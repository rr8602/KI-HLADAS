#pragma once
#include "afxwin.h"

#include "ColorButton.h"
#include "ColorStatic.h"

class CViewAlign : public CViewMng
{
	DECLARE_DYNCREATE(CViewAlign)

public:
	CViewAlign();           // 동적 만들기에 사용되는 protected 생성자입니다.
	virtual ~CViewAlign();

public:
	enum { IDD = IDD_VIEW_ALIGN };

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 지원입니다.

	DECLARE_MESSAGE_MAP()
public:
	void InitUI()  ;
	void NextButton() ;
	void NextButtonSub(int nHighLow) ;
	CColorStatic m_ST_NAME;
	CString m_strNAME;
	CColorButton	m_BT0 ;
	CColorButton	m_BT1 ;
	CColorButton	m_BT2 ;
	CColorButton	m_BT3 ;
	CColorButton	m_BT4 ;
	CColorButton	m_BT5 ;
	CColorButton	m_BT6 ;
	CColorButton	m_BT7 ;
	CColorButton	m_BT8 ;
	CColorButton	m_BT9 ;
	CColorButton	m_BTB ;

	CBitmapButton m_BT_MAIN;
	CBitmapButton m_BT_NEXT;


	CColorButton m_CHK_MANUAL;

	CColorStatic m_ST_H_NAME;
	CColorStatic m_ST_HEIGHT;

	CBitmapButton	m_BT_ZOOMIN ;
	CBitmapButton	m_BT_ZOOMOUT ;

	int				m_nCurrentPos ; // 0 좌 1 우


public:
	CString		m_strHEIGHT;

public:
	afx_msg void OnBnClickedBtMain();
	afx_msg void OnPaint();
	virtual void OnInitialUpdate();
	afx_msg void OnBnClickedBtNext();
	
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
	afx_msg void OnBnClickedChkManual();

	void RefreshTextAdd(CStatic *pStatic, CString strText);
	void RefreshText(CStatic *pStatic, CString strText);

	void SetHeight(double dHeight) ;
	CRect m_ImageRT ;
	CStatic m_ST_IMAGE;
	afx_msg void OnBnClickedBtZoomin();
	afx_msg void OnBnClickedBtZoomout();
};


