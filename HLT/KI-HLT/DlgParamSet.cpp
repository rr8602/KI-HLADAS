// DlgParamSet.cpp : 구현 파일입니다.
//

#include "stdafx.h"
#include "KI-HLT.h"
#include "DlgParamSet.h"
#include "afxdialogex.h"


// CDlgParamSet 대화 상자입니다.

IMPLEMENT_DYNAMIC(CDlgParamSet, CDialogEx)

CDlgParamSet::CDlgParamSet(CWnd* pParent /*=NULL*/)
	: CDialogEx(CDlgParamSet::IDD, pParent)
{

}

CDlgParamSet::~CDlgParamSet()
{
}

void CDlgParamSet::DoDataExchange(CDataExchange* pDX)
{
	CDialogEx::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_ED_HOT_COUNT, m_ED_HOTPOINT_COUNT);
	DDX_Control(pDX, IDC_ED_HOT_TH, m_ED_HOTPOINT_TH);

	DDX_Control(pDX, IDC_ED_CUT_COUNT, m_ED_CUTOFF_COUNT);
	DDX_Control(pDX, IDC_ED_CUT_TH, m_ED_CUTOFF_TH);



	DDX_Text(pDX, IDC_ED_HOT_COUNT, m_nHOTPOINT_COUNT);
	DDX_Text(pDX, IDC_ED_HOT_TH, m_nHOTPOINT_TH);

	DDX_Text(pDX, IDC_ED_CUT_COUNT, m_nCUTOFF_COUNT);
	DDX_Text(pDX, IDC_ED_CUT_TH, m_nCUTOFF_TH);

	DDX_Text(pDX, IDC_ED_BEFORE_DATA_COUNT, m_nBeforeDataCount) ;




	DDX_Control(pDX, IDC_CBO_HOTPOINT, m_CBO_ALGORIZM);

	DDX_Control(pDX, IDC_CBO_CUTOFF, m_CBO_ALGORIZM_CUTOFF);

	DDX_Control(pDX, IDC_ED_BEFORE_DATA_COUNT, m_ED_BEFORE_DATA_COUNT);
	DDX_Control(pDX, IDC_CHK_USE_BEFORE, m_chk_BeforeData);

	DDX_Control(pDX, IDC_ED_ADJUST3RD_COPY,		 m_ED_ADJUST3RD_COPY);
	DDX_Control(pDX, IDC_ED_FINDLINE_TOL,		m_ED_FINDLINE_TOL);
	DDX_Control(pDX, IDC_ED_FINDLINE_TRY,		 m_ED_FINDLINE_TRY);



	DDX_Text(pDX, IDC_ED_ADJUST3RD_COPY,		 m_nADJUST3RD_COPY);
	DDX_Text(pDX, IDC_ED_FINDLINE_TOL,		m_dFINDLINE_TOL);
	DDX_Text(pDX, IDC_ED_FINDLINE_TRY,		 m_nFINDLINE_TRY);


	DDX_Text(pDX, IDC_ED_EXPOSURE,		 m_dExposure);
	
	DDX_Text(pDX, IDC_ED_XLOFFSET,		 m_nXLOffset);
	DDX_Text(pDX, IDC_ED_YLOFFSET,		 m_nYLOffset);


	DDX_Text(pDX, IDC_ED_XROFFSET,		 m_nXROffset);
	DDX_Text(pDX, IDC_ED_YROFFSET,		 m_nYROffset);


	
}


BEGIN_MESSAGE_MAP(CDlgParamSet, CDialogEx)
	ON_BN_CLICKED(IDC_BUTTON2, &CDlgParamSet::OnBnClickedButton2)
	ON_BN_CLICKED(IDC_BT_HOT_APPLY, &CDlgParamSet::OnBnClickedBtHotApply)
	ON_BN_CLICKED(IDC_BT_CUT_APPLY, &CDlgParamSet::OnBnClickedBtCutApply)
	ON_CBN_SELCHANGE(IDC_CBO_HOTPOINT, &CDlgParamSet::OnCbnSelchangeCboHotpoint)
	ON_BN_CLICKED(IDC_BT_CUT_APPLY2, &CDlgParamSet::OnBnClickedBtCutApply2)
	ON_BN_CLICKED(IDC_BT_H_COUNT_UP, &CDlgParamSet::OnBnClickedBtHCountUp)
	ON_BN_CLICKED(IDC_BT_H_COUNT_DN, &CDlgParamSet::OnBnClickedBtHCountDn)
	ON_BN_CLICKED(IDC_BT_H_TH_UP, &CDlgParamSet::OnBnClickedBtHThUp)	
	ON_BN_CLICKED(IDC_BT_H_TH_DN, &CDlgParamSet::OnBnClickedBtHThDn)
	ON_BN_CLICKED(IDC_BT_C_COUNT_UP, &CDlgParamSet::OnBnClickedBtCCountUp)
	ON_BN_CLICKED(IDC_BT_C_COUNT_DN, &CDlgParamSet::OnBnClickedBtCCountDn)
	ON_BN_CLICKED(IDC_BT_C_TH_UP, &CDlgParamSet::OnBnClickedBtCThUp)
	ON_BN_CLICKED(IDC_BT_C_TH_DN, &CDlgParamSet::OnBnClickedBtCThDn)
	ON_BN_CLICKED(IDC_BT_BEFORE_APPLY, &CDlgParamSet::OnBnClickedBtBeforeApply)
	ON_BN_CLICKED(IDC_BT_BEFORE_UP, &CDlgParamSet::OnBnClickedBtBeforeUp)
	ON_BN_CLICKED(IDC_BT_BEFORE_DN, &CDlgParamSet::OnBnClickedBtBeforeDn)
	ON_BN_CLICKED(IDC_CHK_USE_BEFORE, &CDlgParamSet::OnBnClickedChkUseBefore)
	ON_BN_CLICKED(IDC_BT_ADJUST3RD_COPY_UP, &CDlgParamSet::OnBnClickedBtAdjust3rdCopyUp)
	ON_BN_CLICKED(IDC_BT_ADJUST3RD_COPY_DN, &CDlgParamSet::OnBnClickedBtAdjust3rdCopyDn)
	ON_BN_CLICKED(IDC_BT_FIND_LINE_TOL_UP, &CDlgParamSet::OnBnClickedBtFindLineTolUp)
	ON_BN_CLICKED(IDC_BT_FIND_LINE_TOL_DN, &CDlgParamSet::OnBnClickedBtFindLineTolDn)
	ON_BN_CLICKED(IDC_BT_FIND_LINE_TRY_UP, &CDlgParamSet::OnBnClickedBtFindLineTryUp)
	ON_BN_CLICKED(IDC_BT_FIND_LINE_TRY_DN, &CDlgParamSet::OnBnClickedBtFindLineTryDn)
	ON_BN_CLICKED(IDC_BT_EXPOSURE_UP, &CDlgParamSet::OnBnClickedBtExposureUp)
	ON_BN_CLICKED(IDC_BT_EXPOSURE_DN, &CDlgParamSet::OnBnClickedBtExposureDn)
	ON_BN_CLICKED(IDC_BT_EXPOSURE, &CDlgParamSet::OnBnClickedBtExposure)
	ON_BN_CLICKED(IDC_BT_CUT_APPLY3, &CDlgParamSet::OnBnClickedBtCutApply3)
	ON_BN_CLICKED(IDC_BT_OFFSET_LE, &CDlgParamSet::OnBnClickedBtOffsetLe)
	ON_BN_CLICKED(IDC_BT_OFFSET_RI, &CDlgParamSet::OnBnClickedBtOffsetRi)
END_MESSAGE_MAP()


// CDlgParamSet 메시지 처리기입니다.


void CDlgParamSet::PostNcDestroy()
{
	delete this ;


	CDialogEx::PostNcDestroy();
}


BOOL CDlgParamSet::OnInitDialog()
{
	CDialogEx::OnInitDialog();

	

	GetClientRect(m_rt) ;
	
	//ShowParam() ;

	return TRUE;  
	
}


void CDlgParamSet::OnBnClickedButton2()
{
	this->ShowWindow(SW_HIDE) ;

}


void CDlgParamSet::OnBnClickedBtHotApply()
{
	CString strCount, strTh ;
	m_ED_HOTPOINT_COUNT.GetWindowTextA(strCount) ;
	m_ED_HOTPOINT_TH.GetWindowTextA(strTh) ;

	ma->m_stParam.nHot_Count = atoi(strCount) ;
	ma->m_stParam.nHot_Th    = atoi(strTh) ;
	ma->m_Cam_In.m_hlPA.SetAvgHotPosParm(ma->m_stParam.nHot_Count, ma->m_stParam.nHot_Th) ;


	CString strScope ;
	strScope.Format("%d", ma->m_stParam.nHot_Count ); ma->WriteInIValue("PARAM", "HOT_AVG", strScope) ;
	strScope.Format("%d", ma->m_stParam.nHot_Th);	  ma->WriteInIValue("PARAM", "HOT_TH", strScope) ;

}


void CDlgParamSet::OnBnClickedBtCutApply()
{
	
	CString strCount, strTh ;
	m_ED_CUTOFF_COUNT.GetWindowTextA(strCount) ;
	m_ED_CUTOFF_TH.GetWindowTextA(strTh) ;

	ma->m_stParam.nCut_Count = atoi(strCount) ;
	ma->m_stParam.nCut_Th    = atoi(strTh) ;


	ma->m_Cam_In.m_hlPA.SetAvgCrossPointParm(ma->m_stParam.nCut_Count , ma->m_stParam.nCut_Th  ) ;


	CString strScope ;
	strScope.Format("%d", ma->m_stParam.nCut_Count ); ma->WriteInIValue("PARAM", "CUT_AVG", strScope) ;
	strScope.Format("%d", ma->m_stParam.nCut_Th);	  ma->WriteInIValue("PARAM", "CUT_TH", strScope) ;



}

void CDlgParamSet::ShowParam() 
{
	
	

	ma->LoadParamFromModel(ma->m_stParam.strModel_NM) ;

	CString strTemp ;

	ma->m_IDSCam.ReLoadExposure() ;
	m_dExposure = ma->m_IDSCam.m_dbExposure ;

	m_nXLOffset = ma->m_stParam.nOFFSET_XL ;
	m_nYLOffset = ma->m_stParam.nOFFSET_YL ;

	m_nXROffset = ma->m_stParam.nOFFSET_XR ;
	m_nYROffset = ma->m_stParam.nOFFSET_YR ;


	UpdateData(FALSE) ;

	//MoveWindow(800, 100, m_rt.Width(), m_rt.Height()) ;
	//ma->ReadPARAMFile() ;
	strTemp.Format("%d", ma->m_stParam.nHot_Count) ;m_ED_HOTPOINT_COUNT.SetWindowTextA(strTemp) ;
	strTemp.Format("%d", ma->m_stParam.nHot_Th) ;m_ED_HOTPOINT_TH.SetWindowTextA(strTemp) ;
	strTemp.Format("%d", ma->m_stParam.nCut_Count) ;m_ED_CUTOFF_COUNT.SetWindowTextA(strTemp) ;
	strTemp.Format("%d", ma->m_stParam.nCut_Th) ;m_ED_CUTOFF_TH.SetWindowTextA(strTemp) ;
	strTemp.Format("%d", ma->m_stParam.nBeforeDataCount) ;m_ED_BEFORE_DATA_COUNT.SetWindowTextA(strTemp) ;

	strTemp.Format("%d", ma->m_stParam.nCopy_3rdLine) ;m_ED_ADJUST3RD_COPY.SetWindowTextA(strTemp) ;
	strTemp.Format("%.1f", ma->m_stParam.dtol_FindLine) ;m_ED_FINDLINE_TOL.SetWindowTextA(strTemp) ;
	strTemp.Format("%d", ma->m_stParam.nTry_FindLine) ;m_ED_FINDLINE_TRY.SetWindowTextA(strTemp) ;



	m_CBO_ALGORIZM.SetCurSel(ma->m_stParam.nHotAlgorizm) ;
	m_CBO_ALGORIZM_CUTOFF.SetCurSel(ma->m_stParam.nCutAlgorizm) ;


	m_chk_BeforeData.SetCheck(ma->m_stParam.bUseBefore) ;
	
	
	this->ShowWindow(SW_SHOW) ;	
}

void CDlgParamSet::OnCbnSelchangeCboHotpoint()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
}


void CDlgParamSet::OnBnClickedBtCutApply2()
{
	ma->m_stParam.nHotAlgorizm = m_CBO_ALGORIZM.GetCurSel() ;

	CString strScope ;
	strScope.Format("%d", ma->m_stParam.nHotAlgorizm ); ma->WriteInIValue("PARAM", "HOT_ALGORIZM", strScope) ;

}




void CDlgParamSet::OnBnClickedBtHCountUp()
{
	UpdateData(TRUE) ;
	m_nHOTPOINT_COUNT += 10 ;
	UpdateData(FALSE) ;
}


void CDlgParamSet::OnBnClickedBtHCountDn()
{
	UpdateData(TRUE) ;
	if ( m_nHOTPOINT_COUNT == 0 ) {
		AfxMessageBox("음수 불가") ;
		return ;
	}
	m_nHOTPOINT_COUNT -= 10 ;
	UpdateData(FALSE) ;
}


void CDlgParamSet::OnBnClickedBtHThUp()
{
	UpdateData(TRUE) ;
	m_nHOTPOINT_TH += 10 ;
	UpdateData(FALSE) ;
}


void CDlgParamSet::OnBnClickedBtHThDn()
{
	UpdateData(TRUE) ;
	if ( m_nHOTPOINT_TH == 0 ) {
		AfxMessageBox("음수 불가") ;
		return ;
	}
	m_nHOTPOINT_TH -= 10 ;
	UpdateData(FALSE) ;
}


void CDlgParamSet::OnBnClickedBtCCountUp()
{
	UpdateData(TRUE) ;
	m_nCUTOFF_COUNT += 10 ;
	UpdateData(FALSE) ;

}


void CDlgParamSet::OnBnClickedBtCCountDn()
{
	UpdateData(TRUE) ;
	if ( m_nCUTOFF_COUNT == 0 ) {
		AfxMessageBox("음수 불가") ;
		return ;
	}
	m_nCUTOFF_COUNT -= 10 ;
	UpdateData(FALSE) ;
}


void CDlgParamSet::OnBnClickedBtCThUp()
{
	UpdateData(TRUE) ;
	m_nCUTOFF_TH += 10 ;
	UpdateData(FALSE) ;
}


void CDlgParamSet::OnBnClickedBtCThDn()
{
	UpdateData(TRUE) ;
	if ( m_nCUTOFF_TH == 0 ) {
		AfxMessageBox("음수 불가") ;
		return ;
	}

	m_nCUTOFF_TH -= 10 ;
	UpdateData(FALSE) ;
}


void CDlgParamSet::OnBnClickedBtBeforeApply()
{
	
	UpdateData(TRUE) ;
	ma->m_stParam.nBeforeDataCount = m_nBeforeDataCount ;

	CString strDAta ;
	strDAta.Format("%d", ma->m_stParam.nBeforeDataCount ); 
	ma->WriteInIValue("PARAM", "BEFORE_DATA_COUNT", strDAta) ;


}


void CDlgParamSet::OnBnClickedBtBeforeUp()
{
	UpdateData(TRUE) ;
	m_nBeforeDataCount += 1 ;
	UpdateData(FALSE) ;
}


void CDlgParamSet::OnBnClickedBtBeforeDn()
{
	UpdateData(TRUE) ;
	if ( m_nBeforeDataCount == 0 ) {
		AfxMessageBox("음수 불가") ;
		return ;
	}
	m_nBeforeDataCount -= 1 ;
	UpdateData(FALSE) ;
}


void CDlgParamSet::OnBnClickedChkUseBefore()
{
	ma->m_stParam.bUseBefore = m_chk_BeforeData.GetCheck() ;


	CString strDAta ;
	strDAta.Format("%d", ma->m_stParam.bUseBefore ); 
	ma->WriteInIValue("PARAM", "USE_BEFORE_DATA", strDAta) ;
}


void CDlgParamSet::OnBnClickedBtAdjust3rdCopyUp()
{
	UpdateData(TRUE) ;
	m_nADJUST3RD_COPY += 1 ;

	ma->m_stParam.nCopy_3rdLine = m_nADJUST3RD_COPY ;

	CString strDAta ;
	strDAta.Format("%d", ma->m_stParam.nCopy_3rdLine ); 
	ma->WriteInIValue("PARAM", "ADJUST_COPY", strDAta) ;

	UpdateData(FALSE) ;
}


void CDlgParamSet::OnBnClickedBtAdjust3rdCopyDn()
{
	UpdateData(TRUE) ;
	if ( m_nADJUST3RD_COPY == 0 ) {
		AfxMessageBox("음수 불가") ;
		return ;
	}
	m_nADJUST3RD_COPY -= 1 ;


	ma->m_stParam.nCopy_3rdLine = m_nADJUST3RD_COPY ;

	CString strDAta ;
	strDAta.Format("%d", ma->m_stParam.nCopy_3rdLine ); 
	ma->WriteInIValue("PARAM", "ADJUST_COPY", strDAta) ;

	UpdateData(FALSE) ;

}


void CDlgParamSet::OnBnClickedBtFindLineTolUp()
{
	UpdateData(TRUE) ;
	m_dFINDLINE_TOL += 1.0f ;

	ma->m_stParam.dtol_FindLine = m_dFINDLINE_TOL ;

	CString strDAta ;
	strDAta.Format("%.1f", ma->m_stParam.dtol_FindLine ); 
	ma->WriteInIValue("PARAM", "FINDLINE_TOL", strDAta) ;

	UpdateData(FALSE) ;

}


void CDlgParamSet::OnBnClickedBtFindLineTolDn()
{
	UpdateData(TRUE) ;
	if ( m_dFINDLINE_TOL == 0 ) {
		AfxMessageBox("음수 불가") ;
		return ;
	}
	m_dFINDLINE_TOL -= 1.0f ;

	ma->m_stParam.dtol_FindLine = m_dFINDLINE_TOL ;

	CString strDAta ;
	strDAta.Format("%.1f", ma->m_stParam.dtol_FindLine ); 
	ma->WriteInIValue("PARAM", "FINDLINE_TOL", strDAta) ;

	UpdateData(FALSE) ;

}


void CDlgParamSet::OnBnClickedBtFindLineTryUp()
{
	UpdateData(TRUE) ;
	m_nFINDLINE_TRY += 1 ;

	ma->m_stParam.nTry_FindLine = m_nFINDLINE_TRY ;

	CString strDAta ;
	strDAta.Format("%d", ma->m_stParam.nTry_FindLine ); 
	ma->WriteInIValue("PARAM", "FINDLINE_TRY", strDAta) ;

	UpdateData(FALSE) ;

}


void CDlgParamSet::OnBnClickedBtFindLineTryDn()
{
	UpdateData(TRUE) ;
	if ( m_nFINDLINE_TRY == 0 ) {
		AfxMessageBox("음수 불가") ;
		return ;
	}
	m_nFINDLINE_TRY -= 1 ;

	ma->m_stParam.nTry_FindLine = m_nFINDLINE_TRY ;

	CString strDAta ;
	strDAta.Format("%d", ma->m_stParam.nTry_FindLine ); 
	ma->WriteInIValue("PARAM", "FINDLINE_TRY", strDAta) ;

	UpdateData(FALSE) ;

}


void CDlgParamSet::OnBnClickedBtExposureUp()
{
	UpdateData(TRUE) ;
	ma->m_IDSCam.ReLoadExposure() ;

	if ( ma->m_IDSCam.m_dbExposure > ma->m_IDSCam.m_dblMax - 1)	{
		ma->m_Cam_In.HideWnd() ;
		AfxMessageBox("더이상 증가 할 수 없습니다.") ;
		ma->m_Cam_In.ShowWndInCam() ;
		return ;
	}
	double dExposure ;
	dExposure = ma->m_IDSCam.m_dbExposure + ma->m_IDSCam.m_dblInc ;
	ma->m_IDSCam.SetExposure(dExposure) ;
	ma->m_IDSCam.ReLoadExposure() ;
	m_dExposure = ma->m_IDSCam.m_dbExposure ;


	UpdateData(FALSE) ;	

}


void CDlgParamSet::OnBnClickedBtExposureDn()
{
	UpdateData(TRUE) ;
	ma->m_IDSCam.ReLoadExposure() ;
	if ( ma->m_IDSCam.m_dbExposure <= ma->m_IDSCam.m_dblMin  )	{
		ma->m_Cam_In.HideWnd() ;
		AfxMessageBox("더이상 감소 할 수 없습니다.") ;
		ma->m_Cam_In.ShowWndInCam() ;
	}

	double dExposure ;
	dExposure = ma->m_IDSCam.m_dbExposure - ma->m_IDSCam.m_dblInc ;
	ma->m_IDSCam.SetExposure(dExposure) ;
	ma->m_IDSCam.ReLoadExposure() ;
	m_dExposure = ma->m_IDSCam.m_dbExposure ;
	UpdateData(FALSE) ;


}


void CDlgParamSet::OnBnClickedBtExposure()
{
	UpdateData(TRUE) ;
	ma->m_IDSCam.SetExposure(m_dExposure) ;
	ma->m_IDSCam.ReLoadExposure() ;
	m_dExposure = ma->m_IDSCam.m_dbExposure ;
	UpdateData(FALSE) ;

}



void CDlgParamSet::OnBnClickedBtCutApply3()
{
	ma->m_stParam.nCutAlgorizm = m_CBO_ALGORIZM_CUTOFF.GetCurSel() ;

	CString strScope ;
	strScope.Format("%d", ma->m_stParam.nCutAlgorizm ); ma->WriteInIValue("PARAM", "CUT_ALGORIZM", strScope) ;
}




void CDlgParamSet::OnBnClickedBtOffsetLe()
{
	UpdateData(TRUE) ;
	ma->m_stParam.nOFFSET_XL  = m_nXLOffset;
	ma->m_stParam.nOFFSET_YL  = m_nYLOffset;

	UpdateData(FALSE) ;
}


void CDlgParamSet::OnBnClickedBtOffsetRi()
{
	UpdateData(TRUE) ;
	ma->m_stParam.nOFFSET_XR  = m_nXROffset;
	ma->m_stParam.nOFFSET_YR  = m_nYROffset;

	UpdateData(FALSE) ;
}
