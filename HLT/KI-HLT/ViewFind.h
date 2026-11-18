#pragma once


// CViewFind 대화 상자입니다.

class CViewFind : public CViewMng
{
	DECLARE_DYNAMIC(CViewFind)

public:
	CViewFind(CWnd* pParent = NULL);   // 표준 생성자입니다.
	virtual ~CViewFind();

// 대화 상자 데이터입니다.
	enum { IDD = IDD_VIEW_FIND };
public:
	CBitmapButton m_BT_FIND;
	CBitmapButton m_BT_TODAY;
	CBitmapButton m_BT_INPUT;
	CBitmapButton m_BT_OK;
	CBitmapButton	m_BT_DELETE ;
	CBitmapButton m_BT_RESEND;

	CStatic m_ST_CARNO;

	CString		m_strLastFind ;
	CStatic m_ST_YEAR;
	CListBox m_LB_YEAR;
	CStatic m_ST_DATE_START;
	CStatic m_ST_DATE_END;
	CStatic m_PB_LIST_FIND;

	CListCtrl m_resList;


	CString m_strSelectDate;


	CFont m_font;
	CFont m_font1;
public:
	void CViewFind::TodayFind();

	void CViewFind::UpdateListData(CArray<Ctbl_Result, Ctbl_Result&> *pDataArr);
protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 지원입니다.

	DECLARE_MESSAGE_MAP()
public:
	afx_msg void OnBnClickedBtMain();
	afx_msg void OnPaint();
	virtual void OnInitialUpdate();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor); ;
	afx_msg void OnBnClickedBtOk();
	afx_msg void OnBnClickedBtToday();
	afx_msg void OnBnClickedBtFind();
	afx_msg void OnBnClickedBtInput();
	afx_msg void OnBnClickedBtDelete();
	afx_msg void OnBnClickedBtResend();
	afx_msg void OnStnDblclickDateStart();
	afx_msg void OnStnDblclickDateEnd();
	afx_msg void OnStnDblclickStCarno();
};
