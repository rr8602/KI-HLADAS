#if !defined(AFX_COLBUTTON_H__EE375CB7_59E3_4A7C_A41D_540B704F4A22__INCLUDED_)
#define AFX_COLBUTTON_H__EE375CB7_59E3_4A7C_A41D_540B704F4A22__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ColButton.h : header file
//

class CColorButton : public CButton
{
// Construction
public:
	CColorButton();
	virtual ~CColorButton();

// Attributes
public:
	COLORREF m_colBack_ENABLE_CHECK   ;
	COLORREF m_colBack_ENABLE_UNCHECK ;
	COLORREF m_colBack_DISABLE_CHECK  ;
	COLORREF m_colBack_DISABLE_UNCHECK;

	COLORREF m_colFore_ENABLE_CHECK   ;
	COLORREF m_colFore_ENABLE_UNCHECK ;
	COLORREF m_colFore_DISABLE_CHECK  ;
	COLORREF m_colFore_DISABLE_UNCHECK;

	CString m_strBTN_TEXT;
	COLORREF m_colText_ENABLE_CHECK   ;
	COLORREF m_colText_ENABLE_UNCHECK ;
	COLORREF m_colText_DISABLE_CHECK  ;
	COLORREF m_colText_DISABLE_UNCHECK;
	CFont m_fontText;
	BOOL  m_bUseFont;

	int m_iBkWidth;

protected:
	BOOL m_bIsLBUTTON;
	BOOL m_bIsFOCUSED;

// Operations
public:
	void mf_setBkWidth(int iGap = 4) {	m_iBkWidth = iGap;	Invalidate( FALSE );	}
	int  mf_getBkWidth() const {	return m_iBkWidth;	}

	void mf_setBackCol_ENABLE_CHECK   (COLORREF col) {	m_colBack_ENABLE_CHECK    = col;	Invalidate( FALSE );	}
	void mf_setBackCol_ENABLE_UNCHECK (COLORREF col) {	m_colBack_ENABLE_UNCHECK  = col;	Invalidate( FALSE );	}
	void mf_setBackCol_DISABLE_CHECK  (COLORREF col) {	m_colBack_DISABLE_CHECK   = col;	Invalidate( FALSE );	}
	void mf_setBackCol_DISABLE_UNCHECK(COLORREF col) {	m_colBack_DISABLE_UNCHECK = col;	Invalidate( FALSE );	}
	COLORREF mf_getBackCol_ENABLE_CHECK   (COLORREF col) const {	return m_colBack_ENABLE_CHECK   ;	}
	COLORREF mf_getBackCol_ENABLE_UNCHECK (COLORREF col) const {	return m_colBack_ENABLE_UNCHECK ;	}
	COLORREF mf_getBackCol_DISABLE_CHECK  (COLORREF col) const {	return m_colBack_DISABLE_CHECK  ;	}
	COLORREF mf_getBackCol_DISABLE_UNCHECK(COLORREF col) const {	return m_colBack_DISABLE_UNCHECK;	}

	void mf_setForeCol_ENABLE_CHECK   (COLORREF col) {	m_colFore_ENABLE_CHECK    = col;	Invalidate( FALSE );	}
	void mf_setForeCol_ENABLE_UNCHECK (COLORREF col) {	m_colFore_ENABLE_UNCHECK  = col;	Invalidate( FALSE );	}
	void mf_setForeCol_DISABLE_CHECK  (COLORREF col) {	m_colFore_DISABLE_CHECK   = col;	Invalidate( FALSE );	}
	void mf_setForeCol_DISABLE_UNCHECK(COLORREF col) {	m_colFore_DISABLE_UNCHECK = col;	Invalidate( FALSE );	}
	COLORREF mf_getForeCol_ENABLE_CHECK   (COLORREF col) const {	return m_colFore_ENABLE_CHECK   ;	}
	COLORREF mf_getForeCol_ENABLE_UNCHECK (COLORREF col) const {	return m_colFore_ENABLE_UNCHECK ;	}
	COLORREF mf_getForeCol_DISABLE_CHECK  (COLORREF col) const {	return m_colFore_DISABLE_CHECK  ;	}
	COLORREF mf_getForeCol_DISABLE_UNCHECK(COLORREF col) const {	return m_colFore_DISABLE_UNCHECK;	}

	void mf_setTEXT(LPCSTR lpTEXT) {	m_strBTN_TEXT = lpTEXT;	SetWindowText(m_strBTN_TEXT);	Invalidate( FALSE );	}
	void mf_setTextCol_ENABLE_CHECK   (COLORREF col) {	m_colText_ENABLE_CHECK    = col;	Invalidate( FALSE );	}
	void mf_setTextCol_ENABLE_UNCHECK (COLORREF col) {	m_colText_ENABLE_UNCHECK  = col;	Invalidate( FALSE );	}
	void mf_setTextCol_DISABLE_CHECK  (COLORREF col) {	m_colText_DISABLE_CHECK   = col;	Invalidate( FALSE );	}
	void mf_setTextCol_DISABLE_UNCHECK(COLORREF col) {	m_colText_DISABLE_UNCHECK = col;	Invalidate( FALSE );	}
	COLORREF mf_getTextCol_ENABLE_CHECK   (COLORREF col) const {	return m_colText_ENABLE_CHECK   ;	}
	COLORREF mf_getTextCol_ENABLE_UNCHECK (COLORREF col) const {	return m_colText_ENABLE_UNCHECK ;	}
	COLORREF mf_getTextCol_DISABLE_CHECK  (COLORREF col) const {	return m_colText_DISABLE_CHECK  ;	}
	COLORREF mf_getTextCol_DISABLE_UNCHECK(COLORREF col) const {	return m_colText_DISABLE_UNCHECK;	}

	void mf_setCol_ENABLE_CHECK   (COLORREF colBack, COLORREF colFore, COLORREF colText) {	m_colBack_ENABLE_CHECK    = colBack;	m_colFore_ENABLE_CHECK    = colFore;	m_colText_ENABLE_CHECK    = colText;	Invalidate( FALSE );	}
	void mf_setCol_ENABLE_UNCHECK (COLORREF colBack, COLORREF colFore, COLORREF colText) {	m_colBack_ENABLE_UNCHECK  = colBack;	m_colFore_ENABLE_UNCHECK  = colFore;	m_colText_ENABLE_UNCHECK  = colText;	Invalidate( FALSE );	}
	void mf_setCol_DISABLE_CHECK  (COLORREF colBack, COLORREF colFore, COLORREF colText) {	m_colBack_DISABLE_CHECK   = colBack;	m_colFore_DISABLE_CHECK   = colFore;	m_colText_DISABLE_CHECK   = colText;	Invalidate( FALSE );	}
	void mf_setCol_DISABLE_UNCHECK(COLORREF colBack, COLORREF colFore, COLORREF colText) {	m_colBack_DISABLE_UNCHECK = colBack;	m_colFore_DISABLE_UNCHECK = colFore;	m_colText_DISABLE_UNCHECK = colText;	Invalidate( FALSE );	}

	void mf_setUseFont(BOOL bUseFont) {	m_bUseFont = bUseFont;	}	
	void mf_setTextFont(int nHeight, LPCTSTR lpszFacename, 
				BYTE bItalic = FALSE, BYTE bUnderline = FALSE, BYTE cStrikeOut = FALSE) {
		m_fontText.DeleteObject();
		m_fontText.CreateFont(nHeight,0,0,0,0, 
								bItalic,bUnderline,cStrikeOut,
								ANSI_CHARSET,3,2,1,DEFAULT_QUALITY, lpszFacename);
		Invalidate( FALSE );
	}

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CColorButton)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	virtual BOOL OnChildNotify(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pLResult);
	//}}AFX_VIRTUAL

// Implementation
public:
	void mf_drawFrame(CDC* pDC, int iBkWidth = 4);
	COLORREF mf_getTextColor();
	void mf_drawTEXT(CDC* pDC, CRect rect, LPCSTR lpTEXT, COLORREF colTEXT, 
						CFont* pFont = NULL, 
						UINT nFormat = DT_CENTER | DT_VCENTER | DT_SINGLELINE);
	void mf_drawFrText(CDC *pDC, int iBkWidth = 4);
	void mf_drawRect(CDC* pDC, CRect rect, COLORREF colRect);
	void mf_drawFrColor(CDC* pDC, int iBkWidth = 4);
	void mf_drawLine(CDC *pDC, CRect rect, COLORREF colLine, 
					int iLineWidth = 1, int nPenStyle = PS_SOLID);
	void mf_drawLine(CDC* pDC, CPoint ptST, CPoint ptEN, COLORREF colLine, 
					int iLineWidth = 1, int nPenStyle = PS_SOLID);
	void mf_drawBkColor(CDC* pDC, int iBkWidth = 4);
	void mf_drawButton(CDC* pDC = NULL);

	COLORREF mf_SetEnableButtonColor(COLORREF colCheck, COLORREF colUnCheck);	// 2004.01.30 Prabbit
	COLORREF mf_SetDisableButtonColor(COLORREF colCheck, COLORREF colUnCheck);	// 2004.01.30 Prabbit
	COLORREF mf_SetEnableTextColor(COLORREF colCheck, COLORREF colUnCheck);	// 2004.01.30 Prabbit
	COLORREF mf_SetDisableTextColor(COLORREF colCheck, COLORREF colUnCheck);	// 2004.01.30 Prabbit

private:
	COLORREF mf_getFrColor();
	COLORREF mf_getBkColor();

	// Generated message map functions
protected:
	//{{AFX_MSG(CColorButton)
	afx_msg HBRUSH CtlColor(CDC* pDC, UINT nCtlColor);
	afx_msg void OnPaint();
	afx_msg void OnSetFocus(CWnd* pOldWnd);
	afx_msg void OnKillFocus(CWnd* pNewWnd);
	//}}AFX_MSG

	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_COLBUTTON_H__EE375CB7_59E3_4A7C_A41D_540B704F4A22__INCLUDED_)
