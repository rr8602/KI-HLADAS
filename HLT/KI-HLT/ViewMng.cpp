#include "StdAfx.h"
#include "ViewMng.h"
#include "MainFrm.h"

CViewMng::CViewMng(UINT id, CWnd *pWnd)
	: CFormView(id)
{

}
CViewMng::~CViewMng()
{

}
void CViewMng::DoDataExchange(CDataExchange* pDX)
{
	CFormView::DoDataExchange(pDX);
}
BEGIN_MESSAGE_MAP(CViewMng, CFormView)

	ON_WM_CTLCOLOR()
	ON_WM_DESTROY()
	ON_WM_ERASEBKGND()
	//ON_WM_PAINT()
END_MESSAGE_MAP()


BOOL CViewMng::Create(LPCTSTR lpszClassName, LPCTSTR lpszWindowName, DWORD dwStyle, const RECT& rect, CWnd* pParentWnd, UINT nID, CCreateContext* pContext) 
{
	return CFormView::Create(lpszClassName, lpszWindowName, dwStyle, rect, pParentWnd, nID, pContext);
}


void CViewMng::OnInitialUpdate()
{
	CFormView::OnInitialUpdate();

	//m_logo_bitmap.LoadBitmap(IDB_BITMAP_BACKGROUND); 
	//m_bk_brush.CreatePatternBrush(&m_logo_bitmap);  
}

HBRUSH CViewMng::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor)
{
	HBRUSH hbr = CFormView::OnCtlColor(pDC, pWnd, nCtlColor);


	return hbr;
}


void CViewMng::OnDestroy()
{
	CFormView::OnDestroy();
}


BOOL CViewMng::OnEraseBkgnd(CDC* pDC)
{
	return CFormView::OnEraseBkgnd(pDC);
}
// 	BOOL ret = CFormView::OnEraseBkgnd(pDC); 
// 	CRect r; 
// 	GetClientRect(r); 
// 	CBrush *p_old_brush = pDC->SelectObject(&m_bk_brush); 
// 	pDC->Rectangle(r); 
// 	pDC->SelectObject(p_old_brush); 
// 	return ret; 
	//return ret; 

	



// void CViewMng::OnPaint()
// {
// 	CPaintDC dc(this); // device context for painting
// 	m_BGI.Destroy() ;
// 	m_BGI.Load(m_strImagePath) ;
// 	if ( m_BGI == NULL) return ;
// 	if ( m_resizeY <= 0 || m_resizeX <= 0 )
// 	{
// 		m_resizeX = m_BGI.GetWidth() ;
// 		m_resizeY = m_BGI.GetHeight() ;
// 		m_VerticalCent = 0 ;
// 	}
// 
// 	::SetStretchBltMode(dc.m_hDC, COLORONCOLOR) ;
// 	m_BGI.StretchBlt(dc.m_hDC, 0, m_VerticalCent, m_resizeX, m_resizeY, SRCCOPY) ;
// 
// }
