
#include "stdafx.h"
#include "KI-HLT.h"
#include "ViewMesure.h"
#include <math.h>
IMPLEMENT_DYNCREATE(CViewMesure, CFormView)
CViewMesure::CViewMesure()
	: CViewMng(CViewMesure::IDD)
{

}
CViewMesure::~CViewMesure()
{

}

void CViewMesure::DoDataExchange(CDataExchange* pDX)
{
	CViewMng::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_ST_NAME, m_ST_NAME);
	DDX_Text(pDX, IDC_ST_NAME, m_strNAME);
	DDX_Control(pDX, IDC_BT_MAIN, m_BT_MAIN);
	DDX_Control(pDX, IDC_BT_NEXT, m_BT_NEXT);

	DDX_Control(pDX, IDC_ST_TEMP1, m_ST_TEMP1);
	DDX_Control(pDX, IDC_ST_TEMP2, m_ST_TEMP2);
	DDX_Control(pDX, IDC_ST_TEMP3, m_ST_TEMP3);
	DDX_Control(pDX, IDC_ST_TEMP4, m_ST_TEMP4);

	DDX_Control(pDX, IDC_ST_UD, m_ST_UD);
	DDX_Control(pDX, IDC_ST_LR, m_ST_LR);
	DDX_Control(pDX, IDC_ST_CD, m_ST_CD);
	DDX_Control(pDX, IDC_ST_HE, m_ST_HE);

	DDX_Control(pDX, IDC_ST_RESULT_CD, m_ST_RESULT_CD);
	DDX_Control(pDX, IDC_ST_RESULT_UD, m_ST_RESULT_UD);
	DDX_Control(pDX, IDC_ST_RESULT_LR, m_ST_RESULT_LR);
	DDX_Control(pDX, IDC_ST_IMAGE, m_ST_IMAGE);
	DDX_Control(pDX, IDC_BT_ZOOMIN, m_BT_ZOOMIN);
	DDX_Control(pDX, IDC_BT_ZOOMOUT, m_BT_ZOOMOUT);

	DDX_Control(pDX, IDC_ST_DATA, m_ST_DATA);

	DDX_Text(pDX, IDC_ST_DATA, m_strData);


}

BEGIN_MESSAGE_MAP(CViewMesure, CViewMng)
	ON_BN_CLICKED(IDC_BT_MAIN, &CViewMesure::OnBnClickedBtMain)
	ON_WM_PAINT()
	ON_BN_CLICKED(IDC_BT_NEXT, &CViewMesure::OnBnClickedBtNext)
	ON_STN_DBLCLK(IDC_ST_NAME, &CViewMesure::OnStnDblclickStName)
	ON_BN_CLICKED(IDC_BT_CHANGE_UNIT, &CViewMesure::OnBnClickedBtChangeUnit)
	
	ON_WM_TIMER()
	ON_STN_CLICKED(IDC_ST_NAME, &CViewMesure::OnStnClickedStName)
	ON_BN_CLICKED(IDC_BUTTON3, &CViewMesure::OnBnClickedButton3)
	ON_BN_CLICKED(IDC_BUTTON4, &CViewMesure::OnBnClickedButton4)
	ON_BN_CLICKED(IDC_BT_ZOOMIN, &CViewMesure::OnBnClickedBtZoomin)
	ON_BN_CLICKED(IDC_BT_ZOOMOUT, &CViewMesure::OnBnClickedBtZoomout)
	ON_STN_DBLCLK(IDC_ST_HE, &CViewMesure::OnStnDblclickStHe)
	ON_STN_DBLCLK(IDC_ST_UD, &CViewMesure::OnStnDblclickStUd)
	ON_WM_CTLCOLOR()
END_MESSAGE_MAP()

void CViewMesure::OnBnClickedBtMain()
{
	KillTimer(1) ;

	ma->m_Cam_In.HideWnd() ;
	ma->ShowSelectedView(VIEW_ALIGN) ;
}

void CViewMesure::OnPaint()
{
	CViewMng::OnPaint() ;

	CPaintDC dc(this); 
}

void CViewMesure::InitHighLamp()
{
	if( ma->m_bBike && ma->m_nDS == 1) 
	{
		m_nSTD_CD = atoi(ma->m_stSTDData.H_CD_1DS );
		m_nSTD_UP = atoi(ma->m_stSTDData.H_AN_L_U) ;
		m_nSTD_DN = atoi(ma->m_stSTDData.H_AN_L_D) ;
		m_nSTD_LE = atoi(ma->m_stSTDData.H_AN_L_L) ;
		m_nSTD_RI = atoi(ma->m_stSTDData.H_AN_L_R) ;
		m_ST_HE.SetWindowTextA(ma->m_tbl_ResultH.strHEIGHT_L);
		//m_strImagePath = "image\\Background\\MeasureLeft.bmp" ;

		ma->m_nLorR = 0  ;
		return ;
	}

	if ( ma->m_nDS == N00 ) 	m_nSTD_CD = atoi(ma->m_stSTDData.H_CD_2DS );
	else						m_nSTD_CD = atoi(ma->m_stSTDData.H_CD_4DS );


	if ((ma->m_stConfig.strPriority == "0" && ma->m_nStep == N01 ) ||  (ma->m_stConfig.strPriority == "1" && ma->m_nStep == N02 ) ) // 좌선행 1 우선행 2;
	{
		// 좌램프;
		m_nSTD_UP = atoi(ma->m_stSTDData.H_AN_L_U) ;
		m_nSTD_DN = atoi(ma->m_stSTDData.H_AN_L_D) ;
		m_nSTD_LE = atoi(ma->m_stSTDData.H_AN_L_L) ;
		m_nSTD_RI = atoi(ma->m_stSTDData.H_AN_L_R) ;

		//m_strImagePath = "image\\Background\\MeasureLeft.bmp" ;

		
		m_ST_HE.SetWindowTextA(ma->m_tbl_ResultH.strHEIGHT_L);

		ma->m_nLorR = 0  ;
	}
	else
	{
		// 우램프 ;
		m_nSTD_UP = atoi(ma->m_stSTDData.H_AN_R_U) ;
		m_nSTD_DN = atoi(ma->m_stSTDData.H_AN_R_D) ;
		m_nSTD_LE = atoi(ma->m_stSTDData.H_AN_R_L) ;
		m_nSTD_RI = atoi(ma->m_stSTDData.H_AN_R_R) ;

		
		//m_strImagePath = "image\\Background\\MeasureRight.bmp" ;
		
		m_ST_HE.SetWindowTextA(ma->m_tbl_ResultH.strHEIGHT_R);
		
		ma->m_nLorR = 1 ;
	}
	
	//TRACE("") ;
}
void CViewMesure::InitLowLamp()
{
	m_nSTD_CD = atoi(ma->m_stSTDData.L_CD_MIN) ;

	if (   (ma->m_stConfig.strPriority == "0" && ma->m_nStep == N01 ) ||  (ma->m_stConfig.strPriority == "1" && ma->m_nStep == N02 ) ) // 좌선행 1 우선행 2;
	{
		ma->GetLowStdValue(atoi(ma->m_tbl_ResultL.strHEIGHT_L), m_nSTD_UP, m_nSTD_DN) ;
		//m_strImagePath = "image\\Background\\MeasureLeft.bmp" ;

		
		m_ST_HE.SetWindowTextA(ma->m_tbl_ResultL.strHEIGHT_L);

		ma->m_nLorR = 0  ;
	}
	else
	{
		ma->GetLowStdValue(atoi(ma->m_tbl_ResultL.strHEIGHT_R), m_nSTD_UP, m_nSTD_DN) ;
		//m_strImagePath = "image\\Background\\MeasureRight.bmp" ;

		
		
		m_ST_HE.SetWindowTextA(ma->m_tbl_ResultL.strHEIGHT_R);
		ma->m_nLorR = 1  ;
	}

	m_nSTD_LE = -10 ;
	m_nSTD_RI = +10 ;

}
void CViewMesure::InitUI() 
{
	ma->m_Cam_In.SetDrawWnd(&m_ST_IMAGE) ;
	ma->m_Cam_In.m_bReadCam = TRUE ;

	m_nDegLR = N00;
	m_nMinLR = N00;
	m_nDegUD = N00;
	m_nMinUD = N00;
	m_dDegreen = N00 ;
	//m_nCD = N00 ;

	m_nSTD_UP = N00 ;
	m_nSTD_DN = N00 ;
	m_nSTD_LE = N00 ;
	m_nSTD_RI = N00 ;
	m_nSTD_CD = N00 ;

//	m_strBuhoLR = "" ;
//	m_strBuhoUD = "" ;

	if ( ma->m_nHorL_Beam == 0)
	{
		InitHighLamp() ;

	}
	else
	{
		InitLowLamp() ;
	}

	
	SetTimer(1, 400, NULL) ;

}

void CViewMesure::OnInitialUpdate()
{
	CViewMng::OnInitialUpdate();

// 	
	m_ST_UD.SetBkColor(RGB(166,166,166)) ;
	m_ST_LR.SetBkColor(RGB(166,166,166)) ;
	m_ST_CD.SetBkColor(RGB(166,166,166)) ;
	m_ST_HE.SetBkColor(RGB(166,166,166)) ;

	m_ST_UD.SetFont("고딕", 80, 80) ;
	m_ST_LR.SetFont("고딕", 80, 80) ;
	m_ST_CD.SetFont("고딕", 80, 80) ;
	m_ST_HE.SetFont("고딕", 80, 80) ;


	

}
void CViewMesure::MakeResultData(Ctbl_Result *pData, int nLorR)
{
//	double dUD, dLR  ;
	//dUD = ma->DegreeMinToCM(m_nDegUD, m_nMinUD ) ;
	//dLR = ma->DegreeMinToCM(m_nDegLR, m_nMinLR ) ;
	if ( nLorR == 0 ) // 좌
	{
		pData->strL_CD.Format("%d", m_nResCD ) ;
		pData->strL_LR.Format("%s%.1f",m_strBUHOX, m_dResCMX) ;
		pData->strL_UD.Format("%s%.1f",m_strBUHOY, m_dResCMY) ;

		if ( m_nSTD_CD < m_nResCD )
			pData->strL_CD_PAN = "OK";
		else
			pData->strL_CD_PAN = "NG";

		if ( m_ptHotPoing.x <= ma->m_nH_Ang_Val_L[0] ) // 좌 일경우 ;
		{
			if ( m_nSTD_LE > m_dResCMX ) // 좌 기준치 보다 작으면 합격
				pData->strL_LR_PAN = "OK";
			else
				pData->strL_LR_PAN = "NG";
		}
		else if ( m_ptHotPoing.x > ma->m_nH_Ang_Val_L[0] )
		{
			if ( m_nSTD_RI > m_dResCMX )
				pData->strL_LR_PAN = "OK";
			else
				pData->strL_LR_PAN = "NG";
		}
		/////////////////////////////////////////////
		if ( m_ptHotPoing.y <= ma->m_nH_Ang_Val_U[0] )
		{
			if ( m_nSTD_UP > m_dResCMY )	pData->strL_UD_PAN = "OK";	
			else							pData->strL_UD_PAN = "NG";	
			
		}
		else if ( m_ptHotPoing.y > ma->m_nH_Ang_Val_U[0] )
		{
			if ( m_nSTD_DN > m_dResCMY )	pData->strL_UD_PAN = "OK";	
			else							pData->strL_UD_PAN = "NG";	
		}
	}
	else
	{
		pData->strR_CD.Format("%d",   m_nResCD ) ;
		pData->strR_LR.Format("%s%.1f", m_strBUHOX, m_dResCMX) ;
		pData->strR_UD.Format("%s%.1f", m_strBUHOY, m_dResCMY) ;

		if ( m_nSTD_CD < m_nResCD )			pData->strR_CD_PAN = "OK";
		else								pData->strR_CD_PAN = "NG";


		if ( m_ptHotPoing.x <= ma->m_nH_Ang_Val_L[0] ) // 좌 일경우 ;
		{
			if ( m_nSTD_LE > m_dResCMX ) // 좌 기준치 보다 작으면 합격;
				pData->strR_LR_PAN = "OK";
			else
				pData->strR_LR_PAN = "NG";
		}
		else if ( m_ptHotPoing.x > ma->m_nH_Ang_Val_L[0] )
		{
			if ( m_nSTD_RI > m_dResCMX )
				pData->strR_LR_PAN = "OK";
			else
				pData->strR_LR_PAN = "NG";
		}
		/////////////////////////////////////////////



		if ( m_ptHotPoing.y <= ma->m_nH_Ang_Val_U[0] )
		{
			if ( m_nSTD_UP > m_dResCMY )
				pData->strR_UD_PAN = "OK";	
			else
				pData->strR_UD_PAN = "NG";	


		}
		else if ( m_ptHotPoing.y > ma->m_nH_Ang_Val_U[0] )
		{
			if ( m_nSTD_DN > m_dResCMY )
				pData->strR_UD_PAN = "OK";	
			else
				pData->strR_UD_PAN = "NG";	
		}

	}
	
}

void CViewMesure::OnStnDblclickStName()
{
	ma->m_pDlgSimul->ShowSimul() ;
}




void CViewMesure::UpdateDisplayDeg() 
{
// 	double dTempLR, dTempUD ;
// 
// 	dTempLR = fabs(ma->m_fLR) ;
// 	dTempUD = fabs(ma->m_fUD) ;
// 	double dTemp ;
// 
// 	dTemp = ma->CMToDegree(dTempUD) ;
// 
// 	ma->DegreeToDegMin(dTemp, m_nDegLR, m_nMinLR) ;
// 	m_strUD.Format("%s %d˚.%2d'", m_strBuhoUD, m_nDegLR, m_nMinLR) ;
// 
// 	dTemp = ma->CMToDegree(dTempLR) ;
// 	ma->DegreeToDegMin(dTemp, m_nDegUD, m_nMinUD) ;
// 	m_strLR.Format("%s %d˚.%2d'", m_strBuhoLR, m_nDegUD, m_nMinUD) ;

}
void CViewMesure::UpdateDisplayCm() 
{
// 	m_strLR.Format("%s %.1f", m_strBuhoLR, fabs(ma->m_fLR)) ;
// 	m_strUD.Format("%s %.1f", m_strBuhoUD, fabs(ma->m_fUD)) ;
}
void CViewMesure::UpdateDisplay() 
{
	
	
// 	if ( ma->m_fUD > 0 )	    m_strBuhoUD = "상" ;
// 	else if ( ma->m_fUD < 0) 	m_strBuhoUD = "하" ;
// 
// 	if ( ma->m_fLR > 0 )		m_strBuhoLR = "우" ;
// 	else if ( ma->m_fLR < 0) 	m_strBuhoLR = "좌" ;
// 
// 	if ( ma->m_stConfig.strDisplayType == "0") // DEG
// 	{
// 		UpdateDisplayDeg() ;
// 	}
// 	else
// 	{
// 		UpdateDisplayCm() ;
// 	}
// 
// 	m_nCD = ma->m_ulCD ;
// 	m_strCD.Format("%d", ma->m_ulCD) ;
// 
// 	m_ST_UD.SetText(m_strUD) ;
// 	m_ST_LR.SetText(m_strLR) ;
// 	m_ST_CD.SetText(m_strCD) ;
// 
// 
// 	UpdatePanjung() ;
// 
// 	Invalidate(FALSE) ;
}

void CViewMesure::UpdatePanjung()
{
// 	int nUD = atoi(m_strUD) ;
// 	int nLR = atoi(m_strLR) ;
// 	if ( m_nSTD_CD <= m_nCD )	m_strCDPAN = "광도 OK" ;
// 	else						m_strCDPAN = "광도 NG" ;
// 
// 	if ( m_nSTD_DN <= ma->m_fUD &&m_nSTD_UP >= ma->m_fUD) m_strUDPAN = "상하 OK" ;
// 	else									  m_strUDPAN = "상하 NG" ;
// 
// 	if ( m_nSTD_LE <= ma->m_fLR &&m_nSTD_RI >= ma->m_fLR) m_strLRPAN = "좌우 OK" ;
// 	else									  m_strLRPAN = "좌우 NG" ;

// 	m_ST_RESULT_CD.SetWindowTextA(m_strCDPAN) ;
// 	m_ST_RESULT_UD.SetWindowTextA(m_strUDPAN) ;
// 	m_ST_RESULT_LR.SetWindowTextA(m_strLRPAN) ;

// 	m_ST_RESULT_CD.SetText(m_strCDPAN) ;
// 	m_ST_RESULT_UD.SetText(m_strUDPAN) ;
// 	m_ST_RESULT_LR.SetText(m_strLRPAN) ;

// 	CRect Rect ;
// 	m_ST_RESULT_CD.GetWindowRect(&Rect);
// 	ScreenToClient(&Rect);
// 	InvalidateRect(Rect);
// 
// 	m_ST_RESULT_UD.GetWindowRect(&Rect);
// 	ScreenToClient(&Rect);
// 	InvalidateRect(Rect);
// 
// 	m_ST_RESULT_LR.GetWindowRect(&Rect);
// 	ScreenToClient(&Rect);
// 	InvalidateRect(Rect);

}

void CViewMesure::OnBnClickedBtChangeUnit()
{
	if ( ma->m_stConfig.strDisplayType ==  "1" )		ma->m_stConfig.strDisplayType = "0" ;
	else												ma->m_stConfig.strDisplayType = "1" ;

	//m_ST_RESULT_CD.SetBKColorEx(GREEN) ;
	//m_ST_RESULT_CD.SetTextColorEx(RED) ;
	
}

void CViewMesure::NextButton()
{
	// 이륜차 단일 램프 경우 ;
	KillTimer(1) ;
	ma->m_Cam_In.HideWnd() ;

	if( ma->m_bBike && ma->m_nDS == 1) 
	{
		if ( ma->m_nHorL_Beam == 0)  // 하이빔 ;
		{
			MakeResultData(&ma->m_tbl_ResultH, 0)  ;
			ma->m_Database.InsertResult(&ma->m_tbl_ResultH, 0) ;
		}
		else						// 로우빔;
		{
			MakeResultData(&ma->m_tbl_ResultL, 0)  ;
			ma->m_Database.InsertResult(&ma->m_tbl_ResultL, 1) ;
		}
		ma->ShowSelectedView(VIEW_RESULT) ;
		return ;
	}

	if ( ma->m_nStep == N01 ) // 첫번째
	{

		if ( ma->m_stConfig.strPriority == "0" ) //좌 선행
		{
			if ( ma->m_nHorL_Beam == 0) MakeResultData(&ma->m_tbl_ResultH, 0)  ;
			else						MakeResultData(&ma->m_tbl_ResultL, 0)  ;
		}
		else // 우 선행
		{
			if ( ma->m_nHorL_Beam == 0) MakeResultData(&ma->m_tbl_ResultH, 1)  ;
			else						MakeResultData(&ma->m_tbl_ResultL, 1)  ;
		}

		ma->m_nStep = N02 ;		
		ma->ShowSelectedView(VIEW_ALIGN) ;
		
		
	}
	else if ( ma->m_nStep == N02 ) // 두번째
	{

		if ( ma->m_stConfig.strPriority == "0" ) //좌 선행
		{
			if ( ma->m_nHorL_Beam == 0) MakeResultData(&ma->m_tbl_ResultH, 1)  ;
			else						MakeResultData(&ma->m_tbl_ResultL, 1)  ;
		}
		else // 우 선행
		{
			if ( ma->m_nHorL_Beam == 0) MakeResultData(&ma->m_tbl_ResultH, 0)  ;
			else				   MakeResultData(&ma->m_tbl_ResultL, 0)  ;
		}

		ma->m_nStep = N00 ;

		if ( ma->m_nHorL_Beam == 0)
		{
			if ( ma->m_tbl_ResultH.strL_CD_PAN == "OK" && ma->m_tbl_ResultH.strL_UD_PAN == "OK" && ma->m_tbl_ResultH.strL_LR_PAN == "OK" &&
				ma->m_tbl_ResultH.strR_CD_PAN == "OK" && ma->m_tbl_ResultH.strR_UD_PAN == "OK" && ma->m_tbl_ResultH.strR_LR_PAN == "OK")
			{
				ma->m_tbl_ResultH.strTOTALPAN = "OK" ;
			}
			else
			{
				ma->m_tbl_ResultH.strTOTALPAN = "NG" ;
			}
			ma->m_Database.InsertResult(&ma->m_tbl_ResultH, 0) ;

		}
		else 
		{
			if ( ma->m_tbl_ResultL.strL_CD_PAN == "OK" && ma->m_tbl_ResultL.strL_UD_PAN == "OK" && ma->m_tbl_ResultL.strL_LR_PAN == "OK" &&
				ma->m_tbl_ResultL.strR_CD_PAN == "OK" && ma->m_tbl_ResultL.strR_UD_PAN == "OK" && ma->m_tbl_ResultL.strR_LR_PAN == "OK")
			{
				ma->m_tbl_ResultL.strTOTALPAN = "OK" ;
			}
			else
			{
				ma->m_tbl_ResultL.strTOTALPAN = "NG" ;
			}
			ma->m_Database.InsertResult(&ma->m_tbl_ResultL, 1) ;
		}

		ma->SLEEPS(100) ;


		Ctbl_Result cResult;
		//ma->m_Database.FindHLTData(&cResult, ma->m_selectCarName, 0);

		ma->m_Database.FindHLTDataFromJSNO(&cResult, ma->m_tbl_CarInfo.strJSNO, 0) ;

		if ( ma->m_bKimcServer )
		{
			ma->SendResDataKimc(&cResult) ;
			
		}
		else
		{
			ma->SendResData(cResult.strJSNO, cResult.strC_NO, 
				cResult.strL_UD, cResult.strL_LR, cResult.strL_CD,
				cResult.strR_UD, cResult.strR_LR, cResult.strR_CD,
				cResult.strKIND) ;

		}
		

		
		ma->ShowSelectedView(VIEW_RESULT) ;
	}
}

void CViewMesure::OnBnClickedBtNext()
{
	
	NextButton() ;
}




void CViewMesure::DisplayMeasureData(Point pt , int nValue) 
{
	CString strX, strY , strCD;
	 
	m_nResCD = nValue ;
	m_ptHotPoing = pt ;
	 
	m_nResCD = ma->GetCalcLux(nValue) ;
	m_strCD.Format("%d", m_nResCD)  ;


	if ( pt.x <= ma->m_nH_Ang_Val_L[0] )
	{
		m_strBUHOX = "좌" ;
		m_dResCMX = ma->dCalcDataL(pt.x) ;
	}
	else if ( pt.x > ma->m_nH_Ang_Val_L[0] )
	{
		m_strBUHOX = "우" ;
		m_dResCMX = ma->dCalcDataR(pt.x) ;
	}

	if ( pt.y <= ma->m_nH_Ang_Val_U[0] )
	{
		m_strBUHOY = "상" ;
		m_dResCMY = ma->dCalcDataU(pt.y) ;
	}
	else if ( pt.y > ma->m_nH_Ang_Val_U[0] )
	{
		m_strBUHOY = "하" ;
		m_dResCMY = ma->dCalcDataD(pt.y) ;
	}


	if ( m_dResCMX > 60 )
		m_dResCMX = 61.4 ;

	if ( m_dResCMY > 60 )
		m_dResCMY = 61.4 ;


	m_strX.Format("%s %.1fcm", m_strBUHOX, fabs(m_dResCMX)) ;
	m_strY.Format("%s %.1fcm", m_strBUHOY, fabs(m_dResCMY)) ;

	if ( ma->m_stConfig.strDisplayType == "0") // DEG
	{
		
		int nDegX, nMinX ;
		double dDegX = (((m_dResCMX ) * DEGREE_P) / 60) ;
		ma->DegreeToDegMin(dDegX, nDegX, nMinX) ;
		m_strX.Format("%s %d˚%02d'",m_strBUHOX,  abs(nDegX), abs(nMinX)) ;

		//////////////////////////////////////////////////////////////////////////
		//상하
		//////////////////////////////////////////////////////////////////////////

		int nDegY, nMinY ;
		double dDegY = (((m_dResCMY ) * DEGREE_P) / 60) ;
		ma->DegreeToDegMin(dDegY, nDegY, nMinY) ;
		m_strY.Format("%s %d˚%02d'",m_strBUHOY,  abs(nDegY), abs(nMinY)) ;
	}
	else
	{
		m_strX.Format("%s %.1fcm", m_strBUHOX, fabs(m_dResCMX)) ;
		m_strY.Format("%s %.1fcm", m_strBUHOY, fabs(m_dResCMY)) ;
	}
	
}

void CViewMesure::OnTimer(UINT_PTR nIDEvent)
{
	if (nIDEvent == 1)
	{
		m_ST_LR.SetText(m_strX) ;
		m_ST_UD.SetText(m_strY) ;
		m_ST_CD.SetText(m_strCD) ;

		m_ST_DATA.SetWindowTextA(m_strData) ;
	}

	CViewMng::OnTimer(nIDEvent);
}


void CViewMesure::OnStnClickedStName()
{
	// TODO: 여기에 컨트롤 알림 처리기 코드를 추가합니다.;
}

void CViewMesure::OnBnClickedButton3()
{
	CTime cCurrentTime = CTime::GetCurrentTime();

	CString strToday;
	strToday.Format("%02d-%02d-%02d.bmp",cCurrentTime.GetHour(), cCurrentTime.GetMinute(), cCurrentTime.GetSecond());
	imwrite((LPCTSTR)strToday, ma->m_Cam_In.m_src) ;


}

void CViewMesure::OnBnClickedButton4()
{
	ma->m_pDlgParam->ShowParam() ;
}

void CViewMesure::OnBnClickedBtZoomin()
{
	if ( ma->m_stCamSet.dIn_Scope == 5 ) return ;
	ma->m_stCamSet.dIn_Scope = ma->m_stCamSet.dIn_Scope + 1 ;
	ma->SaveCamFile() ;
}

void CViewMesure::OnBnClickedBtZoomout()
{
	if ( ma->m_stCamSet.dIn_Scope == 1 ) return; 
	ma->m_stCamSet.dIn_Scope = ma->m_stCamSet.dIn_Scope - 1 ;
	ma->SaveCamFile() ;
}
void CViewMesure::SetData(float nX, float nY, int nXHot, int nYHot , int nValue) 
{
	m_strData.Format("CutX = %.1f CutY= %.1f HotX = %d HotY = %d value = %d", nX, nY, nXHot, nYHot, nValue) ;
	//m_ST_DATA.SetWindowTextA(m_strData) ;
	//UpdateData(FALSE) ;
}

void CViewMesure::OnStnDblclickStHe()
{
	ma->m_pDlgParam->ShowParam() ;
}

void CViewMesure::OnStnDblclickStUd()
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

void CViewMesure::ColorChangeCD(CDC *pDC, CWnd *pWnd)
{
	COLORREF crRef  ;
	crRef = RGB(0,0,0);
	int nSTDCD ;
	if ( pWnd == &m_ST_CD )
	{

		if( ma->m_bBike) //오도바이경우 ;
		{
			if ( ma->m_nDS == 0)		nSTDCD = atoi(ma->m_stSTDData.H_CD_2DS) ;
			else						nSTDCD = atoi(ma->m_stSTDData.H_CD_1DS) ;

		}
		else
		{
			if ( ma->m_nHorL_Beam == 0 ) //상향등일경우 2, 4등식;
			{
				if ( ma->m_nDS == 0 )  nSTDCD = atoi(ma->m_stSTDData.H_CD_2DS) ;
				else				   nSTDCD = atoi(ma->m_stSTDData.H_CD_4DS) ;
			}
			else // 하향등일 경우 하나밖에 없음;
			{
				nSTDCD = atoi(ma->m_stSTDData.L_CD_MIN) ;
			}
		}

		if ( nSTDCD > m_nResCD )			crRef = RGB(255,0,0);
		else								crRef = RGB(0,255,0);
		pDC->SetTextColor(crRef)  ;
	}
}


void CViewMesure::ColorChangeUD(CDC *pDC, CWnd *pWnd)
{
	COLORREF crRef  ;
	crRef = RGB(0,0,0);
//	int nSTDCD ;
	int nSTDU ;
	int nSTDD ;

	if ( pWnd == &m_ST_UD )
	{
		if ( ma->m_nHorL_Beam == 0 ) //상향등일경우 2, 4등식;
		{
			if ( ma->m_nLorR == 0 ) // 하이빔 좌;
			{
				
				nSTDU = atoi(ma->m_stSTDData.H_AN_L_U) ;
				nSTDD = atoi(ma->m_stSTDData.H_AN_L_D) ;
			}
			else					// 하이빔 우;
			{
				
				nSTDU = atoi(ma->m_stSTDData.H_AN_R_U) ;
				nSTDD = atoi(ma->m_stSTDData.H_AN_R_D) ;
			}

		}
		else // 하향등일경우 해야함 ;
		{
			
			nSTDU = 10 ;
			nSTDD = 10 ;
		}



		if ( m_strY.Find("상") >= 0 )
		{
			if ( (double)nSTDU < m_dResCMY ) 
				crRef = RGB(255,0,0);
			else						  
				crRef = RGB(0,255,0);


		}
		else if(m_strY.Find("하") >= 0 )
		{
			if ( (double)nSTDD < m_dResCMY ) 
				crRef = RGB(255,0,0);
			else						  
				crRef = RGB(0,255,0);
		}



		pDC->SetTextColor(crRef)  ;	
	}
}
void CViewMesure::ColorChangeLR(CDC *pDC, CWnd *pWnd)
{
	COLORREF crRef = RGB(255,255,255)  ;
	int nSTDL ;
	int nSTDR ;
	
	if ( pWnd == &m_ST_LR  )
	{
		
		if ( ma->m_nHorL_Beam == 0 ) //상향등일경우 2, 4등식;
		{
			if ( ma->m_nLorR == 0 ) // 하이빔 좌;
			{
				nSTDL = atoi(ma->m_stSTDData.H_AN_L_L) ;
				nSTDR = atoi(ma->m_stSTDData.H_AN_L_R) ;
				
			}
			else					// 하이빔 우;
			{
				nSTDL = atoi(ma->m_stSTDData.H_AN_R_L) ;
				nSTDR = atoi(ma->m_stSTDData.H_AN_R_R) ;
				
			}

		}
		else // 하향등일경우 해야함 ;
		{
			nSTDL = 30 ;
			nSTDR = 30 ;
			
		}



		if ( m_strX.Find("좌") >= 0 )
		{
			if ( (double)nSTDL < m_dResCMX ) 
				crRef = RGB(255,0,0);
			else						 
				crRef = RGB(0,255,0);

				
		}
		else if(m_strX.Find("우") >= 0 )
		{
			if ( (double)nSTDR < m_dResCMX ) 
				crRef = RGB(255,0,0);
			else						  
				crRef = RGB(0,255,0);
		}
		pDC->SetTextColor(crRef)  ;	
	}

}

HBRUSH CViewMesure::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor)
{
	HBRUSH hbr = CViewMng::OnCtlColor(pDC, pWnd, nCtlColor);
	ColorChangeCD(pDC, pWnd) ;
	ColorChangeUD(pDC, pWnd) ;
	ColorChangeLR(pDC, pWnd) ;

	return hbr;
}
