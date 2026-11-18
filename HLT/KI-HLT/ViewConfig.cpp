// ViewConfig.cpp : ±¸Çö ÆÄÀÏÀÔ´Ï´Ù.
//

#include "stdafx.h"
#include "KI-HLT.h"
#include "ViewConfig.h"
#include "InputCarDlg.h"
#include "DlgStdSet.h"
#include "ViewMain.h"
#define TIMER_INIT	9898
#define TIMER_STATUS	9897

IMPLEMENT_DYNCREATE(CViewConfig, CFormView)

CViewConfig::CViewConfig()
	: CViewMng(CViewConfig::IDD)
{

}

CViewConfig::~CViewConfig()
{
}

void CViewConfig::DoDataExchange(CDataExchange* pDX)
{
	CViewMng::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_BT_CALIBRATION_H, m_BT_HIGH);
	DDX_Control(pDX, IDC_BT_CALIBRATION_L, m_BT_LOW);
	DDX_Control(pDX, IDC_BT_CAM_SET, m_BT_CAM);
	DDX_Control(pDX, IDC_BT_CAM_SET_IN, m_BT_CAM_IN);


	DDX_Control(pDX, IDC_RD_LEFT, m_RD_L);
	DDX_Control(pDX, IDC_RD_RIGHT, m_RD_R);

	DDX_Control(pDX, IDC_RD_DEG, m_RD_DEG);
	DDX_Control(pDX, IDC_RD_MIN, m_RD_MIN);
	DDX_Control(pDX, IDC_RD_CM,  m_RD_CM);


	DDX_Control(pDX, IDC_ST_IP,			m_ST_IP);
	DDX_Control(pDX, IDC_ST_PORT,		m_ST_PORT);
	DDX_Control(pDX, IDC_ST_COM,		m_ST_COM_BOARD);
	DDX_Control(pDX, IDC_ST_COM_PC,		m_ST_COM_PC);


	DDX_Text(pDX, IDC_ST_IP,		m_strIP);
	DDX_Text(pDX, IDC_ST_PORT,		m_strPORT);
	DDX_Text(pDX, IDC_ST_COM,		m_strCOM_BOARD);
	DDX_Text(pDX, IDC_ST_COM_PC,		m_strCOM_PC);

	DDX_Radio(pDX, IDC_RD_LEFT, m_nLeftRight) ;

	DDX_Radio(pDX, IDC_RD_DEG, m_nDisplayMode) ;

	DDX_Control(pDX, IDC_BT_SAVE, m_BT_SAVE);
	DDX_Control(pDX, IDC_BT_MAIN, m_BT_MAIN);
	DDX_Control(pDX, IDC_ST_TEMP1, m_ST_TEMP1);
	DDX_Control(pDX, IDC_ST_TEMP2, m_ST_TEMP2);
	DDX_Control(pDX, IDC_ST_TEMP3, m_ST_TEMP3);
	DDX_Control(pDX, IDC_ST_TEMP4, m_ST_TEMP4);
	DDX_Control(pDX, IDC_ST_TEMP5, m_ST_TEMP5);


	DDX_Control(pDX, IDC_CB_ORDER, m_CB_ORDER);
	DDX_Control(pDX, IDC_CB_UNIT, m_CB_UNIT);
	DDX_Control(pDX, IDC_BT_STD, m_BT_STD);
	DDX_Control(pDX, IDC_BT_REMOTE, m_BT_REMOTE);
	DDX_Control(pDX, IDC_BT_TESTCAR, m_BT_TESTCAR);
	DDX_Control(pDX, IDC_ST_STATE_CAM_IN, m_ST_STATE_CAM_IN);
	DDX_Control(pDX, IDC_ST_STATE_CAM_OUT, m_ST_STATE_CAM_OUT);
	DDX_Control(pDX, IDC_ST_STATE_SVR, m_ST_STATE_SVR);
	DDX_Control(pDX, IDC_ST_STATE_CTR, m_ST_STATE_CTR);


}

BEGIN_MESSAGE_MAP(CViewConfig, CViewMng)
	ON_BN_CLICKED(IDC_BT_MAIN, &CViewConfig::OnBnClickedBtMain)
	ON_WM_PAINT()
	
	ON_BN_CLICKED(IDC_BT_SAVE, &CViewConfig::OnBnClickedBtSave)
	ON_BN_CLICKED(IDC_BT_CALIBRATION_H, &CViewConfig::OnBnClickedBtCalibrationH)
	ON_BN_CLICKED(IDC_BT_CALIBRATION_L, &CViewConfig::OnBnClickedBtCalibrationL)
	ON_BN_CLICKED(IDC_BT_CAM_SET, &CViewConfig::OnBnClickedBtCamSet)
	ON_BN_CLICKED(IDC_BT_CAM_SET_IN, &CViewConfig::OnBnClickedBtCamSetIn)
	ON_WM_TIMER()
	ON_STN_CLICKED(IDC_ST_COM, &CViewConfig::OnStnClickedStCom)
	ON_STN_CLICKED(IDC_ST_IP, &CViewConfig::OnStnClickedStIp)
	ON_STN_CLICKED(IDC_ST_PORT, &CViewConfig::OnStnClickedStPort)
	ON_BN_CLICKED(IDC_BT_STD, &CViewConfig::OnBnClickedBtStd)
	ON_BN_CLICKED(IDC_BT_REMOTE, &CViewConfig::OnBnClickedBtRemote)
	ON_BN_CLICKED(IDC_BT_TESTCAR, &CViewConfig::OnBnClickedBtTestcar)
	ON_STN_CLICKED(IDC_ST_COM_PC, &CViewConfig::OnStnClickedStComPc)
	ON_STN_DBLCLK(IDC_ST_TEMP3, &CViewConfig::OnStnDblclickStTemp3)
	ON_STN_DBLCLK(IDC_ST_TEMP1, &CViewConfig::OnStnDblclickStTemp1)
END_MESSAGE_MAP()



void CViewConfig::OnBnClickedBtMain()
{
	
	ma->ShowSelectedView(VIEW_MAIN) ;
}


void CViewConfig::OnPaint()
{
	CViewMng::OnPaint() ;
	CPaintDC dc(this); // device context for painting
	// TODO: ¿©±â¿¡ ¸Þ½ÃÁö Ã³¸®±â ÄÚµå¸¦ Ãß°¡ÇÕ´Ï´Ù.
	// ±×¸®±â ¸Þ½ÃÁö¿¡ ´ëÇØ¼­´Â CViewMng::OnPaint()À»(¸¦) È£ÃâÇÏÁö ¸¶½Ê½Ã¿À.
}


void CViewConfig::OnInitialUpdate()
{
	CViewMng::OnInitialUpdate();

	//m_strImagePath = "image\\Background\\Config.bmp" ;


	
	m_BT_HIGH.mf_setUseFont(TRUE) ;
	m_BT_HIGH.mf_setTextFont(40, "±¼¸²") ;

	m_BT_LOW.mf_setUseFont(TRUE) ;
	m_BT_LOW.mf_setTextFont(40, "±¼¸²") ;

	m_BT_CAM.mf_setUseFont(TRUE) ;
	m_BT_CAM.mf_setTextFont(40, "±¼¸²") ;

	m_BT_CAM_IN.mf_setUseFont(TRUE) ;
	m_BT_CAM_IN.mf_setTextFont(40, "±¼¸²") ;

	m_RD_MIN.mf_setUseFont(TRUE) ;
	m_RD_MIN.mf_setTextFont(20, "±¼¸²") ;

	m_RD_CM.mf_setUseFont(TRUE) ;
	m_RD_CM.mf_setTextFont(20, "±¼¸²") ;

	m_RD_L.mf_setUseFont(TRUE) ;
	m_RD_L.mf_setTextFont(20, "±¼¸²") ;

	m_RD_DEG.mf_setUseFont(TRUE) ;
	m_RD_DEG.mf_setTextFont(20, "±¼¸²") ;

	m_RD_R.mf_setUseFont(TRUE) ;
	m_RD_R.mf_setTextFont(20, "±¼¸²") ;

	m_ST_IP.SetBkColor(GRAY) ;
	m_ST_PORT.SetBkColor(GRAY) ;
	m_ST_COM_BOARD.SetBkColor(GRAY) ;
	m_ST_COM_PC.SetBkColor(GRAY) ;

	m_ST_IP.SetFont("±¼¸²", 30, 30) ;
	m_ST_COM_BOARD.SetFont("±¼¸²", 30, 30) ;
	m_ST_COM_PC.SetFont("±¼¸²", 30, 30) ;
	m_ST_PORT.SetFont("±¼¸²", 30, 30) ;

	m_ST_TEMP1.SetBkMode(TRUE) ;
	m_ST_TEMP2.SetBkMode(TRUE) ;
	m_ST_TEMP3.SetBkMode(TRUE) ;
	m_ST_TEMP4.SetBkMode(TRUE) ;
	m_ST_TEMP5.SetBkMode(TRUE) ;

	m_ST_TEMP1.SetFont("±¼¸²", 30, 30) ;
	m_ST_TEMP2.SetFont("±¼¸²", 30, 30) ;
	m_ST_TEMP3.SetFont("±¼¸²", 30, 30) ;
	m_ST_TEMP4.SetFont("±¼¸²", 30, 40) ;
	m_ST_TEMP5.SetFont("±¼¸²", 30, 40) ;

	HFONT hNewFont1;     
	hNewFont1=CreateFont( 30,0,0,0,0,0,0,0,HANGEUL_CHARSET,3,2,1,    
		VARIABLE_PITCH | FF_MODERN,"¸¼Àº°íµñ"); 

	m_CB_ORDER.SendMessage( WM_SETFONT, (WPARAM)hNewFont1, (LPARAM)TRUE);
	m_CB_UNIT.SendMessage( WM_SETFONT, (WPARAM)hNewFont1, (LPARAM)TRUE);



	m_BT_STD.mf_setUseFont(TRUE) ;
	m_BT_STD.mf_setTextFont(20, "±¼¸²") ;

	m_BT_REMOTE.mf_setUseFont(TRUE) ;
	m_BT_REMOTE.mf_setTextFont(20, "±¼¸²") ;

	m_BT_TESTCAR.mf_setUseFont(TRUE) ;
	m_BT_TESTCAR.mf_setTextFont(20, "±¼¸²") ;


	RefreshUI() ;

}

void CViewConfig::RefreshUI()
{
	ma->ReadIniFile() ;

 	m_strIP = ma->m_stConfig.strIP ;
 	m_strPORT = ma->m_stConfig.strPort ;
 	m_strCOM_BOARD  = ma->m_stConfig.strBoardPort ;
	m_strCOM_PC  = ma->m_stConfig.strPCPort ;
 	
 	m_nDisplayMode = atoi(ma->m_stConfig.strDisplayType) ;
 	m_nLeftRight = atoi  (ma->m_stConfig.strPriority) ;


	SetTimer(TIMER_INIT, 100, NULL) ;
	SetTimer(TIMER_STATUS, 1000, NULL) ;

	//UpdateData(FALSE) ;
	
}


void CViewConfig::OnBnClickedBtSave()
{
	if ( IDYES== AfxMessageBox(_T("ÀúÀå ÇÏ½Ã°Ú½À´Ï±î?"), MB_YESNO|MB_ICONINFORMATION) )
	{

		UpdateData(TRUE) ;

		ma->m_stConfig.strIP= m_strIP ;
		ma->m_stConfig.strPort= m_strPORT;
		ma->m_stConfig.strBoardPort = m_strCOM_BOARD ;
		ma->m_stConfig.strPCPort = m_strCOM_PC ;

		CString strTemp ;

		int nOrder = m_CB_ORDER.GetCurSel() ;
		int nUnit = m_CB_UNIT.GetCurSel() ;
		strTemp.Format("%d", nOrder) ; ma->m_stConfig.strPriority = strTemp ;
		strTemp.Format("%d", nUnit) ; ma->m_stConfig.strDisplayType = strTemp;
	
		ma->WriteIniFile() ;

	}
}


void CViewConfig::OnBnClickedBtCalibrationH()
{
	ma->m_nCalcHorL = N00 ;
	ma->ShowSelectedView(VIEW_CALC_HIGH) ;
}


void CViewConfig::OnBnClickedBtCalibrationL()
{
	ma->m_nCalcHorL = N01 ;
	ma->ShowSelectedView(VIEW_CALC_LOW) ;
}
void CViewConfig::OnBnClickedBtCamSet()
{
}


void CViewConfig::OnBnClickedBtCamSetIn()
{
	ma->ShowSelectedView(VIEW_CAMSET) ;
	

}


void CViewConfig::OnTimer(UINT_PTR nIDEvent)
{
	if ( nIDEvent == TIMER_INIT)
	{
		UpdateData(FALSE) ;
		KillTimer(TIMER_INIT) ;

		m_CB_UNIT.SetCurSel(atoi(ma->m_stConfig.strDisplayType)) ;
		m_CB_ORDER.SetCurSel(atoi(ma->m_stConfig.strPriority)) ;
		
	}
	else if ( nIDEvent == TIMER_STATUS)
	{
		
		if (ma->m_CamOut.IsOpen())	m_ST_STATE_CAM_OUT.SetBkColor(GREEN) ;
		else						m_ST_STATE_CAM_OUT.SetBkColor(RED) ;


		if (ma->m_Cam_In.IsOpen())	m_ST_STATE_CAM_IN.SetBkColor(GREEN) ;
		else						m_ST_STATE_CAM_IN.SetBkColor(RED) ;


// 		if ( ma->m_TcpClient.IsConnect())
// 			m_ST_STATE_SVR.SetBkColor(GREEN) ;
// 		else
// 		{
// 			ma->ConnectSocketServer() ;
// 			m_ST_STATE_SVR.SetBkColor(RED) ;
// 		}

		if ( ma->m_TcpServer.m_client_index >= 0 ) m_ST_STATE_SVR.SetBkColor(GREEN) ;
		else									   m_ST_STATE_SVR.SetBkColor(RED) ;

		if ( ma->m_SerialBoard.m_bPortInit ) m_ST_STATE_CTR.SetBkColor(GREEN) ;
		else								 m_ST_STATE_CTR.SetBkColor(RED) ;

		
	}

	CViewMng::OnTimer(nIDEvent);
}


void CViewConfig::OnStnClickedStCom()
{
	UpdateData(TRUE) ;
	CInputCarDlg dlg ;
	dlg.m_strCarNum = m_strCOM_BOARD ;
	if ( IDOK == dlg.DoModal() )
	{
		m_strCOM_BOARD = dlg.m_strCarNum ;
		UpdateData(FALSE) ;
	}
	//TRACE("") ;
}


void CViewConfig::OnStnClickedStIp()
{
	CInputCarDlg dlg ;
	dlg.m_strCarNum = m_strIP ;
	if ( IDOK == dlg.DoModal() )
	{
		m_strIP = dlg.m_strCarNum ;
		UpdateData(FALSE) ;
	}
}


void CViewConfig::OnStnClickedStPort()
{
	CInputCarDlg dlg ;
	dlg.m_strCarNum = m_strPORT ;
	if ( IDOK == dlg.DoModal() )
	{
		m_strPORT = dlg.m_strCarNum ;
		UpdateData(FALSE) ;
	}
	
}


void CViewConfig::OnStnClickedStComPc()
{
	CInputCarDlg dlg ;
	dlg.m_strCarNum = m_strCOM_PC ;
	if ( IDOK == dlg.DoModal() )
	{
		m_strCOM_PC = dlg.m_strCarNum ;
		UpdateData(FALSE) ;
	}
}



void CViewConfig::OnBnClickedBtStd()
{
	CDlgStdSet dlg ;

	dlg.DoModal() ;
}

void CViewConfig::OnBnClickedBtRemote()
{
	//ShellExecute(NULL, "open", "iexplore.exe", "https://weather.naver.com/rgn/townWetr.nhn?naverRgnCd=09140104", "", SW_MAXIMIZE); 
	ShellExecute(NULL, "open", "iexplore.exe", "939.co.kr/kimc", "", SW_SHOW); 
	//ma->m_ImageProcess.SetWindowMat("iexplore.exe", NULL) ;

}



void CViewConfig::OnBnClickedBtTestcar()
{
	ma->m_Database.DeleteDBItem("tbl_HLTHigh", "C_NO", "0328118511");
	ma->m_Database.DeleteDBItem("tbl_HLT_Low", "C_NO", "0328118511");
	ma->m_Database.DeleteDBItem("tbl_CarInfo", "C_NO", "0328118511");

	CTime time = CTime::GetCurrentTime() ;
	CString strDate ;
	strDate.Format("%04d-%02d-%02d", time.GetYear(), time.GetMonth(), time.GetDay()) ;




	CStringArray arrName, arrVal;


	arrName.Add("JSNO"); arrVal.Add("TESTKINT");
	arrName.Add("C_NO"); arrVal.Add("0328118511");
	arrName.Add("STEP"); arrVal.Add("0");
	arrName.Add("TEST_DATE"); arrVal.Add(strDate);
	arrName.Add("PANJ"); arrVal.Add("F");

	if ( ma->m_Database.SendSqpStringInsert("tbl_CarInfo", arrName, arrVal) )
	{
		AfxMessageBox("µî·Ï µÇ¾ú½À´Ï´Ù.") ;
		CViewMain *pView = (CViewMain *)ma->m_pFormView[VIEW_MAIN] ;
		if ( pView ) 
			pView->UpdateListData() ;

		
	}


}



void CViewConfig::OnStnDblclickStTemp3()
{
	ma->m_pDlgBoard->ShowWindow(SW_SHOW) ;
}


void CViewConfig::OnStnDblclickStTemp1()
{
	ma->m_pDlgBoard->ShowWindow(SW_SHOW) ;
}
