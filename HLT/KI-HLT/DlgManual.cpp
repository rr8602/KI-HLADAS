// DlgManual.cpp : 구현 파일입니다.
//

#include "stdafx.h"
#include "KI-HLT.h"
#include "DlgManual.h"
IMPLEMENT_DYNAMIC(CDlgManual, CDialog)

CDlgManual::CDlgManual(CWnd* pParent /*=NULL*/)
	: CDialog(CDlgManual::IDD, pParent)
{

}

CDlgManual::~CDlgManual()
{
}

void CDlgManual::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);

	DDX_Control(pDX, IDC_ED_HIGH_L_CD,	m_ED_HIGH_L_CD);
	DDX_Control(pDX, IDC_ED_HIGH_L_UD,	m_ED_HIGH_L_UD);
	DDX_Control(pDX, IDC_ED_HIGH_L_LR,	m_ED_HIGH_L_LR);
	DDX_Control(pDX, IDC_ED_HIGH_R_CD,	m_ED_HIGH_R_CD);
	DDX_Control(pDX, IDC_ED_HIGH_R_UD,	m_ED_HIGH_R_UD);
	DDX_Control(pDX, IDC_ED_HIGH_R_LR,	m_ED_HIGH_R_LR);

	

	DDX_Text(pDX, IDC_ED_HIGH_L_CD, m_strHIGH_L_CD);
	DDX_Text(pDX, IDC_ED_HIGH_L_UD, m_strHIGH_L_UD);
	DDX_Text(pDX, IDC_ED_HIGH_L_LR, m_strHIGH_L_LR);
	DDX_Text(pDX, IDC_ED_HIGH_R_CD, m_strHIGH_R_CD);
	DDX_Text(pDX, IDC_ED_HIGH_R_UD, m_strHIGH_R_UD);
	DDX_Text(pDX, IDC_ED_HIGH_R_LR, m_strHIGH_R_LR);
	DDX_Radio(pDX, IDC_RD_1, m_n2DS) ;
	
}


BEGIN_MESSAGE_MAP(CDlgManual, CDialog)
	ON_BN_CLICKED(IDC_BUTTON1, &CDlgManual::OnBnClickedButton1)
END_MESSAGE_MAP()


BOOL CDlgManual::OnInitDialog()
{
	CDialog::OnInitDialog();

	
	ma->m_Database.FindHLTData(&m_cResult, ma->m_selectCarName, 0);

	m_strHIGH_L_CD = m_cResult.strL_CD ;
	m_strHIGH_L_UD = m_cResult.strL_UD ;
	m_strHIGH_L_LR = m_cResult.strL_LR ;
	m_strHIGH_R_CD = m_cResult.strR_CD ;
	m_strHIGH_R_UD = m_cResult.strR_UD ;
	m_strHIGH_R_LR = m_cResult.strR_LR ;

	m_n2DS = atoi(m_cResult.strKIND) - N02 ;

	UpdateData(FALSE) ;

	return TRUE ;
}


void CDlgManual::OnBnClickedButton1()
{
	UpdateData(TRUE) ;
	
	Ctbl_Result cResult;
	cResult.strL_CD = m_strHIGH_L_CD;
	cResult.strL_UD = m_strHIGH_L_UD;
	cResult.strL_LR = m_strHIGH_L_LR;
	cResult.strR_CD = m_strHIGH_R_CD;
	cResult.strR_UD = m_strHIGH_R_UD;
	cResult.strR_LR = m_strHIGH_R_LR;

	cResult.strJSNO = m_cResult.strJSNO ;
	cResult.strC_NO = m_cResult.strC_NO ;
	cResult.strKIND = m_cResult.strKIND ;
	cResult.strTYPE = m_cResult.strTYPE ;
	
	cResult.strL_CD_PAN = "1" ;
	cResult.strL_UD_PAN = "1" ;
	cResult.strL_LR_PAN = "1" ; 
	cResult.strR_CD_PAN = "1" ; 
	cResult.strR_UD_PAN = "1" ; 
	cResult.strR_LR_PAN = "1" ; 
	cResult.strTOTALPAN = "1" ; 
	cResult.strHEIGHT_L = "1" ; 
	cResult.strHEIGHT_R = "1" ; 
	cResult.strSEND = "0";
	cResult.strDATE = m_cResult.strDATE ;



	ma->m_Database.DeleteDBItem("tbl_HLTHigh", "JSNO", m_cResult.strJSNO) ;
	ma->m_Database.InsertResult(&cResult, 0) ;

}

