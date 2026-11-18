// SubList.cpp : implementation file
//

#include "stdafx.h"

#include "SubList.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

#define IDC_BTN_LIST			1500


#define TIMER_DELETE_LIST		1
CSubList::CSubList()
{
}

CSubList::~CSubList()
{
}


BEGIN_MESSAGE_MAP(CSubList, CListCtrl)
	//{{AFX_MSG_MAP(CSubList)

	ON_BN_CLICKED(IDC_BTN_LIST, OnClick)
	

	//}}AFX_MSG_MAP
	ON_WM_TIMER()
	ON_WM_LBUTTONDBLCLK()
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSubList message handlers



BOOL CSubList::CreateButton()
{
	//DWORD	dwStyle = WS_CHILD | BS_CENTER | BS_PUSHBUTTON | BS_VCENTER;

	//return m_Btn.CreateEx( WS_EX_STATICEDGE, "button", "X", dwStyle, CRect( 0, 0, 0, 0 ), this, IDC_BTN_LIST );
	return TRUE ;

}




void CSubList::OnClick()
{
	//AfxMessageBox("") ;
}






void CSubList::OnTimer(UINT_PTR nIDEvent)
{
	if ( nIDEvent == 1)
	{
		KillTimer(1) ;

		
	}

	CListCtrl::OnTimer(nIDEvent);
}


void CSubList::OnLButtonDblClk(UINT nFlags, CPoint point)
{


	CListCtrl::OnLButtonDblClk(nFlags, point);
}
