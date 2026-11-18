#include "StdAfx.h"
#include "CIDSCamSet.h"

unsigned WINAPI threadProcEvent(void* pv);
#pragma comment(lib, "ueye_api.lib")//
CIDSCamSet::CIDSCamSet()
{
	// init
	m_dwSingleBufferSize = 0;
	m_isSeqAlloc = false; // not allocated yet

	m_isCameraOpend = false; // 카메라 open여부 상태표시
	m_Oimgbuf = NULL; // IDS SDK와 같은 형으로 표현하려고 unsigned 제외
	m_Eimgbuf = NULL;
	m_FrameNum = 0;

	m_hEv = NULL; // Event Handle

	m_hThreadEvent= NULL;
	m_boRunThread= NULL;
	m_dwThreadIDEvent= NULL;

}

CIDSCamSet::~CIDSCamSet()
{
	SeqKill();
	DisableEvent();
	if (m_isCameraOpend)
	{
		is_ExitCamera(m_hCam);
		m_isCameraOpend = false;
	}
}

bool CIDSCamSet::OpenCamera(int id)
{
	if (m_isCameraOpend)
	{
		is_ExitCamera(m_hCam);
		m_isCameraOpend = false;
	}

	// init camera
	m_hCam = (HIDS)id;  // open next camera
	m_Ret = is_InitCamera(&m_hCam, NULL);
	if (m_Ret != IS_SUCCESS)
		return false;

	m_isCameraOpend = true;

	// Retrieve sensor/Camera info
	is_GetSensorInfo(m_hCam, &m_sInfo);
	is_GetCameraInfo(m_hCam, &m_CamInfo);

	// set for monochrome image
// 	m_nBitsPerPixel = 8;
// 	m_Ret = is_SetColorMode(m_hCam, IS_CM_MONO8);
// 	if (m_Ret != IS_SUCCESS)
// 		return false;

	m_Ret = is_ParameterSet(m_hCam, IS_PARAMETERSET_CMD_LOAD_EEPROM, NULL, NULL);

	//m_Ret = is_ParameterSet(m_hCam, IS_PARAMETERSET_CMD_LOAD_FILE, NULL, NULL);


	switch(is_SetColorMode( m_hCam, IS_GET_COLOR_MODE ) )
	{
	case IS_CM_RGBA12_UNPACKED:
	case IS_CM_BGRA12_UNPACKED:
		m_nBitsPerPixel = 64;
		break;

	case IS_CM_RGB12_UNPACKED:
	case IS_CM_BGR12_UNPACKED:
	case IS_CM_RGB10_UNPACKED:
	case IS_CM_BGR10_UNPACKED:
		m_nBitsPerPixel = 48;
		break;

	case IS_CM_RGBA8_PACKED:
	case IS_CM_BGRA8_PACKED:
	case IS_CM_RGB10_PACKED:
	case IS_CM_BGR10_PACKED:
	case IS_CM_RGBY8_PACKED:
	case IS_CM_BGRY8_PACKED:
		m_nBitsPerPixel = 32;
		break;

	case IS_CM_RGB8_PACKED:
	case IS_CM_BGR8_PACKED:
		m_nBitsPerPixel = 24;
		break;

	case IS_CM_BGR565_PACKED:
	case IS_CM_UYVY_PACKED:
	case IS_CM_CBYCRY_PACKED:
		m_nBitsPerPixel = 16;
		break;

	case IS_CM_BGR5_PACKED:
		m_nBitsPerPixel = 15;
		break;

	case IS_CM_MONO16:
	case IS_CM_SENSOR_RAW16:
	case IS_CM_MONO12:
	case IS_CM_SENSOR_RAW12:
	case IS_CM_MONO10:
	case IS_CM_SENSOR_RAW10:
		m_nBitsPerPixel = 16;
		break;

	case IS_CM_RGB8_PLANAR:
		m_nBitsPerPixel = 24;
		break;

	case IS_CM_MONO8:
	case IS_CM_SENSOR_RAW8:
	default:
		m_nBitsPerPixel = 8;
		break;
	}

	//INT nSizeX, nSizeY; 
	//GetMaxImageSize(&nSizeX, &nSizeY);


    is_AOI(m_hCam, IS_AOI_IMAGE_GET_SIZE, (void*)&m_imageSize, sizeof(m_imageSize));

	
	m_Ret = is_AOI(m_hCam, IS_AOI_IMAGE_SET_SIZE, (void*)&m_imageSize, sizeof(m_imageSize));
	if (m_Ret != IS_SUCCESS)
		return false;

	// calculate single buffer size
	m_dwSingleBufferSize = m_imageSize.s32Width * m_imageSize.s32Height * m_nBitsPerPixel / 8;

	// allocate memory and built the sequence
	SeqBuilt();


	INT nRet = is_Exposure(m_hCam, IS_EXPOSURE_CMD_GET_EXPOSURE_RANGE_MIN,
		(void*)&m_dblMin, sizeof(m_dblMin));
	nRet = is_Exposure(m_hCam, IS_EXPOSURE_CMD_GET_EXPOSURE_RANGE_MAX,
		(void*)&m_dblMax, sizeof(m_dblMax));
	nRet = is_Exposure(m_hCam, IS_EXPOSURE_CMD_GET_EXPOSURE_RANGE_INC, 
		(void*)&m_dblInc, sizeof(m_dblInc));


	

	return true;
}

void CIDSCamSet::ReLoadExposure()
{
	int nRet = is_Exposure(m_hCam, IS_EXPOSURE_CMD_GET_EXPOSURE, 
		(void*)&m_dbExposure, sizeof(m_dbExposure));
}

bool CIDSCamSet::SeqKill()
{
	if (m_isSeqAlloc == false)
		return false;

	// remove the buffers from the sequence
	INT nRet = IS_SUCCESS;

	is_ClearSequence(m_hCam);

	// free seq buffers
	int i;
	for (i = (SEQ_BUFFERS - 1); i >= 0; i--)
	{
		// free buffers
		do
		{
			nRet = is_FreeImageMem(m_hCam, m_pcSeqImgMem[i], m_lSeqMemId[i]);
			if (IS_SEQ_BUFFER_IS_LOCKED == nRet)
			{
				::Sleep(1);
				continue;
			}
			break;
		} while (true);
	}

	// set flag
	m_isSeqAlloc = false;

	return true;
}


bool CIDSCamSet::SeqBuilt()
{
	if (m_isSeqAlloc)
		return false;

	// variables
	unsigned int i;

	INT nAllocSizeX = 0;
	INT nAllocSizeY = 0;

	nAllocSizeX = m_imageSize.s32Width;
	nAllocSizeY = m_imageSize.s32Height;

	UINT nAbsPosX = 0;
	UINT nAbsPosY = 0;

	// absolute pos?
	is_AOI(m_hCam, IS_AOI_IMAGE_GET_POS_X_ABS, (void*)& nAbsPosX, sizeof(nAbsPosX));
	is_AOI(m_hCam, IS_AOI_IMAGE_GET_POS_Y_ABS, (void*)& nAbsPosY, sizeof(nAbsPosY));

	if (nAbsPosX)
	{
		nAllocSizeX = m_sInfo.nMaxWidth;
	}
	if (nAbsPosY)
	{
		nAllocSizeY = m_sInfo.nMaxHeight;
	}

	// calculate single buffer size
	//m_dwSingleBufferSize = nAllocSizeX * nAllocSizeY * m_nBitsPerPixel / 8;

	// alloc seq buffers in a loop
	for (i = 0; i < SEQ_BUFFERS; i++)
	{
		// allocate buffer memory
		m_Ret = is_AllocImageMem(m_hCam,
			nAllocSizeX,
			nAllocSizeY,
			m_nBitsPerPixel,
			&m_pcSeqImgMem[i],
			&m_lSeqMemId[i]);
		if (m_Ret != IS_SUCCESS)
		{
			break;  // it makes no sense to continue
		}

		// put memory into seq buffer
		m_Ret = is_AddToSequence(m_hCam, m_pcSeqImgMem[i], m_lSeqMemId[i]);
		m_nSeqNumId[i] = i + 1; // store sequence buffer number Id
		if (m_Ret != IS_SUCCESS)
		{
			// free latest buffer
			is_FreeImageMem(m_hCam, m_pcSeqImgMem[i], m_lSeqMemId[i]);
			break; // it makes no sense to continue
		}

	}

	m_isSeqAlloc = true; // set flag that the sequence buffers are allocated and attached to the SDK 
	return true;
}


void CIDSCamSet::GetMaxImageSize(INT* pnSizeX, INT* pnSizeY)
{
	// Check if the camera supports an arbitrary AOI
	// Only the ueye xs does not support an arbitrary AOI
	INT nAOISupported = 0;
	BOOL bAOISupported = TRUE;
	if (is_ImageFormat(m_hCam,
		IMGFRMT_CMD_GET_ARBITRARY_AOI_SUPPORTED,
		(void*)& nAOISupported,
		sizeof(nAOISupported)) == IS_SUCCESS)
	{
		bAOISupported = (nAOISupported != 0);
	}

	if (bAOISupported)
	{
		// All other sensors
		// Get maximum image size
		SENSORINFO sInfo;
		is_GetSensorInfo(m_hCam, &sInfo);
		*pnSizeX = sInfo.nMaxWidth;
		*pnSizeY = sInfo.nMaxHeight;
	}
	else
	{
		// Only ueye xs
		// Get image size of the current format
		IS_SIZE_2D imageSize;
		is_AOI(m_hCam, IS_AOI_IMAGE_GET_SIZE, (void*)& imageSize, sizeof(imageSize));

		*pnSizeX = imageSize.s32Width;
		*pnSizeY = imageSize.s32Height;
	}
}

bool CIDSCamSet::StartVideo()
{
	SetEvent();
	// run the image acquisition
	m_Ret = is_CaptureVideo(m_hCam, IS_DONT_WAIT);
	if ( IS_SUCCESS == m_Ret ) return true ;
	else return false;
}

void CIDSCamSet::StopVideo()
{
	m_Ret = is_StopLiveVideo(m_hCam, IS_FORCE_VIDEO_STOP);

	TRACE("") ;
}

bool CIDSCamSet::SetEvent()
{
	m_hEv = CreateEvent(NULL, FALSE, FALSE, NULL);
	is_InitEvent(m_hCam, m_hEv, IS_SET_EVENT_FRAME);
	is_EnableEvent(m_hCam, IS_SET_EVENT_FRAME);

	// create threads 
	m_hThreadEvent = (HANDLE)_beginthreadex(NULL, 0, threadProcEvent, (void*)this, 0, (UINT*)& m_dwThreadIDEvent);
	if (m_hThreadEvent == NULL)
		return false;

	// event handler thread must now be active
	m_boRunThread = TRUE;

	return true;
}

bool CIDSCamSet::DisableEvent()
{
	m_boRunThread = false;
	is_DisableEvent(m_hCam, IS_SET_EVENT_FRAME);
	is_ExitEvent(m_hCam, IS_SET_EVENT_FRAME);

	if ( m_hEv ) CloseHandle(m_hEv);


	return true;
}

unsigned WINAPI threadProcEvent(void* pv)
{
	CIDSCamSet* p = (CIDSCamSet*)pv;

	p->ThreadProcEvent();

	_endthreadex(0);

	return 0;
}

void CIDSCamSet::ThreadProcEvent()
{
	DWORD dwRet;
	int i;

	// run the event handler
	do
	{
		// wait to get signaled
		dwRet = WaitForSingleObject(m_hEv, INFINITE);
		if (m_boRunThread)
		{
			// find the latest image buffer
			INT nNum;
			char* pcMem, * pcMemLast;
			is_GetActSeqBuf(m_hCam, &nNum, &pcMem, &pcMemLast);
			for (i = 0; i < SEQ_BUFFERS; i++)
			{
				if (pcMemLast == m_pcSeqImgMem[i])
					break;
			}

			// lock buffer for processing
			m_Ret = is_LockSeqBuf(m_hCam, m_nSeqNumId[i], m_pcSeqImgMem[i]);

			if (IS_SUCCESS == m_Ret)
			{
				if (m_FrameNum % 2) // previous frame number is odd
				{
					if ( m_Eimgbuf )
						memcpy(m_Eimgbuf, m_pcSeqImgMem[i], m_dwSingleBufferSize);
				}
				else {
					if ( m_Oimgbuf )
						memcpy(m_Oimgbuf, m_pcSeqImgMem[i], m_dwSingleBufferSize);
				}
				m_FrameNum++;

				// unlock buffer
				is_UnlockSeqBuf(m_hCam, m_nSeqNumId[i], m_pcSeqImgMem[i]);
			}
			else
			{
				ma->m_LogClient.LogInfo("m_Ret = %d", m_Ret) ;
			}

		}
	} while (m_boRunThread);
}


void CIDSCamSet::LoadParam() 
{

	//if (m_Ret != IS_SUCCESS) AfxMessageBox("Error Load Parameter") ;

}
void CIDSCamSet::SetExposure(double dEposure) 
{

	if ( m_isCameraOpend == false) return ;

	//dEposure= 73.725;
	//dEposure= 0.145;

	if ( ma->m_nHorL_Beam == 0)
	{
		if ( dEposure == 0 )
			dEposure = 1.2 ;
	}
	else
	{
		if (dEposure == 0 )
			dEposure = 6.0f;
	}
	m_Ret = is_Exposure(m_hCam, IS_EXPOSURE_CMD_SET_EXPOSURE, (void*)&dEposure, sizeof(dEposure));
	if (m_Ret != IS_SUCCESS) AfxMessageBox(" Error SetExposure") ;
}
double CIDSCamSet::GetExposure() 
{
	double dCaps = 0;

	m_Ret = is_Exposure(m_hCam, IS_EXPOSURE_CMD_GET_EXPOSURE, (void*)&dCaps, sizeof(dCaps));
	if (m_Ret != IS_SUCCESS) AfxMessageBox(" Error GetExposure") ;

	return dCaps ;

}

void CIDSCamSet::SaveParam() 
{
	int nRet = is_ParameterSet(m_hCam, IS_PARAMETERSET_CMD_SAVE_EEPROM, NULL, NULL);

}
void CIDSCamSet::TestFunc() 
{
	double dblMin, dblMax, dblInc;
	INT nRet = is_Exposure(m_hCam, IS_EXPOSURE_CMD_GET_EXPOSURE_RANGE_MIN,
		(void*)&dblMin, sizeof(dblMin));
	nRet = is_Exposure(m_hCam, IS_EXPOSURE_CMD_GET_EXPOSURE_RANGE_MAX,
		(void*)&dblMax, sizeof(dblMax));
	nRet = is_Exposure(m_hCam, IS_EXPOSURE_CMD_GET_EXPOSURE_RANGE_INC, 
		(void*)&dblInc, sizeof(dblInc));


	nRet = is_ParameterSet(m_hCam, IS_PARAMETERSET_CMD_SAVE_EEPROM, NULL, NULL);
	TRACE("") ;
}
