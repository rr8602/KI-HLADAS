#pragma once
#include "afxbutton.h"
#include "shockwaveflash1.h"
#include "afxwin.h"



// CViewInit 폼 뷰입니다.

class CViewInit : public CViewMng
{
	DECLARE_DYNCREATE(CViewInit)

public:
	CViewInit();           // 동적 만들기에 사용되는 protected 생성자입니다.
	virtual ~CViewInit();

public:
	enum { IDD = IDD_VIEW_INIT };

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 지원입니다.

	DECLARE_MESSAGE_MAP()

private:
	void TestTest(BYTE* pData, int nLength) ;	
public:
	afx_msg void OnBnClickedBtSkip();
	afx_msg void OnBnClickedBtSend();
	afx_msg void OnBnClickedBtSend00();
	afx_msg void OnBnClickedBtSend01();
	afx_msg void OnBnClickedBtSend02();
	afx_msg void OnBnClickedBtSend03();

public:
	//afx_msg void OnPaint();
	virtual void OnInitialUpdate();
	
	CBitmap					m_logo_bitmap; 
	CBrush					m_bk_brush;  


	CFont m_font ;
	CButton m_BT_SKIP ;
	CBitmapButton m_BT_SEND ;
	afx_msg void OnPaint();
	afx_msg BOOL OnEraseBkgnd(CDC* pDC);

	//CShockwaveflash1 m_flash;
	//int Good(int nX) ;
	//std::vector<int> m_nVecX ;
	
	
};


