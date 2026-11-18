// ViewFind.cpp : 구현 파일입니다.
//

#include "stdafx.h"
#include "KI-HLT.h"
#include "ViewFind.h"
#include "InputCarDlg.h"


#include "CalendarDlg.h"

IMPLEMENT_DYNAMIC(CViewFind, CFormView)

CViewFind::CViewFind(CWnd* pParent /*=NULL*/)
	: CViewMng(CViewFind::IDD, pParent)
{

}

CViewFind::~CViewFind()
{
}

void CViewFind::DoDataExchange(CDataExchange* pDX)
{
	CViewMng::DoDataExchange(pDX);

	DDX_Control(pDX, IDC_LIST1, m_resList);
	DDX_Control(pDX, IDC_ST_LIST_FIND, m_PB_LIST_FIND);
	DDX_Control(pDX, IDC_BT_FIND, m_BT_FIND);
	DDX_Control(pDX, IDC_BT_TODAY, m_BT_TODAY);
	DDX_Control(pDX, IDC_BT_INPUT, m_BT_INPUT);
	DDX_Control(pDX, IDC_BT_OK, m_BT_OK);
	DDX_Control(pDX, IDC_ST_CARNO, m_ST_CARNO);

	DDX_Control(pDX, IDC_BT_DELETE, m_BT_DELETE);

	DDX_Control(pDX, IDC_DATE_START, m_ST_DATE_START);
	DDX_Control(pDX, IDC_DATE_END, m_ST_DATE_END);
	DDX_Control(pDX, IDC_BT_RESEND, m_BT_RESEND);

}


BEGIN_MESSAGE_MAP(CViewFind, CViewMng)
	ON_BN_CLICKED(IDC_BT_MAIN, &CViewFind::OnBnClickedBtMain)
	ON_WM_PAINT()
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_OK, &CViewFind::OnBnClickedBtOk)
	ON_BN_CLICKED(IDC_BT_TODAY, &CViewFind::OnBnClickedBtToday)
	ON_BN_CLICKED(IDC_BT_FIND, &CViewFind::OnBnClickedBtFind)
	ON_BN_CLICKED(IDC_BT_INPUT, &CViewFind::OnBnClickedBtInput)
	ON_BN_CLICKED(IDC_BT_DELETE, &CViewFind::OnBnClickedBtDelete)
	ON_BN_CLICKED(IDC_BT_RESEND, &CViewFind::OnBnClickedBtResend)
	ON_STN_DBLCLK(IDC_DATE_START, &CViewFind::OnStnDblclickDateStart)
	ON_STN_DBLCLK(IDC_DATE_END, &CViewFind::OnStnDblclickDateEnd)
	ON_STN_DBLCLK(IDC_ST_CARNO, &CViewFind::OnStnDblclickStCarno)
END_MESSAGE_MAP()


// CViewFind 메시지 처리기입니다.


void CViewFind::OnBnClickedBtMain()
{

	ma->ShowSelectedView(VIEW_MAIN) ;
}


void CViewFind::OnPaint()
{
	CViewMng::OnPaint() ;
	CPaintDC dc(this); // device context for painting
	// TODO: 여기에 메시지 처리기 코드를 추가합니다.
	// 그리기 메시지에 대해서는 CViewMng::OnPaint()을(를) 호출하지 마십시오.
}


void CViewFind::OnInitialUpdate()
{
	CViewMng::OnInitialUpdate();

	//m_strImagePath = "image\\background\\Find.bmp" ;


	
	m_resList.SetExtendedStyle(LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT);
	CRect rect;
	m_resList.GetClientRect(rect);
	m_resList.InsertColumn(0,  _T(""), LVCFMT_CENTER, 0);
	m_resList.InsertColumn(1,  _T("번호"), LVCFMT_CENTER, 100);
	m_resList.InsertColumn(2,  _T("접수번호"), LVCFMT_CENTER, 350);
	m_resList.InsertColumn(3,  _T("차량번호"), LVCFMT_CENTER, 250);
	m_resList.InsertColumn(4,  _T("등식"), LVCFMT_CENTER,  100);
	m_resList.InsertColumn(5,  _T("종류"), LVCFMT_CENTER,  100);
	m_resList.InsertColumn(6,  _T("좌-광도"), LVCFMT_CENTER,  150);
	m_resList.InsertColumn(7,  _T("좌-상하"), LVCFMT_CENTER,  150);
	m_resList.InsertColumn(8,  _T("좌-좌우"), LVCFMT_CENTER,  150);
	m_resList.InsertColumn(9,  _T("우-광도"), LVCFMT_CENTER,  150);
	m_resList.InsertColumn(10, _T("우-상하"), LVCFMT_CENTER,  150);
	m_resList.InsertColumn(11, _T("우-좌우"), LVCFMT_CENTER,  150);

	m_resList.InsertColumn(12, _T("좌-광도판정"), LVCFMT_CENTER,  200);
	m_resList.InsertColumn(13, _T("좌-상하판정"), LVCFMT_CENTER,  200);
	m_resList.InsertColumn(14, _T("좌-좌우판정"), LVCFMT_CENTER,  200);
	m_resList.InsertColumn(15, _T("좌-광도판정"), LVCFMT_CENTER,  200);
	m_resList.InsertColumn(16, _T("좌-상하판정"), LVCFMT_CENTER,  200);
	m_resList.InsertColumn(17, _T("좌-좌우판정"), LVCFMT_CENTER,  200);

	m_resList.InsertColumn(18, _T("전체판정"), LVCFMT_CENTER,  150);
	m_resList.InsertColumn(19, _T("전송유무"), LVCFMT_CENTER,  150);
	m_resList.InsertColumn(20, _T("날짜"), LVCFMT_CENTER,  300);



	HFONT hNewFont;     
	hNewFont=CreateFont( 30,0,0,0,0,0,0,0,HANGEUL_CHARSET,3,2,1,    
		VARIABLE_PITCH | FF_MODERN,"견고딕"); 
	m_resList.SendMessage( WM_SETFONT, (WPARAM)hNewFont, (LPARAM)TRUE);


	CImageList image;
	image.Create(1, 78, ILC_COLORDDB, 1, 0); //높이 조절은 두번째 파라미터 값을 조절
	m_resList.SetImageList(&image, LVSIL_SMALL); 


	m_font1.CreateFont( 40, // nHeight 
		0, // nWidth 
		0, // nEscapement 
		0, // nOrientation 
		1, // nWeight 
		0, // bItalic 
		0, // bUnderline 
		0, // cStrikeOut 
		0, // nCharSet 
		OUT_DEFAULT_PRECIS, // nOutPrecision 
		0,                              // nClipPrecision 
		DEFAULT_QUALITY,       // nQuality
		DEFAULT_PITCH | FF_DONTCARE,  // nPitchAndFamily 
		"견고딕" ); // lpszFacename 

	CTime timetime;
	timetime = CTime::GetCurrentTime() ;
	m_strSelectDate.Format("%04d-%02d-%02d", timetime.GetYear(), timetime.GetMonth(), timetime.GetDay()) ;



	m_ST_CARNO.SetFont(&m_font1, TRUE) ;
	m_ST_DATE_START.SetFont(&m_font1, TRUE) ;
	m_ST_DATE_END.SetFont(&m_font1, TRUE) ;

	m_ST_DATE_START.SetWindowTextA(m_strSelectDate) ;
	m_ST_DATE_END.SetWindowTextA(m_strSelectDate) ;

	TodayFind();
}

void CViewFind::TodayFind()
{
	
	CTime timetime;
	timetime = CTime::GetCurrentTime() ;
	m_strSelectDate.Format("%04d-%02d-%02d", timetime.GetYear(), timetime.GetMonth(), timetime.GetDay()) ;

	CString strDBAll ;
	strDBAll.Format("select * from RESULT where date like '%s'", m_strSelectDate);


	CArray<Ctbl_Result, Ctbl_Result&> DataArr;

	ma->m_Database.FindHLTDataToday(&DataArr, 0);

	CString strYear, strMonth, strDay ;
	strYear.Format("%d년",timetime.GetYear());
	strMonth.Format("%d월",timetime.GetMonth());
	strDay.Format("%d일",timetime.GetDay()) ;

	
	UpdateListData(&DataArr) ;
}


void CViewFind::OnBnClickedBtOk()
{
	ma->ShowSelectedView(VIEW_MAIN) ;
}


void CViewFind::UpdateListData(CArray<Ctbl_Result, Ctbl_Result&> *pDataArr)
{
	m_resList.DeleteAllItems();
	

	for ( int ni = 0 ; ni < pDataArr->GetCount() ; ni++)
	{
		Ctbl_Result cData;

		cData = pDataArr->GetAt(ni);

		CString strData;
		strData="";
		m_resList.InsertItem(ni, strData);
		strData.Format("%d", ni+1);		m_resList.SetItem(ni, 1, LVIF_TEXT, strData, 0,0,0,0);

		strData = cData.strJSNO;		m_resList.SetItem(ni, 2, LVIF_TEXT, strData, 0,0,0,0);
		strData = cData.strC_NO;		m_resList.SetItem(ni, 3, LVIF_TEXT, strData, 0,0,0,0);
		strData = cData.strKIND;		m_resList.SetItem(ni, 4, LVIF_TEXT, strData, 0,0,0,0);
		strData = cData.strTYPE;		m_resList.SetItem(ni, 5, LVIF_TEXT, strData, 0,0,0,0);
		strData = cData.strL_CD;		m_resList.SetItem(ni, 6, LVIF_TEXT, strData, 0,0,0,0);
		strData = cData.strL_UD;		m_resList.SetItem(ni, 7, LVIF_TEXT, strData, 0,0,0,0);
		strData = cData.strL_LR;		m_resList.SetItem(ni, 8, LVIF_TEXT, strData, 0,0,0,0);
		strData = cData.strR_CD;		m_resList.SetItem(ni, 9, LVIF_TEXT, strData, 0,0,0,0);
		strData = cData.strR_UD;		m_resList.SetItem(ni, 10, LVIF_TEXT, strData, 0,0,0,0);
		strData = cData.strR_LR;		m_resList.SetItem(ni, 11, LVIF_TEXT, strData, 0,0,0,0);

		strData = cData.strL_CD_PAN;		m_resList.SetItem(ni, 12, LVIF_TEXT, strData, 0,0,0,0);
		strData = cData.strL_UD_PAN;		m_resList.SetItem(ni, 13, LVIF_TEXT, strData, 0,0,0,0);
		strData = cData.strL_LR_PAN;		m_resList.SetItem(ni, 14, LVIF_TEXT, strData, 0,0,0,0);
		strData = cData.strR_CD_PAN;		m_resList.SetItem(ni, 15, LVIF_TEXT, strData, 0,0,0,0);
		strData = cData.strR_UD_PAN;		m_resList.SetItem(ni, 16, LVIF_TEXT, strData, 0,0,0,0);
		strData = cData.strR_LR_PAN;		m_resList.SetItem(ni, 17, LVIF_TEXT, strData, 0,0,0,0);

		strData = cData.strTOTALPAN;			m_resList.SetItem(ni, 17, LVIF_TEXT, strData, 0,0,0,0);




		//strData = cData.strDate;		m_resList.SetItem(ni, 18, LVIF_TEXT, strData, 0,0,0,0);
	}


}



void CViewFind::OnBnClickedBtToday()
{
	TodayFind();
}



HBRUSH CViewFind::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor)
{
	HBRUSH hbr = CViewMng::OnCtlColor(pDC, pWnd, nCtlColor);

	if( pWnd->GetDlgCtrlID() == IDC_ST_CARNO || 
		pWnd->GetDlgCtrlID() == IDC_DATE_START || pWnd->GetDlgCtrlID() == IDC_DATE_END)  
	{

		pDC->SetTextColor(RGB(255, 255, 255));
		pDC->SetBkMode(TRANSPARENT);
		return (HBRUSH)GetStockObject(NULL_BRUSH);;

	}

	return hbr;
}


void CViewFind::OnBnClickedBtFind()
{
	
	CArray<Ctbl_Result, Ctbl_Result&> DataArr;
	Ctbl_Result cData;

	CString strTableName;
	strTableName = "tbl_HLTHigh";

	CString strStart, strEnd;
	m_ST_DATE_START.GetWindowTextA(strStart) ;
	m_ST_DATE_END.GetWindowTextA(strEnd) ;
	strStart.Replace("-","") ;
	strEnd.Replace("-", "") ;


	ma->m_Database.FindHLTDataDate(&DataArr, 0, strStart, strEnd) ;




	UpdateListData(&DataArr) ;

}


void CViewFind::OnBnClickedBtInput()
{
	CString strTemp ;
	m_ST_CARNO.GetWindowTextA(strTemp) ;
	CArray<Ctbl_Result, Ctbl_Result&> DataArr;
	Ctbl_Result cData;
	

	ma->m_Database.FindHLTData(&cData, strTemp, 0);

	if ( cData.strC_NO != "" )
	{
		DataArr.Add(cData);
		UpdateListData(&DataArr);
	}
	else
		AfxMessageBox("조회 데이터가 없습니다.");

}


void CViewFind::OnBnClickedBtDelete()
{
	if ( IDYES== AfxMessageBox(_T("삭제 하시겠습니까?"), MB_YESNO|MB_ICONSTOP) )
	{

		CString sQuery;

		int nSelectedItem = m_resList.GetNextItem( -1, LVNI_SELECTED );
		CString strKey = m_resList.GetItemText(nSelectedItem, 2);
		
		ma->m_Database.DeleteDBItem("tbl_HLTHigh", "JSNO", strKey);
		ma->m_Database.DeleteDBItem("tbl_CarInfo", "JSNO", strKey);

	}

}


void CViewFind::OnBnClickedBtResend()
{
	int nSelectedItem = m_resList.GetNextItem( -1, LVNI_SELECTED );
	if ( nSelectedItem == -1 )
	{
		AfxMessageBox("선택차량이 없습니다.") ;
		return ;
	}
	CString strKey = m_resList.GetItemText(nSelectedItem, 2);

	Ctbl_Result cResult;
	BOOL bRes = ma->m_Database.FindHLTData(&cResult, strKey, 0);

	if (bRes)
	{
		ma->SendResData(cResult.strJSNO, cResult.strC_NO, 
			cResult.strL_UD, cResult.strL_LR, cResult.strL_CD,
			cResult.strR_UD, cResult.strR_LR, cResult.strR_CD,
			cResult.strKIND) ;
	}

}


void CViewFind::OnStnDblclickDateStart()
{
	CCalendarDlg	 dlg;
	if ( IDOK == dlg.DoModal() )
	{
		m_ST_DATE_START.SetWindowTextA(dlg.m_strSelectDate) ;	

	}

	Invalidate(TRUE) ;
}


void CViewFind::OnStnDblclickDateEnd()
{
	CCalendarDlg	 dlg;
	if ( IDOK == dlg.DoModal() )
	{
		m_ST_DATE_END.SetWindowTextA(dlg.m_strSelectDate) ;	

	}
	Invalidate(TRUE) ;
}


void CViewFind::OnStnDblclickStCarno()
{
	CInputCarDlg dlg;
	int nRes = dlg.DoModal() ;
	CString sQuary;
	if ( nRes == IDOK )
	{
		sQuary.Format("select * from RESULT where CARNO LIKE '%%%s%%'", dlg.m_strCarNum);
		m_ST_CARNO.SetWindowTextA(dlg.m_strCarNum) ;
		Invalidate(TRUE) ;
	}
}
