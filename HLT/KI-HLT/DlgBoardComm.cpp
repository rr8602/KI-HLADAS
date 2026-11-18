// DlgBoardComm.cpp : 구현 파일입니다.
//

#include "stdafx.h"
#include "KI-HLT.h"
#include "DlgBoardComm.h"
#include "afxdialogex.h"


// CDlgBoardComm 대화 상자입니다.

IMPLEMENT_DYNAMIC(CDlgBoardComm, CDialogEx)

CDlgBoardComm::CDlgBoardComm(CWnd* pParent /*=NULL*/)
	: CDialogEx(CDlgBoardComm::IDD, pParent)
{

}

CDlgBoardComm::~CDlgBoardComm()
{
}

void CDlgBoardComm::DoDataExchange(CDataExchange* pDX)
{
	CDialogEx::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_ST_TEMP1, m_ST_TEMP[0]);
	DDX_Control(pDX, IDC_ST_TEMP2, m_ST_TEMP[1]);
	DDX_Control(pDX, IDC_ST_TEMP3, m_ST_TEMP[2]);
	DDX_Control(pDX, IDC_ST_TEMP4, m_ST_TEMP[3]);

	DDX_Control(pDX, IDC_ST_TX, m_ST_TX);
	DDX_Control(pDX, IDC_ST_RX, m_ST_RX);
	DDX_Control(pDX, IDC_ST_INPUT00, m_ST_INPUT[0]);
	DDX_Control(pDX, IDC_ST_INPUT01, m_ST_INPUT[1]);
	DDX_Control(pDX, IDC_ST_INPUT02, m_ST_INPUT[2]);
	DDX_Control(pDX, IDC_ST_INPUT03, m_ST_INPUT[3]);
	DDX_Control(pDX, IDC_ST_INPUT04, m_ST_INPUT[4]);
	DDX_Control(pDX, IDC_ST_INPUT05, m_ST_INPUT[5]);

	DDX_Control(pDX, IDC_BT_CLOSE, m_BT_CLOSE);
	DDX_Control(pDX, IDC_CHK_CD_FIRST, m_CHK_CD_FIRST);
	DDX_Control(pDX, IDC_CHK_CD_CAL, m_CHK_CD_CALC);
	DDX_Control(pDX, IDC_CHK_LASER_V, m_CHK_LASER_V);
	DDX_Control(pDX, IDC_CHK_LASER_H, m_CHK_LASER_H);
}


BEGIN_MESSAGE_MAP(CDlgBoardComm, CDialogEx)
	ON_BN_CLICKED(IDC_BT_CLOSE, &CDlgBoardComm::OnBnClickedBtClose)
	ON_BN_CLICKED(IDC_CHK_CD_FIRST, &CDlgBoardComm::OnBnClickedChkCdFirst)
	ON_BN_CLICKED(IDC_CHK_CD_CAL, &CDlgBoardComm::OnBnClickedChkCdCal)
	ON_BN_CLICKED(IDC_CHK_LASER_V, &CDlgBoardComm::OnBnClickedChkLaserV)
	ON_BN_CLICKED(IDC_CHK_LASER_H, &CDlgBoardComm::OnBnClickedChkLaserH)
END_MESSAGE_MAP()


// CDlgBoardComm 메시지 처리기입니다.


void  CDlgBoardComm::RefreshUI(CString strRX)
{

	CString strParse[16] ;
	int nIndex = 1 ;
	for (int ni = 0 ; ni < 16 ; ni++)
	{
		strParse[ni] = strRX.Mid(ni, 1) ;
	}

	if ( strParse[1] == "K")
	{
		for(int ni = 2 ; ni < 8 ; ni++)
		{
			if(strParse[ni] == "1")
			{
				m_ST_INPUT[ni-2].SetBkColor(RGB(255,0,0)) ;
			}
			else
			{
				m_ST_INPUT[ni-2].SetBkColor(GRAY) ;
			}
		}
	}
	m_ST_RX.SetWindowTextA(strRX) ;

}
void CDlgBoardComm::OnBnClickedBtClose()
{
	this->ShowWindow(SW_HIDE) ;
}


void CDlgBoardComm::OnBnClickedChkCdFirst()
{
//	ma->m_SerialBoard.SendBoardData(LED_INIT_CD, m_CHK_CD_FIRST.GetCheck()) ;

}

void CDlgBoardComm::OnBnClickedChkCdCal()
{
	//ma->m_SerialBoard.SendBoardData(LED_CALC_CD, m_CHK_CD_CALC.GetCheck()) ;

}


void CDlgBoardComm::OnBnClickedChkLaserV()
{
	//ma->m_SerialBoard.SendBoardData(LASER_VETY, m_CHK_LASER_V.GetCheck()) ;

	
}

void CDlgBoardComm::OnBnClickedChkLaserH()
{
	//ma->m_SerialBoard.SendBoardData(LASER_HORI, m_CHK_LASER_H.GetCheck()) ;

	
}

BOOL CDlgBoardComm::OnInitDialog()
{
	CDialogEx::OnInitDialog();
	for ( int ni = 0  ; ni < 6 ; ni++)
	{
		m_ST_INPUT[ni].SetBkColor(GRAY) ;
		m_ST_INPUT[ni].SetFont("굴림", 30, 30) ;		
	}
	m_ST_TX.SetBkColor(GRAY) ;
	m_ST_TX.SetFont("굴림", 30, 30) ;
	
	m_ST_RX.SetBkColor(GRAY) ;
	m_ST_RX.SetFont("굴림", 30, 30) ;

	return TRUE;  
	
}


void CDlgBoardComm::PostNcDestroy()
{
	delete this ;


	CDialogEx::PostNcDestroy();
}
