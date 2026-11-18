#pragma once
#include "afxwin.h"


// CDlgParamSet 대화 상자입니다.

class CDlgParamSet : public CDialogEx
{
	DECLARE_DYNAMIC(CDlgParamSet)

public:
	CDlgParamSet(CWnd* pParent = NULL);   // 표준 생성자입니다.
	virtual ~CDlgParamSet();

// 대화 상자 데이터입니다.
	enum { IDD = IDD_DLG_PARAM };

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 지원입니다.

	DECLARE_MESSAGE_MAP()
	virtual void PostNcDestroy();
public:
	virtual BOOL OnInitDialog();
	afx_msg void OnBnClickedButton2();
	
	
	CEdit m_ED_HOTPOINT_COUNT;
	CEdit m_ED_HOTPOINT_TH;

	CEdit m_ED_CUTOFF_COUNT;
	CEdit m_ED_CUTOFF_TH;

	CEdit	 m_ED_ADJUST3RD_COPY;	
	CEdit	 m_ED_FINDLINE_TOL;	
	CEdit	 m_ED_FINDLINE_TRY;



	int m_nHOTPOINT_COUNT;
	int m_nHOTPOINT_TH;
	
	int m_nCUTOFF_COUNT;
	int m_nCUTOFF_TH;

	int	m_nBeforeDataCount ;

	int	m_nXLOffset ;
	int m_nYLOffset ;

	int	m_nXROffset ;
	int m_nYROffset ;

	int		 m_nADJUST3RD_COPY;	
	double	 m_dFINDLINE_TOL;	
	int		 m_nFINDLINE_TRY;
	double	m_dExposure ;
	CRect m_rt ;

	afx_msg void OnBnClickedBtHotApply();
	afx_msg void OnBnClickedBtCutApply();
	afx_msg void OnCbnSelchangeCboHotpoint();
	CComboBox m_CBO_ALGORIZM;
	CComboBox m_CBO_ALGORIZM_CUTOFF ;

	void ShowParam() ;
	afx_msg void OnBnClickedBtCutApply2();
	afx_msg void OnBnClickedBtHCountUp();
	afx_msg void OnBnClickedBtHCountDn();
	afx_msg void OnBnClickedBtHThUp();
	afx_msg void OnBnClickedBtHThDn();
	afx_msg void OnBnClickedBtCCountUp();
	afx_msg void OnBnClickedBtCCountDn();
	afx_msg void OnBnClickedBtCThUp();
	afx_msg void OnBnClickedBtCThDn();
	CEdit m_ED_BEFORE_DATA_COUNT;
	CButton m_chk_BeforeData;
	afx_msg void OnBnClickedBtBeforeApply();
	afx_msg void OnBnClickedBtBeforeUp();
	afx_msg void OnBnClickedBtBeforeDn();
	afx_msg void OnBnClickedChkUseBefore();
	afx_msg void OnBnClickedBtAdjust3rdCopyUp();
	afx_msg void OnBnClickedBtAdjust3rdCopyDn();
	afx_msg void OnBnClickedBtFindLineTolUp();
	afx_msg void OnBnClickedBtFindLineTolDn();
	afx_msg void OnBnClickedBtFindLineTryUp();
	afx_msg void OnBnClickedBtFindLineTryDn();
	afx_msg void OnBnClickedBtExposureUp();
	afx_msg void OnBnClickedBtExposureDn();
	afx_msg void OnBnClickedBtExposure();
	afx_msg void OnBnClickedBtCutApply3();
	afx_msg void OnBnClickedBtOffsetLe();
	afx_msg void OnBnClickedBtOffsetRi();
};
