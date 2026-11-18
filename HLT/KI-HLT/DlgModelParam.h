#pragma once
#include "afxwin.h"


// CDlgModelParam 대화 상자입니다.

class CDlgModelParam : public CDialogEx
{
	DECLARE_DYNAMIC(CDlgModelParam)

public:
	CDlgModelParam(CWnd* pParent = NULL);   // 표준 생성자입니다.
	virtual ~CDlgModelParam();

// 대화 상자 데이터입니다.
	enum { IDD = IDD_PARAM_MODEL };

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 지원입니다.

	DECLARE_MESSAGE_MAP()
public:
	virtual BOOL OnInitDialog();
	virtual void PostNcDestroy();
	afx_msg void OnLbnSelchangeList2();
	void CDlgModelParam::ShowParam() ;
	CListBox m_List_Model;
	
	CEdit m_ED_MODEL_NM;
	CEdit m_ED_A_HP_CNT;
	CEdit m_ED_A_HP_THE;
	CEdit m_ED_A_BE_CNT;
	CComboBox m_CB_A_ALGORI;
	CEdit m_ED_M_HP_CNT;
	CEdit m_ED_M_HP_THE;
	CEdit m_ED_M_CL_CNT;
	CEdit m_ED_M_CL_THE;
	CEdit m_ED_M_OFF_XL;
	CEdit m_ED_M_OFF_YL;
	CEdit m_ED_M_OFF_XR;
	CEdit m_ED_M_OFF_YR;

	CEdit m_ED_M_BE_CNT;
	CEdit m_ED_M_EXPOSU;
	CEdit m_ED_A_EXPOSU;
	CComboBox m_CB_M_ALGORI;
	CComboBox m_CB_C_ALGORI;


	CString  m_strMODEL_NM;
	CString  m_strA_HP_CNT;
	CString  m_strA_HP_THE;
	CString  m_strA_BE_CNT;
	CString  m_strM_HP_CNT;
	CString  m_strM_HP_THE;
	CString  m_strM_CL_CNT;
	CString  m_strM_CL_THE;
	CString  m_strM_OFF_XL;
	CString  m_strM_OFF_YL;
	CString  m_strM_OFF_XR;
	CString  m_strM_OFF_YR;


	CString  m_strM_BE_CNT;
	CString  m_strM_EXPOSU;

	CString  m_strA_EXPOSU;


	CEdit    m_ED_A_X_MARJIN ;
	CEdit    m_ED_A_Y_MARJIN ;

	CString	 m_strA_X_MARJIN;
	CString	 m_strA_Y_MARJIN;

	int		m_nHDL_POS ;
	afx_msg void OnBnClickedBtAdd();
	afx_msg void OnBnClickedBtEdt();
	afx_msg void OnBnClickedBtDel();
};
