#pragma once
#include "afxwin.h"
class CStaticEx :
	public CStatic
{
public:
	CStaticEx(void);
	~CStaticEx(void);
	DECLARE_MESSAGE_MAP()
	afx_msg void OnPaint();

	CRect m_rect;
	CBitmap m_MemBit;
	CDC m_MemDC;
	CString m_strText ;
public:
	void CStaticEx::InitStatic() ;

	void SetText(CString strText) ;
	void SetTextColorEx(COLORREF clr);
	void SetBKColorEx(COLORREF clr) ;
	
	void CStaticEx::SetFontSize(CString strFace, int nSize)  ;
	void CStaticEx::SetBkMode(int nTransParant) ;
private:
	COLORREF		m_crBk ;
	COLORREF		m_crText ;
public:
	afx_msg BOOL OnEraseBkgnd(CDC* pDC);
};

