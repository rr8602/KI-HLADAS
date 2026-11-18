#pragma once
#include "stdafx.h"
#include <process.h>
#include "uEye.h"


class CIDSCamSet
{
public:
	CIDSCamSet();	// constructor
	~CIDSCamSet();	// distructor
public:

#define SEQ_BUFFERS 10

	// uEye varibles
	HIDS	m_hCam;				// handle to camera
	SENSORINFO m_sInfo;			// Sensor information
	CAMINFO m_CamInfo;			// Camera Infomation
	INT m_nBitsPerPixel;
	unsigned long m_dwSingleBufferSize; // single buffer size

	bool m_isCameraOpend ; // 카메라 open여부 상태표시
	INT m_Ret;

	// buffer export
	char* m_Oimgbuf ; // IDS SDK와 같은 형으로 표현하려고 unsigned 제외
	char* m_Eimgbuf ;
	unsigned long m_FrameNum ;

	// memory and sequence buffers
	INT		m_lSeqMemId[SEQ_BUFFERS];	// camera memory - buffer ID
	char*	m_pcSeqImgMem[SEQ_BUFFERS];	// camera memory - pointer to buffer
	int		m_nSeqNumId[SEQ_BUFFERS];	// varibale to hold the number of the sequence buffer Id
	//	int		m_SeqMode;						// ringbuffer or linear bufer
	bool	m_isSeqAlloc;				// sequence buffer 할당 여부: true -> 할당, false->비할당

	// Init variables
	IS_SIZE_2D m_imageSize;	// camera width, height
	double m_dblMin, m_dblMax, m_dblInc;
	double m_dbExposure ;

	BOOL		m_bInCam ;

	void		GetMaxImageSize(INT* pnSizeX, INT* pnSizeY);
	bool		SeqBuilt();
	bool		SeqKill();

	bool		OpenCamera(int id);
	bool		StartVideo();
	void		StopVideo();

	void		ThreadProcEvent();

	void		LoadParam() ;
	void		SetExposure(double dEposure) ;
	double		GetExposure() ;
	void		TestFunc()  ;
	void		SaveParam() ;
	void		ReLoadExposure() ;
	void		Laser() ;
protected:
	HANDLE  m_hEv; // Event Handle
	// threads
	HANDLE  m_hThreadEvent;
	BOOL    m_boRunThread;
	DWORD   m_dwThreadIDEvent;

	bool SetEvent();
	bool DisableEvent();

};

