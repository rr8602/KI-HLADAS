// DlgParamAlign.cpp : 구현 파일입니다.
//

#include "stdafx.h"
#include "KI-HLT.h"
#include "DlgParamAlign.h"
#include "afxdialogex.h"


// CDlgParamAlign 대화 상자입니다.

IMPLEMENT_DYNAMIC(CDlgParamAlign, CDialogEx)

CDlgParamAlign::CDlgParamAlign(CWnd* pParent /*=NULL*/)
	: CDialogEx(CDlgParamAlign::IDD, pParent)
	,m_nFC_COUNT(0)
	,m_nFC_TH(0)
	,m_nBEFORE_DATA_COUNT(0)
	,m_dExposure(0.0)
{

}

CDlgParamAlign::~CDlgParamAlign()
{
}

void CDlgParamAlign::DoDataExchange(CDataExchange* pDX)
{
	CDialogEx::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_ED_FC_COUNT, m_ED_FC_COUNT);
	DDX_Control(pDX, IDC_ED_FC_TH, m_ED_FC_TH);
	DDX_Control(pDX, IDC_ED_BEFORE_DATA_COUNT, m_ED_BEFORE_DATA_COUNT);
	
	DDX_Control(pDX, IDC_CBO_ALGORIZM, m_CB_ALGORIZM);
	DDX_Control(pDX, IDC_CHK_USE_BEFORE, m_chk_usb_before);

	DDX_Control(pDX, IDC_ED_BOUNDARY_X, m_ED_BOUNDARY_X);
	DDX_Control(pDX, IDC_ED_BOUNDARY_Y, m_ED_BOUNDARY_Y);


	DDX_Text(pDX, IDC_ED_FC_COUNT, m_nFC_COUNT);
	DDX_Text(pDX, IDC_ED_FC_TH, m_nFC_TH);
	DDX_Text(pDX, IDC_ED_BEFORE_DATA_COUNT, m_nBEFORE_DATA_COUNT);
	DDX_Text(pDX, IDC_ED_EXPOSURE,		 m_dExposure);

	DDX_Text(pDX, IDC_ED_BOUNDARY_X,		 m_nBoundary_X);
	DDX_Text(pDX, IDC_ED_BOUNDARY_Y,		 m_nBoundary_Y);



}


BEGIN_MESSAGE_MAP(CDlgParamAlign, CDialogEx)
	ON_BN_CLICKED(IDC_BT_EXPOSURE_UP, &CDlgParamAlign::OnBnClickedBtExposureUp)
	ON_BN_CLICKED(IDC_BT_EXPOSURE_DN, &CDlgParamAlign::OnBnClickedBtExposureDn)
	ON_BN_CLICKED(IDC_BT_FC_APPLY, &CDlgParamAlign::OnBnClickedBtFcApply)
	ON_BN_CLICKED(IDC_BT_BEFORE_APPLY, &CDlgParamAlign::OnBnClickedBtBeforeApply)
	ON_BN_CLICKED(IDC_CHK_USE_BEFORE, &CDlgParamAlign::OnBnClickedChkUseBefore)
	ON_BN_CLICKED(IDC_BT_ALGORIZM_APPLY, &CDlgParamAlign::OnBnClickedBtAlgorizmApply)
	ON_BN_CLICKED(IDC_BT_EXPOSURE, &CDlgParamAlign::OnBnClickedBtExposure)
	ON_BN_CLICKED(IDC_BT_BOUNDARY_APPLY, &CDlgParamAlign::OnBnClickedBtBoundaryApply)
END_MESSAGE_MAP()



void CDlgParamAlign::PostNcDestroy()
{
	delete this ;
	CDialogEx::PostNcDestroy();
}


BOOL CDlgParamAlign::OnInitDialog()
{
	CDialogEx::OnInitDialog();
	return TRUE;  

}

void CDlgParamAlign::ShowParam() 
{
	ma->LoadParamFromModel(ma->m_stParam.strModel_NM) ;
	CString strTemp ;

	ma->m_IDSCam_OUT.ReLoadExposure() ;
	m_dExposure = ma->m_IDSCam_OUT.m_dbExposure ;
	UpdateData(FALSE) ;

	
	//ma->ReadPARAMFileAlign() ;
	strTemp.Format("%d", ma->m_stParamAlign.nFC_Count) ;m_ED_FC_COUNT.SetWindowTextA(strTemp) ;
	strTemp.Format("%d", ma->m_stParamAlign.nFC_Th) ;m_ED_FC_TH.SetWindowTextA(strTemp) ;
	strTemp.Format("%d", ma->m_stParamAlign.nBeforeDataCount) ;m_ED_BEFORE_DATA_COUNT.SetWindowTextA(strTemp) ;

	strTemp.Format("%d", ma->m_stParamAlign.nBoundary_X) ;m_ED_BOUNDARY_X.SetWindowTextA(strTemp) ;
	strTemp.Format("%d", ma->m_stParamAlign.nBoundary_Y) ;m_ED_BOUNDARY_Y.SetWindowTextA(strTemp) ;

	m_CB_ALGORIZM.SetCurSel(ma->m_stParamAlign.nFCAlgorizm) ;
	m_chk_usb_before.SetCheck(ma->m_stParamAlign.bUseBefore) ;

	this->ShowWindow(SW_SHOW) ;	
}


void CDlgParamAlign::OnBnClickedBtExposureUp()
{
	UpdateData(TRUE) ;
	ma->m_IDSCam_OUT.ReLoadExposure() ;

	if ( ma->m_IDSCam_OUT.m_dbExposure > ma->m_IDSCam_OUT.m_dblMax - 1)	{
		ma->m_CamOut.HideWnd() ;
		AfxMessageBox("더이상 증가 할 수 없습니다.") ;
		ma->m_CamOut.ShowWnd() ;
		return ;
	}
	double dExposure ;
	dExposure = ma->m_IDSCam_OUT.m_dbExposure + ma->m_IDSCam_OUT.m_dblInc ;
	ma->m_IDSCam_OUT.SetExposure(dExposure) ;
	ma->m_IDSCam_OUT.ReLoadExposure() ;
	m_dExposure = ma->m_IDSCam_OUT.m_dbExposure ;


	UpdateData(FALSE) ;	
}


void CDlgParamAlign::OnBnClickedBtExposureDn()
{
	UpdateData(TRUE) ;
	ma->m_IDSCam_OUT.ReLoadExposure() ;
	if ( ma->m_IDSCam_OUT.m_dbExposure <= ma->m_IDSCam_OUT.m_dblMin  )	{
		ma->m_CamOut.HideWnd() ;
		AfxMessageBox("더이상 감소 할 수 없습니다.") ;
		ma->m_CamOut.ShowWnd() ;
	}

	double dExposure ;
	dExposure = ma->m_IDSCam_OUT.m_dbExposure - ma->m_IDSCam_OUT.m_dblInc ;
	ma->m_IDSCam_OUT.SetExposure(dExposure) ;
	ma->m_IDSCam_OUT.ReLoadExposure() ;
	m_dExposure = ma->m_IDSCam_OUT.m_dbExposure ;
	UpdateData(FALSE) ;

}


void CDlgParamAlign::OnBnClickedBtFcApply()
{
	CString strCount, strTh ;
	m_ED_FC_COUNT.GetWindowTextA(strCount) ;
	m_ED_FC_TH.GetWindowTextA(strTh) ;

	ma->m_stParamAlign.nFC_Count = atoi(strCount) ;
	ma->m_stParamAlign.nFC_Th    = atoi(strTh) ;

	if(ma->m_CamOut.m_hlFC) 
		ma->m_CamOut.m_hlFC->SetAvgPosParm(ma->m_stParamAlign.nFC_Count, ma->m_stParamAlign.nFC_Th) ;


	CString strData ;
	strData.Format("%d", ma->m_stParamAlign.nFC_Count ); ma->WriteInIValue("PARAM_ALIGN", "FC_AVG", strData) ;
	strData.Format("%d", ma->m_stParamAlign.nFC_Th);	 ma->WriteInIValue("PARAM_ALIGN", "FC_TH", strData) ;


}


void CDlgParamAlign::OnBnClickedBtBeforeApply()
{
	UpdateData(TRUE) ;
	ma->m_stParamAlign.nBeforeDataCount = m_nBEFORE_DATA_COUNT ;

	CString strDAta ;
	strDAta.Format("%d", ma->m_stParamAlign.nBeforeDataCount ); 
	ma->WriteInIValue("PARAM_ALIGN", "BEFORE_DATA_COUNT", strDAta) ;

}


void CDlgParamAlign::OnBnClickedChkUseBefore()
{
	ma->m_stParamAlign.bUseBefore = m_chk_usb_before.GetCheck() ;


	CString strDAta ;
	strDAta.Format("%d", ma->m_stParamAlign.bUseBefore ); 
	ma->WriteInIValue("PARAM_ALIGN", "USE_BEFORE_DATA", strDAta) ;
}



void CDlgParamAlign::OnBnClickedBtAlgorizmApply()
{
	ma->m_stParamAlign.nFCAlgorizm = m_CB_ALGORIZM.GetCurSel() ;

	CString strDAta ;
	strDAta.Format("%d", ma->m_stParamAlign.nFCAlgorizm ); 
	ma->WriteInIValue("PARAM_ALIGN", "FC_ALGORIZM", strDAta) ;

}


void CDlgParamAlign::OnBnClickedBtExposure()
{
	UpdateData(TRUE) ;
	ma->m_IDSCam_OUT.ReLoadExposure() ;

	
	//double dExposure ;
	//dExposure = ma->m_IDSCam_OUT.m_dbExposure + ma->m_IDSCam_OUT.m_dblInc ;
	ma->m_IDSCam_OUT.SetExposure(m_dExposure) ;
	ma->m_IDSCam_OUT.ReLoadExposure() ;
	m_dExposure = ma->m_IDSCam_OUT.m_dbExposure ;


	UpdateData(FALSE) ;	
}


void CDlgParamAlign::OnBnClickedBtBoundaryApply()
{
	UpdateData(TRUE) ;
	ma->m_stParamAlign.nBoundary_X = m_nBoundary_X ;
	ma->m_stParamAlign.nBoundary_Y = m_nBoundary_Y ;

	ma->WriteInIValue("PARAM_ALIGN", "OUT_BOUNDARY_X", ma->m_stParamAlign.nBoundary_X) ;
	ma->WriteInIValue("PARAM_ALIGN", "OUT_BOUNDARY_Y", ma->m_stParamAlign.nBoundary_Y) ;

}
