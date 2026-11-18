#include "StdAfx.h"
#include "MyStatic.h"
//#include "IPInputDlg.h"
#include "InputCarDlg.h"
CMyStatic::CMyStatic(void)
{
	m_nHorL_Beam = 0  ;

}


CMyStatic::~CMyStatic(void)
{
}
BEGIN_MESSAGE_MAP(CMyStatic, CStatic)
	ON_WM_LBUTTONDOWN()
	ON_WM_LBUTTONDBLCLK()
END_MESSAGE_MAP()


void CMyStatic::OnLButtonDown(UINT nFlags, CPoint point)
{
	
	CStatic::OnLButtonDown(nFlags, point);
}


void CMyStatic::OnLButtonDblClk(UINT nFlags, CPoint point)
{
	if ( m_nHorL_Beam == 0 )
	{
		CInputCarDlg dlg;
		dlg.m_DlgType = 1 ;
		if ( dlg.DoModal() == IDOK) 
		{
			SetWindowTextA(dlg.m_strCarNum) ;

		}
	}
	else
	{
		CInputCarDlg dlg ;
		dlg.m_DlgType = 2 ;
		if ( dlg.DoModal() == IDOK) 
			SetWindowTextA(dlg.m_strCarNum) ;

	}

	GetParent()->Invalidate(TRUE) ;
	Invalidate(TRUE) ;

	CStatic::OnLButtonDblClk(nFlags, point);
}
