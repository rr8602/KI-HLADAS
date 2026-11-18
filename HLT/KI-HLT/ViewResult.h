#pragma once
#include "afxext.h"



// CViewResult 폼 뷰입니다.

class CViewResult : public CViewMng
{
	DECLARE_DYNCREATE(CViewResult)

public:
	CViewResult();           // 동적 만들기에 사용되는 protected 생성자입니다.
	virtual ~CViewResult();

public:
	enum { IDD = IDD_VIEW_RESULT };

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 지원입니다.

	DECLARE_MESSAGE_MAP()
public:
	afx_msg void OnBnClickedBtMain();
	virtual void OnInitialUpdate();
	afx_msg void OnPaint();


	CFont				m_font ;
	CStatic				m_ST_HIGH_L_CD;
	CStatic				m_ST_HIGH_L_UD;
	CStatic				m_ST_HIGH_L_LR;
	CStatic				m_ST_HIGH_R_CD;
	CStatic				m_ST_HIGH_R_UD;
	CStatic				m_ST_HIGH_R_LR;

	CStatic				m_ST_LOW_L_CD;
	CStatic				m_ST_LOW_L_UD;
	CStatic				m_ST_LOW_L_LR;
	CStatic				m_ST_LOW_R_CD;
	CStatic				m_ST_LOW_R_UD;
	CStatic				m_ST_LOW_R_LR;

	CString				m_strHIGH_L_CD;
	CString				m_strHIGH_L_UD;
	CString				m_strHIGH_L_LR;
	CString				m_strHIGH_R_CD;
	CString				m_strHIGH_R_UD;
	CString				m_strHIGH_R_LR;

	CString				m_strLOW_L_CD;
	CString				m_strLOW_L_UD;
	CString				m_strLOW_L_LR;
	CString				m_strLOW_R_CD;
	CString				m_strLOW_R_UD;
	CString				m_strLOW_R_LR;
	CListBox			m_LB_INFO;

	CMap<UINT, UINT, BOOL, BOOL>	m_mapHighRes ;
	COLORREF			GetResColor(UINT nCtlColor) ;
	void				ShowReport();
	void				RefreshUI() ;
	afx_msg HBRUSH		OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnTimer(UINT_PTR nIDEvent);

	CBitmapButton m_BT_CLOSE;
	afx_msg void OnBnClickedBtMain2();
	afx_msg void OnBnClickedBtMain3();
	afx_msg void OnLbnDblclkListInfo();
	afx_msg void OnStnDblclickStHighLCd();
};


