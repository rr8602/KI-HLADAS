// ViewCalcLow.cpp : 구현 파일입니다.
//

#include "stdafx.h"
#include "KI-HLT.h"
#include "ViewCalcLow.h"


// CViewCalcLow

IMPLEMENT_DYNCREATE(CViewCalcLow, CFormView)

CViewCalcLow::CViewCalcLow()
	: CViewMng(CViewCalcLow::IDD)
{
	for ( int ni = 0  ; ni < 10 ; ni++)
	{
		m_nBTStatus[ni] = 0 ;
	}
	m_nResCD=0 ;	

}

CViewCalcLow::~CViewCalcLow()
{
}

void CViewCalcLow::DoDataExchange(CDataExchange* pDX)
{
	CViewMng::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_BT_MAIN2, m_BT_MAIN);
	DDX_Control(pDX, IDC_BT_CAM, m_BT_CAM);

	DDX_Control(pDX, IDC_ST_MESURE_UD, m_ST_UD);
	DDX_Control(pDX, IDC_ST_MESURE_LR, m_ST_LR);
	DDX_Control(pDX, IDC_ST_MESURE_LUX, m_ST_CD);
	DDX_Control(pDX, IDC_ST_MESURE_HEIGHT, m_ST_HEIGHT);
	DDX_Control(pDX, IDC_BT_UNIT, m_BT_UNIT);


 	
 	
	DDX_Control(pDX, IDC_BT_ANGLE_SAVE	,  m_BT_ANGLE_SAVE	 ) ;
	DDX_Control(pDX, IDC_BT_ANGLE_INIT	,  m_BT_ANGLE_INIT	 ) ;
	

	DDX_Control(pDX, IDC_BT_LUX_INIT, m_BT_LUX_INIT);
	DDX_Control(pDX, IDC_BT_LUX_SAVE, m_BT_LUX_SAVE);
	DDX_Control(pDX, IDC_BT_LUX_ZERO, m_BT_LUX_ZERO) ;


	DDX_Control(pDX, IDC_ST_2000,   m_ST_CALC_CD[0]);
	DDX_Control(pDX, IDC_ST_5000,  m_ST_CALC_CD[1]);
	DDX_Control(pDX, IDC_ST_8000,  m_ST_CALC_CD[2]);
	DDX_Control(pDX, IDC_ST_10000,  m_ST_CALC_CD[3]);
	DDX_Control(pDX, IDC_ST_15000,  m_ST_CALC_CD[4]);
	DDX_Control(pDX, IDC_ST_20000,  m_ST_CALC_CD[5]);
	DDX_Control(pDX, IDC_ST_25000,  m_ST_CALC_CD[6]);
	DDX_Control(pDX, IDC_ST_30000,  m_ST_CALC_CD[7]);
	DDX_Control(pDX, IDC_ST_35000, m_ST_CALC_CD[8]);
	DDX_Control(pDX, IDC_ST_40000, m_ST_CALC_CD[9]);


	DDX_Control(pDX, IDC_ST_LE05, m_ST_CALC_ANGLE[0]);
	DDX_Control(pDX, IDC_ST_RI05, m_ST_CALC_ANGLE[1]);
	DDX_Control(pDX, IDC_ST_UP05, m_ST_CALC_ANGLE[2]);
	DDX_Control(pDX, IDC_ST_DN05, m_ST_CALC_ANGLE[3]);

	DDX_Control(pDX, IDC_ST_LE01, m_ST_CALC_ANGLE[4]);
	DDX_Control(pDX, IDC_ST_RI01, m_ST_CALC_ANGLE[5]);
	DDX_Control(pDX, IDC_ST_UP01, m_ST_CALC_ANGLE[6]);
	DDX_Control(pDX, IDC_ST_DN01, m_ST_CALC_ANGLE[7]);

	DDX_Control(pDX, IDC_ST_ANGLE_ZERO01, m_ST_CALC_ANGLE_ZERO);


}

BEGIN_MESSAGE_MAP(CViewCalcLow, CViewMng)
	ON_WM_PAINT()
	ON_BN_CLICKED(IDC_BT_MAIN2, &CViewCalcLow::OnBnClickedBtMain2)
	
	ON_BN_CLICKED(IDC_BT_ANGLE_SAVE, &CViewCalcLow::OnBnClickedBtAngleSave)
	ON_BN_CLICKED(IDC_BT_CAM, &CViewCalcLow::OnBnClickedBtCam)
	ON_BN_CLICKED(IDC_BT_ANGLE_ZERO, &CViewCalcLow::OnBnClickedBtAngleZero)
	ON_WM_TIMER()
	
	ON_BN_CLICKED(IDC_BT_LUX_ZERO, &CViewCalcLow::OnBnClickedBtLuxZero)
	ON_STN_CLICKED(IDC_ST_2000, &CViewCalcLow::OnStnClickedSt2000)
	ON_BN_CLICKED(IDC_BT_LUX_INIT, &CViewCalcLow::OnBnClickedBtLuxInit)
	ON_STN_CLICKED(IDC_ST_5000, &CViewCalcLow::OnStnClickedSt5000)
	ON_STN_CLICKED(IDC_ST_8000, &CViewCalcLow::OnStnClickedSt8000)
	ON_STN_CLICKED(IDC_ST_10000, &CViewCalcLow::OnStnClickedSt10000)
	ON_STN_CLICKED(IDC_ST_15000, &CViewCalcLow::OnStnClickedSt15000)
	ON_STN_CLICKED(IDC_ST_20000, &CViewCalcLow::OnStnClickedSt20000)
	ON_STN_CLICKED(IDC_ST_25000, &CViewCalcLow::OnStnClickedSt25000)
	ON_STN_CLICKED(IDC_ST_30000, &CViewCalcLow::OnStnClickedSt30000)
	ON_STN_CLICKED(IDC_ST_35000, &CViewCalcLow::OnStnClickedSt35000)
	ON_STN_CLICKED(IDC_ST_40000, &CViewCalcLow::OnStnClickedSt40000)
	ON_STN_CLICKED(IDC_ST_LE05, &CViewCalcLow::OnStnClickedStLe05)
	ON_STN_CLICKED(IDC_ST_RI05, &CViewCalcLow::OnStnClickedStRi05)
	ON_STN_CLICKED(IDC_ST_UP05, &CViewCalcLow::OnStnClickedStUp05)
	ON_STN_CLICKED(IDC_ST_DN05, &CViewCalcLow::OnStnClickedStDn05)
	ON_STN_CLICKED(IDC_ST_LE01, &CViewCalcLow::OnStnClickedStLe01)
	ON_STN_CLICKED(IDC_ST_RI01, &CViewCalcLow::OnStnClickedStRi01)
	ON_STN_CLICKED(IDC_ST_UP01, &CViewCalcLow::OnStnClickedStUp01)
	ON_STN_CLICKED(IDC_ST_DN01, &CViewCalcLow::OnStnClickedStDn01)
	ON_STN_CLICKED(IDC_ST_ANGLE_ZERO01, &CViewCalcLow::OnStnClickedStAngleZero01)
	ON_BN_CLICKED(IDC_BT_ANGLE_INIT, &CViewCalcLow::OnBnClickedBtAngleInit)
	ON_BN_CLICKED(IDC_BT_LUX_SAVE, &CViewCalcLow::OnBnClickedBtLuxSave)
END_MESSAGE_MAP()


// CViewCalcLow 진단입니다.

#ifdef _DEBUG
void CViewCalcLow::AssertValid() const
{
	CViewMng::AssertValid();
}

#ifndef _WIN32_WCE
void CViewCalcLow::Dump(CDumpContext& dc) const
{
	CViewMng::Dump(dc);
}
#endif
#endif //_DEBUG


// CViewCalcLow 메시지 처리기입니다.


void CViewCalcLow::OnPaint()
{
	CViewMng::OnPaint() ;
	CPaintDC dc(this); // device context for painting
	// TODO: 여기에 메시지 처리기 코드를 추가합니다.
	// 그리기 메시지에 대해서는 CViewMng::OnPaint()을(를) 호출하지 마십시오.
}


void CViewCalcLow::OnInitialUpdate()
{
	CViewMng::OnInitialUpdate();

	
	
	m_ST_UD.SetFont("굴림", 20, 20) ;
	m_ST_LR.SetFont("굴림", 20, 20) ;
	m_ST_CD.SetFont("굴림", 20, 20) ;
	m_ST_HEIGHT.SetFont("굴림", 20, 20) ;

	m_ST_UD.SetBkColor(RGB(166,166,166)) ;
	m_ST_LR.SetBkColor(RGB(166,166,166)) ;
	m_ST_CD.SetBkColor(RGB(166,166,166)) ;
	m_ST_HEIGHT.SetBkColor(RGB(166,166,166)) ;

	m_BT_LUX_SAVE.mf_setUseFont(TRUE) ;
	m_BT_LUX_ZERO.mf_setUseFont(TRUE) ;

	m_BT_ANGLE_SAVE.mf_setUseFont(TRUE) ;
	m_BT_ANGLE_INIT.mf_setUseFont(TRUE) ;

	m_BT_LUX_SAVE.mf_setUseFont(TRUE) ;
	m_BT_LUX_ZERO.mf_setUseFont(TRUE) ;

	m_BT_ANGLE_SAVE.mf_setUseFont(TRUE) ;
	m_BT_ANGLE_INIT.mf_setUseFont(TRUE) ;

	m_BT_LUX_SAVE.mf_setTextFont(20, "굴림") ;
	m_BT_LUX_ZERO.mf_setTextFont(20, "굴림") ;

	m_BT_ANGLE_SAVE.mf_setTextFont(20, "굴림") ;
	m_BT_ANGLE_INIT.mf_setTextFont(20, "굴림") ;

	m_BT_LUX_SAVE.mf_setTextFont(20, "굴림") ;
	m_BT_LUX_ZERO.mf_setTextFont(20, "굴림") ;

	m_BT_ANGLE_SAVE.mf_setTextFont(20, "굴림") ;
	m_BT_ANGLE_INIT.mf_setTextFont(20, "굴림") ;

	m_BT_LUX_INIT.mf_setUseFont(TRUE) ;
	m_BT_LUX_INIT.mf_setTextFont(20, "굴림") ;


	
}


void CViewCalcLow::InitUI()
{



	ma->m_Cam_In.m_bReadCam = TRUE ;
	//m_strImagePath = "image\\Background\\LowCalc.bmp" ;

	m_stOldData = ma->m_stCalibration ;

	for ( int ni = 0 ; ni < 10 ; ni ++)
	{
		if ( ma->m_stCalibration.nLOW__CD[ni] != 0 )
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
		m_ST_CALC_CD[ni].SetFont("굴림", 20, 30) ;
	}


	for ( int ni = 0 ; ni < 8 ; ni ++)
	{
		m_ST_CALC_ANGLE[ni].SetBkTextColor(BUTTON_BK_1, BUTTON_TX_1) ;
		m_ST_CALC_ANGLE[ni].SetFont("굴림", 20, 30) ;
		m_ST_CALC_ANGLE[ni].SetRect(TRUE) ;
	}

	m_ST_CALC_ANGLE_ZERO.SetBkTextColor(BUTTON_BK_1, BUTTON_TX_1) ;
	m_ST_CALC_ANGLE_ZERO.SetFont("굴림", 20, 30) ;

	ma->m_nHorL_Beam = N01 ;
	ma->RefreshAngleData() ;
	ma->RefreshCalcData() ;
	SetTimer(1, 300, NULL) ;

	
}


void CViewCalcLow::DisplayCalcData(Point pt , int nValue) 
{
	//CString strX, strY , strCD;
	CString strBUHOX, strBUHOY ;


	m_nResCD = nValue ;
	m_ptCutoff = pt ;


	int nRes = ma->GetCalcLux(nValue) ;
	m_strCD.Format("%d", nRes)  ;
	
	//////////////////////////////////////////////////////////////////////////
	// 좌우
	//////////////////////////////////////////////////////////////////////////
	double dResAngleX  = 0;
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

	double dResAngleY = 0 ;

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


void CViewCalcLow::OnBnClickedBtMain2()
{
	KillTimer(1) ;
	ma->m_Cam_In.HideWnd() ;
	ma->ShowSelectedView(VIEW_MAIN) ;
}


void CViewCalcLow::OnBnClickedBtAngleSave()
{
	
	if ( IDYES== AfxMessageBox(_T("저장 하시겠습니까?"), MB_YESNO|MB_ICONQUESTION) )
	{
		ma->WriteInIValue("LOW_ANGLE", "LEFT1_X",  ma->m_stCalibration.nLOW_ANGLE_L1_X, "calibration.ini") ;
		ma->WriteInIValue("LOW_ANGLE", "LEFT1_Y",  ma->m_stCalibration.nLOW_ANGLE_L1_Y, "calibration.ini") ;

		ma->WriteInIValue("LOW_ANGLE", "RIGHT1_X", ma->m_stCalibration.nLOW_ANGLE_R1_X, "calibration.ini") ;
		ma->WriteInIValue("LOW_ANGLE", "RIGHT1_Y", ma->m_stCalibration.nLOW_ANGLE_R1_Y, "calibration.ini") ;

		ma->WriteInIValue("LOW_ANGLE", "UP1_X",    ma->m_stCalibration.nLOW_ANGLE_U1_X, "calibration.ini") ;
		ma->WriteInIValue("LOW_ANGLE", "UP1_Y",    ma->m_stCalibration.nLOW_ANGLE_U1_Y, "calibration.ini") ;

		ma->WriteInIValue("LOW_ANGLE", "DOWN1_X",  ma->m_stCalibration.nLOW_ANGLE_D1_X, "calibration.ini") ;
		ma->WriteInIValue("LOW_ANGLE", "DOWN1_Y",  ma->m_stCalibration.nLOW_ANGLE_D1_Y, "calibration.ini") ;

		ma->WriteInIValue("LOW_ANGLE", "LEFT2_X",  ma->m_stCalibration.nLOW_ANGLE_L2_X, "calibration.ini") ;
		ma->WriteInIValue("LOW_ANGLE", "LEFT2_Y",  ma->m_stCalibration.nLOW_ANGLE_L2_Y, "calibration.ini") ;

		
		ma->WriteInIValue("LOW_ANGLE", "RIGHT2_X", ma->m_stCalibration.nLOW_ANGLE_R2_X, "calibration.ini") ;
		ma->WriteInIValue("LOW_ANGLE", "RIGHT2_Y", ma->m_stCalibration.nLOW_ANGLE_R2_Y, "calibration.ini") ;

		
		ma->WriteInIValue("LOW_ANGLE", "UP2_X",    ma->m_stCalibration.nLOW_ANGLE_U2_X, "calibration.ini") ;
		ma->WriteInIValue("LOW_ANGLE", "UP2_Y",    ma->m_stCalibration.nLOW_ANGLE_U2_Y, "calibration.ini") ;

		
		ma->WriteInIValue("LOW_ANGLE", "DOWN2_X",  ma->m_stCalibration.nLOW_ANGLE_D2_X, "calibration.ini") ;
		ma->WriteInIValue("LOW_ANGLE", "DOWN2_Y",  ma->m_stCalibration.nLOW_ANGLE_D2_Y, "calibration.ini") ;

		ma->WriteInIValue("LOW_ANGLE", "ZEROX",  ma->m_stCalibration.nHIGH_ZERO_X, "calibration.ini") ;
		ma->WriteInIValue("LOW_ANGLE", "ZEROY",  ma->m_stCalibration.nHIGH_ZERO_Y, "calibration.ini") ;
	}


}

void CViewCalcLow::OnBnClickedBtLuxInit()
{
	if ( IDYES== AfxMessageBox(_T("초기화 하시겠습니까?"), MB_YESNO|MB_ICONQUESTION) )
	{
		ma->ReadCalFileLowCD() ;
	}
}



void CViewCalcLow::OnBnClickedBtCam()
{
	ma->m_pDlgInCam->ShowCam() ;	
}


void CViewCalcLow::OnBnClickedBtAngleZero()
{
	m_ST_CALC_ANGLE_ZERO.SetBkTextColor(BUTTON_BK_2, BUTTON_TX_2) ;
	if ( IDYES== AfxMessageBox(_T("영점 교정 하시겠습니까?"), MB_YESNO|MB_ICONQUESTION) )
	{

		ma->m_stCalibration.nLOW_ZERO_X = m_ptCutoff.x ;
		ma->m_stCalibration.nLOW_ZERO_Y = m_ptCutoff.y ;
		ma->RefreshAngleData() ;
	}
	m_ST_CALC_ANGLE_ZERO.SetBkTextColor(BUTTON_BK_1, BUTTON_TX_1) ;
}


void CViewCalcLow::OnTimer(UINT_PTR nIDEvent)
{
	if(nIDEvent == 1 )
	{
		m_ST_LR.SetText(m_strX) ;
		m_ST_UD.SetText(m_strY) ;

		m_ST_CD.SetText(m_strCD) ;

	}

	CViewMng::OnTimer(nIDEvent);
}


void CViewCalcLow::OnBnClickedBtLuxZero()
{
	if ( IDYES== AfxMessageBox(_T("영점 교정 하시겠습니까?"), MB_YESNO|MB_ICONQUESTION) )
	{
		ma->m_stCalibration.nLOW_CD_ZERO = m_nResCD ;
		ma->RefreshCalcData() ;
	}

}


void CViewCalcLow::OnStnClickedSt2000()
{
	ClickCalcCDBtn(&m_ST_CALC_CD[0], 0) ;
}

void CViewCalcLow::OnStnClickedSt5000()
{
	ClickCalcCDBtn(&m_ST_CALC_CD[1], 1) ;
}


void CViewCalcLow::OnStnClickedSt8000()
{
	ClickCalcCDBtn(&m_ST_CALC_CD[2], 2) ;
}


void CViewCalcLow::OnStnClickedSt10000()
{
	ClickCalcCDBtn(&m_ST_CALC_CD[3], 3) ;
}


void CViewCalcLow::OnStnClickedSt15000()
{
	ClickCalcCDBtn(&m_ST_CALC_CD[4], 4) ;
}


void CViewCalcLow::OnStnClickedSt20000()
{
	ClickCalcCDBtn(&m_ST_CALC_CD[5], 5) ;
}


void CViewCalcLow::OnStnClickedSt25000()
{
	ClickCalcCDBtn(&m_ST_CALC_CD[6], 6) ;
}


void CViewCalcLow::OnStnClickedSt30000()
{
	ClickCalcCDBtn(&m_ST_CALC_CD[7], 7) ;
}


void CViewCalcLow::OnStnClickedSt35000()
{
	ClickCalcCDBtn(&m_ST_CALC_CD[8], 8) ;
}


void CViewCalcLow::OnStnClickedSt40000()
{
	ClickCalcCDBtn(&m_ST_CALC_CD[9], 9) ;
}



void CViewCalcLow::ClickCalcAngle(CColorStatic *pStatic, int nIndex)
{

	pStatic->SetBkTextColor(BUTTON_BK_2, BUTTON_TX_2) ;
	ma->SLEEPS(300) ;
	pStatic->SetBkTextColor(BUTTON_BK_1, BUTTON_TX_1) ;

}

void CViewCalcLow::OnStnClickedStLe05()
{
	ClickCalcAngle(&m_ST_CALC_ANGLE[0], 0) ;
	ma->m_stCalibration.nLOW_ANGLE_L1_X = m_ptCutoff.x ;
	ma->m_stCalibration.nLOW_ANGLE_L1_Y = m_ptCutoff.y ;
	ma->RefreshAngleData() ;
}


void CViewCalcLow::OnStnClickedStRi05()
{
	ClickCalcAngle(&m_ST_CALC_ANGLE[1], 1) ;
	ma->m_stCalibration.nLOW_ANGLE_R1_X = m_ptCutoff.x ;
	ma->m_stCalibration.nLOW_ANGLE_R1_Y = m_ptCutoff.y ;
	ma->RefreshAngleData() ;
}


void CViewCalcLow::OnStnClickedStUp05()
{
	ClickCalcAngle(&m_ST_CALC_ANGLE[2], 2) ;
	ma->m_stCalibration.nLOW_ANGLE_U1_X = m_ptCutoff.x ;
	ma->m_stCalibration.nLOW_ANGLE_U1_Y = m_ptCutoff.y ;
	ma->RefreshAngleData() ;
}


void CViewCalcLow::OnStnClickedStDn05()
{
	ClickCalcAngle(&m_ST_CALC_ANGLE[3], 3) ;
	ma->m_stCalibration.nLOW_ANGLE_D1_X = m_ptCutoff.x ;
	ma->m_stCalibration.nLOW_ANGLE_D1_Y = m_ptCutoff.y ;
	ma->RefreshAngleData() ;
}


void CViewCalcLow::OnStnClickedStLe01()
{
	ClickCalcAngle(&m_ST_CALC_ANGLE[4], 4) ;
	ma->m_stCalibration.nLOW_ANGLE_L2_X = m_ptCutoff.x ;
	ma->m_stCalibration.nLOW_ANGLE_L2_Y = m_ptCutoff.y ;
	ma->RefreshAngleData() ;
}


void CViewCalcLow::OnStnClickedStRi01()
{
	ClickCalcAngle(&m_ST_CALC_ANGLE[5], 5) ;
	ma->m_stCalibration.nLOW_ANGLE_R2_X = m_ptCutoff.x ;
	ma->m_stCalibration.nLOW_ANGLE_R2_Y = m_ptCutoff.y ;
	ma->RefreshAngleData() ;
}


void CViewCalcLow::OnStnClickedStUp01()
{
	ClickCalcAngle(&m_ST_CALC_ANGLE[6], 6) ;
	ma->m_stCalibration.nLOW_ANGLE_U2_X = m_ptCutoff.x ;
	ma->m_stCalibration.nLOW_ANGLE_U2_Y = m_ptCutoff.y ;
	ma->RefreshAngleData() ;
}


void CViewCalcLow::OnStnClickedStDn01()
{
	ClickCalcAngle(&m_ST_CALC_ANGLE[7], 7) ;
	ma->m_stCalibration.nLOW_ANGLE_D2_X = m_ptCutoff.x ;
	ma->m_stCalibration.nLOW_ANGLE_D2_Y = m_ptCutoff.y ;
	ma->RefreshAngleData() ;
}


void CViewCalcLow::OnStnClickedStAngleZero01()
{
	m_ST_CALC_ANGLE_ZERO.SetBkTextColor(BUTTON_BK_2, BUTTON_TX_2) ;
	if ( IDYES== AfxMessageBox(_T("영점 교정 하시겠습니까?"), MB_YESNO|MB_ICONQUESTION) )
	{

		ma->m_stCalibration.nLOW_ZERO_X = m_ptCutoff.x ;
		ma->m_stCalibration.nLOW_ZERO_Y = m_ptCutoff.y ;
		ma->RefreshAngleData() ;
	}
	m_ST_CALC_ANGLE_ZERO.SetBkTextColor(BUTTON_BK_1, BUTTON_TX_1) ;

}


void CViewCalcLow::OnBnClickedBtAngleInit()
{
	if ( IDYES== AfxMessageBox(_T("초기화 하시겠습니까?"), MB_YESNO|MB_ICONQUESTION) )
	{
		ma->ReadCalFileLowAngle() ;
	}

}


void CViewCalcLow::OnBnClickedBtLuxSave()
{
	if ( IDYES== AfxMessageBox(_T("저장 하시겠습니까?"), MB_YESNO|MB_ICONQUESTION) )
	{
		ma->WriteInIValue("LOW_CD", "ZERO",  ma->m_stCalibration.nLOW_CD_ZERO, "calibration.ini") ;
		ma->WriteInIValue("LOW_CD", "2000",  ma->m_stCalibration.nLOW__CD[0], "calibration.ini") ;
		ma->WriteInIValue("LOW_CD", "5000",  ma->m_stCalibration.nLOW__CD[1], "calibration.ini") ;
		ma->WriteInIValue("LOW_CD", "8000",  ma->m_stCalibration.nLOW__CD[2], "calibration.ini") ;
		ma->WriteInIValue("LOW_CD", "10000", ma->m_stCalibration.nLOW__CD[3], "calibration.ini") ;
		ma->WriteInIValue("LOW_CD", "15000", ma->m_stCalibration.nLOW__CD[4], "calibration.ini") ;
		
	}
}



void CViewCalcLow::ClickCalcCDBtn(CColorStatic	*pStatic, int nIndex)
{
	UpdateData(TRUE) ;

	if ( m_nBTStatus[nIndex] == 0 )  // 기본;
	{
		m_nBTStatus[nIndex] = 1 ;
		ma->m_stCalibration.nLOW__CD[nIndex]         	= ma->ReadInIValueInt("LOW_CD", ma->m_arrLOW_CD[nIndex], "Calibration.ini") ;

	}
	else if ( m_nBTStatus[nIndex] == 1 ) // 파랑;
	{
		m_nBTStatus[nIndex] = 2 ;
		ma->m_stCalibration.nLOW__CD[nIndex] = m_nResCD ;

	}
	else							// Disable;
	{
		m_nBTStatus[nIndex] = 0  ;
		ma->m_stCalibration.nLOW__CD[nIndex] = 0 ;	
	}

	SetButtonColor(&m_ST_CALC_CD[nIndex], m_nBTStatus[nIndex]) ;

	ma->RefreshCalcData() ;
}

void CViewCalcLow::SetButtonColor(CColorStatic	*pStatic, int nStatus)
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
