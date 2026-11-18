// CalendarDlg.cpp : implementation file
//

#include "stdafx.h"
#include "CalendarDlg.h"
//#include "SetDataDlg.h"


const char *gp_day_table[7] = {"일", "월", "화", "수", "목", "금", "토"};
int g_end_day_per_month[12] = {31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31};

/////////////////////////////////////////////////////////////////////////////
// CCalendarDlg dialog

CCalendarDlg::CCalendarDlg(CWnd* pParent) : CDialog(CCalendarDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CCalendarDlg)
	// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
	// Note that LoadIcon does not require a subsequent DestroyIcon in Win32
	m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);

	CTime t = CTime::GetCurrentTime();
	m_year = m_toyear = t.GetYear();
	m_month = m_tomonth = t.GetMonth();
	m_day = m_today = t.GetDay();

	m_selyear = m_selmonth = m_selday = 0;
	m_check_pos = 0;
}

void CCalendarDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CCalendarDlg)
	// NOTE: the ClassWizard will add DDX and DDV calls here
	//}}AFX_DATA_MAP
	DDX_Control(pDX, IDC_PREV_MONTH, m_BT_PRE);
	DDX_Control(pDX, IDC_NEXT_MONTH, m_BT_NEX);
	DDX_Control(pDX, IDOK2, m_BT_OK);
	DDX_Control(pDX, IDC_CURRENT_DAY, m_ST_CURDAY);
}

BEGIN_MESSAGE_MAP(CCalendarDlg, CDialog)
	//{{AFX_MSG_MAP(CCalendarDlg)
	ON_WM_PAINT()
	ON_WM_QUERYDRAGICON()
	ON_BN_CLICKED(IDC_PREV_MONTH, OnPrevMonth)
	ON_BN_CLICKED(IDC_NEXT_MONTH, OnNextMonth)
	
	ON_WM_LBUTTONUP()
	ON_BN_CLICKED(IDOK2, OnOk2)
	//}}AFX_MSG_MAP
	ON_WM_CTLCOLOR()
	ON_WM_ERASEBKGND()
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CCalendarDlg message handlers

BOOL CCalendarDlg::OnInitDialog()
{
	CDialog::OnInitDialog();

	// Set the icon for this dialog.  The framework does this automatically
	//  when the application's main window is not a dialog
	SetIcon(m_hIcon, TRUE);			// Set big icon
	SetIcon(m_hIcon, FALSE);		// Set small icon

	CString str;
	str.Format("%04d-%02d-%02d", m_toyear, m_tomonth, m_today);
	SetDlgItemText(IDC_TO_DAY, str);

	str.Format("%d년 %d월", m_year, m_month);
	SetDlgItemText(IDC_CURRENT_DAY, str);



	

	m_font.CreateFont(  35, 
		20, 
		0, 
		0, 
		1, 
		0,
		0, 
		0, 
		0, 
		OUT_DEFAULT_PRECIS, 
		0,
		DEFAULT_QUALITY,
		DEFAULT_PITCH | FF_DONTCARE,
		_T("견고딕") );


	m_ST_CURDAY.SetFont(&m_font);


	return TRUE;  // return TRUE  unless you set the focus to a control
}

// If you add a minimize button to your dialog, you will need the code below
//  to draw the icon.  For MFC applications using the document/view model,
//  this is automatically done for you by the framework.

void CCalendarDlg::OnPaint() 
{
	CPaintDC dc(this); // device context for painting

	if(IsIconic()){
		SendMessage(WM_ICONERASEBKGND, (WPARAM) dc.GetSafeHdc(), 0);

		// Center icon in client rectangle
		int cxIcon = GetSystemMetrics(SM_CXICON);
		int cyIcon = GetSystemMetrics(SM_CYICON);
		CRect rect;
		GetClientRect(&rect);
		int x = (rect.Width() - cxIcon + 1) / 2;
		int y = (rect.Height() - cyIcon + 1) / 2;

		// Draw the icon
		dc.DrawIcon(x, y, m_hIcon);
	} else {
		DrawCalendar(&dc);
		CDialog::OnPaint();
	}
}

// The system calls this to obtain the cursor to display while the user drags
//  the minimized window.
HCURSOR CCalendarDlg::OnQueryDragIcon()
{
	return (HCURSOR) m_hIcon;
}

void CCalendarDlg::DrawCalendar(CDC *parm_dc)
{
	CString str;
	str.Format("%d년 %d월", m_year, m_month);
	SetDlgItemText(IDC_CURRENT_DAY, str);

	CRect r, draw_rect;
	GetDlgItem(IDC_BASE_RECT)->GetWindowRect(r);  // 달력이 출력될 기준 좌표값을 얻는다.
	ScreenToClient(r);

	r.bottom -= 3;
	r.right -= 3;
	parm_dc->FillSolidRect(r, RGB(118, 166, 212));

	double width = r.Width() / 7.0;
	double height = r.Height() / 7.0;

	int old_mode = parm_dc->SetBkMode(TRANSPARENT);

	CFont font;  
	font.CreateFont(20, 0, 0, 0, FW_BOLD , 0, 0, 0, DEFAULT_CHARSET, 0, 0, 0, 0, "견고딕");
	CFont *p_old_font = parm_dc->SelectObject(&font);

	//CFont *p_old_font = (CFont *)parm_dc->SelectObject(GetFont());

	for(int i = 0; i < 7; i++){
		if(i == 0) parm_dc->SetTextColor(RGB(255, 0, 0));  // 일요일
		else if(i == 6) parm_dc->SetTextColor(RGB(0, 128, 0)); // 토요일
		else parm_dc->SetTextColor(RGB(67, 120, 182)); //  월요일 ~ 금요일

		draw_rect.SetRect(r.left + int(width*i) + 1, r.top + 1, 
			r.left + int(width*(i+1)) + 1, r.top + int(height) - 1);
		parm_dc->FillSolidRect(draw_rect, RGB(189, 209, 234));
		parm_dc->DrawText(gp_day_table[i], draw_rect, DT_SINGLELINE | DT_CENTER | DT_VCENTER);
	}

	g_end_day_per_month[1] = 28; 
	int day = 0; 

	if(!(m_year%4) && ((m_year%100) || !(m_year%400))) g_end_day_per_month[1] = 29;
	for(int i = 0; i < m_month-1; i++) day += g_end_day_per_month[i];

	int start_pos = ((m_year-1)*365+(m_year-1)/4-(m_year-1)/100+(m_year-1)/400 + day+1) % 7;
	int y_pos = 0;
	m_check_pos = start_pos;

	for (int i = 0; i < g_end_day_per_month[m_month-1]; start_pos++, i++)  {
		str.Format("%d", i + 1);
		if(start_pos > 6) { 
			start_pos = 0; 
			y_pos++; 
		}

		draw_rect.SetRect(r.left + int(width*start_pos) + 1, r.top + int(height*(1+y_pos)) + 1, 
			r.left + int(width*(start_pos+1)) + 1, r.top + int(height*(2+y_pos)) - 1); 

		if(start_pos == 0) parm_dc->SetTextColor(RGB(255, 0, 0));  // 일요일
		else if(start_pos == 6) parm_dc->SetTextColor(RGB(0, 128, 0)); // 토요일
		else parm_dc->SetTextColor(RGB(255, 255, 255)); //  월요일 ~ 금요일

		if(m_year == m_toyear && m_month == m_tomonth && i+1 == m_today){  // 오늘..
			parm_dc->FillSolidRect(draw_rect, RGB(154, 168, 187));
			parm_dc->SetTextColor(RGB(190, 225, 246));
		} 

		if(m_year == m_selyear && m_month == m_selmonth && i+1 == m_selday){  // 선택한 날짜
			parm_dc->Draw3dRect(draw_rect, RGB(0, 0, 0), RGB(255, 255, 255));
		}

		parm_dc->DrawText(str, draw_rect, DT_SINGLELINE | DT_CENTER | DT_VCENTER);
	}                

	parm_dc->SelectObject(p_old_font);
	parm_dc->SetBkMode(old_mode);



}

void CCalendarDlg::OnLButtonUp(UINT nFlags, CPoint point) 
{
	CRect r, draw_rect;
	GetDlgItem(IDC_BASE_RECT)->GetWindowRect(r);  // 달력이 출력될 기준 좌표값을 얻는다.
	ScreenToClient(r);

	r.bottom -= 3;
	r.right -= 3;

	double width = r.Width() / 7.0;
	double height = r.Height() / 7.0;

	int start_pos = m_check_pos;
	int y_pos = 0;
	CRect check_rect;

	for (int i = 0; i < g_end_day_per_month[m_month-1]; start_pos++, i++){
		if(start_pos > 6){ 
			start_pos = 0; 
			y_pos++; 
		}
		check_rect.SetRect(int(r.left + width*start_pos) + 1, int(r.top + height*(y_pos+1)) + 1, 
			int(r.left + width*(start_pos+1)) + 1, int(r.top + height*(2+y_pos)) - 1);
		if(check_rect.PtInRect(point) == TRUE){
			m_selyear = m_year;
			m_selmonth = m_month;
			m_selday = i + 1;

			CString str;
			str.Format("%04d-%02d-%02d", m_selyear, m_selmonth, m_selday);
			SetDlgItemText(IDC_SELECT_DAY, str);

			break;
		}
	}

	CClientDC dc(this);
	DrawCalendar(&dc);
}

void CCalendarDlg::OnPrevMonth() 
{
	m_month--;
	if(!m_month){
		m_month = 12;
		m_year--;
	}

	CClientDC dc(this);
	DrawCalendar(&dc);
	Invalidate(TRUE) ;
}

void CCalendarDlg::OnNextMonth() 
{

	m_month++;
	if(m_month >= 13){
		m_month = 1;
		m_year++;
	}

	CClientDC dc(this);
	DrawCalendar(&dc);
	Invalidate(TRUE) ;
}

void CCalendarDlg::OnOk2() 
{

	GetDlgItemText(IDC_SELECT_DAY,m_strSelectDate) ;

	if ( m_strSelectDate == "선택날짜" ) 
	{
		AfxMessageBox("날짜를 선택하세요") ;
		return ;
	}

	CDialog::OnOK();
}


HBRUSH CCalendarDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor)
{
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	if( pWnd->GetDlgCtrlID() == IDC_CURRENT_DAY )  
	{

		pDC->SetTextColor(RGB(0, 0, 0));
		pDC->SetBkMode(TRANSPARENT);
		return (HBRUSH)GetStockObject(NULL_BRUSH);;

	}

	return hbr;
}


BOOL CCalendarDlg::OnEraseBkgnd(CDC* pDC)
{
	BOOL ret = CDialog::OnEraseBkgnd(pDC); 
	CRect r; 
	GetClientRect(r); 
	CBrush *p_old_brush = pDC->SelectObject(&m_bk_brush); 
	pDC->Rectangle(r); 
	pDC->SelectObject(p_old_brush); 
	return ret; 


	return CDialog::OnEraseBkgnd(pDC);
}
