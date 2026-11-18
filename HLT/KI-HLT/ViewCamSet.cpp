// ViewCamSet.cpp : 구현 파일입니다.
//

#include "stdafx.h"
#include "KI-HLT.h"
#include "ViewCamSet.h"


// CViewCamSet

IMPLEMENT_DYNCREATE(CViewCamSet, CFormView)

CViewCamSet::CViewCamSet()
	: CViewMng(CViewCamSet::IDD)
	,m_dbExposure(0)
{
	m_bFirst = TRUE ;
}

CViewCamSet::~CViewCamSet()
{
}

void CViewCamSet::DoDataExchange(CDataExchange* pDX)
{
	CViewMng::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_ST_NAME, m_ST_NAME);
	DDX_Control(pDX, IDC_BT_CONFIG, m_BT_CONFIG);
	DDX_Control(pDX, IDC_BT_MAIN, m_BT_MAIN);
	DDX_Control(pDX, IDC_BT_CENTER, m_BT_CENTER);
	DDX_Control(pDX, IDC_BT_RELOAD, m_BT_RELOAD);
	
	DDX_Control(pDX, IDC_BT_RESET, m_BT_RESET);
	DDX_Control(pDX, IDC_ST_TEMP1, m_ST_TEMP1);
	DDX_Control(pDX, IDC_ST_TEMP2, m_ST_TEMP2);
	DDX_Control(pDX, IDC_ST_HORI, m_ST_HORI);
	DDX_Control(pDX, IDC_ST_VETY, m_ST_VETY);
	DDX_Control(pDX, IDC_ST_IMAGE, m_ST_IMAGE);

	DDX_Control(pDX, IDC_ST_TEMP3, m_ST_TEMP3);
	DDX_Control(pDX, IDC_ST_CD, m_ST_CD);
	DDX_Control(pDX, IDC_ST_LOG, m_ST_LOG);

	DDX_Control(pDX, IDC_ST_EXPOSURE, m_ST_EXPOSURE);
	DDX_Control(pDX, IDC_ST_EXPOSURE2, m_ST_EXPOSURE2);


	DDX_Text(pDX, IDC_ST_EXPOSURE, m_dbExposure) ;
	//DDX_Control(pDX, IDC_BT_ZOOMIN, m_BT_ZOOMIN);
	//DDX_Control(pDX, IDC_BT_ZOOMOUT, m_BT_ZOOMOUT);
	DDX_Control(pDX, IDC_BT_UP, m_BT_UP);
	DDX_Control(pDX, IDC_BT_DN, m_BT_DN);
	DDX_Control(pDX, IDC_BT_LASER, m_BT_LASER);
	DDX_Control(pDX, IDC_BT_SAVE, m_BT_SAVE);
}

BEGIN_MESSAGE_MAP(CViewCamSet, CViewMng)
	ON_WM_PAINT()
	ON_BN_CLICKED(IDC_BT_MAIN, &CViewCamSet::OnBnClickedBtMain)
	ON_BN_CLICKED(IDC_BT_MAIN2, &CViewCamSet::OnBnClickedBtMain2)
	ON_BN_CLICKED(IDC_BT_CONFIG, &CViewCamSet::OnBnClickedBtConfig)
	ON_BN_CLICKED(IDC_BT_IMAGE_LOAD, &CViewCamSet::OnBnClickedBtImageLoad)
	ON_BN_CLICKED(IDC_BT_ZOOMIN, &CViewCamSet::OnBnClickedBtZoomin)
	ON_BN_CLICKED(IDC_BT_ZOOMOUT, &CViewCamSet::OnBnClickedBtZoomout)
	ON_BN_CLICKED(IDC_BT_CENTER, &CViewCamSet::OnBnClickedBtCenter)
	ON_BN_CLICKED(IDC_BT_LOADPARAM, &CViewCamSet::OnBnClickedBtLoadparam)
	ON_BN_CLICKED(IDC_BT_EXPOSURE, &CViewCamSet::OnBnClickedBtExposure)
	ON_BN_CLICKED(IDC_BT_GET_EXPOSURE, &CViewCamSet::OnBnClickedBtGetExposure)
	ON_BN_CLICKED(IDC_BUTTON2, &CViewCamSet::OnBnClickedButton2)
	ON_BN_CLICKED(IDC_BT_SAVE, &CViewCamSet::OnBnClickedBtSave)
	ON_BN_CLICKED(IDC_BT_UP, &CViewCamSet::OnBnClickedBtUp)
	ON_BN_CLICKED(IDC_BT_DN, &CViewCamSet::OnBnClickedBtDn)
	ON_WM_TIMER()
	ON_BN_CLICKED(IDC_BT_LASER, &CViewCamSet::OnBnClickedBtLaser)
	ON_STN_DBLCLK(IDC_ST_PARAM, &CViewCamSet::OnStnDblclickStParam)
	ON_STN_DBLCLK(IDC_ST_HORI, &CViewCamSet::OnStnDblclickStHori)
END_MESSAGE_MAP()




void CViewCamSet::OnPaint()
{
	CViewMng::OnPaint() ;
	CPaintDC dc(this); // device context for painting
	
}

void CViewCamSet::InitUI()
{
	
	

	ma->m_IDSCam.ReLoadExposure() ;
	m_dbExposure = ma->m_IDSCam.m_dbExposure ;

	
	CRect Rect ;
	m_ST_EXPOSURE.GetWindowRect(&Rect);
	ScreenToClient(&Rect);
	InvalidateRect(Rect);



	
	ma->m_Cam_In.SetDrawWnd(&m_ST_IMAGE) ;
	ma->m_Cam_In.m_bReadCam = TRUE ;

	//m_strImagePath = "image\\Background\\InCam.bmp" ;
	
	Invalidate(FALSE) ;
	UpdateData(FALSE) ;

	SetTimer(1, 200, NULL) ;
	m_bLaser = FALSE ;
	return ;
}
void CViewCamSet::OnInitialUpdate()
{
	CViewMng::OnInitialUpdate();

	
 	//m_ST_HORI.SetBkMode(TRUE) ;
 	//m_ST_VETY.SetBkMode(TRUE) ;
	m_ST_HORI.SetBkColor(RGB(166,166,166)) ;
	m_ST_VETY.SetBkColor(RGB(166,166,166)) ;
	m_ST_CD.SetBkColor(RGB(166,166,166)) ;

	m_ST_EXPOSURE.SetBkMode(TRUE) ;
	m_ST_EXPOSURE.SetFont("고딕", 20, 20) ;

	m_ST_EXPOSURE2.SetBkMode(TRUE) ;
	m_ST_EXPOSURE2.SetFont("고딕", 20, 20) ;


	m_ST_HORI.SetFont("고딕", 80, 80) ;
	m_ST_VETY.SetFont("고딕", 80, 80) ;
	m_ST_CD.SetFont("고딕", 80, 80) ;
	m_ST_LOG.SetFont("고딕", 40, 40) ;

	m_ST_NAME.SetFont("굴림", 80, 80) ;


// 	m_BT_CONFIG.mf_setUseFont(TRUE) ;
// 	m_BT_CONFIG.mf_setTextFont(40, "굴림") ;
// 
// 	m_BT_CENTER.mf_setUseFont(TRUE) ;
// 	m_BT_CENTER.mf_setTextFont(40, "굴림") ;
// 
// 	m_BT_RELOAD.mf_setUseFont(TRUE) ;
// 	m_BT_RELOAD.mf_setTextFont(40, "굴림") ;
// 
// 	m_BT_SAVE.mf_setUseFont(TRUE) ;
// 	m_BT_SAVE.mf_setTextFont(40, "굴림") ;
// 
// 	m_BT_RESET.mf_setUseFont(TRUE) ;
// 	m_BT_RESET.mf_setTextFont(40, "굴림") ;


	//m_Slider_Exposure.SetRange(ma->m_IDSCam.m_dblMin, ma->m_IDSCam.m_dblMax) ;
	//m_Slider_Exposure.SetRangeMin(0) ;
	//m_Slider_Exposure.SetRangeMax((int)ma->m_IDSCam.m_dblMin) ;
	//m_Slider_Exposure.SetRange(0, 160)  ;
	//m_Slider_Exposure.SetTicFreq(1);
	//int nPos = ma->m_IDSCam.m_dbExposure
	//m_Slider_Exposure.SetPos((int)ma->m_IDSCam.m_dbExposure) ;


	
	//m_ST_EXPOSURE.SetWindowTextA("") ;

	

	
	
	

	

// 	m_BT_ZOOMIN.LoadBitmaps(IDB_BITMAP_PLUS1, IDB_BITMAP_PLUS2);
// 	m_BT_ZOOMIN.SizeToContent() ;
// 
// 
// 	m_BT_ZOOMOUT.LoadBitmaps(IDB_BITMAP_MINUS1, IDB_BITMAP_MINUS2);
// 	m_BT_ZOOMOUT.SizeToContent() ;

	m_dbExposure =  0 ;


 	m_BT_LASER.mf_setUseFont(TRUE) ;
 	m_BT_LASER.mf_setTextFont(40, "굴림") ;

	m_BT_SAVE.mf_setUseFont(TRUE) ;
	m_BT_SAVE.mf_setTextFont(40, "굴림") ;
 
 	m_BT_UP.mf_setUseFont(TRUE) ;
 	m_BT_DN.mf_setUseFont(TRUE) ;
 
 	m_BT_UP.mf_setTextFont(40, "굴림") ;
 	m_BT_DN.mf_setTextFont(40, "굴림") ;
	


	//UpdateData(FALSE) ;

	//Invalidate(FALSE) ;
	
	

	

}



void CViewCamSet::OnBnClickedBtMain()
{
	ma->m_Cam_In.HideWnd() ;
	KillTimer(1) ;
	ma->ShowSelectedView(VIEW_CONFIG) ;
}


void CViewCamSet::OnBnClickedBtMain2()
{
	KillTimer(1) ;
	ma->m_Cam_In.HideWnd() ;
	ma->ShowSelectedView(VIEW_MAIN) ;
}

void CViewCamSet::OnBnClickedBtConfig()
{
	KillTimer(1) ;
	ma->m_Cam_In.HideWnd() ;
	ma->ShowSelectedView(VIEW_CONFIG) ;
}


void CViewCamSet::OnBnClickedBtImageLoad()
{
	ma->m_Cam_In.HideWnd() ;
	static TCHAR BASED_CODE szFilter[] = _T("이미지 파일(*.BMP, *.GIF, *.JPG) | *.BMP;*.GIF;*.JPG;*.bmp;*.jpg;*.gif |모든파일(*.*)|*.*||");
	CFileDialog dlg(TRUE, _T("*.bmp"), _T("image"), OFN_HIDEREADONLY, szFilter);
	if(IDOK == dlg.DoModal())
	{
		CString pathName = dlg.GetPathName();
		ma->m_Cam_In.m_MatManual = imread((LPCTSTR)pathName, IMREAD_GRAYSCALE) ;	
	}
	ma->m_Cam_In.SetDrawWnd(&m_ST_IMAGE ) ;
	ma->m_Cam_In.m_bReadCam = TRUE ;
}


void CViewCamSet::DisplayCamSet(Point pt , int nValue) 
{
	//int nRes = ma->GetCalcLux(nValue) ;

	int nRes = 0;
	if ( nValue != 0 )
	{
		nRes = (int)((int)nValue / 100 );
		nRes = nRes * 100 ;
	}


	double dTempX = ma->GetPixcelToCMX_L() ;
	double dTempY = ma->GetPixcelToCMY_U() ;


	int nXOffset = (ma->m_IDSCam.m_imageSize.s32Width /2)- pt.x ;
	int nYOffset = (ma->m_IDSCam.m_imageSize.s32Height/2) - pt.y ;

	//dTemp = 1 ;
	double dXValue = dTempX * nXOffset ;
	double dYvalue = dTempY * nYOffset ;

	//CString strX, strY , strCD;
	m_strX.Format("%.1f",dXValue ) ;
	m_strY.Format("%.1f",dYvalue ) ;
	m_strCD.Format("%d", nRes)  ;


	//m_ST_HORI.SetText(m_strX) ;
	//m_ST_VETY.SetText(m_strX) ;
	//m_ST_CD.SetText(m_strX) ;

}


void CViewCamSet::DisplayCamSetClick(Point pt , int nValue) 
{
	
	CString strTemp ;
	strTemp.Format("x = %d y = %d value = %d", pt.x, pt.y , nValue) ;
	m_ST_LOG.SetText(strTemp) ;

	
}


void CViewCamSet::OnBnClickedBtZoomin()
{
	if ( ma->m_stCamSet.dIn_Scope > 2 ) return ;
	ma->m_stCamSet.dIn_Scope = 1.5 ;
	ma->SaveCamFile() ;
}


void CViewCamSet::OnBnClickedBtZoomout()
{
	if ( ma->m_stCamSet.dIn_Scope == 1 ) return; 
	ma->m_stCamSet.dIn_Scope = 1 ;
	ma->SaveCamFile() ;
}



void CViewCamSet::OnBnClickedBtCenter()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
}


void CViewCamSet::OnBnClickedBtLoadparam()
{
	ma->m_IDSCam.StopVideo() ;
	ma->m_IDSCam.LoadParam() ;
	ma->m_IDSCam.SeqKill() ;
	ma->m_IDSCam.SeqBuilt() ;
	ma->m_IDSCam.StartVideo() ;
}


void CViewCamSet::OnBnClickedBtExposure()
{
	ma->m_IDSCam.SetExposure(10) ;
}


void CViewCamSet::OnBnClickedBtGetExposure()
{
	double dExposure ;

	dExposure = ma->m_IDSCam.GetExposure() ;
	//TRACE("") ;
}


void CViewCamSet::OnBnClickedButton2()
{
	ma->m_IDSCam.TestFunc() ;
}


void CViewCamSet::OnBnClickedBtSave()
{
	if ( IDYES== AfxMessageBox(_T("저장 하시겠습니까?"), MB_YESNO|MB_ICONSTOP) )
	{
		ma->m_IDSCam.SaveParam() ;
	}
}


void CViewCamSet::OnBnClickedBtUp()
{
	
	ma->m_IDSCam.ReLoadExposure() ;

	if ( ma->m_IDSCam.m_dbExposure > ma->m_IDSCam.m_dblMax - 1)	{
		ma->m_Cam_In.HideWnd() ;
		AfxMessageBox("더이상 증가 할 수 없습니다.") ;
		ma->m_Cam_In.ShowWnd() ;
		return ;
	}
	double dExposure ;
	dExposure = ma->m_IDSCam.m_dbExposure + ma->m_IDSCam.m_dblInc ;
	ma->m_IDSCam.SetExposure(dExposure) ;
	ma->m_IDSCam.ReLoadExposure() ;
	m_dbExposure = ma->m_IDSCam.m_dbExposure ;


	UpdateData(FALSE) ;	


	CRect Rect ;
	m_ST_EXPOSURE.GetWindowRect(&Rect);
	ScreenToClient(&Rect);
	InvalidateRect(Rect);

	
}

void CViewCamSet::OnBnClickedBtDn()
{
	
	ma->m_IDSCam.ReLoadExposure() ;
	if ( ma->m_IDSCam.m_dbExposure <= ma->m_IDSCam.m_dblMin  )	{
		ma->m_Cam_In.HideWnd() ;
		AfxMessageBox("더이상 감소 할 수 없습니다.") ;
		ma->m_Cam_In.ShowWnd() ;
	}

	double dExposure ;
	dExposure = ma->m_IDSCam.m_dbExposure - ma->m_IDSCam.m_dblInc ;
	ma->m_IDSCam.SetExposure(dExposure) ;
	ma->m_IDSCam.ReLoadExposure() ;
	m_dbExposure = ma->m_IDSCam.m_dbExposure ;
	UpdateData(FALSE) ;

	CRect Rect ;
	m_ST_EXPOSURE.GetWindowRect(&Rect);
	ScreenToClient(&Rect);
	InvalidateRect(Rect);


	
}


void CViewCamSet::OnTimer(UINT_PTR nIDEvent)
{
	
	if ( nIDEvent == 1)
	{
		m_ST_HORI.SetText(m_strX) ;
		m_ST_VETY.SetText(m_strY) ;
		m_ST_CD.SetText(m_strCD) ;

		
	}
	

	CViewMng::OnTimer(nIDEvent);
}


void CViewCamSet::OnBnClickedBtLaser()
{
	m_bLaser = !m_bLaser ;
	
	//ma->m_SerialBoard.SendBoardData(LASER_VETY, m_bLaser) ;
	//ma->m_SerialBoard.SendBoardData(LASER_HORI, m_bLaser) ;

	ma->LASER_OnOff(m_bLaser) ;
}


void CViewCamSet::OnStnDblclickStParam()
{
	ma->m_pDlgParam->ShowParam() ;
}


void CViewCamSet::OnStnDblclickStHori()
{
	ma->m_pDlgParam->ShowParam() ;
}
