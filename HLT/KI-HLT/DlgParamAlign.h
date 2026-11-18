#pragma once
#include "afxwin.h"


// CDlgParamAlign 대화 상자입니다.

class CDlgParamAlign : public CDialogEx
{
	DECLARE_DYNAMIC(CDlgParamAlign)

public:
	CDlgParamAlign(CWnd* pParent = NULL);   // 표준 생성자입니다.
	virtual ~CDlgParamAlign();

// 대화 상자 데이터입니다.
	enum { IDD = IDD_DLG_PARAM_ALIGN };

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 지원입니다.
	virtual BOOL OnInitDialog();
	virtual void PostNcDestroy();
	afx_msg void OnBnClickedBtExposureUp();
	afx_msg void OnBnClickedBtExposureDn();
	afx_msg void OnBnClickedBtFcApply();
	afx_msg void OnBnClickedBtBeforeApply();


	DECLARE_MESSAGE_MAP()
public:
	void ShowParam()  ;

	CEdit m_ED_FC_COUNT;
	CEdit m_ED_FC_TH;
	CEdit m_ED_BEFORE_DATA_COUNT;
	
	int m_nFC_COUNT;
	int m_nFC_TH;
	int m_nBEFORE_DATA_COUNT;
	double m_dExposure ;

	CButton m_chk_usb_before;
	CComboBox m_CB_ALGORIZM;
	
	CEdit	m_ED_BOUNDARY_X ;
	CEdit	m_ED_BOUNDARY_Y ;
	int		m_nBoundary_X ;
	int		m_nBoundary_Y ;

	afx_msg void OnBnClickedChkUseBefore();
	afx_msg void OnBnClickedBtAlgorizmApply();
	afx_msg void OnBnClickedBtExposure();
	afx_msg void OnBnClickedBtBoundaryApply();
};
