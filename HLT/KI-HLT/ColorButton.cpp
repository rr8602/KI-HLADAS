////////////////////////////////////////////////
//	Moo's Color Button 
//		Ver 0.2 - 2004. 01. 13

// ColButton.cpp : implementation file
//

#include "stdafx.h"
#include "ColorButton.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif
// Color.h
// Colorref's to use with your Programs




/////////////////////////////////////////////////////////////////////////////
// CColorButton

CColorButton::CColorButton()
{
	m_colBack_ENABLE_CHECK    = RGB(  0,   0,   0);
	m_colBack_ENABLE_UNCHECK  = RGB(255, 255, 255);
	m_colBack_DISABLE_CHECK   = RGB(  0,   0,   0);
	m_colBack_DISABLE_UNCHECK = RGB(255, 255, 255);

	m_colFore_ENABLE_CHECK    = RGB(242, 242, 242);
	m_colFore_ENABLE_UNCHECK  = RGB(236, 232, 216);
	m_colFore_DISABLE_CHECK   = RGB(242, 242, 242);
	m_colFore_DISABLE_UNCHECK = RGB(236, 232, 216);

	m_colText_ENABLE_CHECK    = RGB(  0,   0,   0);
	m_colText_ENABLE_UNCHECK  = RGB(  0,   0,   0);
	m_colText_DISABLE_CHECK   = RGB(128, 128, 128);
	m_colText_DISABLE_UNCHECK = RGB(128, 128, 128);

	m_strBTN_TEXT = "";
	m_bIsLBUTTON = FALSE;
	m_bIsFOCUSED = FALSE;

	m_iBkWidth = 4;

	m_bUseFont = FALSE;
	m_fontText.CreateFont(12,0,0,0,0, 
							FALSE,FALSE,FALSE,
							ANSI_CHARSET,3,2,1,DEFAULT_QUALITY, "±¼¸²");
//	m_bUseFont =  TRUE;

//*	//// 
	m_colBack_ENABLE_CHECK    = RGB( 64,  64,  64);
	m_colBack_ENABLE_UNCHECK  = RGB(224, 224, 224);

	//m_colFore_ENABLE_CHECK    = RGB(  0, 224,   0);
	m_colFore_ENABLE_CHECK    =  RGB(242, 242, 242) ;
	m_colFore_ENABLE_UNCHECK  = RGB(192, 192, 192);
	m_colFore_DISABLE_CHECK   = RGB(192, 255, 192);
	m_colFore_DISABLE_UNCHECK = RGB(224, 224, 224);


// 	m_colBack_ENABLE_CHECK    = BLUE;
// 	m_colBack_ENABLE_UNCHECK  = BLACK;
// 
// 	m_colFore_ENABLE_CHECK    = BLUE ; 
// 	m_colFore_ENABLE_UNCHECK  = BLUE ;
// 	m_colFore_DISABLE_CHECK   = BLUE ;
// 	m_colFore_DISABLE_UNCHECK = BLUE ;


//*/
}

CColorButton::~CColorButton()
{
}

COLORREF CColorButton::mf_SetEnableButtonColor(COLORREF colCheck, COLORREF colUnCheck)	// 2004.01.30 Prabbit
{
	if(colCheck)	m_colFore_ENABLE_CHECK    = colCheck;
	if(colUnCheck)	m_colFore_ENABLE_UNCHECK  = colUnCheck;

	return true;
}

COLORREF CColorButton::mf_SetDisableButtonColor(COLORREF colCheck, COLORREF colUnCheck)	// 2004.01.30 Prabbit
{
	if(colCheck)	m_colFore_DISABLE_CHECK    = colCheck;
	if(colUnCheck)	m_colFore_DISABLE_UNCHECK  = colUnCheck;

	return true;
}

COLORREF CColorButton::mf_SetEnableTextColor(COLORREF colCheck, COLORREF colUnCheck)	// 2004.01.30 Prabbit
{
	if(colCheck)	m_colText_ENABLE_CHECK    = colCheck;
	if(colUnCheck)	m_colText_ENABLE_UNCHECK  = colUnCheck;

	return true;
}

COLORREF CColorButton::mf_SetDisableTextColor(COLORREF colCheck, COLORREF colUnCheck)	// 2004.01.30 Prabbit
{
	if(colCheck)	m_colText_DISABLE_CHECK    = colCheck;
	if(colUnCheck)	m_colText_DISABLE_UNCHECK  = colUnCheck;

	return true;
}

BEGIN_MESSAGE_MAP(CColorButton, CButton)
	//{{AFX_MSG_MAP(CColorButton)
	ON_WM_CTLCOLOR_REFLECT()
	ON_WM_PAINT()
	ON_WM_SETFOCUS()
	ON_WM_KILLFOCUS()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CColorButton message handlers
HBRUSH CColorButton::CtlColor(CDC* pDC, UINT nCtlColor) 
{
	// TODO: Change any attributes of the DC here

	if (nCtlColor == CTLCOLOR_BTN) {
		PostMessage(WM_PAINT);
//		mf_drawButton(pDC);
	} 

	// TODO: Return a non-NULL brush if the parent's handler should not be called
	return NULL;
}

void CColorButton::OnPaint() 
{
	CPaintDC dc(this); // device context for painting

	// TODO: Add your message handler code here
	mf_drawButton(&dc);

	// Do not call CButton::OnPaint() for painting messages
}

/*	//// 
		{
			char sztemp[100] = "";
			static int nTemp;			nTemp = (nTemp++) % 30;
			wsprintf(sztemp, "Message:%05X WH: %05X, WL:%05X LH: %05X, LL:%05X", pMsg->message, HIWORD(pMsg->wParam), LOWORD(pMsg->wParam), HIWORD(pMsg->lParam), LOWORD(pMsg->lParam));
//			wsprintf(sztemp, "Message:%05X WH: %05X, WL:%05X LH: %05X, LL:%05X", message, HIWORD(wParam), LOWORD(wParam), HIWORD(lParam), LOWORD(lParam));
			HDC hDC = ::GetDC(NULL);	TextOut(hDC, 200, 60+(nTemp*18) ,sztemp, strlen(sztemp));	if(hDC)	DeleteDC(hDC);	
		}// */

BOOL CColorButton::PreTranslateMessage(MSG* pMsg) 
{
	// TODO: Add your specialized code here and/or call the base class
	// #define WM_PAINT                        0x000F
	if (pMsg->message == WM_PAINT) {			mf_drawButton(NULL);	}
	GetWindowText(m_strBTN_TEXT);

	//// LButton-Down - Shifting Text
	if  (pMsg->message == WM_LBUTTONDOWN  )  {	m_bIsLBUTTON =  TRUE;	}
	if  (pMsg->message == WM_LBUTTONDBLCLK)  {	m_bIsLBUTTON =  TRUE;	} 
	if ((pMsg->message == WM_MOUSEMOVE    )
	 && (pMsg->wParam  == MK_LBUTTON      )) {
		CPoint ptPOS;
			ptPOS.x = LOWORD(pMsg->lParam);
			ptPOS.y = HIWORD(pMsg->lParam);
		CRect rect;
		GetClientRect(rect);
		if (rect.PtInRect(ptPOS)) {				m_bIsLBUTTON =  TRUE;
		} else {								m_bIsLBUTTON = FALSE;
		}
	}
	if  (pMsg->message == WM_LBUTTONUP    ) {	m_bIsLBUTTON = FALSE;	} 

	return CButton::PreTranslateMessage(pMsg);
}

BOOL CColorButton::OnChildNotify(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pLResult) 
{
	// TODO: Add your specialized code here and/or call the base class
	//	#define WM_CTLCOLORBTN                  0x0135
	if (message == WM_CTLCOLORBTN) {			mf_drawButton(NULL);	}	// Not Useful

	//	#define WM_COMMAND                      0x0111
	if (message == WM_COMMAND) {
		if (GetDlgCtrlID() == LOWORD(wParam)) {	mf_drawButton(NULL);	}
		// WH : 0000	WL : 03E8
		// Notify Code	wID			L : hWndCtrl // 
	}

	return CButton::OnChildNotify(message, wParam, lParam, pLResult);
}


COLORREF CColorButton::mf_getBkColor()
{
	COLORREF colBk = RGB(  0,   0,   0);

	BOOL bCheck  = FALSE;
	BOOL bEnable = FALSE;

	int iCheckState = GetCheck();
	if        (iCheckState == BST_UNCHECKED   ) {	bCheck  = FALSE;
	} else if (iCheckState == BST_CHECKED     ) {	bCheck  =  TRUE;
//	} else if (GetCheck() == BST_INDETERMINATE) {	bCheck  = FALSE;
	}

	if (m_bIsLBUTTON == TRUE) {	// LButtonDown : Display As Checked 
		bCheck  =  TRUE;
	} 

	bEnable = IsWindowEnabled();
	if        ( bCheck  &&  bEnable) {	colBk = m_colBack_ENABLE_CHECK   ;
	} else if (!bCheck  &&  bEnable) {	colBk = m_colBack_ENABLE_UNCHECK ;
	} else if ( bCheck  && !bEnable) {	colBk = m_colBack_DISABLE_CHECK  ;
	} else if (!bCheck  && !bEnable) {	colBk = m_colBack_DISABLE_UNCHECK;
	}

	return colBk;
}

COLORREF CColorButton::mf_getFrColor() 
{
	COLORREF colFr = RGB(  0,   0,   0);

	BOOL bCheck  = FALSE;
	BOOL bEnable = FALSE;

	int iCheckState = GetCheck();
	if        (iCheckState == BST_UNCHECKED   ) {	bCheck  = FALSE;
	} else if (iCheckState == BST_CHECKED     ) {	bCheck  =  TRUE;
//	} else if (GetCheck() == BST_INDETERMINATE) {	bCheck  = FALSE;
	}

	if (m_bIsLBUTTON == TRUE) {	// LButtonDown : Display As Checked 
//		bCheck  =  TRUE;
	} 

	bEnable = IsWindowEnabled();
	if        ( bCheck  &&  bEnable) {	colFr = m_colFore_ENABLE_CHECK   ;
	} else if (!bCheck  &&  bEnable) {	colFr = m_colFore_ENABLE_UNCHECK ;
	} else if ( bCheck  && !bEnable) {	colFr = m_colFore_DISABLE_CHECK  ;
	} else if (!bCheck  && !bEnable) {	colFr = m_colFore_DISABLE_UNCHECK;
	}

	return colFr;
}

COLORREF CColorButton::mf_getTextColor()
{
	COLORREF colFr = RGB(  0,   0,   0);

	BOOL bCheck  = FALSE;
	BOOL bEnable = FALSE;

	int iCheckState = GetCheck();
	if        (iCheckState == BST_UNCHECKED   ) {	bCheck  = FALSE;
	} else if (iCheckState == BST_CHECKED     ) {	bCheck  =  TRUE;
//	} else if (GetCheck() == BST_INDETERMINATE) {	bCheck  = FALSE;
	}

	if (m_bIsLBUTTON == TRUE) {	// LButtonDown : Display As Checked 
//		bCheck  =  TRUE;	//// Text is not displayed As Checked
	} 

	bEnable = IsWindowEnabled();
	if        ( bCheck  &&  bEnable) {	colFr = m_colText_ENABLE_CHECK   ;
	} else if (!bCheck  &&  bEnable) {	colFr = m_colText_ENABLE_UNCHECK ;
	} else if ( bCheck  && !bEnable) {	colFr = m_colText_DISABLE_CHECK  ;
	} else if (!bCheck  && !bEnable) {	colFr = m_colText_DISABLE_UNCHECK;
	}

	return colFr;
}

void CColorButton::mf_drawButton(CDC *pDC)
{
	CClientDC dc(this);
	if (pDC == NULL) {		pDC = &dc;	}

/*
	CRect rect;
	GetClientRect(rect);
	if        (GetCheck() == BST_UNCHECKED    ) {
		pDC->FillSolidRect(rect, RGB(255,   0, 0));
	} else if (GetCheck() == BST_CHECKED      ) {
		pDC->FillSolidRect(rect, RGB(  0, 255, 0));
	} else if (GetCheck() == BST_INDETERMINATE) {
		pDC->FillSolidRect(rect, RGB(255, 255, 0));
	}
//*/

	mf_drawBkColor(pDC, m_iBkWidth);
	mf_drawFrColor(pDC, m_iBkWidth);
	mf_drawFrame(pDC, m_iBkWidth);
	mf_drawFrText (pDC, m_iBkWidth);
}

void CColorButton::mf_drawBkColor(CDC *pDC, int iBkWidth)
{
	COLORREF colBk = mf_getBkColor();

	int iWidth =  iBkWidth;
	BYTE bUL_R = GetRValue(colBk);			BYTE bRD_R = 255 ^ bUL_R;
	BYTE bUL_G = GetGValue(colBk);			BYTE bRD_G = 255 ^ bUL_G;
	BYTE bUL_B = GetBValue(colBk);			BYTE bRD_B = 255 ^ bUL_B;
	BYTE bDUL_R = (BYTE)(bUL_R / iWidth);	BYTE bDRD_R = (BYTE)(bRD_R / iWidth);
	BYTE bDUL_G = (BYTE)(bUL_G / iWidth);	BYTE bDRD_G = (BYTE)(bRD_G / iWidth);
	BYTE bDUL_B = (BYTE)(bUL_B / iWidth);	BYTE bDRD_B = (BYTE)(bRD_B / iWidth);

	COLORREF colFr = mf_getFrColor();
	BYTE bFUL_R = GetRValue(colFr);
	BYTE bFUL_G = GetGValue(colFr);
	BYTE bFUL_B = GetBValue(colFr);
	bDUL_R = (BYTE)((bUL_R - bFUL_R) / iWidth);	bDRD_R = (BYTE)((bFUL_R - bRD_R) / iWidth);
	bDUL_G = (BYTE)((bUL_G - bFUL_G) / iWidth);	bDRD_G = (BYTE)((bFUL_R - bRD_G) / iWidth);
	bDUL_B = (BYTE)((bUL_B - bFUL_B) / iWidth);	bDRD_B = (BYTE)((bFUL_R - bRD_B) / iWidth);

	CRect rect;
	GetClientRect(rect);
//		pDC->FillSolidRect(rect, RGB(bUL_R, bUL_G, bUL_B));
	for (int i = 0 ; i < iWidth ; i++ ) {
		CPoint ptLB(rect.left , rect.bottom);
		CPoint ptLT(rect.left , rect.top   );
		CPoint ptRT(rect.right, rect.top   );
		CPoint ptRB(rect.right, rect.bottom);

		mf_drawLine(pDC, ptLB, ptLT, RGB(bUL_R, bUL_G, bUL_B));
		mf_drawLine(pDC, ptLT, ptRT, RGB(bUL_R, bUL_G, bUL_B));
		mf_drawLine(pDC, ptRT, ptRB, RGB(bRD_R, bRD_G, bRD_B));
		mf_drawLine(pDC, ptRB, ptLB, RGB(bRD_R, bRD_G, bRD_B));
		rect.left  += 1;		rect.top     += 1;
		rect.right -= 1;		rect.bottom  -= 1;
		bUL_R -= bDUL_R;		bRD_R += bDRD_R;
		bUL_G -= bDUL_G;		bRD_G += bDRD_G;
		bUL_B -= bDUL_B;		bRD_B += bDRD_B;
	}
}

void CColorButton::mf_drawLine(CDC *pDC, CPoint ptST, CPoint ptEN, COLORREF colLine, int iLineWidth, int nPenStyle)
{
	if (pDC               == NULL) {	return;	}
	if (pDC->GetSafeHdc() == NULL) {	return;	}

	CPen penN;
//		penN.CreatePen(PS_SOLID, iLineWidth, colLine);
		penN.CreatePen(nPenStyle, iLineWidth, colLine);
	CPen* ppenO = (CPen*)pDC->SelectObject(&penN);

		pDC->MoveTo(ptST);
		pDC->LineTo(ptEN);

	pDC->SelectObject(ppenO);
	penN.DeleteObject();
	ppenO->DeleteObject();	// 2004.02.18 Edit.
}

void CColorButton::mf_drawLine(CDC *pDC, CRect rect, COLORREF colLine, int iLineWidth, int nPenStyle)
{
	CPoint ptST(rect.left , rect.top   );
	CPoint ptEN(rect.right, rect.bottom);
	mf_drawLine(pDC, ptST, ptEN, colLine, iLineWidth, nPenStyle);
}

void CColorButton::mf_drawFrColor(CDC *pDC, int iBkWidth)
{
	COLORREF colFr = mf_getFrColor();

	CRect rect;
	GetClientRect(rect);
		rect.left  += iBkWidth;	rect.top     += iBkWidth;
		rect.right -= iBkWidth;	rect.bottom  -= iBkWidth;
		//// Overlap For 1 Line
		rect.left  -= 1;		rect.top     -= 1;
		rect.right += 1;		rect.bottom  += 1;

	mf_drawRect(pDC, rect, colFr);
}

void CColorButton::mf_drawRect(CDC *pDC, CRect rect, COLORREF colRect)
{
	if (pDC               == NULL) {	return;	}
	if (pDC->GetSafeHdc() == NULL) {	return;	}

	pDC->FillSolidRect(rect, colRect);
}

void CColorButton::mf_drawFrame(CDC *pDC, int iBkWidth)
{
	if (pDC               == NULL) {	return;	}
	if (pDC->GetSafeHdc() == NULL) {	return;	}

	CRect rect;
	GetClientRect(rect);

	if (m_bIsFOCUSED) {
		COLORREF colBlack = RGB(128, 128, 128);
		// Button - Draw Frame (Real Black Line) 
		DWORD dwStyle = GetStyle();
		if (!(dwStyle  & BS_PUSHLIKE))
		{
			COLORREF colBlack = RGB(  0,   0,   0);
			CBrush brush(colBlack);
			//// Rect (++R, ++B) 
			rect.right += 1;		rect.bottom  += 1;
			pDC->FrameRect(rect, &brush);
		}
/*
		rect.left  += 3;	rect.top     += 3;
		rect.right -= 3;	rect.bottom  -= 3;
		CPoint ptLB(rect.left , rect.bottom);
		CPoint ptLT(rect.left , rect.top   );
		CPoint ptRT(rect.right, rect.top   );
		CPoint ptRB(rect.right, rect.bottom);
		mf_drawLine(pDC, ptLB, ptLT, colBlack, 1, PS_DOT);
		mf_drawLine(pDC, ptLT, ptRT, colBlack, 1, PS_DOT);
		mf_drawLine(pDC, ptRT, ptRB, colBlack, 1, PS_DOT);
		mf_drawLine(pDC, ptRB, ptLB, colBlack, 1, PS_DOT);
//*/
	}
/*
	COLORREF cr = (COLORREF)lpDIS->itemData;
	if ((lpDIS->itemState & ODS_SELECTED) &&
	   (lpDIS->itemAction & (ODA_SELECT | ODA_DRAWENTIRE)))
	{
	   // item has been selected - hilite frame
	   COLORREF crHilite = RGB(255-GetRValue(cr),
				   255-GetGValue(cr), 255-GetBValue(cr));
	   CBrush br(crHilite);
	   pDC->FrameRect(&lpDIS->rcItem, &br);
	}

	if (!(lpDIS->itemState & ODS_SELECTED) &&
	   (lpDIS->itemAction & ODA_SELECT))
	{
	   // Item has been de-selected -- remove frame
	   CBrush br(cr);
	   pDC->FrameRect(&lpDIS->rcItem, &br);
	}
//*/
}

void CColorButton::mf_drawFrText(CDC *pDC, int iBkWidth)
{
	COLORREF colFrText = mf_getTextColor();

	CRect rect;
	GetClientRect(rect);
		rect.left  += iBkWidth;	rect.top     += iBkWidth;
		rect.right -= iBkWidth;	rect.bottom  -= iBkWidth;

	GetWindowText(m_strBTN_TEXT);

	CFont* pFont = NULL;
	if (m_bUseFont) {	pFont = &m_fontText;	}

//	UINT uStyle = GetButtonStyle();
	DWORD dwStyle = GetStyle();
	UINT nFormat = DT_CENTER | DT_VCENTER;
	if (!(dwStyle & BS_MULTILINE)) {
		nFormat |= DT_SINGLELINE;
	}

	//// Draw Disable Button - White Bk Text
	COLORREF colBkText = RGB(0, 0, 0);
	BOOL bEnable = IsWindowEnabled();
	if (!bEnable) {
		CRect rectBk = rect;
		rectBk.left  += 1;	rectBk.top     += 1;
		rectBk.right += 1;	rectBk.bottom  += 1;
		colBkText = RGB(255, 255, 255);
		mf_drawTEXT(pDC, rectBk, m_strBTN_TEXT, colBkText, pFont, nFormat);
	}

	if (m_bIsLBUTTON == TRUE) {
		rect.left  += 1;	rect.top     += 1;
		rect.right += 1;	rect.bottom  += 1;
	}
		mf_drawTEXT(pDC, rect, m_strBTN_TEXT, colFrText, pFont, nFormat);
}

void CColorButton::mf_drawTEXT(CDC *pDC, CRect rect, LPCSTR lpTEXT, COLORREF colTEXT, CFont* pFont, UINT nFormat)
{
	if (pDC               == NULL) {	return;	}
	if (pDC->GetSafeHdc() == NULL) {	return;	}

	CString strTEXT_OUT = lpTEXT;

	int iBkMode = pDC->SetBkMode(TRANSPARENT);
	COLORREF colTextCol = pDC->SetTextColor(colTEXT);

	if (pFont == NULL) {	pFont = GetFont();	}
	CFont* pFontOLD = pDC->SelectObject(pFont);

	pDC->DrawText(strTEXT_OUT, rect, nFormat);
//	pDC->TextOut(rect.CenterPoint().x, rect.CenterPoint().y, strTEXT_OUT);

	pDC->SelectObject(pFontOLD);
	pDC->SetTextColor(colTextCol);
	pDC->SetBkMode(iBkMode);
}

void CColorButton::OnSetFocus(CWnd* pOldWnd) 
{
	CButton::OnSetFocus(pOldWnd);
	
	// TODO: Add your message handler code here
	m_bIsFOCUSED =  TRUE;
}

void CColorButton::OnKillFocus(CWnd* pNewWnd) 
{
	CButton::OnKillFocus(pNewWnd);
	
	// TODO: Add your message handler code here
	m_bIsFOCUSED = FALSE;
}
