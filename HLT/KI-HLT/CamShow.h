#pragma once

#include "opencv2/opencv.hpp"
using namespace cv;

class CCamShow
{
public:
	CCamShow(void);
	~CCamShow(void);

public:
	Mat					m_frameOdd ;
	Mat					m_frameEven ;
	CWnd*				m_pWnd ;	
	BOOL				m_bReadCam ;
	CString				m_strWndName ;
	CString				m_strWndName1;
	CRect				m_WinRect ;
	int					m_nCamNO ;
	BOOL				m_bOpen ;


	Mat					m_src ;
	Mat					dstColor; 

	int					m_nImageMode ; // 0 ; 기본 ; 1 = 등고선 2 = Black & white 3 = 검정

	BOOL				m_bFinish ;
public:
	BOOL				IsOpen(){return m_bOpen ;} 
	void				SetDrawWnd(CWnd* pWnd);
	void				SetDrawWnd1( ) ;
	void				SetDrawWnd_InCam( ) ;
	void				HideWnd() ;
	void				HideWndEx()  ;
	void				ShowWnd()  ;
	void				MyWindowToTop() ;
	void				MoveWindowOut(int nX, int nY, int nW, int nH) ;
	void				ShowWndInCam() ;


};

