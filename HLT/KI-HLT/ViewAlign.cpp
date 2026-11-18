// ViewAlign.cpp : ±¸Çö ÆÄÀÏÀÔ´Ï´Ù.
//

#include "stdafx.h"
#include "KI-HLT.h"
#include "ViewAlign.h"


// CViewAlign

IMPLEMENT_DYNCREATE(CViewAlign, CFormView)

CViewAlign::CViewAlign()
	: CViewMng(CViewAlign::IDD)
{
	m_nCurrentPos = 0  ;
}

CViewAlign::~CViewAlign()
{
}

void CViewAlign::DoDataExchange(CDataExchange* pDX)
{
	CViewMng::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_ST_NAME, m_ST_NAME);
	DDX_Text(pDX, IDC_ST_NAME, m_strNAME);



	DDX_Control(pDX, IDC_BT_0,    m_BT0);
	DDX_Control(pDX, IDC_BT_1,    m_BT1);
	DDX_Control(pDX, IDC_BT_2,    m_BT2);
	DDX_Control(pDX, IDC_BT_3,    m_BT3);
	DDX_Control(pDX, IDC_BT_4,    m_BT4);
	DDX_Control(pDX, IDC_BT_5,    m_BT5);
	DDX_Control(pDX, IDC_BT_6,    m_BT6);
	DDX_Control(pDX, IDC_BT_7,    m_BT7);
	DDX_Control(pDX, IDC_BT_8,    m_BT8);
	DDX_Control(pDX, IDC_BT_9,    m_BT9);
	DDX_Control(pDX, IDC_BT_BACK, m_BTB);



	DDX_Control(pDX, IDC_BT_MAIN, m_BT_MAIN);
	DDX_Control(pDX, IDC_BT_NEXT, m_BT_NEXT);
	DDX_Control(pDX, IDC_CHK_MANUAL, m_CHK_MANUAL);
	DDX_Control(pDX, IDC_ST_H_NAME, m_ST_H_NAME);
	DDX_Control(pDX, IDC_ST_HEIGHT, m_ST_HEIGHT);

	DDX_Text(pDX, IDC_ST_HEIGHT, m_strHEIGHT);

	DDX_Control(pDX, IDC_ST_IMAGE, m_ST_IMAGE);

	DDX_Control(pDX, IDC_BT_ZOOMIN, m_BT_ZOOMIN);
	DDX_Control(pDX, IDC_BT_ZOOMOUT, m_BT_ZOOMOUT);

}

BEGIN_MESSAGE_MAP(CViewAlign, CViewMng)
	ON_BN_CLICKED(IDC_BT_MAIN, &CViewAlign::OnBnClickedBtMain)
	ON_WM_PAINT()
	ON_BN_CLICKED(IDC_BT_NEXT, &CViewAlign::OnBnClickedBtNext)
	ON_BN_CLICKED(IDC_BT_1, &CViewAlign::OnBnClickedBt1)
	ON_BN_CLICKED(IDC_BT_2, &CViewAlign::OnBnClickedBt2)
	ON_BN_CLICKED(IDC_BT_3, &CViewAlign::OnBnClickedBt3)
	ON_BN_CLICKED(IDC_BT_4, &CViewAlign::OnBnClickedBt4)
	ON_BN_CLICKED(IDC_BT_5, &CViewAlign::OnBnClickedBt5)
	ON_BN_CLICKED(IDC_BT_6, &CViewAlign::OnBnClickedBt6)
	ON_BN_CLICKED(IDC_BT_7, &CViewAlign::OnBnClickedBt7)
	ON_BN_CLICKED(IDC_BT_8, &CViewAlign::OnBnClickedBt8)
	ON_BN_CLICKED(IDC_BT_9, &CViewAlign::OnBnClickedBt9)
	ON_BN_CLICKED(IDC_BT_0, &CViewAlign::OnBnClickedBt0)
	ON_BN_CLICKED(IDC_BT_BACK, &CViewAlign::OnBnClickedBtBack)
	ON_BN_CLICKED(IDC_CHK_MANUAL, &CViewAlign::OnBnClickedChkManual)
	ON_BN_CLICKED(IDC_BT_ZOOMIN, &CViewAlign::OnBnClickedBtZoomin)
	ON_BN_CLICKED(IDC_BT_ZOOMOUT, &CViewAlign::OnBnClickedBtZoomout)
END_MESSAGE_MAP()



void CViewAlign::OnBnClickedBtMain()
{
	ma->m_CamOut.HideWnd() ;
	ma->m_CamOut.m_bFinish = TRUE ;
	ma->SLEEPS(300) ;

	
	//ma->m_SerialBoard.SendBoardData(LASER_VETY, FALSE) ;
	//ma->m_SerialBoard.SendBoardData(LASER_HORI, FALSE) ;

	ma->LASER_OnOff(FALSE) ;

	ma->ShowSelectedView(VIEW_MAIN) ;
}


void CViewAlign::OnPaint()
{
	CViewMng::OnPaint() ;
	CPaintDC dc(this); 
	
	
}


void CViewAlign::OnInitialUpdate()
{
	CViewMng::OnInitialUpdate();

	//m_strImagePath = "image\\Background\\AlignLeft.bmp" ;

	//m_logo_bitmap.Detach() ;
	//m_logo_bitmap.LoadBitmap(IDB_BACK_ALIGN_L); 
	//m_bk_brush.Detach() ;
	//m_bk_brush.CreatePatternBrush(&m_logo_bitmap);  

	m_ST_NAME.SetBkMode(TRUE) ;
	m_ST_NAME.SetFont("°íµñ", 80, 80) ;
	
	m_BT0.mf_setUseFont(TRUE) ;
	m_BT0.mf_setTextFont(40, "±¼¸²") ;

	m_BT1.mf_setUseFont(TRUE) ;
	m_BT1.mf_setTextFont(40, "±¼¸²") ;

	m_BT2.mf_setUseFont(TRUE) ;
	m_BT2.mf_setTextFont(40, "±¼¸²") ;

	m_BT3.mf_setUseFont(TRUE) ;
	m_BT3.mf_setTextFont(40, "±¼¸²") ;

	m_BT4.mf_setUseFont(TRUE) ;
	m_BT4.mf_setTextFont(40, "±¼¸²") ;

	m_BT5.mf_setUseFont(TRUE) ;
	m_BT5.mf_setTextFont(40, "±¼¸²") ;

	m_BT6.mf_setUseFont(TRUE) ;
	m_BT6.mf_setTextFont(40, "±¼¸²") ;

	m_BT7.mf_setUseFont(TRUE) ;
	m_BT7.mf_setTextFont(40, "±¼¸²") ;

	m_BT8.mf_setUseFont(TRUE) ;
	m_BT8.mf_setTextFont(40, "±¼¸²") ;

	m_BT9.mf_setUseFont(TRUE) ;
	m_BT9.mf_setTextFont(40, "±¼¸²") ;

	m_BT0.mf_setUseFont(TRUE) ;
	m_BT0.mf_setTextFont(40, "±¼¸²") ;

	m_BTB.mf_setUseFont(TRUE) ;
	m_BTB.mf_setTextFont(40, "±¼¸²") ;


	m_CHK_MANUAL.mf_setUseFont(TRUE) ;
	m_CHK_MANUAL.mf_setTextFont(40, "±¼¸²") ;



	
	
	
	m_ST_H_NAME.SetBkMode(TRUE) ;
	m_ST_H_NAME.SetFont("°íµñ", 40, 40) ;

	m_ST_HEIGHT.SetBkMode(TRUE) ;
	m_ST_HEIGHT.SetFont("°íµñ", 40, 40) ;

	m_ST_IMAGE.GetClientRect(m_ImageRT) ;


	

}

void CViewAlign::NextButtonSub(int nHighLow)
{
	UpdateData(TRUE) ;


	if ( ma->m_nHorL_Beam == 0)  // »óÇâµî
	{
		if ( m_nCurrentPos == 0 )
			ma->m_tbl_ResultH.strHEIGHT_L = m_strHEIGHT ;
		else
			ma->m_tbl_ResultH.strHEIGHT_R = m_strHEIGHT ;
	}
	else  // ÇÏÇâµî
	{

		if ( m_nCurrentPos == 0 )
			ma->m_tbl_ResultL.strHEIGHT_L = m_strHEIGHT ;
		else
			ma->m_tbl_ResultL.strHEIGHT_R = m_strHEIGHT ;

	}

}
void CViewAlign::NextButton()
{
	ma->m_CamOut.HideWnd() ;
	ma->m_CamOut.m_bReadCam = FALSE ;
	NextButtonSub(ma->m_nHorL_Beam) ;

	/*
	if ( ma->m_nStep == N01 ) // Ã¹¹øÂ°
	{
		if ( ma->m_stConfig.strPriority == "0" ) //ÁÂ ¼±Çà
		{
			if ( ma->m_nHorL_Beam == 0) 
			{
				ma->m_tbl_ResultH.strHEIGHT_L = m_strHEIGHT ;
			}
			else
			{
				ma->m_tbl_ResultL.strHEIGHT_L = m_strHEIGHT ;
			}

		}
		else // ¿ì¼±Çà
		{
			if ( ma->m_nHorL_Beam == 0) 
			{
				ma->m_tbl_ResultH.strHEIGHT_R = m_strHEIGHT ;
			}
			else
			{
				ma->m_tbl_ResultL.strHEIGHT_R = m_strHEIGHT ;
			}
		}
	}
	else
	{
		if ( ma->m_stConfig.strPriority == "0" ) //ÁÂ ¼±Çà
		{
			if ( ma->m_nHorL_Beam == 0) ma->m_tbl_ResultH.strHEIGHT_R = m_strHEIGHT ;
			else					    ma->m_tbl_ResultL.strHEIGHT_R = m_strHEIGHT ;
		}
		else
		{
			if ( ma->m_nHorL_Beam == 0) ma->m_tbl_ResultH.strHEIGHT_L = m_strHEIGHT ;
			else					   ma->m_tbl_ResultL.strHEIGHT_L = m_strHEIGHT ;
		}

	}
	*/

	ma->m_CamOut.m_bFinish = TRUE ;
	ma->SLEEPS(300) ;
	ma->ShowSelectedView(VIEW_MEASURE) ;
}

void CViewAlign::OnBnClickedBtNext()
{
	NextButton()  ;
}


void CViewAlign::InitUI() 
{
	CString strName ;
	CString strDS, strLIGHT , strLorR;
	
	

	if ( ma->m_nStep == N01 )
	{
		if (ma->m_stConfig.strPriority == "0" )
		{
			//strLorR = "ÁÂ" ;
			//m_strImagePath = "image\\Background\\AlignLeft.bmp" ;
			

			m_nCurrentPos = 0 ;
		}
		else
		{
			//strLorR = "¿ì" ;
			//m_strImagePath = "image\\Background\\AlignRight.bmp" ;

			
			m_nCurrentPos = 1 ;
		}

		

	}
	else if ( ma->m_nStep == N02 )
	{
		if (ma->m_stConfig.strPriority == "0" )
		{
			//strLorR = "¿ì" ;
			//m_strImagePath = "image\\Background\\AlignRight.bmp" ;

			
			m_nCurrentPos = 1 ;
		}
		else
		{
			//strLorR = "ÁÂ" ;
			//m_strImagePath = "image\\Background\\AlignLeft.bmp" ;

			
			m_nCurrentPos = 0 ;
		}
	}

	if( ma->m_bBike && ma->m_nDS == 1)  // ÀÌ·ûÂ÷ ÀÏ °æ¿ì
	{
		//m_strImagePath = "image\\Background\\AlignLeft.bmp" ;
		

	}


	m_strHEIGHT = "" ;
	//m_strNAME.Format("%s-%s[%s] Á¤´ë", strDS, strLIGHT, strLorR) ;
	UpdateData(FALSE) ;

	//if ( !ma->m_CamOut.InitThread(ma->m_stCamSet.nOutCamNum, "OUTCAM", &m_ST_IMAGE) ) AfxMessageBox("¿ÜºÎ Ä«¸Þ¶ó ¿¡·¯") ;
	//ma->m_CamOut.m_bFinish = FALSE ;
	//ma->m_CamOut.SetDrawWnd(&m_ST_IMAGE);
	//SetTimer(TIMER_OUT, 100, NULL) ;
	ma->m_CamOut.m_bReadCam = TRUE ;

	//ma->m_CamOut.SetDrawWnd(&m_ST_IMAGE) ;
	//ma->m_CamOut.bReadCam = TRUE ;


	ma->LASER_OnOff(TRUE) ;
	
	return ;

}

void CViewAlign::OnBnClickedBt1()
{
	RefreshTextAdd(&m_ST_HEIGHT, "1") ;
}


void CViewAlign::OnBnClickedBt2()
{
	RefreshTextAdd(&m_ST_HEIGHT, "2") ;
}


void CViewAlign::OnBnClickedBt3()
{
	RefreshTextAdd(&m_ST_HEIGHT, "3") ;
}


void CViewAlign::OnBnClickedBt4()
{
	RefreshTextAdd(&m_ST_HEIGHT, "4") ;
}


void CViewAlign::OnBnClickedBt5()
{
	RefreshTextAdd(&m_ST_HEIGHT, "5") ;
}


void CViewAlign::OnBnClickedBt6()
{
	RefreshTextAdd(&m_ST_HEIGHT, "6") ;
}


void CViewAlign::OnBnClickedBt7()
{
	RefreshTextAdd(&m_ST_HEIGHT, "7") ;
}


void CViewAlign::OnBnClickedBt8()
{
	RefreshTextAdd(&m_ST_HEIGHT, "8") ;
}
void CViewAlign::OnBnClickedBt9()
{
	RefreshTextAdd(&m_ST_HEIGHT, "9") ;
}


void CViewAlign::OnBnClickedBt0()
{
	RefreshTextAdd(&m_ST_HEIGHT, "0") ;
}


void CViewAlign::OnBnClickedBtBack()
{
	CRect Rect ;
	m_ST_HEIGHT.GetWindowRect(&Rect);
	ScreenToClient(&Rect);
	InvalidateRect(Rect);
	CString strTemp , strTotal ;
	m_ST_HEIGHT.GetWindowTextA(strTemp) ;

	int nLength = strTemp.GetLength() ;
	strTemp.Delete(nLength-1) ;

	m_ST_HEIGHT.SetWindowTextA(strTemp) ;
}


void CViewAlign::OnBnClickedChkManual()
{
	if ( m_CHK_MANUAL.GetCheck())
	{
		m_BT0.EnableWindow(TRUE) ;
		m_BT1.EnableWindow(TRUE) ;
		m_BT2.EnableWindow(TRUE) ;
		m_BT3.EnableWindow(TRUE) ;
		m_BT4.EnableWindow(TRUE) ;
		m_BT5.EnableWindow(TRUE) ;
		m_BT6.EnableWindow(TRUE) ;
		m_BT7.EnableWindow(TRUE) ;
		m_BT8.EnableWindow(TRUE) ;
		m_BT9.EnableWindow(TRUE) ;
		m_BTB.EnableWindow(TRUE) ;	
	}
	else
	{
		m_BT0.EnableWindow(FALSE) ;
		m_BT1.EnableWindow(FALSE) ;
		m_BT2.EnableWindow(FALSE) ;
		m_BT3.EnableWindow(FALSE) ;
		m_BT4.EnableWindow(FALSE) ;
		m_BT5.EnableWindow(FALSE) ;
		m_BT6.EnableWindow(FALSE) ;
		m_BT7.EnableWindow(FALSE) ;
		m_BT8.EnableWindow(FALSE) ;
		m_BT9.EnableWindow(FALSE) ;
		m_BTB.EnableWindow(FALSE) ;	
	}
}
void CViewAlign::RefreshText(CStatic *pStatic, CString strText)
{
	ASSERT(pStatic) ;
	CRect Rect ;
	pStatic->GetWindowRect(&Rect);
	ScreenToClient(&Rect);
	InvalidateRect(Rect);
	pStatic->SetWindowTextA(strText) ;
}

void CViewAlign::RefreshTextAdd(CStatic *pStatic, CString strText)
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

void CViewAlign::SetHeight(double dHeight) 
{
	CString strTemp ;
	strTemp.Format("%.1f", dHeight) ;
	RefreshText(&m_ST_HEIGHT, strTemp) ;
}

void CViewAlign::OnBnClickedBtZoomin()
{
	if ( ma->m_stCamSet.dOutScope == 2.5 ) return ;
	ma->m_stCamSet.dOutScope = ma->m_stCamSet.dOutScope + 0.5 ;
	ma->SaveCamFile() ;
}


void CViewAlign::OnBnClickedBtZoomout()
{
	if ( ma->m_stCamSet.dOutScope == 1 ) return; 
	ma->m_stCamSet.dOutScope = ma->m_stCamSet.dOutScope - 0.5 ;
	ma->SaveCamFile() ;
}

