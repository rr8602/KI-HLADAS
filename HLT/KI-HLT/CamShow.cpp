#include "StdAfx.h"
#include "CamShow.h"


CCamShow::CCamShow(void)
{
	m_bReadCam = FALSE ;
	m_pWnd = NULL ;
	m_strWndName = "" ;
	m_bOpen = FALSE ;
	m_bFinish = FALSE ;
}


CCamShow::~CCamShow(void)
{
}
void CCamShow::SetDrawWnd(CWnd* pWnd )
{
	
	m_nImageMode = 0  ;
	m_pWnd = pWnd ;
	ma->m_ImageProcess.SetWindowMat(m_strWndName, m_pWnd) ;
	ma->GetWindowRect(m_WinRect) ;
	HWND m_hMediaWindow = (HWND)cvGetWindowHandle(m_strWndName);
	HWND hParent = ::FindWindow(0, m_strWndName);
	::MoveWindow(hParent, 1030,120, 735, 640, TRUE) ;

}

void CCamShow::SetDrawWnd_InCam( )
{

	m_nImageMode = 0  ;
	m_pWnd = NULL ;
	ma->m_ImageProcess.SetWindowMat(m_strWndName, m_pWnd) ;
	ma->GetWindowRect(m_WinRect) ;
	HWND m_hMediaWindow = (HWND)cvGetWindowHandle(m_strWndName);
	HWND hParent = ::FindWindow(0, m_strWndName);
	::MoveWindow(hParent, 1030,120, 735, 640, TRUE) ;

}

void CCamShow::SetDrawWnd1( )
{
	return ;

	m_nImageMode = 0  ;
	ma->m_ImageProcess.SetWindowMat(m_strWndName1, NULL) ;
	HWND m_hMediaWindow = (HWND)cvGetWindowHandle(m_strWndName1);
	HWND hParent = ::FindWindow(0, m_strWndName1);
	::MoveWindow(hParent, 28,150, 630, 480, TRUE) ;
}

void CCamShow::MoveWindowOut(int nX, int nY, int nW, int nH)
{

	m_nImageMode = 0  ;
	//ma->m_ImageProcess.SetWindowMat(m_strWndName, m_pWnd) ;
	//ma->GetWindowRect(m_WinRect) ;
	HWND m_hMediaWindow = (HWND)cvGetWindowHandle(m_strWndName);
	HWND hParent = ::FindWindow(0, m_strWndName);
	::MoveWindow(hParent, nX, nY, nW, nH, TRUE) ;

}


void CCamShow::HideWnd() 
{

	m_bReadCam = FALSE ;	
	HWND hParent = ::FindWindow(0, m_strWndName);

	if ( hParent )
		::ShowWindow(hParent, SW_HIDE) ;
	HWND hParent1 = ::FindWindow(0, m_strWndName1);

	if ( hParent1 )
		::ShowWindow(hParent1, SW_HIDE) ;
	
	
	return ;
}


void CCamShow::HideWndEx() 
{
	HWND hParent = ::FindWindow(0, m_strWndName);
	::ShowWindow(hParent, SW_HIDE) ;
	return ;
}





void CCamShow::ShowWnd() 
{
	ma->m_oldPos.x = 999 ;
	m_bReadCam = TRUE ;

	HWND hParent = ::FindWindow(0, m_strWndName);
	::ShowWindow(hParent, SW_SHOW) ;
	
	if ( m_strWndName == "OUT_CAM")
	{
		::SetWindowPos(hParent, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_SHOWWINDOW ) ;
		::ShowWindow(hParent, SW_SHOW) ;
		MyWindowToTop() ;
	}
	HWND hParent1 = ::FindWindow(0, m_strWndName1);
	::ShowWindow(hParent1, SW_SHOW) ;

	if ( m_strWndName1 == "OUTCAM1")
	{
		::SetWindowPos(hParent1, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_SHOWWINDOW ) ;
		::ShowWindow(hParent1, SW_SHOW) ;
		MyWindowToTop() ;
	}

	HWND hParent2 = ::FindWindow(0, m_strWndName);

	if ( m_strWndName == "IN_CAM") //Camera 화면에서
	{
		::SetWindowPos(hParent2, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_SHOWWINDOW ) ;
		::MoveWindow(hParent2, 1030,120, 735, 640, TRUE) ;
		::ShowWindow(hParent2, SW_SHOW) ;
		MyWindowToTop() ;
	}

	//ma->m_Cam_In.m_hlPA.SetAvgCrossPointParm(ma->m_stParam.nCut_Count , ma->m_stParam.nCut_Th  ) ;

	return ;
}


void CCamShow::ShowWndInCam() 
{
	//측정 에서는 보여주지 않는다.
	m_bReadCam = TRUE ;

	ma->m_nCutOffLorR = 0 ;
	ma->m_nCutOffLineCount = 0 ;
	ma->m_oldPos.x = 999 ;

	HWND hParent = ::FindWindow(0, m_strWndName);
	::ShowWindow(hParent, SW_MINIMIZE) ;
	ma->m_Cam_In.m_hlPA.SetAvgCrossPointParm(ma->m_stParam.nCut_Count , ma->m_stParam.nCut_Th  ) ;
	
	return ;
}




void CCamShow::MyWindowToTop()
{
	HWND hWnd = ::FindWindow(0, m_strWndName);
	if (hWnd == ::GetForegroundWindow()) // 타겟이 현재 작동중인 윈도우이면 안함.
		return;



	// 포커스를 우선 내가 받고 다시 남주기
	::SetActiveWindow(hWnd);
	::UpdateWindow(hWnd);

	DWORD dwID;

	::GetWindowThreadProcessId(::GetForegroundWindow(), &dwID);
	::AttachThreadInput(dwID, ::GetCurrentThreadId(), TRUE);

	::ShowWindow(hWnd, SW_SHOWNORMAL);
	::BringWindowToTop(hWnd); // 아래 방법으로 대체

	::GetWindowThreadProcessId(::GetForegroundWindow(), &dwID);
	::AttachThreadInput(dwID, ::GetCurrentThreadId(), FALSE);

	::UpdateWindow(hWnd);
}




