#include "StdAfx.h"
#include "StaticEx.h"


CStaticEx::CStaticEx(void)
{
	m_crBk = WHITE ;
	m_crText = BLACK ;
}


CStaticEx::~CStaticEx(void)
{
}
BEGIN_MESSAGE_MAP(CStaticEx, CStatic)
	ON_WM_PAINT()
	ON_WM_ERASEBKGND()
END_MESSAGE_MAP()


void CStaticEx::OnPaint()
{
	CPaintDC dc(this); // device context for painting
	dc.BitBlt(0,0,m_rect.Width(),m_rect.Height(), &m_MemDC,0,0, SRCCOPY);
}
void CStaticEx::InitStatic()
{
	GetClientRect(&m_rect);
	CClientDC dc(this);
	m_MemBit.CreateCompatibleBitmap(&dc, m_rect.Width(), m_rect.Height());
	m_MemDC.CreateCompatibleDC(&dc);
	m_MemDC.SelectObject(&m_MemBit);
	m_MemDC.FillSolidRect(&m_rect, m_crBk);

	CString strTemp ;
	GetWindowTextA(strTemp) ;
	SetText(strTemp) ;
}

void CStaticEx::SetText(CString strText)
{
	//if (m_strText == strText ) return ;
	CClientDC dc(this) ;
	CRect rt1 ;
	GetClientRect(rt1) ;
	RECT rt = {0, 0, rt1.Width(), rt1.Height()} ;
	m_strText = strText ;
	
	m_MemDC.FillSolidRect(&m_rect, m_crBk);
	m_MemDC.DrawText(strText, &rt, DT_CENTER |DT_SINGLELINE | DT_VCENTER) ;
	
	
	Invalidate(TRUE) ;

}
void CStaticEx::SetTextColorEx(COLORREF clr)
{
	m_crText = clr ;
	m_MemDC.SetTextColor(clr) ;
	SetText(m_strText) ;


	

	
}

void CStaticEx::SetBKColorEx(COLORREF clr)
{
	m_crBk = clr ;
	SetText(m_strText) ;

}
void CStaticEx::SetBkMode(int nTransParant)
{
	return ;
	m_MemDC.SetBkMode(TRANSPARENT) ;
	SetText(m_strText) ;
}

void CStaticEx::SetFontSize(CString strFace, int nSize) 
{
	

	CFont font;    //CFont object 확보

	LOGFONT lf;
	memset(&lf, 0, sizeof(LOGFONT));       // Zero out the structure.

	_tcscpy_s(lf.lfFaceName,strFace);			// Set Font Familly
	lf.lfHeight = nSize;					// Set Height
	lf.lfWeight = FW_BOLD;		
	//lf.lfWidth = nWidth;
	lf.lfCharSet = DEFAULT_CHARSET;
	font.CreateFontIndirect(&lf);

	m_MemDC.SelectObject(&font);     //pDC에 font 등록 ;
	SetText(m_strText) ;
	
}


BOOL CStaticEx::OnEraseBkgnd(CDC* pDC)
{
	return TRUE ;
	
	return FALSE  ;
	
	
}
