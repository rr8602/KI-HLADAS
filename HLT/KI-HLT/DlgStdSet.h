#pragma once

#include "afxwin.h"
#include "afxcmn.h"
#include "afxbutton.h"

class CDlgStdSet : public CDialogEx
{
	DECLARE_DYNAMIC(CDlgStdSet)

public:
	CDlgStdSet(CWnd* pParent = NULL);   // 표준 생성자입니다.
	virtual ~CDlgStdSet();

// 대화 상자 데이터입니다.
	enum { IDD = IDD_STD_DATA };

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 지원입니다.
	virtual BOOL OnInitDialog();
	
	DECLARE_MESSAGE_MAP()
public:									   
	CBrush					m_br[10];
	CStatic					m_ST_TITLE[10];
	CStatic					m_ST_TEMP[25];
	CMFCButton				m_BT_ADD;
	CMFCButton				m_BT_EDT;
	CMFCButton				m_BT_DEL;
	CMFCButton				m_BT_CANC;
public:
	CEdit					m_ED_H_CD_1DS;
	CEdit					m_ED_H_CD_2DS;
	CEdit					m_ED_H_CD_4DS;

	CEdit					m_ED_H_AN_L_U;
	CEdit					m_ED_H_AN_L_D;
	CEdit					m_ED_H_AN_L_L;
	CEdit					m_ED_H_AN_L_R;

	CEdit					m_ED_H_AN_R_U;
	CEdit					m_ED_H_AN_R_D;
	CEdit					m_ED_H_AN_R_L;
	CEdit					m_ED_H_AN_R_R;

	CEdit					m_ED_L_CD_MAX;
	CEdit					m_ED_L_CD_MIN;

	CEdit					m_ED_L_AN_L_U;
	CEdit					m_ED_L_AN_L_D;

	CEdit					m_ED_L_AN_H_U;
	CEdit					m_ED_L_AN_H_D;


	CEdit					m_ED_S_AN_L_U;
	CEdit					m_ED_S_AN_L_D;
	CEdit					m_ED_S_AN_L_L;
	CEdit					m_ED_S_AN_L_R;
								 
	CEdit					m_ED_S_AN_R_U;
	CEdit					m_ED_S_AN_R_D;
	CEdit					m_ED_S_AN_R_L;
	CEdit					m_ED_S_AN_R_R;


	//////////////////////////////////////////////////////////////////////////
	//
	//////////////////////////////////////////////////////////////////////////
	CString					H_CD_1DS;
	CString					H_CD_2DS;
	CString					H_CD_4DS;
							
	CString					H_AN_L_U;
	CString					H_AN_L_D;
	CString					H_AN_L_L;
	CString					H_AN_L_R;
							
	CString					H_AN_R_U;
	CString					H_AN_R_D;
	CString					H_AN_R_L;
	CString					H_AN_R_R;
							
	CString					L_CD_MAX;
	CString					L_CD_MIN;
							
	CString					L_AN_L_U;
	CString					L_AN_L_D;
		    
	CString					L_AN_H_U;
	CString					L_AN_H_D;


	CString					S_AN_L_U;
	CString					S_AN_L_D;
	CString					S_AN_L_L;
	CString					S_AN_L_R;
							
	CString					S_AN_R_U;
	CString					S_AN_R_D;
	CString					S_AN_R_L;
	CString					S_AN_R_R;


	CEdit					m_ED_Model_NM ;
	CString					Model_NM;

	CListCtrl				m_ListModel;
	CFont					m_font ;
	CFont					m_font1 ;

	void					UpdateListData() ;
	void					EnableSudong() ;
	void					ClearStdData() ;
	void					UpdateUI(CString strModel) ;
	Ctbl_StdDAta			m_tblStdData ;

	BOOL					m_bShow ;
	CRect					m_RectWnd ;
public:
	
	afx_msg void			OnBnClickedBtCanc();
	afx_msg void			OnLvnItemchangedListModel(NMHDR *pNMHDR, LRESULT *pResult);
	afx_msg HBRUSH			OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void			OnBnClickedBtAdd();
	afx_msg void			OnBnClickedBtEdt();
	afx_msg void			OnBnClickedBtDel();
	afx_msg void OnStnDblclickStTitle1();
	CStatic m_ST_NAME;
	afx_msg void OnBnClickedBtCanc2();
};