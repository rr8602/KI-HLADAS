// DlgSimulator.cpp : 구현 파일입니다.
//

#include "stdafx.h"
#include "KI-HLT.h"
#include "DlgSimulator.h"
#include "afxdialogex.h"


// CDlgSimulator 대화 상자입니다.

IMPLEMENT_DYNAMIC(CDlgSimulator, CDialogEx)

CDlgSimulator::CDlgSimulator(CWnd* pParent /*=NULL*/)
	: CDialogEx(CDlgSimulator::IDD, pParent)
	, m_strUnit("")
	, m_fUD(0)
	, m_fLR(0)
	, m_nCD(0)
{

}

CDlgSimulator::~CDlgSimulator()
{
}

void CDlgSimulator::DoDataExchange(CDataExchange* pDX)
{
	CDialogEx::DoDataExchange(pDX);

	DDX_Text(pDX, IDC_ED_UD, m_fUD) ;
	DDX_Text(pDX, IDC_ED_LR, m_fLR) ;
	DDX_Text(pDX, IDC_ST_UNIT, m_strUnit) ;
	DDX_Text(pDX, IDC_ED_CD, m_nCD) ;

	DDX_Radio(pDX, IDC_RD_U, m_nUD) ;
	DDX_Radio(pDX, IDC_RD_L, m_nLR) ;
}


BEGIN_MESSAGE_MAP(CDlgSimulator, CDialogEx)
	ON_BN_CLICKED(IDC_BT_UD, &CDlgSimulator::OnBnClickedBtUd)
	ON_BN_CLICKED(IDC_BT_LR, &CDlgSimulator::OnBnClickedBtLr)
	ON_BN_CLICKED(IDC_BT_CD, &CDlgSimulator::OnBnClickedBtCd)
END_MESSAGE_MAP()



BOOL CDlgSimulator::OnInitDialog()
{
	CDialogEx::OnInitDialog();
	
	return TRUE;  // return TRUE unless you set the focus to a control
	// 예외: OCX 속성 페이지는 FALSE를 반환해야 합니다.
}


void CDlgSimulator::PostNcDestroy()
{
	delete this ;

	CDialogEx::PostNcDestroy();
}


void CDlgSimulator::ShowSimul()
{
	this->ShowWindow(SW_SHOW);

	if (ma->m_stConfig.strDisplayType == "0" )		m_strUnit = "DEG" ;
	else if ( ma->m_stConfig.strDisplayType == "1") m_strUnit = "cm" ;
	else											m_strUnit = "cm" ;
//	m_strUnit = "" ;
	m_fUD = 0 ;
	m_fLR= 0 ;
	m_nCD= 0 ;

	m_nUD = 0  ;
	m_nLR = 0  ;
	

	UpdateData(FALSE) ;
	

}

void CDlgSimulator::OnBnClickedBtUd()
{
	UpdateData(TRUE) ;

	if ( m_nUD == 1 ) m_fUD *= -1 ;

	double dRes = m_fUD;
	if ( ma->m_stConfig.strDisplayType == "0" )
	{
		dRes = ma->DegreeMinToCM(m_fUD ) ;
	}

	ma->SetUD(dRes) ;
	ma->UpdateDisplay() ;
}


void CDlgSimulator::OnBnClickedBtLr()
{
	UpdateData(TRUE) ;
	if ( m_nLR == 0 ) m_fLR *= -1 ;
	double dRes = m_fLR;
	if ( ma->m_stConfig.strDisplayType == "0" )
	{
		dRes = ma->DegreeMinToCM(m_fLR ) ;
	}
	
	ma->SetLR(dRes) ;
	ma->UpdateDisplay() ;
}


void CDlgSimulator::OnBnClickedBtCd()
{
	UpdateData(TRUE) ;


	ma->SetCD(m_nCD) ;
	ma->UpdateDisplay() ;

}
