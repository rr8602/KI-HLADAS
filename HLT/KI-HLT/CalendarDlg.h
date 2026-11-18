// CalendarDlg.h : header file
#pragma once

class CCalendarDlg : public CDialog
{
private:
	int m_year, m_month, m_day;
	int m_toyear, m_tomonth, m_today;
	int m_selyear, m_selmonth, m_selday;
	int m_check_pos;
	CBitmap					m_logo_bitmap; 
	// 대화상자의 배경에 사용할 블러쉬 객체 
	CBrush					m_bk_brush;  

	// Construction
public:
	CCalendarDlg(CWnd* pParent = NULL);	// standard constructor

	void DrawCalendar(CDC *parm_dc);


	// Dialog Data
	//{{AFX_DATA(CCalendarDlg)
	enum { IDD = IDD_SELECT_DATE };
	// NOTE: the ClassWizard will add data members here
	//}}AFX_DATA

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CCalendarDlg)
protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV support
	//}}AFX_VIRTUAL
public:
	CString m_strSelectDate ;

	// Implementation
protected:
	HICON m_hIcon;

	// Generated message map functions
	//{{AFX_MSG(CCalendarDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnPaint();
	afx_msg HCURSOR OnQueryDragIcon();
	afx_msg void OnPrevMonth();
	afx_msg void OnNextMonth();

	afx_msg void OnLButtonUp(UINT nFlags, CPoint point);
	afx_msg void OnOk2();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
public:
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg BOOL OnEraseBkgnd(CDC* pDC);
	CBitmapButton m_BT_PRE;
	CBitmapButton m_BT_NEX;
	CBitmapButton m_BT_OK;
	CStatic m_ST_CURDAY;
	CFont m_font ;
};


