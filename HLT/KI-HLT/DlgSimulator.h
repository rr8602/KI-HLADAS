#pragma once



#include "afxdialogex.h"

class CDlgSimulator : public CDialogEx
{
	DECLARE_DYNAMIC(CDlgSimulator)

public:
	CDlgSimulator(CWnd* pParent = NULL);   // 표준 생성자입니다.
	virtual ~CDlgSimulator();

// 대화 상자 데이터입니다.
	enum { IDD = IDD_SIMUL };

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 지원입니다.
	virtual BOOL OnInitDialog();
	DECLARE_MESSAGE_MAP()
	virtual void PostNcDestroy();
public:
	CString m_strUnit;
	float m_fUD;
	float m_fLR;
	ULONG	  m_nCD;
	afx_msg void OnBnClickedBtUd();
	afx_msg void OnBnClickedBtLr();
	void CDlgSimulator::ShowSimul();
	int		m_nUD ;
	int		m_nLR ;
	afx_msg void OnBnClickedBtCd();
};
