// ViewResult.cpp : 구현 파일입니다.
//

#include "stdafx.h"
#include "KI-HLT.h"
#include "ViewResult.h"


// CViewResult

IMPLEMENT_DYNCREATE(CViewResult, CFormView)

CViewResult::CViewResult()
	: CViewMng(CViewResult::IDD)
{

}

CViewResult::~CViewResult()
{
}

void CViewResult::DoDataExchange(CDataExchange* pDX)
{
	CViewMng::DoDataExchange(pDX);

	DDX_Control(pDX, IDC_ST_HIGH_L_CD,	m_ST_HIGH_L_CD);
	DDX_Control(pDX, IDC_ST_HIGH_L_UD,	m_ST_HIGH_L_UD);
	DDX_Control(pDX, IDC_ST_HIGH_L_LR,	m_ST_HIGH_L_LR);
	DDX_Control(pDX, IDC_ST_HIGH_R_CD,	m_ST_HIGH_R_CD);
	DDX_Control(pDX, IDC_ST_HIGH_R_UD,	m_ST_HIGH_R_UD);
	DDX_Control(pDX, IDC_ST_HIGH_R_LR,	m_ST_HIGH_R_LR);

	DDX_Control(pDX, IDC_ST_LOW_L_CD,	m_ST_LOW_L_CD);
	DDX_Control(pDX, IDC_ST_LOW_L_UD,	m_ST_LOW_L_UD);
	DDX_Control(pDX, IDC_ST_LOW_L_LR,	m_ST_LOW_L_LR);
	DDX_Control(pDX, IDC_ST_LOW_R_CD,	m_ST_LOW_R_CD);
	DDX_Control(pDX, IDC_ST_LOW_R_UD,	m_ST_LOW_R_UD);
	DDX_Control(pDX, IDC_ST_LOW_R_LR,	m_ST_LOW_R_LR);


	DDX_Text(pDX, IDC_ST_HIGH_L_CD, m_strHIGH_L_CD);
	DDX_Text(pDX, IDC_ST_HIGH_L_UD, m_strHIGH_L_UD);
	DDX_Text(pDX, IDC_ST_HIGH_L_LR, m_strHIGH_L_LR);
	DDX_Text(pDX, IDC_ST_HIGH_R_CD, m_strHIGH_R_CD);
	DDX_Text(pDX, IDC_ST_HIGH_R_UD, m_strHIGH_R_UD);
	DDX_Text(pDX, IDC_ST_HIGH_R_LR, m_strHIGH_R_LR);

	DDX_Text(pDX, IDC_ST_LOW_L_CD,  m_strLOW_L_CD);
	DDX_Text(pDX, IDC_ST_LOW_L_UD,  m_strLOW_L_UD);
	DDX_Text(pDX, IDC_ST_LOW_L_LR,  m_strLOW_L_LR);
	DDX_Text(pDX, IDC_ST_LOW_R_CD,  m_strLOW_R_CD);
	DDX_Text(pDX, IDC_ST_LOW_R_UD,  m_strLOW_R_UD);
	DDX_Text(pDX, IDC_ST_LOW_R_LR,  m_strLOW_R_LR);

	DDX_Control(pDX, IDC_LIST_INFO, m_LB_INFO);
	//DDX_Control(pDX, IDC_BT_CLOSE, m_BT_CLOSE);

	DDX_Control(pDX, IDC_BT_MAIN, m_BT_CLOSE);
}

BEGIN_MESSAGE_MAP(CViewResult, CViewMng)
	ON_BN_CLICKED(IDC_BT_MAIN, &CViewResult::OnBnClickedBtMain)
	ON_WM_PAINT()
	ON_WM_CTLCOLOR()
	ON_WM_TIMER()

	ON_BN_CLICKED(IDC_BT_MAIN2, &CViewResult::OnBnClickedBtMain2)
	ON_BN_CLICKED(IDC_BT_MAIN3, &CViewResult::OnBnClickedBtMain3)
	ON_LBN_DBLCLK(IDC_LIST_INFO, &CViewResult::OnLbnDblclkListInfo)
	ON_STN_DBLCLK(IDC_ST_HIGH_L_CD, &CViewResult::OnStnDblclickStHighLCd)
END_MESSAGE_MAP()



void CViewResult::OnBnClickedBtMain()
{
	
	ma->ShowSelectedView(VIEW_MAIN) ;
}


void CViewResult::OnInitialUpdate()
{
	CViewMng::OnInitialUpdate();
	//m_strImagePath = "image\\Background\\Result.bmp" ;

	

	m_strHIGH_L_CD = "" ;

	


	m_font.CreateFont(  40, 
		13, 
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


	m_ST_HIGH_L_CD.SetFont(&m_font);
	m_ST_HIGH_L_UD.SetFont(&m_font);
	m_ST_HIGH_L_LR.SetFont(&m_font);
	m_ST_HIGH_R_CD.SetFont(&m_font);
	m_ST_HIGH_R_UD.SetFont(&m_font);
	m_ST_HIGH_R_LR.SetFont(&m_font);
	m_ST_LOW_L_CD.SetFont(&m_font);
	m_ST_LOW_L_UD.SetFont(&m_font);
	m_ST_LOW_L_LR.SetFont(&m_font);
	m_ST_LOW_R_CD.SetFont(&m_font);
	m_ST_LOW_R_UD.SetFont(&m_font);
	m_ST_LOW_R_LR.SetFont(&m_font);



	m_LB_INFO.SetFont(&m_font) ;
	UpdateData(FALSE);


}

void CViewResult::RefreshUI() 
{
	SetTimer(0, 100, NULL) ;
	
}

void CViewResult::ShowReport()
{
	//m_strImagePath = "image\\Background\\검사결과.bmp" ;
	//m_strImagePath = "image\\Background\\Result.bmp" ;

	

	m_mapHighRes.RemoveAll() ;
	m_LB_INFO.ResetContent() ;
	
	if ( ma->m_selectCarName == "-------------" || ma->m_selectCarName == "" ) return ;
	//	CString sQuery ;
	//sQuery.Format("select * from RESULT where CARNO = '%s'", pGlobal->g_selectCarName );
	//CppSQLite3Query stmt = pMain->m_DB.execQuery(sQuery);

	Ctbl_Result cResult;
	ma->m_Database.FindHLTDataFromJSNO(&cResult, ma->m_tbl_CarInfo.strJSNO, 0);
	//int nFields = stmt.numFields();	///< 필드 개수
	//int nRow = 0;					///< 레코드 개수

	//CString szText[DB_RESULT_TOTAL] ;


	BOOL bL_CD_PAN, bL_UD_PAN, bL_LR_PAN ;
	BOOL bR_CD_PAN, bR_UD_PAN, bR_LR_PAN ;

	bL_LR_PAN = bL_UD_PAN = bL_CD_PAN = TRUE   ;
	bR_LR_PAN = bR_UD_PAN = bR_CD_PAN = TRUE   ;



	m_strHIGH_L_CD = cResult.strL_CD ;
	m_strHIGH_L_UD = cResult.strL_UD ;
	m_strHIGH_L_LR = cResult.strL_LR ;
	m_strHIGH_R_CD = cResult.strR_CD ;
	m_strHIGH_R_UD = cResult.strR_UD ;
	m_strHIGH_R_LR = cResult.strR_LR ;



	if ( cResult.strL_CD_PAN == "F" || cResult.strL_CD_PAN == "NG") bL_CD_PAN = FALSE ;
	if ( cResult.strL_UD_PAN == "F" || cResult.strL_UD_PAN == "NG") bL_UD_PAN = FALSE ;
	if ( cResult.strL_LR_PAN == "F" || cResult.strL_LR_PAN == "NG") bL_LR_PAN = FALSE ;

	if ( cResult.strR_CD_PAN == "F" || cResult.strR_CD_PAN == "NG") bR_CD_PAN = FALSE ;
	if ( cResult.strR_UD_PAN == "F" || cResult.strR_UD_PAN == "NG") bR_UD_PAN = FALSE ;
	if ( cResult.strR_LR_PAN == "F" || cResult.strR_LR_PAN == "NG") bR_LR_PAN = FALSE ;

	m_mapHighRes.SetAt(IDC_ST_HIGH_L_CD, bL_CD_PAN) ;
	m_mapHighRes.SetAt(IDC_ST_HIGH_L_UD, bL_UD_PAN) ;
	m_mapHighRes.SetAt(IDC_ST_HIGH_L_LR, bL_LR_PAN) ;
	m_mapHighRes.SetAt(IDC_ST_HIGH_R_CD, bR_CD_PAN) ;
	m_mapHighRes.SetAt(IDC_ST_HIGH_R_UD, bR_UD_PAN) ;
	m_mapHighRes.SetAt(IDC_ST_HIGH_R_LR, bR_LR_PAN) ;



	UpdateData(FALSE) ;

	int nIndex = 0 ;
	CString strTemp ;

	if ( !bL_CD_PAN ) 
	{
		strTemp.Format("(좌램프) %s", REPORT_ERROR_CD ) ;
		m_LB_INFO.InsertString(nIndex++ ,  strTemp ) ;
	}

	if ( !bR_CD_PAN ) 
	{
		strTemp.Format("(우램프) %s", REPORT_ERROR_CD ) ;
		m_LB_INFO.InsertString(nIndex++ ,  strTemp ) ;
	}

	if ( !bL_UD_PAN )
	{
		if ( m_strHIGH_L_UD.Find("+") >=0 )
		{
			strTemp.Format("(좌램프) %s", REPORT_ERROR_AXIS_UP ) ;
			m_LB_INFO.InsertString(nIndex++ ,  strTemp ) ;
		}
		else	
		{
			strTemp.Format("(우램프) %s", REPORT_ERROR_AXIS_DN ) ;
			m_LB_INFO.InsertString(nIndex++ ,  REPORT_ERROR_AXIS_DN ) ;
		}
	}
	if ( !bR_UD_PAN )
	{
		if ( m_strHIGH_R_UD.Find("+") >=0 )
		{
			strTemp.Format("(좌램프) %s", REPORT_ERROR_AXIS_UP ) ;
			m_LB_INFO.InsertString(nIndex++ ,  strTemp ) ;
		}
		else	
		{
			strTemp.Format("(우램프) %s", REPORT_ERROR_AXIS_DN) ;
			m_LB_INFO.InsertString(nIndex++ ,  strTemp ) ;
		}
	}

	if ( !bL_LR_PAN )
	{
		if ( m_strHIGH_R_UD.Find("+") >=0 )
		{
			strTemp.Format("(좌램프) %s", REPORT_ERROR_AXIS_DL ) ;
			m_LB_INFO.InsertString(nIndex++ ,  strTemp ) ;
		}
		else	
		{
			strTemp.Format("(좌램프) %s", REPORT_ERROR_AXIS_DR );
			m_LB_INFO.InsertString(nIndex++ ,  strTemp ) ;
		}
	}


	if ( !bL_LR_PAN )
	{
		if ( m_strHIGH_R_UD.Find("+") >=0 )
		{
			strTemp.Format("(우램프) %s", REPORT_ERROR_AXIS_PL ) ;
			m_LB_INFO.InsertString(nIndex++ ,  strTemp ) ;
		}
		else	
		{
			strTemp.Format("(우램프) %s", REPORT_ERROR_AXIS_PR );
			m_LB_INFO.InsertString(nIndex++ ,  strTemp ) ;
		}
	}

	Invalidate(TRUE) ;
}



void CViewResult::OnPaint()
{
	CViewMng::OnPaint() ;
	CPaintDC dc(this); // device context for painting
	// TODO: 여기에 메시지 처리기 코드를 추가합니다.
	// 그리기 메시지에 대해서는 CViewMng::OnPaint()을(를) 호출하지 마십시오.
}



HBRUSH CViewResult::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor)
{
	HBRUSH hbr = CViewMng::OnCtlColor(pDC, pWnd, nCtlColor);

	if( pWnd->GetDlgCtrlID() == IDC_ST_HIGH_L_CD || 
		pWnd->GetDlgCtrlID() == IDC_ST_HIGH_L_UD || 
		pWnd->GetDlgCtrlID() == IDC_ST_HIGH_L_LR || 
		pWnd->GetDlgCtrlID() == IDC_ST_HIGH_R_CD || 
		pWnd->GetDlgCtrlID() == IDC_ST_HIGH_R_UD || 
		pWnd->GetDlgCtrlID() == IDC_ST_HIGH_R_LR || 
		pWnd->GetDlgCtrlID() == IDC_ST_LOW_L_CD || 
		pWnd->GetDlgCtrlID() == IDC_ST_LOW_L_UD || 
		pWnd->GetDlgCtrlID() == IDC_ST_LOW_L_LR || 
		pWnd->GetDlgCtrlID() == IDC_ST_LOW_R_CD || 
		pWnd->GetDlgCtrlID() == IDC_ST_LOW_R_UD || 
		pWnd->GetDlgCtrlID() ==	IDC_ST_LOW_R_LR )

	{
		COLORREF crColor = GetResColor(pWnd->GetDlgCtrlID()) ;
		pDC->SetTextColor(crColor);
		pDC->SetBkMode(TRANSPARENT);
		return (HBRUSH)GetStockObject(NULL_BRUSH);;

	}

	return hbr;
}

COLORREF CViewResult::GetResColor(UINT nCtlColor)
{
	COLORREF crRes = RGB(0,0,0) ;
	BOOL bRES ;
	m_mapHighRes.Lookup(nCtlColor, bRES) ;

	if (!bRES)	crRes = RED ;

	return crRes ;


	// 	switch(nCtlColor )
	// 	{
	// 		case			IDC_ST_HIGH_L_CD :
	// 			{
	// 
	// 			}
	// 		case			IDC_ST_HIGH_L_UD:
	// 		case			IDC_ST_HIGH_L_LR:
	// 		case			IDC_ST_HIGH_R_CD:
	// 		case			IDC_ST_HIGH_R_UD:
	// 		case			IDC_ST_HIGH_R_LR:
	// 		case			IDC_ST_LOW_L_CD :
	// 		case			IDC_ST_LOW_L_UD :
	// 		case			IDC_ST_LOW_L_LR :
	// 		case			IDC_ST_LOW_R_CD :
	// 		case			IDC_ST_LOW_R_UD :
	// 		case			IDC_ST_LOW_R_LR :
	// 		default:
	// 			{
	// 
	// 			}

	//	}
	return crRes ;
}


void CViewResult::OnBnClickedBtMain2()
{
	ma->ShowSelectedView(VIEW_MAIN) ;

}

void CViewResult::OnTimer(UINT_PTR nIDEvent)
{
	if ( nIDEvent == 0)
	{
		//ShowReport() ;
		KillTimer(0) ;
		Invalidate(TRUE) ;
	}
}


void CViewResult::OnBnClickedBtMain3()
{
	OnPaint() ;
}

#include "DlgManual.h"
void CViewResult::OnLbnDblclkListInfo()
{

}


void CViewResult::OnStnDblclickStHighLCd()
{
	CDlgManual dlg ;

	dlg.DoModal() ;
}
