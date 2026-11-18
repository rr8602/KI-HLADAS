// DlgInCam.cpp : 구현 파일입니다.
//

#include "stdafx.h"
#include "KI-HLT.h"
#include "DlgInCam.h"
#include "afxdialogex.h"


// CDlgInCam 대화 상자입니다.

IMPLEMENT_DYNAMIC(CDlgInCam, CDialogEx)

CDlgInCam::CDlgInCam(CWnd* pParent /*=NULL*/)
	: CDialogEx(CDlgInCam::IDD, pParent)
	,m_strData("")
{
	m_bShow = FALSE ;
}

CDlgInCam::~CDlgInCam()
{
}

void CDlgInCam::DoDataExchange(CDataExchange* pDX)
{
	CDialogEx::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_ST_IMAGE, m_ST_IMAGE);
	DDX_Control(pDX, IDC_ST_DATA, m_ST_DATA);

	//DDX_Text(pDX, IDC_ST_DATA, m_strData);
}


BEGIN_MESSAGE_MAP(CDlgInCam, CDialogEx)
	ON_BN_CLICKED(IDOK, &CDlgInCam::OnBnClickedOk)
	ON_WM_CLOSE()
	ON_BN_CLICKED(IDC_BT_ZOOMIN, &CDlgInCam::OnBnClickedBtZoomin)
END_MESSAGE_MAP()


// CDlgInCam 메시지 처리기입니다.



void CDlgInCam::ShowCam()
{
	this->ShowWindow(SW_SHOW);
	ma->m_Cam_In.SetDrawWnd(&m_ST_IMAGE);
	
	m_bShow = TRUE ;
	ma->SLEEPS(100) ;
}


BOOL CDlgInCam::OnInitDialog()
{
	CDialogEx::OnInitDialog();

	return TRUE;  
}


void CDlgInCam::OnBnClickedOk()
{
	this->ShowWindow(SW_HIDE);
	m_bShow = FALSE ;
	ma->m_Cam_In.HideWndEx() ;

	CDialogEx::OnOK();
}


void CDlgInCam::OnClose()
{
	this->ShowWindow(SW_HIDE);
	m_bShow = FALSE ;
	ma->m_Cam_In.HideWndEx() ;


	CDialogEx::OnClose();
}

void CDlgInCam::SetData(int nX, int nY, int nValue) 
{
	if ( m_bShow )
	{
		//m_strData.Format("x = %d, y = %d, value = %d", nX, nY, nValue) ;
		//m_ST_DATA.SetWindowText(m_strData) ;
	}
//	UpdateData(FALSE) ;

}

void CDlgInCam::OnBnClickedBtZoomin()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
}


void CDlgInCam::PostNcDestroy()
{
	delete this ;
	CDialogEx::PostNcDestroy();
}
