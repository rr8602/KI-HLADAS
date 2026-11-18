// ViewInit.cpp : 구현 파일입니다.
//

#include "stdafx.h"
#include "KI-HLT.h"
#include "ViewInit.h"


// CViewInit

IMPLEMENT_DYNCREATE(CViewInit, CFormView)

CViewInit::CViewInit()
	: CViewMng(CViewInit::IDD)
{

}

CViewInit::~CViewInit()
{
}

void CViewInit::DoDataExchange(CDataExchange* pDX)
{
	CViewMng::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_BT_SEND, m_BT_SEND);
	
	DDX_Control(pDX, IDC_BT_SKIP, m_BT_SKIP);
}

BEGIN_MESSAGE_MAP(CViewInit, CViewMng)
	ON_BN_CLICKED(IDC_BT_SKIP, &CViewInit::OnBnClickedBtSkip)
	ON_BN_CLICKED(IDC_BT_SEND, &CViewInit::OnBnClickedBtSend)
	//ON_WM_PAINT()
	ON_WM_PAINT()
	ON_BN_CLICKED(IDC_BT_SEND00, &CViewInit::OnBnClickedBtSend00)
	ON_BN_CLICKED(IDC_BT_SEND01, &CViewInit::OnBnClickedBtSend01)
	ON_BN_CLICKED(IDC_BT_SEND02, &CViewInit::OnBnClickedBtSend02)
	ON_BN_CLICKED(IDC_BT_SEND03, &CViewInit::OnBnClickedBtSend03)
	ON_WM_ERASEBKGND()

END_MESSAGE_MAP()
void CViewInit::OnBnClickedBtSkip()
{
	ma->ShowSelectedView(VIEW_MAIN) ;

	//ma->SetTimer(2, 5000, NULL) ;

	//ma->m_TcpServer.RecvData("<ABS/111><BBB/222/333><CCC/444/555>") ;

}

void CViewInit::TestTest(BYTE* pData, int nLength) 
{
	CString strTemp ;
// 	CString strTemp = "HC010S02/D0482019052000011/01
	strTemp.Format("%s", pData) ;
	AfxMessageBox(strTemp) ;
}

void CViewInit::OnBnClickedBtSend()
{
	ma->ReceiveBoardData("<K1000000000000000>") ;
	

	//Good(10) ;
// 	double fCm = 10 ;
// 	double fDeg = fCm * 3.4482 ;
// 	int nDeg  = (int)(fDeg / N60) ;
// 	int nMin  = (int)fDeg & N60 ;
// 	int nMax = 0  ;
// 
// 	
// 	ma->GetLowStdValue(1001, nMin, nMax) ;
// 		Temp_Deg = Abs(Temp \ N60)
// 		Temp_Min = Abs(Temp Mod N60)
	

	//CString strTemp  = "오징어" ;
	//TestTest((BYTE*)strTemp.GetBuffer(), strTemp.GetLength()) ;
//	CMainFrame *pMain = GETMAINWND ;//무6385//////////	//////////////////////////////////////";
// 	pMain->m_TcpClient.RecvData(strTemp) ;
// 	Ctbl_Result cResult;
// 	BOOL bRes = pMain->m_Database.FindHLTData(&cResult, "01무6385", "tbl_HLTHigh");
// 
// 
// 	if (bRes)
// 	{
// 		pMain->SendResData(cResult.strJSNO, cResult.strC_NO, 
// 			cResult.strL_UD, cResult.strL_LR, cResult.strL_CD,
// 			cResult.strR_UD, cResult.strR_LR, cResult.strR_CD,
// 			cResult.strKIND) ;
// 	}


// 	CString strTemp ;
// 	CString str1 ="h2";
// 	strTemp.Format("%4s", str1) ;
// 	CString FormatA[14];
// 	CString Str ;
// 	//Str  = "  H1ML0000000000000000000F00000000000000000000000000000000000000";
// 	//Str  = "  H1NL001900F2-192T2+612FF00000000000000000000000000000000000000";
// //				H1ER0000000000000000000T001900F2-192T2+612F002200F2-318F2+612F
// 	            
// 				 
// 	CString strKind = "H2" ;
// 	CString strState = "M";
// 	CString strLEFT = "L" ;
// 	
// 
// 	CString strL_Lux = "001900";
// 	CString strL_LuxPan = "F" ;
// 	CString strL_UD = "-192" ;
// 	CString strL_UDPan = "F" ;
// 	CString strL_LR = "+612" ;
// 	CString strL_LRPan = "F" ;
// 
// 
// 	CString strR_Lux = "002200";
// 	CString strR_LuxPan = "F" ;
// 	CString strR_UD = "-311" ;
// 	CString strR_UDPan = "F" ;
// 	CString strR_LR = "+612" ;
// 	CString strR_LRPan = "F" ;
// 
// 
// 
// 	//pMain->m_SerialComm.SendMoveString(strKind, strLEFT) ;
// 
// 	//pMain->m_SerialComm.SendMeasureString(strKind, strLEFT, strL_Lux, strL_LuxPan, strL_UD, strL_UDPan, strL_LR, strL_LRPan ) ;
// 
// 	ma->m_SerialComm.SendEndString(strKind,"R",strL_Lux, strL_LuxPan, strL_UD, strL_UDPan, strL_LR, strL_LRPan, 
// 												  strR_Lux, strR_LuxPan, strR_UD, strR_UDPan, strR_LR, strR_LRPan ) ;
// 
// 	
// 	//TRACE("") ;
	
	return ;

}






/*

// 	FormatA[N01] = Str.Mid( N01, N01)  ;// 'STX
// 	FormatA[N02] = Str.Mid( N02, N02)  ;// 'H1:2등식, H2:4등식, H3:하향등
// 	FormatA[N03] = Str.Mid( N04, N01)  ;// '동작 상태
// 	FormatA[N04] = Str.Mid( N05, N01)  ;// '좌/우
// 									   ;//
// 	FormatA[N05] = Str.Mid( N06, N06)  ;// '광도
// 	FormatA[N06] = Str.Mid( N12, N01)  ;// '광도 판정
// 									   ;//
// 	//'Mid(Str, N13, N01)   '단위		// ;
// 	FormatA[N07] = Str.Mid( N14, N04)  ;// '상하
// 	FormatA[N08] = Str.Mid( N18, N01)  ;// '광축 상하 판정
// 									   ;//
// 	//'Mid(Str, N19, N01)   '단위		// ;
// 	FormatA[N09] = Str.Mid( N20, N04)  ;// '좌우
// 	FormatA[N10] = Str.Mid( N24, N01)  ;// '광축 좌우 판정
// 									   ;//
// 	FormatA[N11] = Str.Mid( N25, N01)  ;// '측정 완료
// 									   ;//
// 	FormatA[N12] = Str.Mid( N26, N38)  ;// '최종 데이터
// 	FormatA[N13] = Str.Mid( N64, N01)  ;// 'ETX
// 
// 	TRACE("") ;


//H1NL001900F2-192T2+612FF00000000000000000000000000000000000000
//H1EL0000000000000000000T001900F2-192T2+612F000000F00000F00000F
//H1ML0000000000000000000F00000000000000000000000000000000000000
//H1ML0000000000000000000F00000000000000000000000000000000000000
//H1ML0000000000000000000F00000000000000000000000000000000000000


'          1               2            3         4         5         6         7
'1234 567890 1 2 3456 7 8 9012 3 4 5678901234567890123456789012345678901234567890
 H1NL 002500 F 2 -190 T 2 +612 F F 00000000000000000000000000000000000000
 H1NL002000F 2 -211T2 + 5 99FF 0 0 000000000000000000000000000000000000
 H1NL001900F 2 -185T2 + 6 12FF 0 0 000000000000000000000000000000000000
 H1NL002000F 2 -204T2 + 6 12FF 0 0 000000000000000000000000000000000000
 H1NL001900F 2 -190T2 + 6 12FF 0 0 000000000000000000000000000000000000
 H1NL002000F 2 -220T2 + 6 12FF 0 0 000000000000000000000000000000000000
 H1NL001900F 2 -211T2 + 6 12FF 0 0 000000000000000000000000000000000000
 H1NL001900F 2 -192T2 + 6 12FF 0 0 000000000000000000000000000000000000
 H1EL0000000 0 000000 0 0 000T 0 0 1900F2-192T2+612F000000F00000F00000F
 H1EL0000000 0 000000 0 0 000T 0 0 1900F2-192T2+612F000000F00000F00000F
 H1EL0000000 0 000000 0 0 000T 0 0 1900F2-192T2+612F000000F00000F00000F
 H1EL0000000 0 000000 0 0 000T 0 0 1900F2-192T2+612F000000F00000F00000F
 H1EL0000000 0 000000 0 0 000T 0 0 1900F2-192T2+612F000000F00000F00000F
 H1EL0000000 0 000000 0 0 000T 0 0 1900F2-192T2+612F000000F00000F00000F
 H1EL0000000 0 000000 0 0 000T 0 0 1900F2-192T2+612F000000F00000F00000F
 H1EL0000000 0 000000 0 0 000T 0 0 1900F2-192T2+612F000000F00000F00000F
 H1EL0000000 0 000000 0 0 000T 0 0 1900F2-192T2+612F000000F00000F00000F
 H1EL0000000 0 000000 0 0 000T 0 0 1900F2-192T2+612F000000F00000F00000F
 H1EL0000000 0 000000 0 0 000T 0 0 1900F2-192T2+612F000000F00000F00000F
 H1EL0000000 0 000000 0 0 000T 0 0 1900F2-192T2+612F000000F00000F00000F
 H1EL0000000 0 000000 0 0 000T 0 0 1900F2-192T2+612F000000F00000F00000F
 H1MR0000000 0 000000 0 0 000F 0 0 1900F2-192T2+612F0000000000000000000
 H1MR0000000 0 000000 0 0 000F 0 0 1900F2-192T2+612F0000000000000000000
 H1NR001800F 2 -302F2 + 6 12FF 0 0 1900F2-192T2+612F0000000000000000000
 H1NR002000F 2 -318F2 + 5 49FF 0 0 1900F2-192T2+612F0000000000000000000
 H1NR002100F 2 -323F2 + 6 01FF 0 0 1900F2-192T2+612F0000000000000000000
 H1NR002200F 2 -318F2 + 6 12FF 0 0 1900F2-192T2+612F0000000000000000000
 H1ER0000000 0 000000 0 0 000T 0 0 1900F2-192T2+612F002200F2-318F2+612F
 H1ER0000000 0 000000 0 0 000T 0 0 1900F2-192T2+612F002200F2-318F2+612F
 H1ER0000000 0 000000 0 0 000T 0 0 1900F2-192T2+612F002200F2-318F2+612F
 
 */
// 
// void CViewInit::OnPaint()
// {
// 	CPaintDC dc(this); // device context for painting
// 	m_BGI.Destroy() ;
// 	m_BGI.Load(m_strImagePath) ;
// 
// 	if ( m_resizeY <= 0 || m_resizeX <= 0 )
// 	{
// 		m_resizeX = m_BGI.GetWidth() ;
// 		m_resizeY = m_BGI.GetHeight() ;
// 		m_VerticalCent = 0 ;
// 	}
// 
// 	if ( m_BGI == NULL) 
// 	{
// 		AfxMessageBox("Error") ;
// 	}
// 	::SetStretchBltMode(dc.m_hDC, COLORONCOLOR) ;
// 	m_BGI.StretchBlt(dc.m_hDC, 0, m_VerticalCent, m_resizeX, m_resizeY, SRCCOPY) ;
// 
// 	
// }	


void CViewInit::OnInitialUpdate()
{
	CViewMng::OnInitialUpdate();
	//CString strPath = ma->m_strProgramPath  + "\\intro.swf";
	
// 	m_flash.Stop() ;
// 	m_flash.put_Movie(strPath);
// 	m_flash.put_Loop(TRUE);
// 	m_flash.Play();

	//m_BT_SKIP.LoadBitmaps(IDB_INIT_SKIP1, IDB_INIT_SKIP2);
	//m_BT_SKIP.SizeToContent() ;


	m_logo_bitmap.Detach() ;
	m_logo_bitmap.LoadBitmap(IDB_INIT); 
	m_bk_brush.Detach() ;
	m_bk_brush.CreatePatternBrush(&m_logo_bitmap);  
	m_font.DeleteObject() ;

	m_font.CreateFont(  40, 
		0, 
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

	
	m_BT_SKIP.SetFont(&m_font) ;

		SetWindowTextA("KI-HLT") ;
	ma->SetWindowTextA("KI-HLT") ;
}

void CViewInit::OnPaint()
{
	//CViewMng::OnPaint() ;
	CPaintDC dc(this); 
	
}



void CViewInit::OnBnClickedBtSend00()
{
	double dCM = 10 ;

	double dDeg = ma->CMToDegree(dCM) ;

	int nD, nM ;
	ma->DegreeToDegMin(dDeg, nD, nM) ;
	TRACE("") ;
}


void CViewInit::OnBnClickedBtSend01()
{
	
}


void CViewInit::OnBnClickedBtSend02()
{
	
}


void CViewInit::OnBnClickedBtSend03()
{
	
}

BOOL CViewInit::OnEraseBkgnd(CDC* pDC)
{
	BOOL ret = CFormView::OnEraseBkgnd(pDC); 
	CRect r; 
	GetClientRect(r); 
	CBrush *p_old_brush = pDC->SelectObject(&m_bk_brush); 
	pDC->Rectangle(r); 
	pDC->SelectObject(p_old_brush); 
	return ret; 
	//return ret; 

	return CFormView::OnEraseBkgnd(pDC);
}

