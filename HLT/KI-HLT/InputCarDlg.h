#pragma once
#include "afxwin.h"
#include "resource.h"

#include "ColorButton.h"

class CInputCarDlg : public CDialogEx
{
	DECLARE_DYNAMIC(CInputCarDlg)

public:
	CInputCarDlg(CWnd* pParent = NULL);   // 표준 생성자입니다.
	virtual ~CInputCarDlg();

	// 대화 상자 데이터입니다.
	enum { IDD = IDD_INPUT_CAR };


protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 지원입니다.
	virtual BOOL OnInitDialog();
	DECLARE_MESSAGE_MAP()
public:
	afx_msg void OnBnClickedOk();
	afx_msg void OnBnClickedBt1();
	afx_msg void OnBnClickedBt2();
	afx_msg void OnBnClickedBt3();
	afx_msg void OnBnClickedBt4();
	afx_msg void OnBnClickedBt5();
	afx_msg void OnBnClickedBt6();
	afx_msg void OnBnClickedBt7();
	afx_msg void OnBnClickedBt8();
	afx_msg void OnBnClickedBt9();
	afx_msg void OnBnClickedBt0();
	afx_msg void OnBnClickedBtBack();
	afx_msg void OnBnClickedCancle();

	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBnClickedBtDot();

	int m_DlgType ;  // 0 = 차량번호 검색 1 = IP 2 = PORT ;
	CString m_strCarNum;

	CColorButton	m_BT_OK;
	CColorButton    m_bt_End ;
	CColorButton	m_BT_DOT ;
	CColorButton	m_BT_BACK;

	CColorButton	m_btNUM[10];

	CBitmap			m_logo_bitmap ;
	CBrush			m_bk_brush;

	CFont			m_font ;
	CStatic			m_ST_CARNO;
	CString			m_strImagePath ;
	CImage			m_BGI ;
	int				m_resizeY ;
	int				m_resizeX ;
	int				m_VerticalCent  ;
	afx_msg void OnPaint();
	void CInputCarDlg::RefreshText(CStatic *pStatic, CString strText) ;
	
};
