#pragma once
#include "afxwin.h"


#include "ColorStatic.h"

class CDlgBoardComm : public CDialogEx
{
	DECLARE_DYNAMIC(CDlgBoardComm)

public:
	CDlgBoardComm(CWnd* pParent = NULL);   // 표준 생성자입니다.
	virtual ~CDlgBoardComm();

// 대화 상자 데이터입니다.
	enum { IDD = IDD_BOARD_TEST };

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 지원입니다.

	DECLARE_MESSAGE_MAP()
public:
	afx_msg void OnBnClickedBtClose();
	afx_msg void OnBnClickedChkCdFirst();
	afx_msg void OnBnClickedChkCdCal();
	afx_msg void OnBnClickedChkLaserV();
	afx_msg void OnBnClickedChkLaserH();
	CColorStatic m_ST_TEMP[10];
	
	CColorStatic m_ST_TX;
	CColorStatic m_ST_RX;
	CColorStatic m_ST_INPUT[10];
	CButton m_BT_CLOSE;

	void RefreshUI(CString strRX) ;

	virtual BOOL OnInitDialog();
	CButton m_CHK_CD_FIRST;
	CButton m_CHK_CD_CALC;
	CButton m_CHK_LASER_V;
	CButton m_CHK_LASER_H;
	virtual void PostNcDestroy();
};
