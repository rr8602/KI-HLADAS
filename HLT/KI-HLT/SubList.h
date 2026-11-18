#if !defined(AFX_SUBLIST_H__E8527172_144A_432D_863E_1371B020CB3D__INCLUDED_)
#define AFX_SUBLIST_H__E8527172_144A_432D_863E_1371B020CB3D__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SubList.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CSubList window

class CSubList : public CListCtrl
{
// Construction
public:
	CSubList();

// Attributes
public:

// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSubList)
	//}}AFX_VIRTUAL

// Implementation
public:
	BOOL CreateButton();
	virtual ~CSubList();

	// Generated message map functions
protected:
	//{{AFX_MSG(CSubList)
	//}}AFX_MSG

	DECLARE_MESSAGE_MAP()
	afx_msg void OnClick();
private:
	CButton		m_Btn;

	CString		m_strSelectCARNO ;
		
public:
	afx_msg void OnTimer(UINT_PTR nIDEvent);
	afx_msg void OnLButtonDblClk(UINT nFlags, CPoint point);
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SUBLIST_H__E8527172_144A_432D_863E_1371B020CB3D__INCLUDED_)
