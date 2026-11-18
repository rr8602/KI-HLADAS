// DlgOutCam.cpp : 구현 파일입니다.
//

#include "stdafx.h"
#include "KI-HLT.h"
#include "DlgOutCam.h"
#include "afxdialogex.h"

#include "opencv2/opencv.hpp"

using namespace cv;

#define TIMER_OUT 1
// CDlgOutCam 대화 상자입니다.

IMPLEMENT_DYNAMIC(CDlgOutCam, CDialogEx)

CDlgOutCam::CDlgOutCam(CWnd* pParent /*=NULL*/)
	: CDialogEx(CDlgOutCam::IDD, pParent)
{
	m_bLaser = TRUE ;
}

CDlgOutCam::~CDlgOutCam()
{
}

void CDlgOutCam::DoDataExchange(CDataExchange* pDX)
{
	CDialogEx::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_ST_IMAGE, m_ST_IMAGE);
	DDX_Control(pDX, IDC_BT_ZOOMIN, m_BT_ZOOMIN);
	DDX_Control(pDX, IDC_BT_ZOOMOUT, m_BT_ZOOMOUT);
	DDX_Control(pDX, IDC_CHK_LASER, m_CHK_LASER);
	DDX_Control(pDX, IDC_BT_LASER, m_BT_LASER);
	DDX_Control(pDX, IDOK, m_BT_OK);
}


BEGIN_MESSAGE_MAP(CDlgOutCam, CDialogEx)
	ON_BN_CLICKED(IDC_BT_ZOOMIN, &CDlgOutCam::OnBnClickedBtZoomin)
	ON_BN_CLICKED(IDC_BT_ZOOMOUT, &CDlgOutCam::OnBnClickedBtZoomout)
	ON_BN_CLICKED(IDOK, &CDlgOutCam::OnBnClickedOk)
	ON_WM_TIMER()
	ON_WM_DESTROY()
	ON_BN_CLICKED(IDC_CHK_LASER, &CDlgOutCam::OnBnClickedChkLaser)
	ON_BN_CLICKED(IDC_BT_LASER, &CDlgOutCam::OnBnClickedBtLaser)
	ON_WM_PAINT()
END_MESSAGE_MAP()


// CDlgOutCam 메시지 처리기입니다.


void CDlgOutCam::OnBnClickedBtZoomin()
{
	if ( ma->m_stCamSet.dOutScope == 2.5 ) return ;
	ma->m_stCamSet.dOutScope = ma->m_stCamSet.dOutScope + 0.5 ;
	ma->SaveCamFile() ;
}


void CDlgOutCam::OnBnClickedBtZoomout()
{
	if ( ma->m_stCamSet.dOutScope == 1 ) return; 
	ma->m_stCamSet.dOutScope = ma->m_stCamSet.dOutScope - 0.5 ;
	ma->SaveCamFile() ;
}


void CDlgOutCam::OnBnClickedOk()
{
	m_bLaser = !m_bLaser ;
	

	//ma->m_SerialBoard.SendBoardData(LASER_VETY, m_bLaser) ;
	//ma->m_SerialBoard.SendBoardData(LASER_HORI, m_bLaser) ;

	ma->LASER_OnOff(m_bLaser) ;


	CDialogEx::OnOK();
}
// #pragma comment( lib, "vfw32.lib" )
// #include <Vfw.h>
// 
// HWND hWndMain;
// HDC hdc;
// HWND hVfw;
// BITMAPINFO Bm;
// LRESULT CALLBACK FramInfo(HWND, LPVIDEOHDR);


BOOL CDlgOutCam::OnInitDialog()
{
	CDialogEx::OnInitDialog();

	
	
 	if ( !ma->m_CamOut.InitThread(ma->m_stCamSet.nOutCamNum, "OUTCAM", &m_ST_IMAGE) ) AfxMessageBox("외부 카메라 에러") ;
 	ma->m_CamOut.m_bFinish = FALSE ;
 	//ma->m_CamOut.SetDrawWnd(&m_ST_IMAGE);
 	//SetTimer(TIMER_OUT, 100, NULL) ;
 	ma->m_CamOut.m_bReadCam = TRUE ;


 	m_ST_IMAGE.GetClientRect(m_rect);
	//if ( m_VideoCapture.open(0) )
	//{
		//SetTimer(1, 200, NULL) ;
	//}


	
// 	m_BT_ZOOMIN.LoadBitmaps(IDB_BITMAP_PLUS1, IDB_BITMAP_PLUS2);
// 	m_BT_ZOOMOUT.LoadBitmaps(IDB_BITMAP_MINUS1, IDB_BITMAP_MINUS2);


	m_BT_LASER.mf_setUseFont(TRUE) ;
	m_BT_LASER.mf_setTextFont(20, "굴림") ;

	m_BT_OK.mf_setUseFont(TRUE) ;
	m_BT_OK.mf_setTextFont(20, "굴림") ;


	//ma->m_SerialBoard.SendBoardData(LASER_VETY, m_bLaser) ;
	//ma->m_SerialBoard.SendBoardData(LASER_HORI, m_bLaser) ;

	ma->LASER_OnOff(m_bLaser) ;

	return TRUE;  
}


void CDlgOutCam::DrawMat(HDC hDC, cv::Mat& img)
{
	CV_Assert(!img.empty() && hDC != NULL);
	int ws = (img.cols + 3) & ~3;
	DrawMat(hDC, img, 0, 0, ws, img.rows);


}

void CDlgOutCam::DrawMat(HDC hDC, cv::Mat& img, int x, int y, int dw, int dh)
{
	CV_Assert(!img.empty() && hDC != NULL);

	int bpp = (int)(8 * img.elemSize());
	CV_Assert((bpp == 8 || bpp == 24 || bpp == 32));

	int padding = 0;
	if (bpp < 32) padding = 4 - (img.cols % 4);
	if (padding == 4) padding = 0;

	if (padding > 0 || img.isContinuous() == false) 
	{
		//cv::copyMakeBorder(img, img, 0, 0, 0, padding, cv::BORDER_CONSTANT, 0);
	}

	uchar buffer[sizeof(BITMAPINFO) + 255 * sizeof(RGBQUAD)];
	BITMAPINFO* binfo = (BITMAPINFO*)buffer;

	BITMAPINFOHEADER* bmih = &(binfo->bmiHeader);
	memset(bmih, 0, sizeof(*bmih));
	bmih->biSize = sizeof(BITMAPINFOHEADER);
	bmih->biWidth = img.cols;
	bmih->biHeight = -abs(img.rows);
	bmih->biPlanes = 1;
	bmih->biBitCount = (unsigned short)bpp;
	bmih->biCompression = BI_RGB;

	if (img.channels() == 1) {
		RGBQUAD* palette = binfo->bmiColors;
		for (int i = 0; i < 256; i++) {
			palette[i].rgbBlue = palette[i].rgbGreen = palette[i].rgbRed = (uchar)i;
			palette[i].rgbReserved = 0;
		}
	}

	if (img.cols == dw && img.rows == dh) {
		::SetDIBitsToDevice(hDC,	// hdc
			x,				// DestX
			y,				// DestY
			img.cols,		// nSrcWidth
			img.rows,		// nSrcHeight
			0,				// SrcX
			0,				// SrcY
			0,				// nStartScan
			img.rows,		// nNumScans
			img.data,		// lpBits
			binfo,			// lpBitsInfo
			DIB_RGB_COLORS);	// wUsage
	}
	else {
		SetStretchBltMode(hDC, COLORONCOLOR);
 		 		::StretchDIBits(hDC,
 		 			x, y, dw, dh,
 		 			0, 0, img.cols, img.rows,
 		 			img.data, binfo, DIB_RGB_COLORS, SRCCOPY);

// 		int nCenterX = img.cols /2 ;
// 		int nCenterY = img.rows /2 ;
// 		int nStartX = img.cols/4 ;
// 		int nStartY = img.rows/4 ;
// 		::StretchDIBits(hDC,
// 			x, y, dw, dh,
// 			nStartX, nStartY, nCenterX, nCenterY,
// 			img.data, binfo, DIB_RGB_COLORS, SRCCOPY);



	}
}



void CDlgOutCam::OnTimer(UINT_PTR nIDEvent)
{

	if ( nIDEvent == 1 )
	{
		m_VideoCapture.read(m_frameEven) ;
		ma->m_ImageProcess.ZoomOutcam(m_frameEven, m_ImageRes, ma->m_stCamSet.dOutScope) ;
		Invalidate(FALSE) ;
	}

	CDialogEx::OnTimer(nIDEvent);
}


void CDlgOutCam::OnDestroy()
{
	KillTimer(1) ;
	//m_VideoCapture.release() ;
	ma->m_CamOut.HideWnd() ;
	ma->m_CamOut.m_bFinish = TRUE ;

	CDialogEx::OnDestroy();
	
	


}


void CDlgOutCam::OnBnClickedChkLaser()
{
	
	ma->LASER_OnOff(m_CHK_LASER.GetCheck() ) ;
	//ma->m_SerialBoard.SendBoardData(LASER_VETY, m_CHK_LASER.GetCheck() ) ;
	//ma->m_SerialBoard.SendBoardData(LASER_HORI, m_CHK_LASER.GetCheck() ) ;

}


void CDlgOutCam::OnBnClickedBtLaser()
{
	m_bLaser = !m_bLaser ;

	ma->LASER_OnOff(m_bLaser) ;
	//ma->m_SerialBoard.SendBoardData(LASER_VETY, m_bLaser) ;
	//ma->m_SerialBoard.SendBoardData(LASER_HORI, m_bLaser) ;


}


void CDlgOutCam::OnPaint()
{
	CPaintDC dc(this); 
	

	if ( !m_ImageRes.empty() ) 
	{
		DrawMat(m_ST_IMAGE.GetDC()->m_hDC, m_ImageRes, m_rect.left, m_rect.top, m_rect.Width(), m_rect.Height());
	}
}
