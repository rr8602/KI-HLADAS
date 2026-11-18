// InputCarDlg.cpp : 구현 파일입니다.
//

#include "stdafx.h"

//#include "KI-HLT1000IT.h"
#include "InputCarDlg.h"
#include "afxdialogex.h"


// CInputCarDlg 대화 상자입니다.

IMPLEMENT_DYNAMIC(CInputCarDlg, CDialogEx)

	CInputCarDlg::CInputCarDlg(CWnd* pParent /*=NULL*/)
	: CDialogEx(CInputCarDlg::IDD, pParent)
	, m_strCarNum(_T(""))
{
	m_DlgType = 0  ;
}

CInputCarDlg::~CInputCarDlg()
{
}

void CInputCarDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialogEx::DoDataExchange(pDX);
	DDX_Text(pDX, IDC_ST_CARNO, m_strCarNum) ;

	DDX_Control(pDX, IDOK, m_BT_OK);
	DDX_Control(pDX, IDC_CANCLE, m_bt_End);


	DDX_Control(pDX, IDC_BT_1, m_btNUM[1]);
	DDX_Control(pDX, IDC_BT_2, m_btNUM[2]);
	DDX_Control(pDX, IDC_BT_3, m_btNUM[3]);
	DDX_Control(pDX, IDC_BT_4, m_btNUM[4]);
	DDX_Control(pDX, IDC_BT_5, m_btNUM[5]);
	DDX_Control(pDX, IDC_BT_6, m_btNUM[6]);
	DDX_Control(pDX, IDC_BT_7, m_btNUM[7]);
	DDX_Control(pDX, IDC_BT_8, m_btNUM[8]);
	DDX_Control(pDX, IDC_BT_9, m_btNUM[9]);
	DDX_Control(pDX, IDC_BT_0, m_btNUM[0]);


	DDX_Control(pDX, IDC_ST_CARNO, m_ST_CARNO);

	DDX_Control(pDX, IDC_BT_DOT, m_BT_DOT);

	DDX_Control(pDX, IDC_BT_BACK, m_BT_BACK);
}


BEGIN_MESSAGE_MAP(CInputCarDlg, CDialogEx)
	ON_BN_CLICKED(IDOK, &CInputCarDlg::OnBnClickedOk)
	ON_BN_CLICKED(IDC_BT_1, &CInputCarDlg::OnBnClickedBt1)
	ON_BN_CLICKED(IDC_BT_2, &CInputCarDlg::OnBnClickedBt2)
	ON_BN_CLICKED(IDC_BT_3, &CInputCarDlg::OnBnClickedBt3)
	ON_BN_CLICKED(IDC_BT_4, &CInputCarDlg::OnBnClickedBt4)
	ON_BN_CLICKED(IDC_BT_5, &CInputCarDlg::OnBnClickedBt5)
	ON_BN_CLICKED(IDC_BT_6, &CInputCarDlg::OnBnClickedBt6)
	ON_BN_CLICKED(IDC_BT_7, &CInputCarDlg::OnBnClickedBt7)
	ON_BN_CLICKED(IDC_BT_8, &CInputCarDlg::OnBnClickedBt8)
	ON_BN_CLICKED(IDC_BT_9, &CInputCarDlg::OnBnClickedBt9)
	ON_BN_CLICKED(IDC_BT_0, &CInputCarDlg::OnBnClickedBt0)
	ON_BN_CLICKED(IDC_BT_BACK, &CInputCarDlg::OnBnClickedBtBack)
	ON_BN_CLICKED(IDC_CANCLE, &CInputCarDlg::OnBnClickedCancle)

	

	ON_WM_CTLCOLOR()

	ON_BN_CLICKED(IDC_BT_DOT, &CInputCarDlg::OnBnClickedBtDot)
	ON_WM_PAINT()
END_MESSAGE_MAP()


BOOL CInputCarDlg::OnInitDialog()
{
	CDialogEx::OnInitDialog();
	SetWindowTextA("입력란") ;
	m_strImagePath = "image\\Number.bmp" ;
	

	m_font.CreateFont( 50, // nHeight 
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

	m_ST_CARNO.SetFont(&m_font, TRUE) ;

	for(int ni= 0  ; ni < 10 ; ni++)
	{
		m_btNUM[ni].mf_setUseFont(TRUE) ;
		m_btNUM[ni].mf_setTextFont(40, "굴림") ;
	}
	
	m_BT_OK.mf_setUseFont(TRUE) ;
	m_bt_End.mf_setUseFont(TRUE) ;
	m_BT_DOT.mf_setUseFont(TRUE) ;
	m_BT_BACK.mf_setUseFont(TRUE) ;

	m_BT_OK.mf_setTextFont(40, "굴림") ;
	m_bt_End.mf_setTextFont(40, "굴림") ;
	m_BT_DOT.mf_setTextFont(40, "굴림") ;
	m_BT_BACK.mf_setTextFont(40, "굴림") ;


	UpdateData(FALSE) ;
	return TRUE;  // return TRUE unless you set the focus to a control
	// 예외: OCX 속성 페이지는 FALSE를 반환해야 합니다.
}




void CInputCarDlg::OnBnClickedOk()
{
	UpdateData(TRUE) ;

	UpdateData(FALSE) ;
	CDialogEx::OnOK();
}


void CInputCarDlg::OnBnClickedBt1()
{

	//m_strCarNum += "1" ;
	//UpdateData(FALSE) ;
	
// 	CRect Rect ;
// 	m_ST_CARNO.GetWindowRect(&Rect);
// 	ScreenToClient(&Rect);
// 	InvalidateRect(Rect);
// 	CString strTemp , strTotal ;
// 	m_ST_CARNO.GetWindowTextA(strTemp) ;
// 	strTotal = strTemp + "1" ;
// 	m_ST_CARNO.SetWindowTextA(strTotal) ;

	RefreshText(&m_ST_CARNO, "1") ;
	//Invalidate(FALSE) ;
}

void CInputCarDlg::RefreshText(CStatic *pStatic, CString strText)
{
	ASSERT(pStatic) ;

	CRect Rect ;
	pStatic->GetWindowRect(&Rect);
	ScreenToClient(&Rect);
	InvalidateRect(Rect);
	CString strTemp , strTotal ;
	pStatic->GetWindowTextA(strTemp) ;
	strTotal = strTemp + strText ;
	pStatic->SetWindowTextA(strTotal) ;


}

void CInputCarDlg::OnBnClickedBt2()
{
	RefreshText(&m_ST_CARNO, "2") ;
}


void CInputCarDlg::OnBnClickedBt3()
{
	RefreshText(&m_ST_CARNO, "3") ;
}


void CInputCarDlg::OnBnClickedBt4()
{
	RefreshText(&m_ST_CARNO, "4") ;
}


void CInputCarDlg::OnBnClickedBt5()
{
	RefreshText(&m_ST_CARNO, "5") ;
}


void CInputCarDlg::OnBnClickedBt6()
{
	RefreshText(&m_ST_CARNO, "6") ;
}


void CInputCarDlg::OnBnClickedBt7()
{
	RefreshText(&m_ST_CARNO, "7") ;
}


void CInputCarDlg::OnBnClickedBt8()
{
	RefreshText(&m_ST_CARNO, "8") ;
}


void CInputCarDlg::OnBnClickedBt9()
{
	RefreshText(&m_ST_CARNO, "9") ;
}


void CInputCarDlg::OnBnClickedBt0()
{
	RefreshText(&m_ST_CARNO, "0") ;
}


void CInputCarDlg::OnBnClickedBtBack()
{
// 	UpdateData(TRUE) ;
// 
// 	int nLength = m_strCarNum.GetLength() ;
// 	m_strCarNum.Delete(nLength-1) ;
// 
// 	
// 
// 	Invalidate(TRUE) ;
// 
// 

	CRect Rect ;
	m_ST_CARNO.GetWindowRect(&Rect);
	ScreenToClient(&Rect);
	InvalidateRect(Rect);
	CString strTemp , strTotal ;
	m_ST_CARNO.GetWindowTextA(strTemp) ;

	int nLength = strTemp.GetLength() ;
	strTemp.Delete(nLength-1) ;

	m_ST_CARNO.SetWindowTextA(strTemp) ;

	//m_ST_CARNO.Invalidate(TRUE) ;

}


void CInputCarDlg::OnBnClickedCancle()
{
	EndDialog(0) ;

}





HBRUSH CInputCarDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor)
{
	HBRUSH hbr = CDialogEx::OnCtlColor(pDC, pWnd, nCtlColor);

	if( pWnd->GetDlgCtrlID() == IDC_ST_CARNO )  
	{

		pDC->SetTextColor(RGB(0, 0, 0));
		pDC->SetBkMode(TRANSPARENT);
		return (HBRUSH)GetStockObject(NULL_BRUSH);;

	}

	return hbr;
}



void CInputCarDlg::OnBnClickedBtDot()
{
	RefreshText(&m_ST_CARNO, ".") ;
}


void CInputCarDlg::OnPaint()
{
	CPaintDC dc(this); // device context for painting
	m_BGI.Destroy() ;
	m_BGI.Load(m_strImagePath) ;
	if ( m_BGI == NULL) return ;
	if ( m_resizeY <= 0 || m_resizeX <= 0 )
	{
		m_resizeX = m_BGI.GetWidth() ;
		m_resizeY = m_BGI.GetHeight() ;
		m_VerticalCent = 0 ;
	}

	::SetStretchBltMode(dc.m_hDC, COLORONCOLOR) ;
	m_BGI.StretchBlt(dc.m_hDC, 0, m_VerticalCent, m_resizeX, m_resizeY, SRCCOPY) ;

}