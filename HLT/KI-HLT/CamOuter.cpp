#include "StdAfx.h"
#include "CamOuter.h"
#include "opencv2/opencv.hpp"
#include "ViewMain.h"



CCamOuter::CCamOuter(void)
{
	
	m_hlFC = NULL ;
	
}

CCamOuter::~CCamOuter(void)
{

}



BOOL CCamOuter::InitThread(int nCamNo, CString strWndName, CWnd *pWnd) 
{
	if (nCamNo == 0 ) return FALSE ;
	m_strWndName = strWndName ;
	m_strWndName1 = m_strWndName + "1";

	m_nCamNO = nCamNo ;
	CWinThread *p1 = NULL ;

	p1 = AfxBeginThread(ThreadCamReadOut, this) ;

	if ( p1 == NULL) 
	{
		AfxMessageBox("Thread Error!!") ;
		return FALSE ;
	}
	return TRUE ;
}


UINT CCamOuter::ThreadCamReadOut(LPVOID _mothod)                                       
{
	
	CCamOuter *pThis = (CCamOuter*)_mothod;
	if ( !pThis ) return 0;
	pThis->ThreadFunc() ;
	return 0 ;
 	
}
void CCamOuter::ThreadFunc() 
{
	if ( !ma->m_IDSCam_OUT.OpenCamera(m_nCamNO) ) return ;

	if (ma->m_IDSCam_OUT.m_nBitsPerPixel == 8 )
	{
		m_frameOdd.create(ma->m_IDSCam_OUT.m_imageSize.s32Height, ma->m_IDSCam_OUT.m_imageSize.s32Width, CV_8UC1) ;
		m_frameEven.create(ma->m_IDSCam_OUT.m_imageSize.s32Height, ma->m_IDSCam_OUT.m_imageSize.s32Width, CV_8UC1) ;
	}
	else
	{
		m_frameOdd.create(ma->m_IDSCam_OUT.m_imageSize.s32Height, ma->m_IDSCam_OUT.m_imageSize.s32Width, CV_8UC4) ;
		m_frameEven.create(ma->m_IDSCam_OUT.m_imageSize.s32Height, ma->m_IDSCam_OUT.m_imageSize.s32Width, CV_8UC4) ;
	}

	m_bOpen = TRUE ;


	unsigned int oldFrameNum = 0;
	ma->m_IDSCam_OUT.m_Oimgbuf = (char *)m_frameOdd.data;
	ma->m_IDSCam_OUT.m_Eimgbuf = (char *)m_frameEven.data;

	if ( !ma->m_IDSCam_OUT.StartVideo() ) return ;
	ma->SetTimer(2, 100, NULL) ;

	ma->m_IDSCam_OUT.m_FrameNum = 0 ;

	Point2i p0 ;
	Point2f pf0 ;

	Size2i imgsize = Size2i(ma->m_IDSCam_OUT.m_imageSize.s32Width,ma->m_IDSCam_OUT.m_imageSize.s32Height) ;
	
	m_hlFC = new CHeadlampFC(imgsize) ;
	
	if(m_hlFC) 
		m_hlFC->SetAvgPosParm(10, 20) ;

	while(!m_bFinish)
	{
		if ( !m_bReadCam)
		{
			ma->SLEEPS(1) ;
			continue;
		}


	
		if(ma->m_IDSCam_OUT.m_FrameNum!=0 /*&& ma->m_IDSCam.m_FrameNum!= oldFrameNum*/)
		{
			oldFrameNum = ma->m_IDSCam_OUT.m_FrameNum;
			if (ma->m_IDSCam_OUT.m_FrameNum % 2) { // Odd
				m_src = m_frameOdd.clone() ;
			}
			else {

				m_src = m_frameEven.clone() ;
			}
		}
		else
			continue ;

		if ( m_src.rows == 0 || m_src.cols == 0 ) continue ;

		if (ma->m_IDSCam_OUT.m_nBitsPerPixel == 32 )
			cvtColor(m_src, m_src, COLOR_BGR2GRAY) ;

		m_hlFC->SetImage(m_src);


		Point2f pf0, pf1, pf2, pf3, pf4 ;
		int num = m_hlFC->SearchLampCenter(TRUE);
		//num = 1 ;
		if ( num <= 0 ) 
		{
			pf0.x = 0 ; 
			pf0.y = 0 ;

		}
		else
		{
			if (ma->m_nHorL_Beam == N00 && ma->m_nLorR == N01 )
			{
				ma->m_stParamAlign.nFCAlgorizm = FC_LE ;
			}
			else if ( ma->m_nHorL_Beam == N00 && ma->m_nLorR == N00 )
			{
				ma->m_stParamAlign.nFCAlgorizm = FC_RI ;
			}
			//else
				//ma->m_stParamAlign.nFCAlgorizm = FC_BOUNDARY ;


			switch(ma->m_stParamAlign.nFCAlgorizm )
			{
			case FC_UP:
				pf0 = m_hlFC->GetLampCenterTop(true) ;
				break;
			case FC_DN:
				pf0 = m_hlFC->GetLampCenterBottom(true) ;
				break;
			case FC_LE:
				pf0 = m_hlFC->GetLampCenterLeft(true) ;
				break;
			case FC_RI:
				pf0 = m_hlFC->GetLampCenterRight(true) ;
				break;
			case FC_BIG:
				pf0 = m_hlFC->GetLampCenterSizeOrder(0) ;
				break;
			case FC_SMALL:
				pf0 = m_hlFC->GetLampCenterSizeOrder(num-1) ;
				break;
			case FC_BOUNDARY:
				pf0 = m_hlFC->GetBoundaryCenter(true) ;
				break;
			case FC_CENTROID:
				pf0 = m_hlFC->GetLampCentroid(true) ;
				break;
			}
		}
		
		

		//if ( pf0.x == 0 || pf0.y == 0 ) continue ;

		dstColor = Mat(m_src.rows, m_src.cols, CV_8UC3) ;		
		cvtColor(m_src, dstColor, COLOR_GRAY2BGR) ;
		
		if ( ma->m_bLineOut )
			ma->m_ImageProcess.DrawCenterImage(dstColor, Scalar(255), 2) ;

		
		if ( ma->m_bTargetOut )
		{
			pf1 = (pf0 - Point2f(30, 0));
			pf2 = (pf0 + Point2f(30, 0));
			pf3 = (pf0 - Point2f(0, 30));
			pf4 = (pf0 + Point2f(0, 30));
			line(dstColor, pf1, pf2, Scalar(255, 255, 255), 4);
			line(dstColor, pf3, pf4, Scalar(255, 255, 255), 4);
			line(dstColor, pf1, pf2, Scalar(0, 255, 0), 2);
			line(dstColor, pf3, pf4, Scalar(0, 255, 0), 2);

		}

		if ( ma->m_bOutDataShow )
		{
			int nXDiff = pf0.x - m_src.cols/2 ;
			int nYDiff = pf0.y - m_src.rows/2;
			ma->m_ImageProcess.ShowDiffText(dstColor, nXDiff, nYDiff) ;
		}
		CViewMain *pView = (CViewMain *)ma->m_pFormView[VIEW_MAIN] ;
		
		
		imshow((LPCTSTR)m_strWndName, dstColor) ;

		if ( pf0.x > -1 )
			pView->SetCenterPosition(pf0) ;
		ma->SLEEPS(50) ;
	}


}
