#pragma once
#include <atlimage.h>

class CViewMng : public CFormView
{
public:
	CViewMng(UINT, CWnd* pWnd = NULL );
	~CViewMng(void);

public:
	virtual BOOL Create(LPCTSTR lpszClassName, LPCTSTR lpszWindowName, DWORD dwStyle, const RECT& rect, CWnd* pParentWnd, UINT nID, CCreateContext* pContext = NULL);
protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	DECLARE_MESSAGE_MAP()
	CSize m_sizMainFrame;
public:
	virtual void OnInitialUpdate();

	//CBitmap					m_logo_bitmap; 
	// 대화상자의 배경에 사용할 블러쉬 객체 
	//CBrush					m_bk_brush;  

	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnDestroy();
	afx_msg BOOL OnEraseBkgnd(CDC* pDC);
	CString m_strImagePath ;
	CImage	m_BGI;
	int		m_resizeX ;
	int		m_resizeY ;
	int		m_VerticalCent ;

	//afx_msg void OnPaint();
};

