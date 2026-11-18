
// MainFrm.cpp : CMainFrame 클래스의 구현
//

#include "stdafx.h"
#include "KI-HLT.h"
#include "MainFrm.h"

#include "KI-HLTDoc.h"
#include "KI-HLTView.h"
#include "ViewMain.h"
#include "ViewInit.h"
#include "ViewConfig.h"
#include "ViewAlign.h"
#include "ViewFind.h"
#include "ViewResult.h"
#include "ViewMesure.h"
#include "ViewCamSet.h"
#include "ViewCalcHigh.h"
#include "viewcalclow.h"

#define TIMER_INIT 1
#define TIMER_SELECT_MAIN 2
#include "math.h"
#include <PowrProf.h>
#pragma comment(lib, "PowrProf.lib")

#define LM_TRAY_TIP_MESSAGE            28000

IMPLEMENT_DYNCREATE(CMainFrame, CFrameWnd)



BEGIN_MESSAGE_MAP(CMainFrame, CFrameWnd)
	ON_WM_TIMER()
	ON_WM_CREATE()	
	ON_WM_CLOSE()
	ON_MESSAGE(LM_TRAY_TIP_MESSAGE, OnTrayMessage)

END_MESSAGE_MAP()

// CMainFrame 생성/소멸

CMainFrame::CMainFrame()
{
	m_nCurrentView = -1 ;
	m_pMainView = NULL ;
	for (int ni = 0 ; ni < TOTALVIEW ; ni++) m_pFormView[ni] = NULL ;

	m_nStep = 0  ;
	m_pDlgSimul = NULL ;
	m_pDlgInCam = NULL ;
	m_pDlgBoard = NULL ;
	m_pDlgParam = NULL ;
	m_pDlgAlign = NULL ;
	m_pDlgModel = NULL ;

	m_fUD  = 0  ;
	m_fLR  = 0  ;
	m_ulCD = 0  ;
	m_nCalcCountLow = 0  ;
	for ( int ni = 0  ; ni < 10 ; ni++)
	{
		m_arrKey[ni] = 0 ;
		m_arrValue[ni] = 0 ;
		m_dArrSpanvalue[ni] = 0 ;
	}

	//m_arrHIGHCD[0] = "5000" ;
	m_arrHIGHCD[0] = "10000" ;
	m_arrHIGHCD[1] = "20000" ;
	m_arrHIGHCD[2] = "30000" ;
	m_arrHIGHCD[3] = "40000" ;
	m_arrHIGHCD[4] = "50000" ;
	m_arrHIGHCD[5] = "60000" ;
	m_arrHIGHCD[6] = "70000" ;
	m_arrHIGHCD[7] = "80000" ;
	m_arrHIGHCD[8] = "90000" ;
	m_arrHIGHCD[9] = "100000" ;
	//m_arrHIGHCD[8] = "120000" ;

	
	m_arrLOW_CD[0] = "2000" ;
	m_arrLOW_CD[1] = "5000" ;
	m_arrLOW_CD[2] = "8000" ;
	m_arrLOW_CD[3] = "10000" ;
	m_arrLOW_CD[4] = "15000" ;
	m_arrLOW_CD[5] = "20000" ;
	m_arrLOW_CD[6] = "25000" ;
	m_arrLOW_CD[7] = "30000" ;
	m_arrLOW_CD[8] = "350000" ;
	m_arrLOW_CD[9] = "400000" ;

	m_nHorL_Beam = 0  ;
	m_nDS = 0  ;
	m_nLorR = 0  ;

	m_nAng_Key[0] = 0 ;
	m_nAng_Key[1] = 174 ;
	m_nAng_Key[2] = 348 ;

	m_bKimcServer = FALSE ;

	m_nAlignWidth = 1024;
	m_nAlignHeight = 960;



	
	m_nMeasureWidth = 1024;
	m_nMeasureHeight = 960;
	m_bCalcMode = FALSE ;
	m_nCutOffLineCount = 0 ;
	m_nXOffset  = 0 ;
	m_nYOffset = 0 ;
	m_nCutLHDorRRD = 0 ;
	
	m_bLineOut  = TRUE ;
	m_bLineIN   = FALSE ;

	m_bTargetOut = TRUE ;
	m_bTargetIn  = FALSE ;

	m_bIn_DataShow = FALSE ;
	m_bOutDataShow = FALSE ;

	m_stConfig.strBoardType = "1" ;

	m_bFinishMakeOffset = FALSE ;
}

CMainFrame::~CMainFrame()
{
}


BOOL CMainFrame::PreCreateWindow(CREATESTRUCT& cs)
{
	if( !CFrameWnd::PreCreateWindow(cs) )
		return FALSE;
	
	//cs.style = WS_OVERLAPPED | WS_CAPTION | FWS_ADDTOTITLE
		//| WS_THICKFRAME;

	cs.hMenu=NULL;
	cs.lpszName = "KI-HLT";
	cs.style &= ~FWS_ADDTOTITLE ; 

	return TRUE;
}



BOOL	CMainFrame::CheckBettery() 
{
	SYSTEM_BATTERY_STATE sbs = {0};
	CallNtPowerInformation(SystemBatteryState, NULL, 0, &sbs, sizeof(sbs));
	return (int)sbs.Charging ;

}

void CMainFrame::DoEvents()
{
	MSG msg;
	while(::PeekMessage(&msg, NULL, 0, 0, PM_REMOVE))
	{
		::TranslateMessage(&msg);
		::DispatchMessage(&msg);
	}
}

void CMainFrame::SLEEPS(int Wtv)
{
	clock_t Ofst ;  Ofst = clock() ;
	while(TRUE)
	{
		if ( abs(clock() - Ofst ) >= Wtv) break;	
		DoEvents() ;
	}
}

void CMainFrame::InitalPage()
{
	
}
void CMainFrame::ShowSelectedView(int index)
{
	if ( m_nCurrentView == index ) return ;
	m_pMainView = (CKIHLTView*)GetActiveView();
	if ( !m_pMainView ) return; 
	if(m_pFormView[index] == NULL)
	{
		switch(index)
		{
		case VIEW_ALIGN:    // 첫 화면 ;
			m_pFormView[VIEW_ALIGN] = new CViewAlign ;
			break;
		case VIEW_CONFIG:
			m_pFormView[VIEW_CONFIG] = new CViewConfig ;
			break;
		case VIEW_FIND:
			m_pFormView[VIEW_FIND] = new CViewFind ;
			break;
		case VIEW_INIT:
			m_pFormView[VIEW_INIT] = new CViewInit ;
			break;
		case VIEW_MAIN:
			m_pFormView[VIEW_MAIN] = new CViewMain ;
			break;
		case VIEW_MEASURE:
			m_pFormView[VIEW_MEASURE] = new CViewMesure ;
			break;
		case VIEW_RESULT:
			m_pFormView[VIEW_RESULT] = new CViewResult ;
			break;
		case VIEW_CAMSET:
			m_pFormView[VIEW_CAMSET] = new CViewCamSet ;
			break;
		case VIEW_CALC_HIGH:
			m_pFormView[VIEW_CALC_HIGH] = new CViewCalcHigh ;
			break;
		case VIEW_CALC_LOW:
			m_pFormView[VIEW_CALC_LOW] = new CViewCalcLow ;
			break;
		}

		CCreateContext context;
		//현재 View의 도큐먼트를 받는다;
		context.m_pCurrentDoc = m_pMainView->GetDocument();
		//View를 만든다;
		m_pFormView[index]->Create(NULL, NULL, 0L, CFrameWnd::rectDefault, this, 2, &context);
		//화면에 업데이트;
		//if ( index != VIEW_RESULT)
		m_pFormView[index]->OnInitialUpdate();
		m_pCurrentWnd = m_pFormView[index] ;
	}
	//활성화시킨다;
	SetActiveView(m_pFormView[index]);
	//보여준다;
	
	m_pFormView[index]->ShowWindow(SW_SHOW);
	
	//메인 View를 감춘다;
	m_pMainView->ShowWindow(SW_HIDE);
	///첫번째 PANE으로 설정한다;
	m_pFormView[index]->SetDlgCtrlID(AFX_IDW_PANE_FIRST);
	RecalcLayout();

	m_nCurrentView = index ;
	Sleep(100) ;


	switch ( index )
	{
	case VIEW_MAIN:
		{
			CViewMain *pView = (CViewMain *)m_pFormView[index] ;
			pView->InitUI() ;
			break;
		}
		
	case VIEW_CONFIG:
		{
			CViewConfig *pView = (CViewConfig *)m_pFormView[index] ;
			if ( pView)
				pView->RefreshUI() ;
			break;
		}
		
	case VIEW_FIND:
		{
			CViewFind *pView = (CViewFind *)m_pFormView[index] ;
			
			break;
		}
		
	case VIEW_MEASURE:
		{
			CViewMesure *pView = (CViewMesure *)m_pFormView[index] ;
			pView->InitUI() ;
			break;
		}
		break;
	case VIEW_ALIGN:
		{
			CViewAlign *pView = (CViewAlign  *)m_pFormView[index] ;
			pView->InitUI() ;
			break;
		}
		break;
	case VIEW_RESULT:
		{
			CViewResult *pView = (CViewResult  *)m_pFormView[index] ;
			pView->ShowReport() ;
			break;
		}

	case VIEW_CAMSET:
		{
			CViewCamSet *pView = (CViewCamSet  *)m_pFormView[index] ;
			pView->InitUI() ;
			break;
		}
	case VIEW_CALC_HIGH:
		{
			CViewCalcHigh *pView = (CViewCalcHigh  *)m_pFormView[index] ;
			pView->InitUI() ;
			break;
		}
	case VIEW_CALC_LOW:
		{
			CViewCalcLow *pView = (CViewCalcLow  *)m_pFormView[index] ;
			pView->InitUI() ;
			break;
		}

	}
 	

}


BOOL CMainFrame::CreateSimpleWnd(CWnd& rwnd,CString sWndClsName,DWORD dwStyle,CWnd* rpwndParent,
	CRect rc,DWORD dwExStyle)
{
	if (::IsWindow(rwnd.GetSafeHwnd())) return TRUE;

	//	static BOOL bFirst=TRUE;
	//	if (bFirst)
	{
		WNDCLASSEX wcex;
		wcex.cbSize = sizeof(WNDCLASSEX); 
		wcex.style			= CS_HREDRAW | CS_VREDRAW | CS_DBLCLKS;
		wcex.lpfnWndProc	= ::DefWindowProc;
		wcex.cbClsExtra		= 0;
		wcex.cbWndExtra		= 0;
		wcex.hInstance		= ::AfxGetInstanceHandle();
		wcex.hIcon			= LoadIcon(NULL, IDI_APPLICATION);
		wcex.hCursor		= LoadCursor(NULL, IDC_ARROW);
		wcex.hbrBackground	= (HBRUSH)(COLOR_BTNFACE+1);
		wcex.lpszMenuName	= NULL;
		wcex.lpszClassName	= sWndClsName;
		wcex.hIconSm		= LoadIcon(NULL, IDI_APPLICATION);
		RegisterClassEx(&wcex);
	}//Create(NULL,"imanPrivateToolbar",WS_CHILD|WS_VISIBLE,rcPosition,pParent,0x300)
	//return rwnd.Create(NULL,sWndClsName,dwStyle,CRect(0,0,0,0),rpwndParent,0x300);

	BOOL bRes=rwnd.CreateEx(dwExStyle,sWndClsName,"",dwStyle,rc,rpwndParent,NULL);
	ASSERT(bRes);
	return bRes;
}




BOOL CMainFrame::CreateDir(CString dir)
{    
	CFileFind file;    
	CString strFile = _T("*.*");    
	BOOL bResult = file.FindFile(dir + strFile);     
	if(!bResult)    
	{        
		bResult = CreateDirectory(dir, NULL);    
	}     
	return bResult;
}

CString CMainFrame::GetInstancePath(HINSTANCE hInstance)
{
	if (hInstance==NULL) return "";
	TCHAR pszPathName[MAX_PATH];
	char chLongPath[MAX_PATH];
	::GetModuleFileName(hInstance, pszPathName, MAX_PATH); 
	GetLongPathName(pszPathName,chLongPath,MAX_PATH);
	CString s(chLongPath);
	return s;	
}



void CMainFrame::OnTimer(UINT_PTR nIDEvent)
{
	if ( nIDEvent == TIMER_INIT )
	{
		KillTimer(TIMER_INIT) ;

		//SetWindowText("HLT") ;

// 		if ( !ma->CheckBettery() )
// 		{
// 			AfxMessageBox("시스템의 전원이 연결 되지 않았습니다.\r\n프로그램을 종료 합니다.") ;
// 			ma->SLEEPS(1000) ;
// 			AfxGetMainWnd()->PostMessage(WM_COMMAND,ID_APP_EXIT);
// 		}
		
		m_TcpServer.InitTCP(m_stConfig.strIP, atoi(m_stConfig.strPort)) ;

		if ( m_stConfig.strBoardPort != "0" )
		{
			if ( m_SerialBoardNew.OpenPort(atoi(ma->m_stConfig.strBoardPort), 115200) == FALSE)
			{
				//AfxMessageBox("Can not connect board") ;
			}
			else
			{
				//				m_SerialBoardNew.SetParant(GetSafeHwnd()) ;
				m_SerialBoardNew.SendReadAll() ;
				SLEEPS(30) ;
				m_SerialBoardNew.SendReadAll() ;
				SLEEPS(30) ;
				m_SerialBoardNew.SendReadAll() ;
				SLEEPS(30) ;
				m_SerialBoardNew.SendReadAll() ;
				SLEEPS(30) ;
				m_SerialBoardNew.SendReadAll() ;
				//성공;
			}
		}
		
//		CGlobalData*	pGlobal = GLOBALDATA ; ASSERT(pGlobal) ;
		CString  strServer, strClient;
		CString strTempPath;
		CString strLogPath ;
		strLogPath = m_strProgramPath + "\\LOG\\" ;
		CreateDir(strLogPath) ;

		strTempPath = strLogPath + "Server\\" ;
		CreateDir(strTempPath) ;
		strTempPath = strLogPath + "Client\\" ;
		CreateDir(strTempPath) ;

		strClient = strLogPath + "Client\\" ;
		m_LogClient.SetLogPath(strClient);   // Set Log File Path
		m_LogClient.SetLogAppName("Client"); // Set Log File Name
		m_LogClient.SetLogExt("log");    // Set Log File Extension
		m_LogClient.EnableTimestamp(TRUE);  // Set Time Stamp
		m_LogClient.SetLogFileDay(CxLog::spDay); // Set Log File Day Type
		m_LogClient.SetLogDelimiter(".");   // Set Log Delimiter
		m_LogClient.LogInfo(">>Start");

		
		strServer = strLogPath + "Server\\" ;
		m_LogServer.SetLogPath(strServer);   // Set Log File Path
		m_LogServer.SetLogAppName("Server"); // Set Log File Name
		m_LogServer.SetLogExt("log");    // Set Log File Extension
		m_LogServer.EnableTimestamp(TRUE);  // Set Time Stamp
		m_LogServer.SetLogFileDay(CxLog::spDay); // Set Log File Day Type
		m_LogServer.SetLogDelimiter(".");   // Set Log Delimiter
		m_LogServer.LogInfo(">>Start");
//
		m_IDSCam.m_bInCam = TRUE ;
		if ( !m_Cam_In.InitThread(atoi(m_stConfig.strIn_CamID), "IN_CAM", FALSE ) ) AfxMessageBox("내부 카메라 에러") ;

 		ma->SLEEPS(5000) ;
// 
 		m_IDSCam_OUT.m_bInCam = FALSE ;
   		if ( !m_CamOut.InitThread(atoi(m_stConfig.strOutCamID), "OUT_CAM", FALSE ) ) 
		{
			//AfxMessageBox("외부 카메라 에러") ;
		}


	}
	else if ( nIDEvent == TIMER_SELECT_MAIN)
	{
		KillTimer(TIMER_SELECT_MAIN) ;

		if ( m_nCurrentView == VIEW_INIT)	ShowSelectedView(VIEW_MAIN) ;

		CString strSend ;

		strSend.Format("<Ready/OK>") ;
		m_TcpServer.SendToClient(strSend) ;

		
		LoadParamFromModel(m_stParam.strModel_NM) ;
		SetWindowTextA("KI-HLT V220609.0") ;
		ShowWindow(SW_MINIMIZE) ;
		//TrayStateSetup(NIM_ADD, NULL) ;
	}
	
	
	CFrameWnd::OnTimer(nIDEvent);
}


CString CMainFrame::GetProgramPath()
{
	CString strPath ;

	char pszPathName[255] ;
	::GetModuleFileName(::AfxGetInstanceHandle(), pszPathName, 255) ;

	strPath.Format("%s", pszPathName) ;
	int i =  strPath.ReverseFind('\\') ;
	strPath = strPath.Left(i) ;
	return strPath;
}

void CMainFrame::ConnectSocketServer()
{
	return; 
//	CGlobalData*	pGlobal = GLOBALDATA ; ASSERT(pGlobal) ;

	//if ( !m_TcpClient.IsConnect() ) return ;

	CString strIP, strPort ;
	strIP = ReadInIValue("CLIENT","IP") ;
	strPort = ReadInIValue("CLIENT","PORT") ;
	

	BOOL bRes = m_TcpClient.InitClient(m_stConfig.strIP, atoi(m_stConfig.strPort)) ;
}


int CMainFrame::OnCreate(LPCREATESTRUCT lpCreateStruct)
{
	if (CFrameWnd::OnCreate(lpCreateStruct) == -1)
		return -1;


	HANDLE hEvent;
	hEvent = CreateEvent(NULL, FALSE, TRUE, AfxGetAppName());
	if ( GetLastError() == ERROR_ALREADY_EXISTS)
	{
		AfxMessageBox("이미 프로그램이 실행중입니다.");
		PostQuitMessage(WM_QUIT);
	}



// 	LONG style = ::GetWindowLong(this->m_hWnd, GWL_STYLE) ;
// 	//::ShowWindow(this->m_hWnd, SW_MAXIMIZE) ;
// 	style = ::GetWindowLong(this->m_hWnd, GWL_STYLE) ;
// 	style &= ~(WS_DLGFRAME | WS_THICKFRAME) ;
// 	::SetWindowLongA(this->m_hWnd, GWL_STYLE, style) ;

	m_strProgramPath = GetProgramPath() ;
	CString sDBFolder = m_strProgramPath + "\\Data.mdb" ;

	
	
	ReadIniFile() ;
	ReadStdFile() ;
	ReadCamFile() ;
	ReadPARAMFile() ;
	ReadPARAMFileAlign() ;
	
	ReadCalFileHighCD() ;
	ReadCalFileHighAngle() ;

	ReadCalFileLowCD() ;
	ReadCalFileLowAngle() ;

	//sDBFolder = m_stConfig.strDBPath ;


	if(m_Database.OpenDBFile(sDBFolder) == FALSE)     
	{
		AfxMessageBox("DB Can't Open") ;
		return -1;
	}


//	ReadCalFile() ;

	SetTimer(TIMER_INIT, 1000, NULL) ;

	return 0;

}


void CMainFrame::UpdateList()
{
//	CMainPageView *pView = (CMainPageView *)m_pFormView[PAGE_MAIN] ;
	//if( pView )
		//pView->UpdateListData() ;
}

void CMainFrame::ClearInfoDB()
{
	m_tbl_CarInfo.strJSNO = "" ;
	m_tbl_CarInfo.strC_NO = "" ;
	m_tbl_CarInfo.strSTEP = "" ;
	m_tbl_CarInfo.strDATE = "" ;
	m_tbl_CarInfo.str_PAN = "" ;
	
}
void CMainFrame::ClearResDB()
{
	m_tbl_ResultL.strJSNO= "" ;
	m_tbl_ResultL.strC_NO= "" ;
	m_tbl_ResultL.strKIND= "" ;
	m_tbl_ResultL.strTYPE= "" ;
	m_tbl_ResultL.strL_CD= "" ;
	m_tbl_ResultL.strL_UD= "" ;
	m_tbl_ResultL.strL_LR= "" ;
	m_tbl_ResultL.strR_CD= "" ;
	m_tbl_ResultL.strR_UD= "" ;
	m_tbl_ResultL.strR_LR= "" ;
	m_tbl_ResultL.strL_CD_PAN= "" ;
	m_tbl_ResultL.strL_UD_PAN= "" ;
	m_tbl_ResultL.strL_LR_PAN= "" ;
	m_tbl_ResultL.strR_CD_PAN= "" ;
	m_tbl_ResultL.strR_UD_PAN= "" ;
	m_tbl_ResultL.strR_LR_PAN= "" ;
	m_tbl_ResultL.strTOTALPAN= "" ;
	m_tbl_ResultL.strHEIGHT_R= "" ;
	m_tbl_ResultL.strHEIGHT_L= "" ;
	m_tbl_ResultL.strSEND= "" ;
	m_tbl_ResultL.strDATE= "" ;

	m_tbl_ResultH.strJSNO= "" ;
	m_tbl_ResultH.strC_NO= "" ;
	m_tbl_ResultH.strKIND= "" ;
	m_tbl_ResultH.strTYPE= "" ;
	m_tbl_ResultH.strL_CD= "" ;
	m_tbl_ResultH.strL_UD= "" ;
	m_tbl_ResultH.strL_LR= "" ;
	m_tbl_ResultH.strR_CD= "" ;
	m_tbl_ResultH.strR_UD= "" ;
	m_tbl_ResultH.strR_LR= "" ;
	m_tbl_ResultH.strL_CD_PAN= "" ;
	m_tbl_ResultH.strL_UD_PAN= "" ;
	m_tbl_ResultH.strL_LR_PAN= "" ;
	m_tbl_ResultH.strR_CD_PAN= "" ;
	m_tbl_ResultH.strR_UD_PAN= "" ;
	m_tbl_ResultH.strR_LR_PAN= "" ;
	m_tbl_ResultH.strTOTALPAN= "" ;
	m_tbl_ResultH.strHEIGHT_L= "" ;
	m_tbl_ResultH.strHEIGHT_R= "" ;
	m_tbl_ResultH.strSEND= "" ;
	m_tbl_ResultH.strDATE= "" ;

}

BOOL CMainFrame::SendResDataKimc(Ctbl_Result *pData)
{
	CString strRes  = "<RST/HLT/";
	CString strData ;

	strData = strData + pData->strJSNO  + "/";
	strData = strData + pData->strKIND  + "/";
	strData = strData + pData->strTYPE  + "/";
	strData = strData + pData->strL_CD  + "/";
	strData = strData + pData->strL_CD_PAN  + "/";
	strData = strData + pData->strL_UD  + "/";
	strData = strData + pData->strL_UD_PAN  + "/";
	strData = strData + pData->strL_LR  + "/";
	strData = strData + pData->strL_LR_PAN  + "/";

	strData = strData + pData->strR_CD  + "/";
	strData = strData + pData->strR_CD_PAN  + "/";
	strData = strData + pData->strR_UD  + "/";
	strData = strData + pData->strR_UD_PAN  + "/";
	strData = strData + pData->strR_LR  + "/";
	strData = strData + pData->strR_LR_PAN  + "/";

	strData = strData + pData->strR_LR_PAN  + "/";
	strData = strData + pData->strR_LR_PAN  + "/";

	strData = strData + "0"  + "/";
	strData = strData + "0"  + "/>";

	strRes = strRes + strData ;

	return ma->m_TcpClient.SendToServer(strRes) ;

	return TRUE ;
}

BOOL CMainFrame::SendResData(CString strJSNO, CString strCARNO ,CString  L_UD, CString L_LR, CString L_LUX,
															    CString  R_UD, CString R_LR, CString R_LUX, CString strKIND, BOOL bSerial)
{

	if ( strJSNO == "TESTKINT") return FALSE ;

	CString strDS ;
	if ( strKIND == "2") strDS ="1";
	else				  strDS ="2";

	CString VIC_L_UPV, VIC_R_UPV, VIC_L_DNV, VIC_R_DNV, VIC_L_LEFTV, VIC_R_LEFTV, VIC_L_RIGHTV, VIC_R_RIGHTV;
	if ( L_UD.Find("+") >=0 || L_UD.Find("상") >=0)  // 좌상하
	{
		L_UD.Replace("+","") ;
		L_UD.Replace("상","") ;
		VIC_L_UPV.Format("%03s", L_UD) ;
		VIC_L_DNV.Format("%03s", "000") ;
	}
	else
	{
		L_UD.Replace("하","") ;
		VIC_L_UPV.Format("%03s", "000") ;
		VIC_L_DNV.Format("%03s", L_UD) ;
	}


	if ( R_UD.Find("+") >=0 || R_UD.Find("상") >=0)  // 우상하
	{
		R_UD.Replace("+","") ;
		R_UD.Replace("상","") ;
		VIC_R_UPV.Format("%03s", R_UD) ;
		VIC_R_DNV.Format("%03s", "000") ;
	}
	else
	{
		R_UD.Replace("-","") ;
		R_UD.Replace("하","") ;
		VIC_R_UPV.Format("%03s", "000") ;
		VIC_R_DNV.Format("%03s", R_UD) ;
	}

	if ( L_LR.Find("+") >=0 || L_LR.Find("우") >=0)  // 좌 좌우
	{
		L_LR.Replace("+","") ;
		L_LR.Replace("우","") ;
		VIC_L_LEFTV.Format("%03s", "000") ;
		VIC_L_RIGHTV.Format("%03s", L_LR) ;
	}
	else
	{
		L_LR.Replace("-","") ;
		L_LR.Replace("좌","") ;
		VIC_L_LEFTV.Format("%03s", L_LR) ;
		VIC_L_RIGHTV.Format("%03s", "000") ;
	}

	if ( R_LR.Find("+") >=0 || R_LR.Find("우") >=0)  // 우 좌우
	{
		R_LR.Replace("+","") ;
		R_LR.Replace("우","") ;
		VIC_R_LEFTV.Format("%03s", "000") ;
		VIC_R_RIGHTV.Format("%03s", R_LR) ;
	}
	else
	{
		R_LR.Replace("-","") ;
		R_LR.Replace("좌","") ;
		VIC_R_LEFTV.Format("%03s", R_LR) ;
		VIC_R_RIGHTV.Format("%03s", "000") ;
	}

	int nL_LUX = atoi(L_LUX) / 100 ;
	int nR_LUX = atoi(R_LUX) / 100 ;

	int nVIC_L_UPV, nVIC_R_UPV, nVIC_L_DNV, nVIC_R_DNV, nVIC_L_LEFTV, nVIC_R_LEFTV, nVIC_L_RIGHTV, nVIC_R_RIGHTV;

	nVIC_L_UPV = (int)(atof(VIC_L_UPV) * 10) ;
	nVIC_R_UPV = (int)(atof(VIC_R_UPV) * 10 );
	nVIC_L_DNV = (int)(atof(VIC_L_DNV) * 10 );
	nVIC_R_DNV = (int)(atof(VIC_R_DNV) * 10 );
	nVIC_L_LEFTV = (int)(atof(VIC_L_LEFTV) * 10 );
	nVIC_R_LEFTV = (int)(atof(VIC_R_LEFTV) * 10 );
	nVIC_L_RIGHTV = (int)(atof(VIC_L_RIGHTV) * 10 );
	nVIC_R_RIGHTV = (int)(atof(VIC_R_RIGHTV) * 10 );

	CString strResult ;
	strResult.Format("%04d%04d%03d%03d%03d%03d%03d%03d%03d%03d%s", 
		nL_LUX, nR_LUX,
		nVIC_L_UPV,  nVIC_R_UPV,
		nVIC_L_DNV,  nVIC_R_DNV,
		nVIC_L_LEFTV,  nVIC_R_LEFTV,
		nVIC_L_RIGHTV,  nVIC_R_RIGHTV,
		strDS);
	CString strSend ;

	strSend.Format("%cCH030S02/%s/%s/%s%c" , 0x02, strJSNO, strCARNO, strResult,0x03  ) ;
	m_Database.FinishTest("1") ;
	//AfxMessageBox(strSend) ;

	//if (!bSerial)
		return ma->m_TcpClient.SendToServer(strSend) ;


//	else
	//	return pMain->m_CommThread.WriteComm((BYTE*)strSend.GetBuffer(), strSend.GetLength()) ;

	
	return TRUE ;

}



CString CMainFrame::ReadInIValue(CString strSecsion, CString strKey, CString strFile)
{
	char szBuff[MAX_PATH] ;	memset(szBuff,0,MAX_PATH);
	CString path;
	path.Format("%s\\%s", m_strProgramPath, strFile) ;
	GetPrivateProfileString(strSecsion, strKey,"",szBuff, MAX_PATH, path) ;
	CString strTemp ;	strTemp.Format("%s",szBuff) ;
	return strTemp ;
}
int CMainFrame::ReadInIValueInt(CString strSecsion, CString strKey, CString strFile)
{
	char szBuff[MAX_PATH] ;	memset(szBuff,0,MAX_PATH);
	CString path;
	path.Format("%s\\%s", m_strProgramPath, strFile) ;

	int nRes = GetPrivateProfileInt(strSecsion, strKey,0,path) ;
	
	return nRes ;
}

double CMainFrame::ReadInIValueDouble(CString strSecsion, CString strKey, CString strFile)
{
	char szBuff[MAX_PATH] ;	memset(szBuff,0,MAX_PATH);
	CString path;
	path.Format("%s\\config.ini", m_strProgramPath) ;
	GetPrivateProfileString(strSecsion, strKey,"",szBuff, MAX_PATH, path) ;
	CString strTemp ;	strTemp.Format("%s",szBuff) ;

	double dRes = atof(strTemp) ;
	return dRes ;


}


void	CMainFrame::WriteInIValue(CString strSecsion, CString strKey, int nValue, CString strFile)
{
	char szBuff[MAX_PATH] ;	memset(szBuff,0,MAX_PATH);
	CString path;
	path.Format("%s\\%s", m_strProgramPath, strFile) ;

	CString strValue ;
	strValue.Format("%d", nValue) ;
	WritePrivateProfileString(strSecsion, strKey, strValue,  path) ;
}


void	CMainFrame::WriteInIValue(CString strSecsion, CString strKey, CString strValue, CString strFile)
{
	char szBuff[MAX_PATH] ;	memset(szBuff,0,MAX_PATH);
	CString path;
	path.Format("%s\\%s", m_strProgramPath, strFile) ;
	WritePrivateProfileString(strSecsion, strKey, strValue,  path) ;

}

void CMainFrame::ReadIniFile()
{
	m_stConfig.strIP			  = ReadInIValue("CONFIG", "IP") ;
	m_stConfig.strPort	          = ReadInIValue("CONFIG", "PORT") ;
	m_stConfig.strPriority        = ReadInIValue("CONFIG", "PRIORITY") ;
	m_stConfig.strDisplayType     = ReadInIValue("CONFIG", "DISPLAY_TYPE") ;
	m_stConfig.strBoardPort		  = ReadInIValue("CONFIG", "BOARD_PORT") ;
	m_stConfig.strPCPort		  = ReadInIValue("CONFIG", "PC_PORT") ;
	m_stConfig.strBike			  = ReadInIValue("CONFIG", "BIKE_MODE") ;
	m_stConfig.strModelNM		  = ReadInIValue("CONFIG", "MODEL_NM") ;

	m_stConfig.strIn_CamID		  = ReadInIValue("CONFIG", "INCAM_ID") ;
	m_stConfig.strOutCamID		  = ReadInIValue("CONFIG", "OUTCAMID") ;
	
	m_stConfig.strSaveImage       = ReadInIValue("CONFIG", "SAVE_IMAGE") ;
	m_stConfig.strDBPath		  = ReadInIValue("CONFIG", "DBPATH") ;

	TRACE("") ;

}
void CMainFrame::ReadCamFile()
{
	m_stCamSet.dOutScope		= ReadInIValueDouble("CAMSET", "OUTSCOPE") ;
	m_stCamSet.dIn_Scope		= ReadInIValueDouble("CAMSET", "INSCOPE") ;
}

void CMainFrame::ReadPARAMFile()
{

	m_stParam.strModel_NM = ReadInIValue("PARAM", "LAST_MODEL" ) ;

	m_stParam.nHot_Count = ReadInIValueInt("PARAM", "HOT_AVG" ) ;
	m_stParam.nHot_Th = ReadInIValueInt("PARAM", "HOT_TH" ) ;

	m_stParam.nCut_Count = ReadInIValueInt("PARAM", "CUT_AVG" ) ;
	m_stParam.nCut_Th = ReadInIValueInt("PARAM", "CUT_TH" ) ;

	m_stParam.nHotAlgorizm = ReadInIValueInt("PARAM", "HOT_ALGORIZM" ) ;
	m_stParam.bUseBefore = ReadInIValueInt("PARAM", "USE_BEFORE_DATA" ) ;
	m_stParam.nBeforeDataCount = ReadInIValueInt("PARAM", "BEFORE_DATA_COUNT" ) ;



	m_stParam.nCopy_3rdLine = ReadInIValueInt("PARAM", "ADJUST_COPY") ;
	m_stParam.nTry_FindLine = ReadInIValueInt("PARAM", "FINDLINE_TRY") ;
	m_stParam.dtol_FindLine = ReadInIValueInt("PARAM", "FINDLINE_TOL") ;





	m_stCamSet.dOutScope		= ReadInIValueDouble("CAMSET", "OUTSCOPE") ;
	m_stCamSet.dIn_Scope		= ReadInIValueDouble("CAMSET", "INSCOPE") ;

	
	//LoadParamFromModel(m_stParam.strModel_NM) ;
}


void CMainFrame::ReadPARAMFileAlign()
{
	m_stParam.strModel_NM = ReadInIValue("PARAM", "LAST_MODEL" ) ;

	m_stParamAlign.nFC_Count = ReadInIValueInt("PARAM_ALIGN", "FC_AVG" ) ;
	m_stParamAlign.nFC_Th = ReadInIValueInt("PARAM_ALIGN", "FC_TH" ) ;

	m_stParamAlign.nFCAlgorizm = ReadInIValueInt("PARAM_ALIGN", "FC_ALGORIZM" ) ;
	m_stParamAlign.bUseBefore = ReadInIValueInt("PARAM_ALIGN", "USE_BEFORE_DATA" ) ;
	m_stParamAlign.nBeforeDataCount = ReadInIValueInt("PARAM_ALIGN", "BEFORE_DATA_COUNT" ) ;

	m_stParamAlign.nBoundary_X = ReadInIValueInt("PARAM_ALIGN", "OUT_BOUNDARY_X") ;
	m_stParamAlign.nBoundary_Y = ReadInIValueInt("PARAM_ALIGN", "OUT_BOUNDARY_Y") ;


	//LoadParamFromModel(m_stParam.strModel_NM) ;
	
}

void CMainFrame::SaveCamFile()
{
	CString strScope ;
	strScope.Format("%.1f", m_stCamSet.dOutScope); WriteInIValue("CAMSET", "OUTSCOPE", strScope) ;
	strScope.Format("%.1f", m_stCamSet.dIn_Scope); WriteInIValue("CAMSET", "INSCOPE", strScope) ;
}




void CMainFrame::SetArrayCalcCDHigh()
{
// 	m_stCalibration.nHIGH_CD[0] = m_stCalibration.nHIGH_CD_5000   ;
// 	m_stCalibration.nHIGH_CD[1] = m_stCalibration.nHIGH_CD_10000  ;
// 	m_stCalibration.nHIGH_CD[2] = m_stCalibration.nHIGH_CD_20000  ;
// 	m_stCalibration.nHIGH_CD[3] = m_stCalibration.nHIGH_CD_30000  ; 
// 	m_stCalibration.nHIGH_CD[4] = m_stCalibration.nHIGH_CD_40000  ;
// 	m_stCalibration.nHIGH_CD[5] = m_stCalibration.nHIGH_CD_50000  ;
// 	m_stCalibration.nHIGH_CD[6] = m_stCalibration.nHIGH_CD_60000  ;
// 	m_stCalibration.nHIGH_CD[7] = m_stCalibration.nHIGH_CD_70000  ;
// 	m_stCalibration.nHIGH_CD[8] = m_stCalibration.nHIGH_CD_100000 ;
// 	m_stCalibration.nHIGH_CD[9] = m_stCalibration.nHIGH_CD_120000 ;
}

void CMainFrame::ReadCalFileHighCD()
{
	//////////////////////////////////////////////////////////////////////////
	///상향등
	//////////////////////////////////////////////////////////////////////////

	if ( m_nHorL_Beam == 0) 
	{
		m_stCalibration.nHIGH_CD_ZERO         	= ReadInIValueInt("HIGH_CD", "ZERO", "Calibration.ini") ;       

		for ( int ni = 0 ; ni < 10 ; ni++)
		{
			m_stCalibration.nHIGH_CD[ni] = ReadInIValueInt("HIGH_CD", m_arrHIGHCD[ni], "Calibration.ini") ;       
		}

		
	}
	else
	{
		m_stCalibration.nHIGH_CD_ZERO         	= ReadInIValueInt("HIGH_CD", "ZERO", "Calibration.ini") ;       

		for ( int ni = 0 ; ni < 10 ; ni++)
		{
			m_stCalibration.nHIGH_CD[ni] = ReadInIValueInt("HIGH_CD", m_arrHIGHCD[ni], "Calibration.ini") ;       
		}
	}
	RefreshCalcData() ;
	

}

void CMainFrame::ReadCalFileLowCD() 
{
	//////////////////////////////////////////////////////////////////////////
	///하향등
	//////////////////////////////////////////////////////////////////////////

	m_stCalibration.nLOW_CD_ZERO         	= ReadInIValueInt("LOW_CD", "ZERO", "Calibration.ini") ;       

	for ( int ni = 0 ; ni < 10 ; ni++)
	{
		m_stCalibration.nLOW__CD[ni] = ReadInIValueInt("LOW_CD", m_arrLOW_CD[ni], "Calibration.ini") ;       
	}

	m_stCalibration.nLOW_CD_ZERO            = ReadInIValueInt("LOW_CD", "ZERO", "Calibration.ini") ;       
	m_stCalibration.nLOW_CD_2000            = ReadInIValueInt("LOW_CD", "2000", "Calibration.ini") ;       
	m_stCalibration.nLOW_CD_5000			= ReadInIValueInt("LOW_CD", "5000", "Calibration.ini") ;       
	m_stCalibration.nLOW_CD_8000			= ReadInIValueInt("LOW_CD", "8000", "Calibration.ini") ;       
	m_stCalibration.nLOW_CD_10000			= ReadInIValueInt("LOW_CD", "10000", "Calibration.ini") ;       
	m_stCalibration.nLOW_CD_15000			= ReadInIValueInt("LOW_CD", "15000", "Calibration.ini") ;       
	RefreshCalcDataLow();
}


void CMainFrame::ReadCalFileHighAngle() 
{

	m_stCalibration.nHIGH_ZERO_X			= ReadInIValueInt("HIGH_ANGLE", "ZEROX", "Calibration.ini") ;       
	m_stCalibration.nHIGH_ZERO_Y			= ReadInIValueInt("HIGH_ANGLE", "ZEROY", "Calibration.ini") ;       

	m_stCalibration.nHIGH_ANGLE_L1_X			= ReadInIValueInt("HIGH_ANGLE", "LEFT1_X", "Calibration.ini") ;       
	m_stCalibration.nHIGH_ANGLE_L2_X			= ReadInIValueInt("HIGH_ANGLE", "LEFT2_X", "Calibration.ini") ;       

	m_stCalibration.nHIGH_ANGLE_R1_X			= ReadInIValueInt("HIGH_ANGLE", "RIGHT1_X", "Calibration.ini") ;       
	m_stCalibration.nHIGH_ANGLE_R2_X			= ReadInIValueInt("HIGH_ANGLE", "RIGHT2_X", "Calibration.ini") ;       

	m_stCalibration.nHIGH_ANGLE_U1_X			= ReadInIValueInt("HIGH_ANGLE", "UP1_X", "Calibration.ini") ;       
	m_stCalibration.nHIGH_ANGLE_U2_X			= ReadInIValueInt("HIGH_ANGLE", "UP2_X", "Calibration.ini") ;       

	m_stCalibration.nHIGH_ANGLE_D1_X			= ReadInIValueInt("HIGH_ANGLE", "DOWN1_X", "Calibration.ini") ;       
	m_stCalibration.nHIGH_ANGLE_D2_X			= ReadInIValueInt("HIGH_ANGLE", "DOWN2_X", "Calibration.ini") ;   
	////

	m_stCalibration.nHIGH_ANGLE_L1_Y			= ReadInIValueInt("HIGH_ANGLE", "LEFT1_Y", "Calibration.ini") ;       
	m_stCalibration.nHIGH_ANGLE_L2_Y			= ReadInIValueInt("HIGH_ANGLE", "LEFT2_Y", "Calibration.ini") ;       

	m_stCalibration.nHIGH_ANGLE_R1_Y			= ReadInIValueInt("HIGH_ANGLE", "RIGHT1_Y", "Calibration.ini") ;       
	m_stCalibration.nHIGH_ANGLE_R2_Y			= ReadInIValueInt("HIGH_ANGLE", "RIGHT2_Y", "Calibration.ini") ;       

	m_stCalibration.nHIGH_ANGLE_U1_Y			= ReadInIValueInt("HIGH_ANGLE", "UP1_Y", "Calibration.ini") ;       
	m_stCalibration.nHIGH_ANGLE_U2_Y			= ReadInIValueInt("HIGH_ANGLE", "UP2_Y", "Calibration.ini") ;       

	m_stCalibration.nHIGH_ANGLE_D1_Y			= ReadInIValueInt("HIGH_ANGLE", "DOWN1_Y", "Calibration.ini") ;       
	m_stCalibration.nHIGH_ANGLE_D2_Y			= ReadInIValueInt("HIGH_ANGLE", "DOWN2_Y", "Calibration.ini") ;   

	RefreshAngleData() ;
}


void CMainFrame::ReadCalFileLowAngle() 
{
	m_stCalibration.nLOW_ZERO_X				= ReadInIValueInt("LOW_ANGLE", "ZEROX", "Calibration.ini") ;   
	m_stCalibration.nLOW_ZERO_Y				= ReadInIValueInt("LOW_ANGLE", "ZEROY", "Calibration.ini") ;   

	m_stCalibration.nLOW_ANGLE_L1_X		= ReadInIValueInt("LOW_ANGLE", "LEFT1_X", "Calibration.ini") ;   
	m_stCalibration.nLOW_ANGLE_L1_Y		= ReadInIValueInt("LOW_ANGLE", "LEFT1_Y", "Calibration.ini") ;   

	m_stCalibration.nLOW_ANGLE_R1_X		= ReadInIValueInt("LOW_ANGLE", "RIGHT1_X", "Calibration.ini") ;  
	m_stCalibration.nLOW_ANGLE_R1_Y		= ReadInIValueInt("LOW_ANGLE", "RIGHT1_Y", "Calibration.ini") ;  

	m_stCalibration.nLOW_ANGLE_U1_X		= ReadInIValueInt("LOW_ANGLE", "UP1_X", "Calibration.ini") ;     
	m_stCalibration.nLOW_ANGLE_U1_Y		= ReadInIValueInt("LOW_ANGLE", "UP1_Y", "Calibration.ini") ;     

	m_stCalibration.nLOW_ANGLE_D1_X		= ReadInIValueInt("LOW_ANGLE", "DOWN1_X", "Calibration.ini") ;   
	m_stCalibration.nLOW_ANGLE_D1_Y		= ReadInIValueInt("LOW_ANGLE", "DOWN1_Y", "Calibration.ini") ;   


	m_stCalibration.nLOW_ANGLE_L2_X		= ReadInIValueInt("LOW_ANGLE", "LEFT2_X", "Calibration.ini") ;   
	m_stCalibration.nLOW_ANGLE_L2_Y		= ReadInIValueInt("LOW_ANGLE", "LEFT2_Y", "Calibration.ini") ;   
								
	m_stCalibration.nLOW_ANGLE_R2_X		= ReadInIValueInt("LOW_ANGLE", "RIGHT2_X", "Calibration.ini") ;  
	m_stCalibration.nLOW_ANGLE_R2_Y		= ReadInIValueInt("LOW_ANGLE", "RIGHT2_Y", "Calibration.ini") ;  
								
	m_stCalibration.nLOW_ANGLE_U2_X		= ReadInIValueInt("LOW_ANGLE", "UP2_X", "Calibration.ini") ;     
	m_stCalibration.nLOW_ANGLE_U2_Y		= ReadInIValueInt("LOW_ANGLE", "UP2_Y", "Calibration.ini") ;     
								
	m_stCalibration.nLOW_ANGLE_D2_X		= ReadInIValueInt("LOW_ANGLE", "DOWN2_X", "Calibration.ini") ;   
	m_stCalibration.nLOW_ANGLE_D2_Y		= ReadInIValueInt("LOW_ANGLE", "DOWN2_Y", "Calibration.ini") ;   
	RefreshAngleDataLow() ;
}

void CMainFrame::ReadStdFile()
{
	
	
}


void CMainFrame::GetLowStdValue(IN int nHeight, OUT int &nMIN, int &nMAX)
{

	// 기준치 해야함.
// 
// 	if ( atoi(m_stSTDData.nLOW_HEIGHT_MAX1 >= nHeight  )
// 	{
// 		nMIN = m_stSTDData.nLOW_STD_MIN1 ;
// 		nMAX = m_stSTDData.nLOW_STD_MAX1 ;
// 	}
// 	else
// 	{
// 		nMIN = m_stSTDData.nLOW_STD_MIN2 ;
// 		nMAX = m_stSTDData.nLOW_STD_MAX2 ;
// 	}
}

void CMainFrame::WriteIniFile()
{
	
	WriteInIValue("CONFIG", "IP", m_stConfig.strIP) ;
	WriteInIValue("CONFIG", "PORT", m_stConfig.strPort) ;
	WriteInIValue("CONFIG", "PRIORITY", m_stConfig.strPriority) ;
	WriteInIValue("CONFIG", "DISPLAY_TYPE", m_stConfig.strDisplayType ) ;
	WriteInIValue("CONFIG", "BOARD_PORT", m_stConfig.strBoardPort) ;
	WriteInIValue("CONFIG", "PC_PORT", m_stConfig.strPCPort) ;
	WriteInIValue("CONFIG", "BIKE_MODE", m_stConfig.strBike) ;
	WriteInIValue("CONFIG", "SAVE_IMAGE", m_stConfig.strSaveImage) ;


	WriteInIValue("CONFIG", "DBPATH", m_stConfig.strDBPath) ;


}

void CMainFrame::OnClose()
{
	if ( m_pDlgSimul )
	{
		m_pDlgSimul->DestroyWindow() ;
	}
	if ( m_pDlgInCam)
	{
		m_pDlgInCam->DestroyWindow() ;
	}
	if ( m_pDlgBoard)
	{
		m_pDlgBoard->DestroyWindow() ;
	}
	if ( m_pDlgParam)
		m_pDlgParam->DestroyWindow() ;
	if ( m_pDlgAlign)
		m_pDlgAlign->DestroyWindow() ;
	if ( m_pDlgModel) 
		m_pDlgModel->DestroyWindow() ;
	CFrameWnd::OnClose();
}

void CMainFrame::UpdateDisplay()
{
	CViewMesure *pView = (CViewMesure *)m_pFormView[VIEW_MEASURE] ;
	if ( !pView ) return ;
	if (m_nCurrentView != VIEW_MEASURE ) return ;	
	pView->UpdateDisplay() ;

}


//Ex 1.9 * 17.4 = 33.06CM
double CMainFrame::DegreeToCM(double dDeg )
{
	return  dDeg * DEGTOCM ;
}

//Ex (17.4 * 3.4482) / 60 = 1도
double CMainFrame::CMToDegree(double dCM )
{
	return ((dCM * DEGREE_P) / N60) ;
}

// 각도 1.5를 주면 1분 30도 를 리턴함. ;
void CMainFrame::DegreeToDegMin(double dDeg , int &nResDeg, int &nMin)
{
	nResDeg = (int)dDeg  ;
	double dNamo = dDeg - nResDeg ;
	double dRes  =  dNamo * N60 + 0.5 ;
	nMin = (int)dRes ;

	if ( nMin == 60 ) 
	{
		nResDeg++ ;
		nMin = 0 ;
	}
}

// 각도를 주면 분을 주면 cm 을 리턴한다 ;
// 1 -> 17.4 ;
double CMainFrame::DegreeMinToCM(double dDegMin)
{
	int nMok = (int)dDegMin ;
	double dNamo = dDegMin - nMok  ;
	double dHap = nMok + ((dNamo * 100) / 60) ;
	double dRes = DegreeToCM(dHap ) ;

	return dRes ;

}
// 각도와 분을 주면 cm을 리턴한다.
// 1분 00도 -> 17.4 ;
double CMainFrame::DegreeMinToCM(int nDeg, int nMin)
{
	int nMok = nDeg ;
	double dNamo  ;
	if (nMin == 0) dNamo = 0 ;
	else		   dNamo = nMin / 100 ;

	double dHap = nMok + ((dNamo * 100) / 60) ;
	double dRes = DegreeToCM(dHap ) ;

	return dRes ;

}



void CMainFrame::OuterCamShow(cv::Mat srcImage)
{
	if ( m_nCurrentView != VIEW_ALIGN) return ;
	CViewAlign *pView = (CViewAlign  *)m_pFormView[VIEW_ALIGN] ;
	if ( !pView) return ;

	m_ImageProcess.DrawMat(pView->m_ST_IMAGE.GetDC()->m_hDC, srcImage,0 , 0, pView->m_ImageRT.Width(), pView->m_ImageRT.Height());
	
}

void CMainFrame::DisplayCamSet(Point pt, int nValue)
{
	CViewCamSet *pView = (CViewCamSet  *)m_pFormView[VIEW_CAMSET] ;
	if ( !pView) return ;
	pView->DisplayCamSet(pt, nValue) ;
	return ;
}

void CMainFrame::DisplayCalcValue(Point pt, int nValue)
{
	CViewCalcHigh *pView = (CViewCalcHigh  *)m_pFormView[VIEW_CALC_HIGH] ;
	if ( !pView) return ;
	pView->DisplayCalcData(pt, nValue) ;
	return ;
}
void CMainFrame::DisplayCalcValueLow(Point pt, int nValue)
{
	CViewCalcLow *pView = (CViewCalcLow  *)m_pFormView[VIEW_CALC_LOW] ;
	if ( !pView) return ;
	pView->DisplayCalcData(pt, nValue) ;
	return ;
}
void CMainFrame::DisplayMeasureValue(Point pt, int nValue)
{
	CViewMesure *pView = (CViewMesure  *)m_pFormView[VIEW_MEASURE] ;
	if ( !pView) return ;
	pView->DisplayMeasureData(pt, nValue) ;
	return ;
}


void	CMainFrame::DisplayCamSetClick(Point pt, int nValue) 
{
	if (m_nCurrentView != VIEW_CAMSET ) return ;

	CViewCamSet *pView = (CViewCamSet  *)m_pFormView[VIEW_CAMSET] ;
	if ( !pView) return ;
	pView->DisplayCamSetClick(pt, nValue) ;
	return ;
}
void	CMainFrame::ReceiveBoardData(CString strData)
{
	m_pDlgBoard->RefreshUI(strData) ;

	if ( strData == "<K1000000000000000>" ) // 다음;
	{
		switch(m_nCurrentView)
		{
		case VIEW_ALIGN:    // 첫 화면 ;
			{
				CViewAlign *pView = (CViewAlign  *)m_pFormView[m_nCurrentView] ;
				pView->NextButton() ;
			}
			break;
		case VIEW_CONFIG:
			{
				CViewConfig *pView = (CViewConfig  *)m_pFormView[m_nCurrentView] ;
				ShowSelectedView(VIEW_MAIN) ;
			}
			break;
		case VIEW_FIND:
			{
				CViewFind *pView = (CViewFind  *)m_pFormView[m_nCurrentView] ;
				ShowSelectedView(VIEW_MAIN) ;
			}
			break;
		case VIEW_INIT:
			{
				CViewInit *pView = (CViewInit  *)m_pFormView[m_nCurrentView] ;
				ma->SetTimer(2, 100, NULL) ;
			}

			break;
		case VIEW_MAIN:
			{
				CViewMain *pView = (CViewMain  *)m_pFormView[m_nCurrentView] ;
				pView->OnBnClickedBtStart() ;
			}
			break;
		case VIEW_MEASURE:
			{
				CViewMesure *pView = (CViewMesure  *)m_pFormView[m_nCurrentView] ;
				pView->NextButton() ;
			}

			break;
		case VIEW_RESULT:
			{
				CViewResult *pView = (CViewResult  *)m_pFormView[m_nCurrentView] ;
				ShowSelectedView(VIEW_MAIN) ;
			}
			break;
		case VIEW_CAMSET:
			{
				CViewCamSet *pView = (CViewCamSet  *)m_pFormView[m_nCurrentView] ;
				ShowSelectedView(VIEW_MAIN) ;
			}
			break;
		case VIEW_CALC_HIGH:
			{
				CViewCalcHigh *pView = (CViewCalcHigh  *)m_pFormView[m_nCurrentView] ;
				ShowSelectedView(VIEW_MAIN) ;
			}
		case VIEW_CALC_LOW:
			{
				CViewCalcHigh *pView = (CViewCalcHigh  *)m_pFormView[m_nCurrentView] ;
				ShowSelectedView(VIEW_MAIN) ;
			}
			break;
		}

	}
	else if ( strData == "<K0100000000000000>") // 체크 ;
	{

	}
	else if ( strData == "<K1010000000000000>")// 취소		 ;
	{
		switch(m_nCurrentView)
		{
		case VIEW_ALIGN:    // 첫 화면 ;
			{
				CViewAlign *pView = (CViewAlign  *)m_pFormView[m_nCurrentView] ;
			}
			break;
		case VIEW_CONFIG:
			{
				CViewConfig *pView = (CViewConfig  *)m_pFormView[m_nCurrentView] ;
			}
			break;
		case VIEW_FIND:
			{
				CViewFind *pView = (CViewFind  *)m_pFormView[m_nCurrentView] ;
			}
			break;
		case VIEW_INIT:
			{
				CViewInit *pView = (CViewInit  *)m_pFormView[m_nCurrentView] ;
			}

			break;
		case VIEW_MAIN:
			{
				CViewMain *pView = (CViewMain  *)m_pFormView[m_nCurrentView] ;
				ShowSelectedView(VIEW_ALIGN) ;
			}
			break;
		case VIEW_MEASURE:
			{
				CViewMesure *pView = (CViewMesure  *)m_pFormView[m_nCurrentView] ;
			}

			break;
		case VIEW_RESULT:
			{
				CViewResult *pView = (CViewResult  *)m_pFormView[m_nCurrentView] ;
			}
			break;
		case VIEW_CAMSET:
			{
				CViewCamSet *pView = (CViewCamSet  *)m_pFormView[m_nCurrentView] ;
			}
			break;
		case VIEW_CALC_HIGH:
			{
				CViewCalcHigh *pView = (CViewCalcHigh  *)m_pFormView[m_nCurrentView] ;
			}
			break;
		}

	}
	else if ( strData == "<K0101000000000000>")// 2등4등	 ;
	{
		if ( m_nCurrentView != VIEW_MAIN) return ;
		CViewMain *pView = (CViewMain  *)m_pFormView[m_nCurrentView] ;

		pView->m_nDS = !pView->m_nDS;

		
		pView->UpdateData(FALSE) ;
		pView->Refresh2RDDS(pView->m_nDS);
		
	}
	else if ( strData == "<K0000100000000000>")// LorR	   ;
	{
		if ( m_nCurrentView != VIEW_MAIN) return ;
		CViewMain *pView = (CViewMain  *)m_pFormView[m_nCurrentView] ;

		pView->ListUP() ;
	}
	else if ( strData == "<K0000010000000000>")// 상향하향  ;
	{
		if ( m_nCurrentView != VIEW_MAIN) return ;
		CViewMain *pView = (CViewMain  *)m_pFormView[m_nCurrentView] ;
		pView->ListDN() ;
	}
	
	return ;

}



int CMainFrame::GetCalcLux(int nOrijinData)
{

	for ( int ni = 0 ; ni < m_nCalcCount-1 ; ni++)
	{
		// 기울기;
		m_dArrSpanvalue[ni] = (double)((double)(m_arrKey[ni+1] - m_arrKey[ni]) /  (double)(m_arrValue[ni+1] - m_arrValue[ni])) ;
	}

	int nResValue =0 ;

	int nk = 1 ;

	if ( nOrijinData <= m_arrValue[0])
	{
		nResValue = (int)(nOrijinData * (double)((double)m_arrKey[0]/(double)m_arrValue[0]) ) ; 

	}
	else if ( nOrijinData >= m_arrValue[m_nCalcCount-1])
	{
		nResValue = (int)(nOrijinData * (double)((double)m_arrKey[m_nCalcCount-1]/(double)m_arrValue[m_nCalcCount-1]) ) ; 
	}
	else
	{
		for ( nk = 1 ; nk < m_nCalcCount ; nk++)
		{
			if (nOrijinData <= m_arrValue[nk])
			{
				nResValue = GetSpanValue(nOrijinData, m_arrKey[nk-1], m_arrValue[nk-1], m_dArrSpanvalue[nk-1]);
				break;
			}
		}
	}

	int nRes = 0;
	if ( nResValue != 0 )
	{
		nRes = (int)((int)nResValue / 100 );
		nRes = nRes * 100 ;
	}

	return nRes ;

}


int CMainFrame::GetCalcLuxLow(int nOrijinData)
{

	for ( int ni = 0 ; ni < m_nCalcCountLow-1 ; ni++)
	{
		// 기울기;
		m_dArrSpanvalueLow[ni] = (double)((double)(m_arrKeyLow[ni+1] - m_arrKeyLow[ni]) /  (double)(m_arrValueLow[ni+1] - m_arrValueLow[ni])) ;
	}

	int nResValue =0 ;

	int nk = 1 ;

	if ( nOrijinData <= m_arrValueLow[0])
	{
		nResValue = (int)(nOrijinData * (double)((double)m_arrKeyLow[0]/(double)m_arrValueLow[0]) ) ; 

	}
	else if ( nOrijinData >= m_arrValueLow[m_nCalcCountLow-1])
	{
		nResValue = (int)(nOrijinData * (double)((double)m_arrKeyLow[m_nCalcCountLow-1]/(double)m_arrValue[m_nCalcCountLow-1]) ) ; 
	}
	else
	{
		for ( nk = 1 ; nk < m_nCalcCountLow ; nk++)
		{
			if (nOrijinData <= m_arrValueLow[nk])
			{
				nResValue = GetSpanValue(nOrijinData, m_arrKeyLow[nk-1], m_arrValueLow[nk-1], m_dArrSpanvalueLow[nk-1]);
				break;
			}
		}
	}

	int nRes = 0;
	if ( nResValue != 0 )
	{
		nRes = (int)((int)nResValue / 100 );
		nRes = nRes * 100 ;
	}

	return nRes ;

}


void	CMainFrame::RefreshCalcData() 
{
	m_nCalcCount = 0  ;
	int nIndex = 0 ;

	//kdg. 해야함.
	//m_nHorL_Beam = N00 ;


	for ( int ni = 0 ; ni < 10 ; ni++)
	{
		if ( m_stCalibration.nHIGH_CD[ni] != 0 )
		{
			m_arrKey[nIndex] = atoi(m_arrHIGHCD[ni]) ;
			m_arrValue[nIndex] = m_stCalibration.nHIGH_CD[ni] ;
			nIndex++ ;
		}
	}

	m_nCalcCount = nIndex ;
}


void	CMainFrame::RefreshCalcDataLow() 
{
	m_nCalcCountLow = 0  ;
	int nIndex = 0 ;

	for ( int ni = 0 ; ni < 10 ; ni++)
	{
		if ( m_stCalibration.nLOW__CD[ni] != 0 )
		{
			m_arrKeyLow[nIndex] = atoi(m_arrLOW_CD[ni]) ;
			m_arrValueLow[nIndex] = m_stCalibration.nLOW__CD[ni] ;
			nIndex++ ;
		}
	}

	m_nCalcCountLow = nIndex ;
}



void CMainFrame::RefreshAngleData()
{
	m_nH_Ang_Val_L[0] = m_stCalibration.nHIGH_ZERO_X ;
	m_nH_Ang_Val_L[1] = m_stCalibration.nHIGH_ANGLE_L1_X ;
	m_nH_Ang_Val_L[2] = m_stCalibration.nHIGH_ANGLE_L2_X ;

	m_nH_Ang_Val_R[0] = m_stCalibration.nHIGH_ZERO_X ;
	m_nH_Ang_Val_R[1] = m_stCalibration.nHIGH_ANGLE_R1_X ;
	m_nH_Ang_Val_R[2] = m_stCalibration.nHIGH_ANGLE_R2_X ;

	m_nH_Ang_Val_U[0] = m_stCalibration.nHIGH_ZERO_Y ;
	m_nH_Ang_Val_U[1] = m_stCalibration.nHIGH_ANGLE_U1_Y ;
	m_nH_Ang_Val_U[2] = m_stCalibration.nHIGH_ANGLE_U2_Y ;

	m_nH_Ang_Val_D[0] = m_stCalibration.nHIGH_ZERO_Y ;
	m_nH_Ang_Val_D[1] = m_stCalibration.nHIGH_ANGLE_D1_Y ;
	m_nH_Ang_Val_D[2] = m_stCalibration.nHIGH_ANGLE_D2_Y ;


	
	
}

void CMainFrame::RefreshAngleDataLow()
{

	m_nL_Ang_Val_L[0] = m_stCalibration.nLOW_ZERO_X ;
	m_nL_Ang_Val_L[1] = m_stCalibration.nLOW_ANGLE_L1_X ;
	m_nL_Ang_Val_L[2] = m_stCalibration.nLOW_ANGLE_L2_X ;

	m_nL_Ang_Val_R[0] = m_stCalibration.nLOW_ZERO_X ;
	m_nL_Ang_Val_R[1] = m_stCalibration.nLOW_ANGLE_R1_X ;
	m_nL_Ang_Val_R[2] = m_stCalibration.nLOW_ANGLE_R2_X ;

	m_nL_Ang_Val_U[0] = m_stCalibration.nLOW_ZERO_Y ;
	m_nL_Ang_Val_U[1] = m_stCalibration.nLOW_ANGLE_U1_Y ;
	m_nL_Ang_Val_U[2] = m_stCalibration.nLOW_ANGLE_U2_Y ;

	m_nL_Ang_Val_D[0] = m_stCalibration.nLOW_ZERO_Y ;
	m_nL_Ang_Val_D[1] = m_stCalibration.nLOW_ANGLE_D1_Y ;
	m_nL_Ang_Val_D[2] = m_stCalibration.nLOW_ANGLE_D2_Y ;

}

int  CMainFrame::GetSpanValue(int nReadValue, int nKey, int nValue, double dSpan)
{
	double dRes  = (double)((nReadValue - nValue) * dSpan) + nKey ;
	return (int)dRes ;	
}
void CMainFrame::SS_InvalidTextUpdate(CWnd *pWnd)
{
	CRect useRect;
	pWnd->GetWindowRect(useRect);
	ScreenToClient(&useRect);
	InvalidateRect(useRect);
}



double  CMainFrame::GetPixcelToCMX_L()
{
	Point2d ptCM ;
	// 325 - 255  = 70; 원점 에서 좌1을 뺀다.
	int nTemp = ma->m_stCalibration.nHIGH_ZERO_X -  ma->m_stCalibration.nHIGH_ANGLE_L1_X ;

	// 1도가 70 픽셀 이다

	return nTemp / DEGTOCM ;

}
double  CMainFrame::GetPixcelToCMY_U()
{
	Point2d ptCM ;
	// 325 - 255  = 70; 원점 에서 좌1을 뺀다.
	int nTemp = ma->m_stCalibration.nHIGH_ZERO_Y -  ma->m_stCalibration.nHIGH_ANGLE_U1_Y ;

	// 1도가 70 픽셀 이다

	return nTemp / DEGTOCM ;

}

double  CMainFrame::GetPixcelToCMX_R()
{
	Point2d ptCM ;
	// 325 - 255  = 70; 원점 에서 좌1을 뺀다.
	int nTemp = abs(ma->m_stCalibration.nHIGH_ZERO_X -  ma->m_stCalibration.nHIGH_ANGLE_R1_X) ;

	// 1도가 70 픽셀 이다

	return nTemp / DEGTOCM ;

}
double  CMainFrame::GetPixcelToCMY_D()
{
	Point2d ptCM ;

	int nTemp = abs(ma->m_stCalibration.nHIGH_ZERO_Y -  ma->m_stCalibration.nHIGH_ANGLE_D1_Y) ;

	// 1도가 70 픽셀 이다

	return nTemp / DEGTOCM ;

}


Point2f CMainFrame::ConvertWinPosToCM( Point pt )
{
	Point2d ptCM ;

	Point ptCenter ;
	ptCenter.x = pt.x - ma->m_stCalibration.nHIGH_ZERO_X ;
	ptCenter.y = pt.y - ma->m_stCalibration.nHIGH_ZERO_Y ;



	return ptCenter ;

}





double CMainFrame::dCalcDataL(int nInputData)
{
	double dResdata = 0  ;
	double dAng_Span[2] ;

	int	 nAngleVal[3] ;
	for ( int ni = 0  ; ni < 3 ; ni++)
	{
		if ( m_nHorL_Beam == 0) nAngleVal[ni] = m_nH_Ang_Val_L[ni] ;
		else					nAngleVal[ni] = m_nL_Ang_Val_L[ni] ;

		nAngleVal[ni] = m_nH_Ang_Val_L[ni] ;
	}

	

	for ( int ni = 0 ; ni < 3-1 ; ni++)
	{
		// 기울기;
		double dTempVKey  = m_nAng_Key[ni+1] - m_nAng_Key[ni] ;
		double dTempValue = nAngleVal[ni+1] - nAngleVal[ni] ;
		dTempValue = fabs(dTempValue) ;
		dAng_Span[ni] = dTempVKey / dTempValue;

	}
	if ( nInputData <= nAngleVal[0] && nInputData > nAngleVal[1] )
	{
		dResdata = (double)((nAngleVal[0] - nInputData) * dAng_Span[0]) + m_nAng_Key[0] ;
	}
	else
	{
		dResdata = (double)((nAngleVal[1] - nInputData) * dAng_Span[1]) + m_nAng_Key[1] ;
	}

	//mm->cm
	if ( dResdata != 0 )
		dResdata = dResdata / 10 ;
	return dResdata ;
}

double CMainFrame::dCalcDataR(int nInputData)
{
	double dResdata = 0  ;
	double dAng_Span[2] ;

	int	 nAngleVal[3] ;
	for ( int ni = 0  ; ni < 3 ; ni++)
	{
		if ( m_nHorL_Beam == 0) nAngleVal[ni] = m_nH_Ang_Val_R[ni] ;
		else					nAngleVal[ni] = m_nL_Ang_Val_R[ni] ;

		nAngleVal[ni] = m_nH_Ang_Val_R[ni] ;
	}

	for ( int ni = 0 ; ni < 2 ; ni++)
	{
		// 기울기;
		double dTempVKey  = m_nAng_Key[ni+1] - m_nAng_Key[ni] ;
		double dTempValue = nAngleVal[ni+1] - nAngleVal[ni] ;
		dTempValue = fabs(dTempValue) ;
		dAng_Span[ni] = dTempVKey / dTempValue;

	}
	if ( nInputData >= nAngleVal[0] && nInputData < nAngleVal[1] )
	{
		dResdata = (double)((nInputData - nAngleVal[0] ) * dAng_Span[0]) + m_nAng_Key[0] ;
	}
	else
	{
		
		dResdata = (double)(( nInputData - nAngleVal[1] ) * dAng_Span[1]) + m_nAng_Key[1] ;
	}

	//mm->cm'
	if ( dResdata != 0 )
		dResdata = dResdata / 10 ;
	return dResdata ;

}


double CMainFrame::dCalcDataU(int nInputData)
{
	double dResdata = 0  ;
	double dAng_Span[2] ;

	int	 nAngleVal[3] ;
	for ( int ni = 0  ; ni < 3 ; ni++)
	{
		if ( m_nHorL_Beam == 0) nAngleVal[ni] = m_nH_Ang_Val_U[ni] ;
		else					nAngleVal[ni] = m_nL_Ang_Val_U[ni] ;
		nAngleVal[ni] = m_nH_Ang_Val_U[ni] ;

	}

	for ( int ni = 0 ; ni < 3-1 ; ni++)
	{
		// 기울기;
		double dTempVKey  = m_nAng_Key[ni+1] - m_nAng_Key[ni] ;
		double dTempValue = nAngleVal[ni+1] - nAngleVal[ni] ;
		dTempValue = fabs(dTempValue) ;
		dAng_Span[ni] = dTempVKey / dTempValue;

	}
	if ( nInputData <= nAngleVal[0] && nInputData > nAngleVal[1] )
	{
		dResdata = (double)((nAngleVal[0] - nInputData) * dAng_Span[0]) + m_nAng_Key[0] ;
	}
	else
	{
		dResdata = (double)((nAngleVal[1] - nInputData) * dAng_Span[1]) + m_nAng_Key[1] ;
	}

	//mm->cm
	if ( dResdata != 0 )
		dResdata = dResdata / 10 ;

	return dResdata ;

}

double CMainFrame::dCalcDataD(int nInputData)
{
	double dResdata = 0  ;

	double dAng_Span[2] ;

	int	 nAngleVal[3] ;
	for ( int ni = 0  ; ni < 3 ; ni++)
	{
		if ( m_nHorL_Beam == 0) nAngleVal[ni] = m_nH_Ang_Val_D[ni] ;
		else					nAngleVal[ni] = m_nL_Ang_Val_D[ni] ;

		nAngleVal[ni] = m_nH_Ang_Val_D[ni] ;
	}

	for ( int ni = 0 ; ni < 2 ; ni++)
	{
		// 기울기;
		//m_dH_Ang_Span_D[ni] = fabs((double)((double)(m_nH_Ang_Key[ni+1] - m_nH_Ang_Key[ni]) /  (double)(m_nH_Ang_Val_D[ni+1] - m_nH_Ang_Val_D[ni]))) ;

		double dTempVKey  = m_nAng_Key[ni+1] - m_nAng_Key[ni] ;
		double dTempValue = nAngleVal[ni+1] - nAngleVal[ni] ;
		dTempValue = fabs(dTempValue) ;
		dAng_Span[ni] = dTempVKey / dTempValue;
	}
	if ( nInputData >= nAngleVal[0] && nInputData < nAngleVal[1] )
	{
		dResdata = (double)((nInputData - nAngleVal[0]  ) * dAng_Span[0]) + m_nAng_Key[0] ;
	}
	else
	{
		dResdata = (double)((nInputData - nAngleVal[1]  ) * dAng_Span[1]) + m_nAng_Key[1] ;
	}

	//mm->cm
	if ( dResdata != 0 )
		dResdata = fabs(dResdata / 10) ;
	return dResdata ;

}






void CMainFrame::RegistTestNum()
{
	ma->m_Database.DeleteDBItem("tbl_HLTHigh", "C_NO", "0328118511");
	ma->m_Database.DeleteDBItem("tbl_HLT_Low", "C_NO", "0328118511");
	ma->m_Database.DeleteDBItem("tbl_CarInfo", "C_NO", "0328118511");

	CTime time = CTime::GetCurrentTime() ;
	CString strDate ;
	strDate.Format("%04d-%02d-%02d", time.GetYear(), time.GetMonth(), time.GetDay()) ;




	CStringArray arrName, arrVal;


	arrName.Add("JSNO"); arrVal.Add("D1234");
	arrName.Add("C_NO"); arrVal.Add("0328118511");
	arrName.Add("STEP"); arrVal.Add("0");
	arrName.Add("TEST_DATE"); arrVal.Add(strDate);
	arrName.Add("PANJ"); arrVal.Add("F");

	if ( ma->m_Database.SendSqpStringInsert("tbl_CarInfo", arrName, arrVal) )
	{
		//AfxMessageBox("등록 되었습니다.") ;
		CViewMain *pView = (CViewMain *)ma->m_pFormView[VIEW_MAIN] ;
		if ( pView ) 
			pView->UpdateListData() ;
	}

}

BOOL CMainFrame::PreTranslateMessage(MSG* pMsg)
{
	if(pMsg->message==WM_KEYDOWN &&  pMsg->wParam==VK_F7 )
	{
		m_pDlgParam->ShowParam() ;
		return TRUE;
	}
	else if(pMsg->message==WM_KEYDOWN &&  pMsg->wParam==VK_F8)
	{
		m_pDlgAlign->ShowParam() ;
		return TRUE;
	}
	else if(pMsg->message==WM_KEYDOWN && pMsg->wParam==VK_F9)
	{
		m_pDlgModel->ShowParam() ;
		return TRUE;
	}


	return CFrameWnd::PreTranslateMessage(pMsg);
}

int CMainFrame::GetIndexHighCD(int nCalcSTD)
{
	int nIndex ;

	switch(nCalcSTD)
	{
	case 0:
		nIndex = 0 ;
		break;
	case 10000:
		nIndex = 0 ;
		break;
	case 20000:
		nIndex = 1 ;
		break;
	case 30000:
		nIndex = 2 ;
		break;
	case 40000:
		nIndex = 3 ;
		break;
	case 50000:
		nIndex = 4 ;
		break;
	case 60000:
		nIndex = 5 ;
		break;
	case 70000:
		nIndex = 6 ;
		break;
	case 80000:
		nIndex = 7 ;
		break;
	case 90000:
		nIndex = 8 ;
		break;
	case 100000:
		nIndex = 9 ;
		break;
	default:
		return 0 ;
		break;
	}
	return nIndex ;
}

int CMainFrame::GetIndex_LowCD(int nCalcSTD)
{
	int nIndex ;

	switch(nCalcSTD)
	{
	case 0:
		nIndex = 0 ;
		break;
	case 2000:
		nIndex = 0 ;
		break;
	case 5000:
		nIndex = 1 ;
		break;
	case 8000:
		nIndex = 2 ;
		break;
	case 10000:
		nIndex = 3 ;
		break;
	case 15000:
		nIndex = 4 ;
		break;
	case 20000:
		nIndex = 5 ;
		break;
	case 25000:
		nIndex = 6 ;
		break;
	case 30000:
		nIndex = 7 ;
		break;
	case 35000:
		nIndex = 8 ;
		break;
	case 40000:
		nIndex = 9 ;
		break;
	default:
		return 0 ;
		break;
	}
	return nIndex ;
}

void CMainFrame::CalibrationHighCD(int nIndex, int nValue)
{
	ma->m_stCalibration.nHIGH_CD[nIndex] = nValue ;
}

void CMainFrame::Calibration_LowCD(int nIndex, int nValue)
{
	ma->m_stCalibration.nLOW__CD[nIndex] = nValue ;
}

void CMainFrame::SaveCalcAngle()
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

void CMainFrame::SaveCalcLux()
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
	ma->WriteInIValue("HIGH_CD", "80000",  ma->m_stCalibration.nHIGH_CD[7], "calibration.ini") ;
	ma->WriteInIValue("HIGH_CD", "90000",  ma->m_stCalibration.nHIGH_CD[8], "calibration.ini") ;
	ma->WriteInIValue("HIGH_CD", "100000", ma->m_stCalibration.nHIGH_CD[9], "calibration.ini") ;
	//ma->WriteInIValue("HIGH_CD", "120000", ma->m_stCalibration.nHIGH_CD[8], "calibration.ini") ;

}

void CMainFrame::LoadParamFromModel(CString strModel)
{
	CTbl_Model cData ;
	m_nCutLHDorRRD = 0 ;

	ma->m_Database.FindModelParam(&cData, strModel) ;
	if ( cData.MODEL_NM == "" )
	{
		ma->m_Database.FindModelParam(&cData, "DEFAULT") ;
	}
	

	m_cCurModel = cData ;

	CViewMain *pView = (CViewMain *)ma->m_pFormView[VIEW_MAIN] ;
	if (pView) pView->RefreshModel(cData.MODEL_NM) ;

	m_nCutLHDorRRD = 0 ;

	if ( cData.MODEL_NM.Find("RHD") >= 0 )
	{
		m_nCutLHDorRRD = 1 ;
		m_LogServer.LogInfo("RHD CAR") ;
	}
	else
	{
		m_nCutLHDorRRD = 0 ;
	}
	m_stParamAlign.nFC_Count = atoi(cData.A_HP_CNT) ; //ReadInIValueInt("PARAM_ALIGN", "FC_AVG" ) ;
	m_stParamAlign.nFC_Th = atoi(cData.A_HP_THE) ; // ReadInIValueInt("PARAM_ALIGN", "FC_TH" ) ;

	m_stParamAlign.nFCAlgorizm = atoi(cData.A_ALGORI) ; // ReadInIValueInt("PARAM_ALIGN", "FC_ALGORIZM" ) ;
	m_stParamAlign.nBeforeDataCount = atoi(cData.A_BE_CNT) ; //ReadInIValueInt("PARAM_ALIGN", "BEFORE_DATA_COUNT" ) ;

	m_stParamAlign.nBoundary_X = atoi(cData.A_XMARJI);
	m_stParamAlign.nBoundary_Y = atoi(cData.A_YMARJI);

	/////////////////////////////////////////////////////////////////////////////////////////////////////////////////

	m_stParam.nHot_Count = atoi(cData.M_HP_CNT) ; //ReadInIValueInt("PARAM", "HOT_AVG" ) ;
	m_stParam.nHot_Th = atoi(cData.M_HP_THE) ; // ReadInIValueInt("PARAM", "HOT_TH" ) ;

	m_stParam.nCut_Count = atoi(cData.M_CL_CNT) ;//ReadInIValueInt("PARAM", "CUT_AVG" ) ;
	m_stParam.nCut_Th = atoi(cData.M_CL_THE) ; // ReadInIValueInt("PARAM", "CUT_TH" ) ;

	m_stParam.nHotAlgorizm = atoi(cData.M_ALGORI) ; // ReadInIValueInt("PARAM", "HOT_ALGORIZM" ) ;
	m_stParam.nBeforeDataCount = atoi(cData.M_BE_CNT) ; // ReadInIValueInt("PARAM", "BEFORE_DATA_COUNT" ) ;
	m_stParam.dExposure = atof(cData.M_EXPOSU) ;

	m_stParam.dExposureOut = atof(cData.A_EXPOSU) ;

	m_stParam.nCutAlgorizm = atoi(cData.C_ALGORI) ;
	
	m_stParam.nOFFSET_XL = atoi(cData.M_OFF_XL) ;
	m_stParam.nOFFSET_YL = atoi(cData.M_OFF_YL) ;

	m_stParam.nOFFSET_XR = atoi(cData.M_OFF_XR) ;
	m_stParam.nOFFSET_YR = atoi(cData.M_OFF_YR) ;


	m_stParam.strModel_NM = cData.MODEL_NM ;


	ma->m_Cam_In.m_hlPA.SetAvgHotPosParm(ma->m_stParam.nHot_Count, ma->m_stParam.nHot_Th) ;
	ma->m_Cam_In.m_hlPA.SetAvgCrossPointParm(ma->m_stParam.nCut_Count , ma->m_stParam.nCut_Th ) ;

	if ( ma->m_CamOut.m_hlFC)
		ma->m_CamOut.m_hlFC->SetAvgPosParm(m_stParamAlign.nFC_Count, m_stParamAlign.nFC_Th) ;

	//if ( ma->m_nHorL_Beam == 1 )
		//ma->m_IDSCam.SetExposure(ma->m_stParam.nExposure) ;

	TRACE("") ;
	ma->m_IDSCam.SetExposure(m_stParam.dExposure) ;
}




// parm_command : 트레이에 등록, 해제, 변경 옵션 지정
// parm_tip_string : 등록된 트레이 아이콘에 마우스를 가져갔을 때 툴팁에 출력된 메시지
void CMainFrame::TrayStateSetup(int parm_command, const char *parm_tip_string)
{
	NOTIFYICONDATA taskbar_notify_data;

// 	if(parm_tip_string != NULL) strcpy(taskbar_notify_data.szTip, parm_tip_string);

	switch(parm_command){
	case NIM_ADD :
		taskbar_notify_data.uFlags = NIF_MESSAGE | NIF_ICON | NIF_TIP;
		break;
	case NIM_DELETE :
		taskbar_notify_data.uFlags = 0;
		break;
	case NIM_MODIFY :
		taskbar_notify_data.uFlags = NIF_TIP | NIF_ICON;
		break;
	}

	taskbar_notify_data.uID = (UINT)IDR_MAINFRAME;
	taskbar_notify_data.cbSize = sizeof(NOTIFYICONDATA);
	taskbar_notify_data.hWnd = this->m_hWnd;
	taskbar_notify_data.uCallbackMessage = LM_TRAY_TIP_MESSAGE;
	taskbar_notify_data.hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);

	Shell_NotifyIcon(parm_command, &taskbar_notify_data);


	HWND hWnd = AfxGetMainWnd()->GetSafeHwnd(); 

	long style = GetWindowLong(hWnd, GWL_EXSTYLE); 
	style &= ~(WS_VISIBLE); 
	style |= WS_EX_TOOLWINDOW; 
	style &= ~(WS_EX_APPWINDOW); 

	::ShowWindow(hWnd, SW_HIDE); 
	SetWindowLong(hWnd, GWL_EXSTYLE, style); 
	::ShowWindow(hWnd, SW_SHOW); 

}

LRESULT CMainFrame::OnTrayMessage(WPARAM wParam, LPARAM lParam)
{
	// 한개의 응용 프로그램에서 여러개의 트레이 아이콘을 등록할수 있기 때문에 어떤 트레이 아이콘에서
	// 메시지가 들어왔는지 확인해야 한다. 트레이 아이콘을 등록할때 taskbar_notify_data.uID에 
	// 입력한 값이 wParam으로 전달되기 때문에 자신이 등록한 값과 비교해서 사용하면 된다.
	if(IDR_MAINFRAME == wParam){
		// 트레이 아이콘에 발생한 마우스 이벤트가 lParam으로 전달된다.
		if(lParam == WM_LBUTTONDOWN) 
		{
			HWND hWnd = AfxGetMainWnd()->GetSafeHwnd(); 

			long style = GetWindowLong(hWnd, GWL_EXSTYLE); 
			// 			style &= ~(WS_VISIBLE); 
			// 			style |= WS_EX_TOOLWINDOW; 
			// 			style &= ~(WS_EX_APPWINDOW); 

			::ShowWindow(hWnd, SW_HIDE); 
			SetWindowLong(hWnd, GWL_EXSTYLE, style); 
			::ShowWindow(hWnd, SW_SHOW); 
		}
	}
	return 0;
}

void CMainFrame::LASER_OnOff(BOOL bON)
{
	
	ma->m_SerialBoardNew.SendLaserON(bON) ;
	
}

void CMainFrame::MakeOffset(int nX, int nY)
{
	ma->m_stParam.nXOffset  = nX;
	ma->m_stParam.nYOffset  = nY;

	CString strTemp ;

	strTemp.Format("%d", ma->m_stParam.nXOffset);
	ma->WriteInIValue("PARAM", "X_OFFSET", strTemp) ;

	strTemp.Format("%d", ma->m_stParam.nYOffset);
	ma->WriteInIValue("PARAM", "Y_OFFSET", strTemp) ;


	return ;
}
