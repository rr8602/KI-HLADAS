#pragma once
#include "afxwin.h"
class CMyStatic :
	public CStatic
{
public:
	CMyStatic(void);
	~CMyStatic(void);
	DECLARE_MESSAGE_MAP()
	afx_msg void OnLButtonDown(UINT nFlags, CPoint point);

public:
	int m_nHorL_Beam ; // 0=IP, 1=PORT ;
	CString m_strData ;

	afx_msg void OnLButtonDblClk(UINT nFlags, CPoint point);
};

