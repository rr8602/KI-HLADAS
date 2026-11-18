#include "stdafx.h"
#include "KI-HLT.h"
#include "ViewCalcHigh.h"

IMPLEMENT_DYNCREATE(CViewCalcHigh, CFormView)

CViewCalcHigh::CViewCalcHigh()
	: CViewMng(CViewCalcHigh::IDD)
	
{
	for ( int ni = 0  ; ni < 10 ; ni++)
	{
		m_nBTStatus[ni] = 0 ;
	}
	m_nResCD=0 ;	

	for ( int ni = 0  ; ni < 8 ; ni++)
	{
		m_nAngleStatus[ni] = 0 ;
	}
	m_nAngleZeroStatus = 0 ;
}

CViewCalcHigh::~CViewCalcHigh()
{
}

void CViewCalcHigh::DoDataExchange(CDataExchange* pDX)
{
	CViewMng::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_ST_NAME, m_ST_NAME);
	DDX_Control(pDX, IDC_BT_MAIN, m_BT_MAIN);
	DDX_Control(pDX, IDC_BT_CAM, m_BT_CAM);
	DDX_Control(pDX, IDC_ST_MESURE_UD, m_ST_UD);
	DDX_Control(pDX, IDC_ST_MESURE_LR, m_ST_LR);
	DDX_Control(pDX, IDC_ST_MESURE_LUX, m_ST_CD);
	DDX_Control(pDX, IDC_ST_MESURE_HEIGHT, m_ST_HEIGHT);
	DDX_Control(pDX, IDC_BT_UNIT, m_BT_UNIT);

	DDX_Control(pDX, IDC_BT_ANGLE_SAVE	,  m_BT_ANGLE_SAVE	 ) ;
	DDX_Control(pDX, IDC_BT_ANGLE_INIT	,  m_BT_ANGLE_INIT	 ) ;

	DDX_Control(pDX, IDC_ST_TEMP1, m_ST_TEMP[1]);
	DDX_Control(pDX, IDC_ST_TEMP2, m_ST_TEMP[2]);
	DDX_Control(pDX, IDC_ST_TEMP3, m_ST_TEMP[3]);
	DDX_Control(pDX, IDC_ST_TEMP4, m_ST_TEMP[4]);
	DDX_Control(pDX, IDC_ST_TEMP5, m_ST_TEMP[5]);
	DDX_Control(pDX, IDC_ST_TEMP6, m_ST_TEMP[6]);

	DDX_Control(pDX, IDC_BT_LUX_INIT, m_BT_LUX_INIT);
	DDX_Control(pDX, IDC_BT_LUX_SAVE, m_BT_LUX_SAVE);
	DDX_Control(pDX, IDC_BT_LUX_ZERO, m_BT_LUX_ZERO) ;


	//DDX_Control(pDX, IDC_ST_5000,   m_ST_CALC_CD[0]);
	DDX_Control(pDX, IDC_ST_10000,  m_ST_CALC_CD[0]);
	DDX_Control(pDX, IDC_ST_20000,  m_ST_CALC_CD[1]);
	DDX_Control(pDX, IDC_ST_30000,  m_ST_CALC_CD[2]);
	DDX_Control(pDX, IDC_ST_40000,  m_ST_CALC_CD[3]);
	DDX_Control(pDX, IDC_ST_50000,  m_ST_CALC_CD[4]);
	DDX_Control(pDX, IDC_ST_60000,  m_ST_CALC_CD[5]);
	DDX_Control(pDX, IDC_ST_70000,  m_ST_CALC_CD[6]);
	DDX_Control(pDX, IDC_ST_80000,  m_ST_CALC_CD[7]);
	DDX_Control(pDX, IDC_ST_90000,  m_ST_CALC_CD[8]);
	DDX_Control(pDX, IDC_ST_100000, m_ST_CALC_CD[9]);
	DDX_Control(pDX, IDC_ST_120000, m_ST_CALC_CD[9]);


	DDX_Control(pDX, IDC_ST_LE1, m_ST_CALC_ANGLE[0]);
	DDX_Control(pDX, IDC_ST_RI1, m_ST_CALC_ANGLE[1]);
	DDX_Control(pDX, IDC_ST_UP1, m_ST_CALC_ANGLE[2]);
	DDX_Control(pDX, IDC_ST_DN1, m_ST_CALC_ANGLE[3]);

	DDX_Control(pDX, IDC_ST_LE2, m_ST_CALC_ANGLE[4]);
	DDX_Control(pDX, IDC_ST_RI2, m_ST_CALC_ANGLE[5]);
	DDX_Control(pDX, IDC_ST_UP2, m_ST_CALC_ANGLE[6]);
	DDX_Control(pDX, IDC_ST_DN2, m_ST_CALC_ANGLE[7]);

	DDX_Control(pDX, IDC_ST_ANGLE_ZERO, m_ST_CALC_ANGLE_ZERO);


}

BEGIN_MESSAGE_MAP(CViewCalcHigh, CViewMng)
	ON_WM_PAINT()
	ON_BN_CLICKED(IDC_BT_MAIN, &CViewCalcHigh::OnBnClickedBtMain)
	
	ON_BN_CLICKED(IDC_BT_LUX_SAVE, &CViewCalcHigh::OnBnClickedBtLuxSave)
	ON_BN_CLICKED(IDC_BT_CAM, &CViewCalcHigh::OnBnClickedBtCam)
	ON_BN_CLICKED(IDC_BT_ANGLE_INIT, &CViewCalcHigh::OnBnClickedBtAngleInit)
	ON_BN_CLICKED(IDC_BT_ANGLE_SAVE, &CViewCalcHigh::OnBnClickedBtAngleSave)
	ON_BN_CLICKED(IDC_BT_LUX_INIT, &CViewCalcHigh::OnBnClickedBtLuxInit)
	ON_BN_CLICKED(IDC_BT_UNIT, &CViewCalcHigh::OnBnClickedBtUnit)
	ON_BN_CLICKED(IDC_BT_LUX_ZERO, &CViewCalcHigh::OnBnClickedBtLuxZero)
	ON_WM_TIMER()
	ON_STN_CLICKED(IDC_ST_5000, &CViewCalcHigh::OnStnClickedSt5000)
	ON_STN_CLICKED(IDC_ST_10000, &CViewCalcHigh::OnStnClickedSt10000)
	ON_STN_CLICKED(IDC_ST_20000, &CViewCalcHigh::OnStnClickedSt20000)
	ON_STN_CLICKED(IDC_ST_30000, &CViewCalcHigh::OnStnClickedSt30000)
	ON_STN_CLICKED(IDC_ST_40000, &CViewCalcHigh::OnStnClickedSt40000)
	ON_STN_CLICKED(IDC_ST_50000, &CViewCalcHigh::OnStnClickedSt50000)
	ON_STN_CLICKED(IDC_ST_60000, &CViewCalcHigh::OnStnClickedSt60000)
	ON_STN_CLICKED(IDC_ST_70000, &CViewCalcHigh::OnStnClickedSt70000)
	ON_STN_CLICKED(IDC_ST_100000, &CViewCalcHigh::OnStnClickedSt100000)
	ON_STN_CLICKED(IDC_ST_120000, &CViewCalcHigh::OnStnClickedSt120000)
	ON_STN_CLICKED(IDC_ST_LE1, &CViewCalcHigh::OnStnClickedStLe1)
	ON_STN_CLICKED(IDC_ST_RI1, &CViewCalcHigh::OnStnClickedStRi1)
	ON_STN_CLICKED(IDC_ST_UP1, &CViewCalcHigh::OnStnClickedStUp1)
	ON_STN_CLICKED(IDC_ST_DN1, &CViewCalcHigh::OnStnClickedStDn1)
	ON_STN_CLICKED(IDC_ST_LE2, &CViewCalcHigh::OnStnClickedStLe2)
	ON_STN_CLICKED(IDC_ST_RI2, &CViewCalcHigh::OnStnClickedStRi2)
	ON_STN_CLICKED(IDC_ST_UP2, &CViewCalcHigh::OnStnClickedStUp2)
	ON_STN_CLICKED(IDC_ST_DN2, &CViewCalcHigh::OnStnClickedStDn2)
	ON_STN_CLICKED(IDC_ST_ANGLE_ZERO, &CViewCalcHigh::OnStnClickedStAngleZero)
	ON_STN_DBLCLK(IDC_ST_MESURE_UD, &CViewCalcHigh::OnStnDblclickStMesureUd)
	ON_STN_CLICKED(IDC_ST_MESURE_UD, &CViewCalcHigh::OnStnClickedStMesureUd)
	ON_BN_CLICKED(IDC_BUTTON1, &CViewCalcHigh::OnBnClickedButton1)
	ON_STN_CLICKED(IDC_ST_80000, &CViewCalcHigh::OnStnClickedSt80000)
	ON_STN_CLICKED(IDC_ST_90000, &CViewCalcHigh::OnStnClickedSt90000)
END_MESSAGE_MAP()


// CViewCalcHigh 진단입니다.
 //_DEBUG


// CViewCalcHigh 메시지 처리기입니다.


void CViewCalcHigh::OnPaint()
{
	CViewMng::OnPaint() ;
	CPaintDC dc(this); // device context for painting
	// TODO: 여기에 메시지 처리기 코드를 추가합니다.
	// 그리기 메시지에 대해서는 CFormView::OnPaint()을(를) 호출하지 마십시오.
}


void CViewCalcHigh::OnInitialUpdate()
{
	CFormView::OnInitialUpdate();

	for ( int ni = 1 ; ni <=6 ; ni++)
	{
		m_ST_TEMP[ni].SetBkMode(TRUE) ;
		m_ST_TEMP[ni].SetFont("굴림", 20, 20) ;
	}


	  


	m_ST_UD.SetFont("굴림", 20, 20) ;
	m_ST_LR.SetFont("굴림", 20, 20) ;
	m_ST_CD.SetFont("굴림", 20, 20) ;
	m_ST_HEIGHT.SetFont("굴림", 20, 20) ;

	m_ST_UD.SetBkColor(RGB(166,166,166)) ;
	m_ST_LR.SetBkColor(RGB(166,166,166)) ;
	m_ST_CD.SetBkColor(RGB(166,166,166)) ;
	m_ST_HEIGHT.SetBkColor(RGB(166,166,166)) ;

	//m_ST_NAME.SetFont("굴림", 80, 80) ;

	
	
// 	m_BT_LUX_SAVE.mf_setUseFont(TRUE) ;
// 	m_BT_LUX_ZERO.mf_setUseFont(TRUE) ;
// 
// 	m_BT_ANGLE_SAVE.mf_setUseFont(TRUE) ;
// 	m_BT_ANGLE_INIT.mf_setUseFont(TRUE) ;
// 
// 	m_BT_LUX_SAVE.mf_setUseFont(TRUE) ;
// 	m_BT_LUX_ZERO.mf_setUseFont(TRUE) ;
// 
// 	m_BT_ANGLE_SAVE.mf_setUseFont(TRUE) ;
// 	m_BT_ANGLE_INIT.mf_setUseFont(TRUE) ;
// 
// 	m_BT_LUX_SAVE.mf_setTextFont(20, "굴림") ;
// 	m_BT_LUX_ZERO.mf_setTextFont(20, "굴림") ;
// 
// 	m_BT_ANGLE_SAVE.mf_setTextFont(20, "굴림") ;
// 	m_BT_ANGLE_INIT.mf_setTextFont(20, "굴림") ;
// 	
// 
// 	m_BT_LUX_SAVE.mf_setTextFont(20, "굴림") ;
// 	m_BT_LUX_ZERO.mf_setTextFont(20, "굴림") ;
// 
// 	m_BT_ANGLE_SAVE.mf_setTextFont(20, "굴림") ;
// 	m_BT_ANGLE_INIT.mf_setTextFont(20, "굴림") ;
// 	
// 	m_BT_LUX_INIT.mf_setUseFont(TRUE) ;
// 	m_BT_LUX_INIT.mf_setTextFont(20, "굴림") ;
// 
// 	m_BT_UNIT.mf_setUseFont(TRUE) ;
// 	m_BT_UNIT.mf_setTextFont(20, "굴림") ;
}

void CViewCalcHigh::InitUI()
{
	
	ma->m_Cam_In.m_bReadCam = TRUE ;
	m_ST_NAME.SetWindowTextA("상향등 교정") ;
	//m_strImagePath = "image\\Background\\HighCalc.bmp" ;

	
	m_stOldData = ma->m_stCalibration ;
	for ( int ni = 0 ; ni < 10 ; ni ++)
	{
		if ( ma->m_stCalibration.nHIGH_CD[ni] != 0 )
		{
			m_nBTStatus[ni] = 1 ;
			m_ST_CALC_CD[ni].SetBkTextColor(BUTTON_BK_1, BUTTON_TX_1) ;
			
			
		}
		else
		{
			m_nBTStatus[ni] = 0 ;
			m_ST_CALC_CD[ni].SetBkTextColor(BUTTON_BK_3, BUTTON_TX_3) ;
			
		}

		//m_ST_CALC_CD[ni].SetRect(TRUE) ;
		m_ST_CALC_CD[ni].SetFont("굴림", 12, 12) ;
	}


	for ( int ni = 0 ; ni < 8 ; ni ++)
	{
		m_ST_CALC_ANGLE[ni].SetBkTextColor(BUTTON_BK_1, BUTTON_TX_1) ;
		m_ST_CALC_ANGLE[ni].SetFont("굴림", 12, 12) ;
		m_ST_CALC_ANGLE[ni].SetRect(TRUE) ;
	}

	m_ST_CALC_ANGLE_ZERO.SetBkTextColor(BUTTON_BK_1, BUTTON_TX_1) ;
	m_ST_CALC_ANGLE_ZERO.SetFont("굴림", 12, 12) ;

	ma->m_nHorL_Beam = N00 ;
	ma->RefreshAngleData() ;
	ma->RefreshCalcData() ;
	SetTimer(1, 600, NULL) ;
		SetWindowTextA("KI-HLT") ;
	ma->SetWindowTextA("KI-HLT") ;

}


void CViewCalcHigh::OnBnClickedBtLuxSave()
{


	if ( IDYES== AfxMessageBox(_T("저장 하시겠습니까?"), MB_YESNO|MB_ICONQUESTION) )
	{
		ma->WriteInIValue("HIGH_CD", "ZERO",   ma->m_stCalibration.nHIGH_CD_ZERO, "calibration.ini") ;
		//ma->WriteInIValue("HIGH_CD", "5000",   ma->m_stCalibration.nHIGH_CD[0], "calibration.ini") ;
		
		ma->WriteInIValue("HIGH_CD", "10000",  ma->m_stCalibration.nHIGH_CD[0], "calibration.ini") ;
		ma->WriteInIValue("HIGH_CD", "20000",  ma->m_stCalibration.nHIGH_CD[1], "calibration.ini") ;
		ma->WriteInIValue("HIGH_CD", "30000",  ma->m_stCalibration.nHIGH_CD[2], "calibration.ini") ;
		ma->WriteInIValue("HIGH_CD", "40000",  ma->m_stCalibration.nHIGH_CD[3], "calibration.ini") ;
		ma->WriteInIValue("HIGH_CD", "50000",  ma->m_stCalibration.nHIGH_CD[4], "calibration.ini") ;
		ma->WriteInIValue("HIGH_CD", "60000",  ma->m_stCalibration.nHIGH_CD[5], "calibration.ini") ;
		ma->WriteInIValue("HIGH_CD", "70000",  ma->m_stCalibration.nHIGH_CD[6], "calibration.ini") ;
		ma->WriteInIValue("HIGH_CD", "80000", ma->m_stCalibration.nHIGH_CD[7], "calibration.ini") ;
		ma->WriteInIValue("HIGH_CD", "90000", ma->m_stCalibration.nHIGH_CD[8], "calibration.ini") ;
		ma->WriteInIValue("HIGH_CD", "100000", ma->m_stCalibration.nHIGH_CD[9], "calibration.ini") ;
		//ma->WriteInIValue("HIGH_CD", "120000", ma->m_stCalibration.nHIGH_CD[9], "calibration.ini") ;

	}


	

	InitUI() ;

	
}


void CViewCalcHigh::OnBnClickedBtCam()
{
	ma->m_Cam_In.ShowWnd() ;
	//ma->m_pDlgInCam->ShowCam() ;	
}


void CViewCalcHigh::OnBnClickedBtLuxInit()
{
	if ( IDYES== AfxMessageBox(_T("초기화 하시겠습니까?"), MB_YESNO|MB_ICONQUESTION) )
	{
		ma->ReadCalFileHighCD() ;
	}
	

}
void CViewCalcHigh::OnBnClickedBtAngleInit()
{
	if ( IDYES== AfxMessageBox(_T("초기화 하시겠습니까?"), MB_YESNO|MB_ICONQUESTION) )
	{
		ma->ReadCalFileHighAngle() ;
	}
	
	
}

void CViewCalcHigh::OnBnClickedBtAngleSave()
{
	if ( IDYES== AfxMessageBox(_T("저장 하시겠습니까?"), MB_YESNO|MB_ICONQUESTION) )
	{
		ma->WriteInIValue("HIGH_ANGLE", "LEFT1_X",  ma->m_stCalibration.nHIGH_ANGLE_L1_X, "calibration.ini") ;
		ma->WriteInIValue("HIGH_ANGLE", "LEFT1_Y",  ma->m_stCalibration.nHIGH_ANGLE_L1_Y, "calibration.ini") ;

		ma->WriteInIValue("HIGH_ANGLE", "LEFT2_X",  ma->m_stCalibration.nHIGH_ANGLE_L2_X, "calibration.ini") ;
		ma->WriteInIValue("HIGH_ANGLE", "LEFT2_Y",  ma->m_stCalibration.nHIGH_ANGLE_L2_Y, "calibration.ini") ;

		ma->WriteInIValue("HIGH_ANGLE", "RIGHT1_X", ma->m_stCalibration.nHIGH_ANGLE_R1_X, "calibration.ini") ;
		ma->WriteInIValue("HIGH_ANGLE", "RIGHT1_Y", ma->m_stCalibration.nHIGH_ANGLE_R1_Y, "calibration.ini") ;

		ma->WriteInIValue("HIGH_ANGLE", "RIGHT2_X", ma->m_stCalibration.nHIGH_ANGLE_R2_X, "calibration.ini") ;
		ma->WriteInIValue("HIGH_ANGLE", "RIGHT2_Y", ma->m_stCalibration.nHIGH_ANGLE_R2_Y, "calibration.ini") ;

		ma->WriteInIValue("HIGH_ANGLE", "UP1_X",    ma->m_stCalibration.nHIGH_ANGLE_U1_X, "calibration.ini") ;
		ma->WriteInIValue("HIGH_ANGLE", "UP1_Y",    ma->m_stCalibration.nHIGH_ANGLE_U1_Y, "calibration.ini") ;

		ma->WriteInIValue("HIGH_ANGLE", "UP2_X",    ma->m_stCalibration.nHIGH_ANGLE_U2_X, "calibration.ini") ;
		ma->WriteInIValue("HIGH_ANGLE", "UP2_Y",    ma->m_stCalibration.nHIGH_ANGLE_U2_Y, "calibration.ini") ;

		ma->WriteInIValue("HIGH_ANGLE", "DOWN1_X",  ma->m_stCalibration.nHIGH_ANGLE_D1_X, "calibration.ini") ;
		ma->WriteInIValue("HIGH_ANGLE", "DOWN1_Y",  ma->m_stCalibration.nHIGH_ANGLE_D1_Y, "calibration.ini") ;

		ma->WriteInIValue("HIGH_ANGLE", "DOWN2_X",  ma->m_stCalibration.nHIGH_ANGLE_D2_X, "calibration.ini") ;
		ma->WriteInIValue("HIGH_ANGLE", "DOWN2_Y",  ma->m_stCalibration.nHIGH_ANGLE_D2_Y, "calibration.ini") ;

		ma->WriteInIValue("HIGH_ANGLE", "ZEROX",  ma->m_stCalibration.nHIGH_ZERO_X, "calibration.ini") ;
		ma->WriteInIValue("HIGH_ANGLE", "ZEROY",  ma->m_stCalibration.nHIGH_ZERO_Y, "calibration.ini") ;
	}
	
}


void CViewCalcHigh::OnBnClickedBtUnit()
{
	if ( ma->m_stConfig.strDisplayType == "0") // DEG
	{
		ma->m_stConfig.strDisplayType = "1" ;
	}
	else
	{
		ma->m_stConfig.strDisplayType = "0" ;
	}
}


void CViewCalcHigh::OnBnClickedBtMain()
{


	KillTimer(1) ;
	ma->m_Cam_In.HideWnd() ;
	ma->ShowSelectedView(VIEW_MAIN) ;

}

void CViewCalcHigh::DisplayCalcData(Point pt , int nValue) 
{
	CString strX, strY , strCD;
	CString strBUHOX, strBUHOY ;


	m_nOrinCD = nValue ;
	m_ptHotPoing = pt ;
	CString strXXX ;

	strXXX.Format("x = %d\n", pt.x) ;
	//TRACE(strXXX) ;

	m_nResCD = ma->GetCalcLux(nValue) ;
	m_strCD.Format("%d", m_nResCD)  ;
	//m_ST_CD.SetText(m_strCD) ;

	//Point2d ptCM = ma->ConvertWinPosToCM(pt) ;
	//pt = ptCM ;
	//////////////////////////////////////////////////////////////////////////
	// 좌우
	//////////////////////////////////////////////////////////////////////////


	if ( ma->m_nHorL_Beam == 0 )
	{
		if ( pt.x <= ma->m_nH_Ang_Val_L[0] )
		{
			strBUHOX = "좌" ;
			m_dResCMX = ma->dCalcDataL(pt.x) ;
		}
		else if ( pt.x > ma->m_nH_Ang_Val_L[0] )
		{
			strBUHOX = "우" ;
			m_dResCMX = ma->dCalcDataR(pt.x) ;
		}

		if ( pt.y <= ma->m_nH_Ang_Val_U[0] )
		{
			strBUHOY = "상" ;
			m_dResCMY = ma->dCalcDataU(pt.y) ;
		}
		else if ( pt.y > ma->m_nH_Ang_Val_U[0] )
		{
			strBUHOY = "하" ;
			m_dResCMY = ma->dCalcDataD(pt.y) ;
		}
	}
	else
	{
		if ( pt.x <= ma->m_nL_Ang_Val_L[0] )
		{
			strBUHOX = "좌" ;
			m_dResCMX = ma->dCalcDataL(pt.x) ;
		}
		else if ( pt.x > ma->m_nL_Ang_Val_L[0] )
		{
			strBUHOX = "우" ;
			m_dResCMX = ma->dCalcDataR(pt.x) ;
		}

		if ( pt.y <= ma->m_nL_Ang_Val_U[0] )
		{
			strBUHOY = "상" ;
			m_dResCMY = ma->dCalcDataU(pt.y) ;
		}
		else if ( pt.y > ma->m_nL_Ang_Val_U[0] )
		{
			strBUHOY = "하" ;
			m_dResCMY = ma->dCalcDataD(pt.y) ;
		}
	}


	if ( ma->m_stConfig.strDisplayType == "0") // DEG
	{

		int nDegX, nMinX ;
		double dDegX = (((m_dResCMX ) * DEGREE_P) / 60) ;
		ma->DegreeToDegMin(dDegX, nDegX, nMinX) ;
		m_strX.Format("%s %d˚%02d'",strBUHOX,  abs(nDegX), abs(nMinX)) ;

		//////////////////////////////////////////////////////////////////////////
		//상하
		//////////////////////////////////////////////////////////////////////////

		int nDegY, nMinY ;
		double dDegY = (((m_dResCMY ) * DEGREE_P) / 60) ;
		ma->DegreeToDegMin(dDegY, nDegY, nMinY) ;
		m_strY.Format("%s %d˚%02d'",strBUHOY,  abs(nDegY), abs(nMinY)) ;
	}
	else
	{
		m_strX.Format("%s %.1fcm", strBUHOX, fabs(m_dResCMX)) ;
		m_strY.Format("%s %.1fcm", strBUHOY, fabs(m_dResCMY)) ;
	}

}


void CViewCalcHigh::OnBnClickedBtLuxZero()
{
	if ( IDYES== AfxMessageBox(_T("영점 교정 하시겠습니까?"), MB_YESNO|MB_ICONQUESTION) )
	{
		ma->m_stCalibration.nHIGH_CD_ZERO = m_nResCD ;
		ma->RefreshCalcData() ;
	}
	

}


void CViewCalcHigh::OnTimer(UINT_PTR nIDEvent)
{
	if ( nIDEvent == 1 )
	{
		m_ST_LR.SetText(m_strX) ;
		m_ST_UD.SetText(m_strY) ;

		m_ST_CD.SetText(m_strCD) ;

	}

	CViewMng::OnTimer(nIDEvent);
}


void CViewCalcHigh::ClickCalcCDBtn(CColorStatic	*pStatic, int nIndex)
{
	UpdateData(TRUE) ;

	if ( m_nBTStatus[nIndex] == 0 )  // 기본;
	{
		m_nBTStatus[nIndex] = 1 ;
		ma->m_stCalibration.nHIGH_CD[nIndex]         	= ma->ReadInIValueInt("HIGH_CD", ma->m_arrHIGHCD[nIndex], "Calibration.ini") ;

	}
	else if ( m_nBTStatus[nIndex] == 1 ) // 파랑;
	{
		m_nBTStatus[nIndex] = 2 ;
		ma->m_stCalibration.nHIGH_CD[nIndex] = m_nOrinCD ;

	}
	else							// Disable;
	{
		m_nBTStatus[nIndex] = 0  ;
		ma->m_stCalibration.nHIGH_CD[nIndex] = 0 ;	
	}

	SetButtonColor(&m_ST_CALC_CD[nIndex], m_nBTStatus[nIndex]) ;
	ma->RefreshCalcData() ;
}


void CViewCalcHigh::ClickCalcAngle(CColorStatic *pStatic, int nIndex)
{

	pStatic->SetBkTextColor(BUTTON_BK_2, BUTTON_TX_2) ;
	ma->SLEEPS(300) ;
	pStatic->SetBkTextColor(BUTTON_BK_1, BUTTON_TX_1) ;

// 	if ( m_nAngleStatus[nIndex] == 0 )  // 기본;
// 	{
// 		m_nAngleStatus[nIndex] = 1 ;
// 		pStatic->SetBkTextColor(BUTTON_BK_2, BUTTON_TX_2) ;
// 	}
// 	else if ( m_nAngleStatus[0] == 1 ) // 파랑;
// 	{
// 		m_nAngleStatus[nIndex] = 0 ;
// 		pStatic->SetBkTextColor(BUTTON_BK_1, BUTTON_TX_1) ;
// 	}


}

void CViewCalcHigh::SetButtonColor(CColorStatic	*pStatic, int nStatus)
{
	switch(nStatus)
	{
	case 1:
		pStatic->SetBkTextColor(BUTTON_BK_1, BUTTON_TX_1) ;
		break;
	case 2:
		pStatic->SetBkTextColor(BUTTON_BK_2, BUTTON_TX_2) ;
		break;
	case 0:
		pStatic->SetBkTextColor(BUTTON_BK_3, BUTTON_TX_3) ;
		break;
	}
}

void CViewCalcHigh::OnStnClickedSt5000()
{
	ClickCalcCDBtn(&m_ST_CALC_CD[0], 0) ;
}

void CViewCalcHigh::OnStnClickedSt10000()
{
	ClickCalcCDBtn(&m_ST_CALC_CD[0], 0) ;
}


void CViewCalcHigh::OnStnClickedSt20000()
{
	ClickCalcCDBtn(&m_ST_CALC_CD[1], 1) ;
}


void CViewCalcHigh::OnStnClickedSt30000()
{
	ClickCalcCDBtn(&m_ST_CALC_CD[2], 2) ;
}


void CViewCalcHigh::OnStnClickedSt40000()
{
	ClickCalcCDBtn(&m_ST_CALC_CD[3], 3) ;
}


void CViewCalcHigh::OnStnClickedSt50000()
{
	ClickCalcCDBtn(&m_ST_CALC_CD[4], 4) ;
}


void CViewCalcHigh::OnStnClickedSt60000()
{
	ClickCalcCDBtn(&m_ST_CALC_CD[5], 5) ;
}


void CViewCalcHigh::OnStnClickedSt70000()
{
	ClickCalcCDBtn(&m_ST_CALC_CD[6], 6) ;
}


void CViewCalcHigh::OnStnClickedSt80000()
{
	ClickCalcCDBtn(&m_ST_CALC_CD[7], 7) ;
}


void CViewCalcHigh::OnStnClickedSt90000()
{
	ClickCalcCDBtn(&m_ST_CALC_CD[8], 8) ;
}

void CViewCalcHigh::OnStnClickedSt100000()
{
	ClickCalcCDBtn(&m_ST_CALC_CD[9], 9) ;
}


void CViewCalcHigh::OnStnClickedSt120000()
{
	ClickCalcCDBtn(&m_ST_CALC_CD[8], 9) ;
}


void CViewCalcHigh::OnStnClickedStLe1()
{
	ClickCalcAngle(&m_ST_CALC_ANGLE[0], 0) ;
	ma->m_stCalibration.nHIGH_ANGLE_L1_X = m_ptHotPoing.x ;
	ma->m_stCalibration.nHIGH_ANGLE_L1_Y = m_ptHotPoing.y ;
	ma->RefreshAngleData() ;
}


void CViewCalcHigh::OnStnClickedStRi1()
{
	ClickCalcAngle(&m_ST_CALC_ANGLE[1], 1) ;
	ma->m_stCalibration.nHIGH_ANGLE_R1_X = m_ptHotPoing.x ;
	ma->m_stCalibration.nHIGH_ANGLE_R1_Y = m_ptHotPoing.y ;
	ma->RefreshAngleData() ;
}


void CViewCalcHigh::OnStnClickedStUp1()
{
	ClickCalcAngle(&m_ST_CALC_ANGLE[2], 2) ;
	ma->m_stCalibration.nHIGH_ANGLE_U1_X = m_ptHotPoing.x ;
	ma->m_stCalibration.nHIGH_ANGLE_U1_Y = m_ptHotPoing.y ;
	ma->RefreshAngleData() ;
}


void CViewCalcHigh::OnStnClickedStDn1()
{
	ClickCalcAngle(&m_ST_CALC_ANGLE[3], 3) ;
	ma->m_stCalibration.nHIGH_ANGLE_D1_X = m_ptHotPoing.x ;
	ma->m_stCalibration.nHIGH_ANGLE_D1_Y = m_ptHotPoing.y ;
	ma->RefreshAngleData() ;
}


void CViewCalcHigh::OnStnClickedStLe2()
{
	ClickCalcAngle(&m_ST_CALC_ANGLE[4], 4) ;
	ma->m_stCalibration.nHIGH_ANGLE_L2_X = m_ptHotPoing.x ;
	ma->m_stCalibration.nHIGH_ANGLE_L2_Y = m_ptHotPoing.y ;
	ma->RefreshAngleData() ;
}


void CViewCalcHigh::OnStnClickedStRi2()
{
	ClickCalcAngle(&m_ST_CALC_ANGLE[5], 5) ;
	ma->m_stCalibration.nHIGH_ANGLE_R2_X = m_ptHotPoing.x ;
	ma->m_stCalibration.nHIGH_ANGLE_R2_Y = m_ptHotPoing.y ;
	ma->RefreshAngleData() ;
}


void CViewCalcHigh::OnStnClickedStUp2()
{
	ClickCalcAngle(&m_ST_CALC_ANGLE[6], 6) ;
	ma->m_stCalibration.nHIGH_ANGLE_U2_X = m_ptHotPoing.x ;
	ma->m_stCalibration.nHIGH_ANGLE_U2_Y = m_ptHotPoing.y ;
	ma->RefreshAngleData() ;
}


void CViewCalcHigh::OnStnClickedStDn2()
{
	ClickCalcAngle(&m_ST_CALC_ANGLE[7], 7) ;
	ma->m_stCalibration.nHIGH_ANGLE_D2_X = m_ptHotPoing.x ;
	ma->m_stCalibration.nHIGH_ANGLE_D2_Y = m_ptHotPoing.y ;
	ma->RefreshAngleData() ;
}


void CViewCalcHigh::OnStnClickedStAngleZero()
{
	m_ST_CALC_ANGLE_ZERO.SetBkTextColor(BUTTON_BK_2, BUTTON_TX_2) ;
	if ( IDYES== AfxMessageBox(_T("영점 교정 하시겠습니까?"), MB_YESNO|MB_ICONQUESTION) )
	{
		int nGap = 36 ;
		ma->m_stCalibration.nHIGH_ZERO_X = m_ptHotPoing.x ;
		ma->m_stCalibration.nHIGH_ZERO_Y = m_ptHotPoing.y ;

		// Auto Angle calc
		
		ma->m_stCalibration.nHIGH_ANGLE_L1_X = ma->m_stCalibration.nHIGH_ZERO_X  - nGap;
		ma->m_stCalibration.nHIGH_ANGLE_L2_X = ma->m_stCalibration.nHIGH_ZERO_X  - nGap - nGap;

		ma->m_stCalibration.nHIGH_ANGLE_R1_X = ma->m_stCalibration.nHIGH_ZERO_X  + nGap;
		ma->m_stCalibration.nHIGH_ANGLE_R2_X = ma->m_stCalibration.nHIGH_ZERO_X  + nGap + nGap;
							
		ma->m_stCalibration.nHIGH_ANGLE_U1_Y = ma->m_stCalibration.nHIGH_ZERO_Y  - nGap;
		ma->m_stCalibration.nHIGH_ANGLE_U2_Y = ma->m_stCalibration.nHIGH_ZERO_Y  - nGap - nGap;
							
		ma->m_stCalibration.nHIGH_ANGLE_D1_Y = ma->m_stCalibration.nHIGH_ZERO_Y  + nGap;
		ma->m_stCalibration.nHIGH_ANGLE_D2_Y = ma->m_stCalibration.nHIGH_ZERO_Y  + nGap + nGap;


		ma->RefreshAngleData() ;
	}
	m_ST_CALC_ANGLE_ZERO.SetBkTextColor(BUTTON_BK_1, BUTTON_TX_1) ;

}


void CViewCalcHigh::OnStnDblclickStMesureUd()
{
	ma->m_pDlgParam->ShowParam() ;
}


void CViewCalcHigh::OnStnClickedStMesureUd()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.
}


void CViewCalcHigh::OnBnClickedButton1()
{
	if ( ma->m_stConfig.strDisplayType == "0") // DEG
	{
		ma->m_stConfig.strDisplayType = "1" ;
	}
	else
	{
		ma->m_stConfig.strDisplayType = "0" ;
	}
}

