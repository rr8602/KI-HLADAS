#include "StdAfx.h"
#include "TcpManager.h"
#include "ViewMain.h"

#pragma warning(disable:4996)
CTcpManager::CTcpManager(void)
{

	m_bAccept = FALSE ;
	mh_listen_socket = NULL;
	// mh_client_socket[] 소켓 배열을 NULL값으로 초기화;
	for(int i = 0 ; i < MAX_CLIENT_COUNT ; i++) mh_client_socket[i] = NULL;
	m_client_index = 0;

}
CTcpManager::~CTcpManager(void)
{
		WSACleanup();
}
BEGIN_MESSAGE_MAP(CTcpManager, CWnd)
	ON_WM_TIMER()
	ON_MESSAGE(10000, OnServerMessage)
END_MESSAGE_MAP()
BOOL CTcpManager::IsConnect()
{
	if ( mh_client_socket[0] ) return TRUE ;
	return FALSE ;
}
BOOL CTcpManager::CreateSimpleWnd(CWnd& rwnd,CString sWndClsName,DWORD dwStyle,CWnd* rpwndParent,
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


BOOL CTcpManager::InitTCP(CString strIP, int nPort) 
{
	BOOL bRes = TRUE ;
	
	if (!::IsWindow(GetSafeHwnd()))
	{
		if (!CreateSimpleWnd(*this,"c",NULL,NULL))
		{
			return FALSE;
		}
	}
	// 현제 사용된 소켓 버전을 체크하기 위한 구조체 변수;
	WSADATA data;
	// WS2_32.DLL을 사용하기 위해 선언한다.;
	// WSAStartup(사용하는 소켓의 버전, 가져온 정보를 저장하는 구조체 변수);;
	WSAStartup(0x0202, &data);
	// 사용자 접속을 체크할 소켓을 생성한다.;
	// socket(네트워크 주소 체계, 소켓 타입(TCP), 추가적으로 프로토콜);;
	mh_listen_socket = socket(AF_INET, SOCK_STREAM, 0);
	// mh_listen_socket에 소켓 정보를 저장할 구조체 변수 선언;
	struct sockaddr_in srv_addr;
	// srv_addr에 저장할 네트워크 주소 체계는 AF_INET;
	srv_addr.sin_family = AF_INET;

	// srv_addr에 저장할 IP Address는 "xxx.xxx.xxx.xxx";
	// inet_addr() 함수는 문자열 형태의 주소를 정수형으로 변환한다.;
	// 자기 컴퓨터의 IP 주소를 넣어서 컴파일 하도록 하세요~!!!!!!!!!!!!;
	srv_addr.sin_addr.s_addr = inet_addr(strIP);

	// srv_addr에 저장할 Port Number는 2001;
	// htons() 함수는 현재 운영체제의 바이트 정렬을 네트워크(TCP/IP)에서 사용하는 바이트 정렬로 변환한다.;
	srv_addr.sin_port = htons(nPort);

	
	bind(mh_listen_socket, (LPSOCKADDR)&srv_addr, sizeof(struct sockaddr_in));

	
	int nTemp = listen(mh_listen_socket, 1);

	//if ( nTemp == 0 ) AfxMessageBox("성공") ;


	// 계속 사용자 접속을 체크만 하고 있을 수 없으므로 비동기 설정을 걸어준다.;
	// mh_listen_socket에 FD_ACCEPT라는 이벤트가 발생했을때에 m_hWnd에 10000 이라는 메세지를 보낸다.;
	// WSAAsyncSelect(체크할 소켓, 메세지를 받을 윈도우, 이벤트가 일어났을경우 보낼 메세지, 체크할 이벤트);;
	WSAAsyncSelect(mh_listen_socket, m_hWnd, 10000, FD_ACCEPT);

	return bRes ;

}
void CTcpManager::Close()
{
	
}

int CTcpManager::GetFindCharCount(CString parm_string, char parm_find_char)
{
	int length = parm_string.GetLength(), find_count = 0;
	for(int i = 0; i < length; i++)
	{ 
		if(parm_string[i] == parm_find_char)
		{
			find_count++;
		}
	}
	return find_count; 
}
void CTcpManager::RecvData(CString strTemp)
{
	CStringArray arrData ;
	int nDataCount =GetFindCharCount(strTemp, '<') ;

	for ( int ni = 0 ; ni < nDataCount ; ni++)
	{
		CString strEach ;
		AfxExtractSubString(strEach, strTemp,   ni, '>');
		RecvDataEach(strEach) ;
	}
	
}
void CTcpManager::RecvDataEach(CString strTemp)
{

 	strTemp.Replace("<","") ;
 	strTemp.Replace(">","") ;

	CString strToken;
	
	AfxExtractSubString(strToken, strTemp,   0, '/');

	if ( strToken == "Pattern" )
	{
		GetPattern(strTemp) ;
	}
	else if ( strToken == "MDB")
	{
		GetMDB(strTemp) ;
	}
	else if ( strToken == "Spec" )
	{
		GetSpec(strTemp) ;
	}
	else if ( strToken == "Move" )
	{
		GetMove(strTemp) ;
	}
	else if ( strToken == "Test" || strToken == "Check")
	{
		GetTest(strTemp) ;
	}
	else if ( strToken == "Result" )
	{
		GetResult(strTemp) ;
	}
	else if ( strToken == "Judge" )
	{
		GetJudge(strTemp) ;
	}
	else if ( strToken == "Stop" )
	{
		GetStop(strTemp) ;
	}
	else if ( strToken == "Cal" )
	{
		GetCalc(strTemp) ; 
	}
	else if ( strToken == "Laser" )
	{
		GetLaser(strTemp) ;
	}
	else if ( strToken == "L" )
	{
		GetL(strTemp) ;
	}
	else if ( strToken == "Version" )
	{
		GetVersion(strTemp) ;
	}
	else if ( strToken == "Mode" )
	{
		GetMode(strTemp) ;
	}
	else if ( strToken == "Pass") 
	{
		GetPass(strTemp) ;
	}
	else if ( strToken.Find("Cal") >= 0 )
	{
		GetCalc(strTemp) ; 
	}
	else if ( strToken.Find("Model") >= 0 )
	{
		GetModel(strTemp) ;
	}
	else if ( strToken == "Camera")
	{
		GetCamera(strTemp) ;
	}

	TRACE(strTemp + "\r\n") ;
}
void CTcpManager::GetCamera(CString strData)
{
	CString strToken[10];
	CString strSend ;
	//<Pass/2Lamp/High/Right/Stop>

	//"<Cal/Luminous/10000>"

	AfxExtractSubString(strToken[0], strData,   0, '/'); //Camera
	AfxExtractSubString(strToken[1], strData,   1, '/'); //In or Out
	AfxExtractSubString(strToken[2], strData,   2, '/'); //Show...etc
	AfxExtractSubString(strToken[3], strData,   3, '/'); //CenterLine, Target Get Set Algo 
	AfxExtractSubString(strToken[4], strData,   4, '/'); //Show...etc

	if ( strToken[1] == "In")
	{
		if ( strToken[2] == "Show")
		{
			ma->m_Cam_In.ShowWnd() ;
			ma->m_CamOut.HideWnd() ;


			strSend.Format("<Camera/%s/%s/OK>", strToken[1], strToken[2]) ;
			SendToClient(strSend) ;

		}
		else if ( strToken[2] == "CenterLine")
		{
			if ( strToken[3] == "On") ma->m_bLineIN = TRUE ;
			else					  ma->m_bLineIN = FALSE ;

			strSend.Format("<Camera/%s/%s/%s/OK>", strToken[1], strToken[2], strToken[3]) ;
			SendToClient(strSend) ;

		}
		else if ( strToken[2] == "Target")
		{
			if ( strToken[3] == "On") ma->m_bTargetIn = TRUE ;
			else					  ma->m_bTargetIn = FALSE ;

			strSend.Format("<Camera/%s/%s/%s/OK>", strToken[1], strToken[2], strToken[3]) ;
			SendToClient(strSend) ;


		}
		else if ( strToken[2] == "Get")
		{
			if ( strToken[3] == "Expo")
			{
				CString strTemp ;
				strTemp.Format("%.1f", ma->m_IDSCam.GetExposure() );
				strSend.Format("<Camera/In/Get/Expo/%s/OK>", strTemp) ;
				SendToClient(strSend) ;

			}
		}
		else if ( strToken[2] == "Set")
		{
			if ( strToken[3] == "Expo" )
			{
				ma->m_IDSCam.SetExposure(atoi(strToken[4])) ;
			}

			strSend.Format("<Camera/%s/%s/%s/%s/OK>", strToken[1], strToken[2], strToken[3], strToken[4]) ;
			SendToClient(strSend) ;

		}
		else if ( strToken[2] == "DataShow")
		{
			if ( strToken[3] == "On") ma->m_bIn_DataShow = TRUE ;
			else					  ma->m_bIn_DataShow = FALSE ;

			strSend.Format("<Camera/%s/%s/%s/OK>", strToken[1], strToken[2], strToken[3]) ;
			SendToClient(strSend) ;

		}

	}
	//////////////////////////////////////////////////////////////////////////
	else if ( strToken[1] == "Out")
	{
		if ( strToken[2] == "Show")
		{
			ma->m_Cam_In.HideWnd() ;
			ma->m_CamOut.ShowWnd() ;


			strSend.Format("<Camera/%s/%s/OK>", strToken[1], strToken[2]) ;
			SendToClient(strSend) ;

		}
		else if ( strToken[2] == "CenterLine")
		{
			if ( strToken[3] == "On") ma->m_bLineOut = TRUE ;
			else					  ma->m_bLineOut = FALSE ;

			strSend.Format("<Camera/%s/%s/%s/OK>", strToken[1], strToken[2], strToken[3]) ;
			SendToClient(strSend) ;

		}
		else if ( strToken[2] == "Target")
		{
			if ( strToken[3] == "On") ma->m_bTargetOut = TRUE ;
			else					  ma->m_bTargetOut = FALSE ;

			strSend.Format("<Camera/%s/%s/%s/OK>", strToken[1], strToken[2], strToken[3]) ;
			SendToClient(strSend) ;


		}
		else if ( strToken[2] == "Get")
		{
			if ( strToken[3] == "Expo")
			{
				CString strTemp ;
				strTemp.Format("%.1f", ma->m_IDSCam_OUT.GetExposure() );
				strSend.Format("<Camera/Out/Get/Expo/%s/OK>", strTemp) ;
				SendToClient(strSend) ;

			}
		}
		else if ( strToken[2] == "Set")
		{
			if ( strToken[3] == "Expo" )
			{
				ma->m_IDSCam_OUT.SetExposure(atoi(strToken[4])) ;
			}

			strSend.Format("<Camera/%s/%s/%s/%s/OK>", strToken[1], strToken[2], strToken[3], strToken[4]) ;
			SendToClient(strSend) ;

		}

		else if ( strToken[2] == "DataShow")
		{
			if ( strToken[3] == "On") ma->m_bIn_DataShow = TRUE ;
			else					  ma->m_bIn_DataShow = FALSE ;

			strSend.Format("<Camera/%s/%s/%s/OK>", strToken[1], strToken[2], strToken[3]) ;
			SendToClient(strSend) ;

		}
	}
}

void CTcpManager::GetModel(CString strModel)
{

	//CString strToken[10];
	//AfxExtractSubString(strToken[0], strModel,   0, '/'); //Model
	//AfxExtractSubString(strToken[1], strModel,   1, '/'); //EZ or Qz

	//
	//ma->WriteInIValue("PARAM", "LAST_MODEL", strToken[1]) ;
	//ma->LoadParamFromModel(strToken[1]) ;
}
void CTcpManager::GetMDB(CString strMDB)
{
	CString strToken[10];
	AfxExtractSubString(strToken[0], strMDB,   0, '/'); //Model
	AfxExtractSubString(strToken[1], strMDB,   1, '/'); //EZ or Qz
	CString strSend ;
	strSend.Format("<MDB/%s/OK>", strToken[1]) ;
	SendToClient(strSend) ;

	ma->WriteInIValue("PARAM", "LAST_MODEL", strToken[1]) ;
	ma->LoadParamFromModel(strToken[1]) ;


}
void CTcpManager::GetCalc(CString strCalc)
{
	CString strToken[10];
	CString strSend ;
	//<Pass/2Lamp/High/Right/Stop>

	//"<Cal/Luminous/10000>"

	AfxExtractSubString(strToken[0], strCalc,   0, '/'); //Cal
	AfxExtractSubString(strToken[1], strCalc,   1, '/'); //Luminous
	AfxExtractSubString(strToken[2], strCalc,   2, '/'); //10000
	CViewMain *pView = (CViewMain *)ma->m_pFormView[VIEW_MAIN] ;
	if ( strToken[1] == "Open")
	{
		ma->m_bCalcMode = TRUE ;

		ma->m_CamOut.HideWnd() ;
		ma->m_Cam_In.ShowWndInCam() ;
		
		
		strSend.Format("<Cal/Open/OK>") ;
		SendToClient(strSend) ;

		
	}
	else if ( strToken[1] == "Exit")
	{
		ma->m_bCalcMode = FALSE ;

		ma->m_CamOut.HideWnd() ;
		ma->m_Cam_In.HideWnd() ;

		strSend.Format("<Cal/Exit/OK>") ;
		SendToClient(strSend) ;

	}
	else if ( strToken[1] == "Luminous")
	{
		if ( strToken[2] == "Save")
		{
			ma->SaveCalcLux() ;
			strSend.Format("<Cal/Luminous/Save/OK>") ;
			SendToClient(strSend) ;
		}
		else if ( strToken[2] == "Screen")
		{
			strSend.Format("<Cal/Luminous/Screen/OK>") ;
			SendToClient(strSend) ;
		}
		else if ( strToken[2] == "Init")
		{
			ma->ReadCalFileHighCD() ;
			strSend.Format("<Cal/Luminous/Init/OK>") ;
			SendToClient(strSend) ;
		}
		else
		{
			if ( !pView ) return ;
			ma->CalibrationHighCD(ma->GetIndexHighCD(atoi(strToken[2])), pView->m_nOrinCD) ;
			ma->RefreshCalcData() ;
			strSend.Format("<Cal/Luminous/%s/OK>", strToken[2]) ;
			SendToClient(strSend) ;
		}


	}
	else if ( strToken[1] == "UpDown") // 영점 교정
	{
		if ( strToken[2] == "0")
		{
			//ma->m_stCalibration.nHIGH_ZERO_X = pView->m_ptHotPoing.x ;
			ma->m_stCalibration.nHIGH_ZERO_Y = pView->m_ptHotPoing.y ;
			ma->RefreshAngleData() ;
			strSend.Format("<Cal/UpDown/0/OK>") ;
			SendToClient(strSend) ;
		}
		else if ( strToken[2] == "Screen")
		{
			strSend.Format("<Cal/UpDown/Screen/OK>") ;
			SendToClient(strSend) ;
		}
		else if ( strToken[2] == "Save")
		{
			ma->SaveCalcAngle() ;
			strSend.Format("<Cal/UpDown/Save/OK>") ;
			SendToClient(strSend) ;
		}
		else if ( strToken[2] == "Init")
		{
			ma->ReadCalFileHighAngle() ;
			strSend.Format("<Cal/UpDown/Init/OK>") ;
			SendToClient(strSend) ;
		}

		
	}
	else if ( strToken[1] == "Up")
	{
		if ( strToken[2] == "1")
		{
			ma->m_stCalibration.nHIGH_ANGLE_U1_X = pView->m_ptHotPoing.x ;
			ma->m_stCalibration.nHIGH_ANGLE_U1_Y = pView->m_ptHotPoing.y ;
			
			strSend.Format("<Cal/Up/1/OK>") ;
			SendToClient(strSend) ;
			
		}
		else if ( strToken[2] == "2")
		{
			ma->m_stCalibration.nHIGH_ANGLE_U2_X = pView->m_ptHotPoing.x ;
			ma->m_stCalibration.nHIGH_ANGLE_U2_Y = pView->m_ptHotPoing.y ;	
			
			strSend.Format("<Cal/Up/2/OK>") ;
			SendToClient(strSend) ;
		}
		ma->RefreshAngleData() ;
		
	}
	else if ( strToken[1] == "Down")
	{
		if ( strToken[2] == "1")
		{
			ma->m_stCalibration.nHIGH_ANGLE_D1_X = pView->m_ptHotPoing.x ;
			ma->m_stCalibration.nHIGH_ANGLE_D1_Y = pView->m_ptHotPoing.y ;

			strSend.Format("<Cal/Down/1/OK>") ;
			SendToClient(strSend) ;

		}
		else if ( strToken[2] == "2")
		{
			ma->m_stCalibration.nHIGH_ANGLE_D2_X = pView->m_ptHotPoing.x ;
			ma->m_stCalibration.nHIGH_ANGLE_D2_Y = pView->m_ptHotPoing.y ;	
			strSend.Format("<Cal/Down/2/OK>") ;
			SendToClient(strSend) ;
		}
		ma->RefreshAngleData() ;
	}
	else if ( strToken[1] == "LeftRight")
	{
		if ( strToken[2] == "0") 
		{
			ma->m_stCalibration.nHIGH_ZERO_X = pView->m_ptHotPoing.x ;
			//ma->m_stCalibration.nHIGH_ZERO_Y = pView->m_ptHotPoing.y ;
			ma->RefreshAngleData() ;
			strSend.Format("<Cal/LeftRight/0/OK>") ;
			SendToClient(strSend) ;

		}
		else if ( strToken[2] == "Init")
		{
			strSend.Format("<Cal/LeftRight/Init/OK>") ;
			SendToClient(strSend) ;
		}
		else if ( strToken[2] == "Screen")
		{
			strSend.Format("<Cal/LeftRight/Screen/OK>") ;
			SendToClient(strSend) ;
		}

		else if ( strToken[2] == "Save")
		{
			ma->SaveCalcAngle() ;
			strSend.Format("<Cal/LeftRight/Save/OK>") ;
			SendToClient(strSend) ;
		}
	}

	else if ( strToken[1] == "Left")
	{
		if ( strToken[2] == "1")
		{
			ma->m_stCalibration.nHIGH_ANGLE_L1_X = pView->m_ptHotPoing.x ;
			ma->m_stCalibration.nHIGH_ANGLE_L1_Y = pView->m_ptHotPoing.y ;
			strSend.Format("<Cal/Left/1/OK>") ;
			SendToClient(strSend) ;

		}
		else if ( strToken[2] == "2")
		{
			ma->m_stCalibration.nHIGH_ANGLE_L2_X = pView->m_ptHotPoing.x ;
			ma->m_stCalibration.nHIGH_ANGLE_L2_Y = pView->m_ptHotPoing.y ;	
			strSend.Format("<Cal/Left/2/OK>") ;
			SendToClient(strSend) ;
		}
		ma->RefreshAngleData() ;
	}
	else if ( strToken[1] == "Right")
	{
		if ( strToken[2] == "1")
		{
			ma->m_stCalibration.nHIGH_ANGLE_R1_X = pView->m_ptHotPoing.x ;
			ma->m_stCalibration.nHIGH_ANGLE_R1_Y = pView->m_ptHotPoing.y ;

			strSend.Format("<Cal/Right/1/OK>") ;
			SendToClient(strSend) ;
		}
		else if ( strToken[2] == "2")
		{
			ma->m_stCalibration.nHIGH_ANGLE_R2_X = pView->m_ptHotPoing.x ;
			ma->m_stCalibration.nHIGH_ANGLE_R2_Y = pView->m_ptHotPoing.y ;	
			strSend.Format("<Cal/Right/2/OK>") ;
			SendToClient(strSend) ;
		}
		ma->RefreshAngleData() ;
	}




}
void CTcpManager::GetPass(CString strData)
{
	CString strToken[10];
	//<Pass/2Lamp/High/Right/Stop>

	AfxExtractSubString(strToken[0], strData,   0, '/'); //Pass
	AfxExtractSubString(strToken[1], strData,   1, '/'); //2Lamp
	AfxExtractSubString(strToken[2], strData,   2, '/'); //High
	AfxExtractSubString(strToken[3], strData,   3, '/'); //Right
	AfxExtractSubString(strToken[4], strData,   4, '/'); //Stop


	CString strSend ;	
	//[13:17:15] [ HLT  Gets ] <Pass/2Lamp/High/Right/OK>
	strSend.Format("<%s/%s/%s/%s/OK>", strToken[0],strToken[1], strToken[2], strToken[3]) ;
	SendToClient(strSend) ;

	if ( strToken[4] == "Stop")
	{
		ma->m_CamOut.HideWnd() ;
		ma->m_Cam_In.HideWnd() ;
	}

}
void CTcpManager::GetPattern(CString strData) 
{
	
}
void CTcpManager::GetSpec(CString strData) 
{
	ma->m_pDlgModel->ShowParam() ;
	return ;
//	CString strToken[10];
//
//	AfxExtractSubString(strToken[0], strData,   0, '/');
//	AfxExtractSubString(strToken[1], strData,   1, '/');
//	AfxExtractSubString(strToken[2], strData,   2, '/');
//
//	//AfxExtractSubString(strToken[3], strData,   3, '/');
//
////	Spec/Method/HotPoint
//	if ( strToken[1] == "Method")
//	{
//		if ( strToken[2] == "HotPoint")
//		{
//
//		}
//		else if (strToken[2] == "Low Beam")
//		{
//
//		}
//	}
//
//	if ( strToken[1] == "Spec-1")
//	{
//		ma->WriteInIValue("PARAM", "LAST_MODEL", "EG") ;
//		ma->LoadParamFromModel("EG") ;
//	}
//	else
//	{
//		ma->WriteInIValue("PARAM", "LAST_MODEL", strToken[1]) ;
//		ma->LoadParamFromModel(strToken[1]) ;
//	}


	
}
void CTcpManager::GetMove(CString strData) 
{
	CString strToken[10];
	//Test/2Lamp/High/Start
	AfxExtractSubString(strToken[0], strData,   0, '/'); //Move
	AfxExtractSubString(strToken[1], strData,   1, '/'); //2Lamp
	AfxExtractSubString(strToken[2], strData,   2, '/'); //High
	AfxExtractSubString(strToken[3], strData,   3, '/'); //Right
	AfxExtractSubString(strToken[4], strData,   4, '/'); //Stop

	CString strSend ;
	//<Align/Data/002173/050700/+140/U14.0/-074/L7.4/OK/150>
	strSend.Format("<%s/%s/%s/%s/%s/OK>", strToken[0],strToken[1], strToken[2], strToken[3], strToken[4]) ;
	SendToClient(strSend) ;
	
	if ( strToken[4] == "Stop")
	{
		if(ma->m_CamOut.m_hlFC) 
			ma->m_CamOut.m_hlFC->SetAvgPosParm(ma->m_stParamAlign.nFC_Count, ma->m_stParamAlign.nFC_Th) ;

		ma->m_strDS = strToken[1] ;
		ma->m_strHorL = strToken[2] ;
		ma->m_strLorR = strToken[3] ;

		//if ( ma->m_strLorR == "Right" )
// 		{
// 			ma->m_stParamAlign.nFCAlgorizm = FC_RI ;
// 		}
// 		else 
// 			ma->m_stParamAlign.nFCAlgorizm = FC_LE ;

		ma->m_IDSCam_OUT.SetExposure(ma->m_stParam.dExposureOut) ;
		ma->m_CamOut.ShowWnd() ;
	}
	
}
void CTcpManager::GetTest(CString strData) 
{
	CString strToken[10];
	CString strSend ;
	//Test/2Lamp/High/Start
	AfxExtractSubString(strToken[0], strData,   0, '/'); //Test
	AfxExtractSubString(strToken[1], strData,   1, '/'); //2Lamp
	AfxExtractSubString(strToken[2], strData,   2, '/'); //High
	AfxExtractSubString(strToken[3], strData,   3, '/'); //Start or right or left

	if ( strToken[3] == "Start")
	{
		ma->m_bCalcMode = FALSE ;
		strSend.Format("<Test/%s/%s/%s/OK>", strToken[1], strToken[2], strToken[3]) ;
		SendToClient(strSend) ;

		
		if ( strToken[1] == "2Lamp" ) ma->m_nDS = 0 ;
		else						  ma->m_nDS = 1 ;
		
		if ( strToken[2] == "High" )  
		{
			ma->m_nHorL_Beam = 0 ;
			ma->ReadCalFileHighCD() ;
		}	
		else
		{
			ma->m_nHorL_Beam = 1 ;
			ma->ReadCalFileHighCD() ;
		}
		if ( strToken[3] == "Left" )  ma->m_nLorR = 0 ;
		else						  ma->m_nLorR = 1 ;


		
		
		ma->m_strHeader = strToken[0] ;

		strSend.Format("<Test/%s/%s/%s/OK>", strToken[1], strToken[2], strToken[3]) ;
		SendToClient(strSend) ;
	}
	else if ( strToken[2] == "End")
	{
		strSend.Format("<Test/%s/OK>",strToken[1] ) ;
		SendToClient(strSend) ;


		ma->m_CamOut.HideWnd() ;
		ma->m_Cam_In.HideWnd() ;
		//ma->m_CamOut.m_bReadCam = FALSE ;
		//ma->m_Cam_In.m_bReadCam = FALSE ;


	}
	else if ( strToken[3] == "Right" || strToken[3] == "Left" )
	{
		ma->m_bCalcMode = FALSE ;
		
		//ma->m_CamOut.m_bReadCam = FALSE ;
		//ma->m_Cam_In.m_bReadCam = TRUE ;


		if ( strToken[1] == "2Lamp" ) ma->m_nDS = 0 ;
		else						  ma->m_nDS = 1 ;

		if ( strToken[2] == "High" )  ma->m_nHorL_Beam = 0 ;
		else						  ma->m_nHorL_Beam = 1 ;

		if ( strToken[3] == "Left" )  ma->m_nLorR = 0 ;
		else						  ma->m_nLorR = 1 ;

		ma->m_strHeader = strToken[0] ;
		ma->m_strDS = strToken[1] ;
		ma->m_strHorL = strToken[2] ;
		ma->m_strLorR = strToken[3] ;

		strSend.Format("<%s/%s/%s/%s/OK>", strToken[0], strToken[1], strToken[2], strToken[3]) ;
		SendToClient(strSend) ;


		

		ma->m_CamOut.HideWnd() ;
		ma->m_Cam_In.ShowWndInCam() ;



	}

}
void CTcpManager::GetResult(CString strData) 
{
	CString strToken[10];
	CString strSend ;
	//Test/2Lamp/High/Start
	AfxExtractSubString(strToken[0], strData,   0, '/'); //Test
	AfxExtractSubString(strToken[1], strData,   1, '/'); //2Lamp
	AfxExtractSubString(strToken[2], strData,   2, '/'); //High
	AfxExtractSubString(strToken[3], strData,   3, '/'); //Start or right or left

	ma->m_strHeader = strToken[0] ;
	ma->m_strDS = strToken[1] ;
	ma->m_strHorL = strToken[2] ;
	ma->m_strLorR = strToken[3] ;

	strSend.Format("<%s/%s/%s/%s/OK>", strToken[0], strToken[1], strToken[2], strToken[3]) ;
	SendToClient(strSend) ;

}
void CTcpManager::GetJudge(CString strData) 
{

}
void CTcpManager::GetStop(CString strData) 
{

}
void CTcpManager::GetCal(CString strData) 
{

}
void CTcpManager::GetLaser(CString strData) 
{
	CString strToken[10];
	CString strSend ;
	//Test/2Lamp/High/Start
	AfxExtractSubString(strToken[0], strData,   0, '/'); //Laser
	AfxExtractSubString(strToken[1], strData,   1, '/'); //0 = Off 1 = Ver 2 = Hori 3 = All On

	if (strToken[1] == "0")
	{
		ma->LASER_OnOff(FALSE) ;
	}
	else if (strToken[1] == "1")
	{
		ma->LASER_OnOff(TRUE) ;

	}
	else if (strToken[1] == "2")
	{

		ma->LASER_OnOff(TRUE) ;
	}
	else if (strToken[1] == "3")
	{
		ma->LASER_OnOff(TRUE) ;
	}
}
void CTcpManager::GetL(CString strData) 
{

}
void CTcpManager::GetVersion(CString strData) 
{

}
void CTcpManager::GetMode(CString strData) 
{

}

int	CTcpManager::SendToClient(CString sMsg)
{
	if ( !mh_client_socket[0] ) return 0 ;

	char msg[MAX_PATH] ;	
	strcpy_s(msg, (LPSTR)(LPCSTR)sMsg) ;
	int nTemp = send(mh_client_socket[0],sMsg, sMsg.GetLength(),MSG_DONTROUTE) ;
	if ( nTemp  < 0 ) {
		//AfxMessageBox("장비 연결을 확인하세요!") ;
		return 0 ;
	}
	sMsg = "Tx->: " + sMsg ;
	ma->m_LogServer.LogInfo(sMsg);
	

	
	return nTemp ;

}

// 10000 이란 메세지가 발생하였을 경우 호출되는 함수 OnServerMessage;
// WPARAM 에는 발생한 소켓의 핸들값, LPARAM에는 이벤트 정보와 에러 정보가 들어있다.;
LRESULT CTcpManager::OnServerMessage(WPARAM wParam, LPARAM lParam)
{

	// 함수를 호출시킨 소켓의 핸들값을 cur_socket이란 변수를 선언하여 저장;
	SOCKET cur_socket = (SOCKET)wParam;

	// WSAGETSELECTEVENT(lParam) : lParam에 들어있는 이벤트 정보를 확인해주는 함수;
	switch(WSAGETSELECTEVENT(lParam))
	{
		// FD_ACCEPT라는 이벤트가 발생하였을 경우;
	case FD_ACCEPT:
		// WSAGETSELECTERROR(lParam) : lParam에 들어있는 에러 정보를 확인해주는 함수;
		// 에러가 없으면 if문을 실행;
		if(WSAGETSELECTERROR(lParam) == 0)
		{
			if(m_client_index < MAX_CLIENT_COUNT)
			{
				// 접속한 사용자의 정보를 저장하기 위한 구조체 변수를 선언;
				struct sockaddr_in client_addr;
				// 접속한 사용자의 구조체 변수 사이즈를 저장하기 위한 변수 선언;
				int client_addr_size = sizeof(struct sockaddr_in);

				// mh_listen_socket은 계속 사용자의 접속을 체크하는 일을 해야 하므로;
				// accept()함수는 mh_listen_socket의 클론 소켓인 mh_client_socket[i]에게 클라이언트를 연결시키고;
				// 접속한 사용자의 정보를 구조체 변수 client_addr에 저장한다.;
				// accept(클론 소켓을 만들 소켓, 받아온 정보를 저장할 구조체 변수, 받아온 정보를 저장할 구조체 사이즈);
				mh_client_socket[m_client_index] = accept(cur_socket, (LPSOCKADDR)&client_addr, &client_addr_size);

				// 접속한 사용자와 통신할 새로 만들어진 소켓에 이벤트가 일어 났을경우에 메세지를 발생시키도록 비동기를 건다.;
				// WSAAsyncSelect(비동기를 걸 소켓, 메세지를 받을 윈도우, 이벤트가 일어났을 경우 전달할 메세지, 체크할 이벤트);
				// FD_READ : ① 비어있는 수신버퍼에 새로운 데이터가 들어올 경우 발생;
				//			 ② recv() 함수를 사용하고도, 수신버퍼에 데이터가 남아있을 경우 발생;
				//			 ③ FD_READ가 들어있는 비동기가 발생할때, 수신버퍼에 데이터가 남아있을 경우 발생;
				// FD_CLOSE : 사용자 소켓과 연결이 끊어졌을 경우 발생;
				WSAAsyncSelect(mh_client_socket[m_client_index], m_hWnd, 10000, FD_READ | FD_CLOSE);
				m_client_index++;

			} else {
				AfxMessageBox("더 이상 클라이언트가 접속할 수 없습니다.");
			}
		}
		break;
	case FD_READ:
		{
			WSAAsyncSelect(cur_socket, m_hWnd, 10000, FD_CLOSE);
			char data_size = 0;
			char buffer[1024] ;
			memset(buffer, 0, 1024) ;
			recv(cur_socket, buffer, 1024, 0);
			CString strTemp ;
			strTemp.Format("%s", buffer) ;
			RecvData(strTemp) ;
			
			strTemp = "Rx->" + strTemp ;
			ma->m_LogServer.LogInfo(strTemp) ;
			
			WSAAsyncSelect(cur_socket, m_hWnd, 10000, FD_READ | FD_CLOSE);
		}
		break;
	case FD_CLOSE:
		{
			DestroySocket(cur_socket);
			// 반복문을 돌면서
			for(int i = 0; i < MAX_CLIENT_COUNT; i++)
			{
				
				if(mh_client_socket[i] == cur_socket)
				{
					
					mh_client_socket[i] = mh_client_socket[m_client_index-1];
					m_client_index--;
					break;
				}
			}
		}
		break;
	}
	return 1;
}

void CTcpManager::DestroySocket(SOCKET parm_socket)
{
	if(parm_socket == INVALID_SOCKET) return;
	LINGER l_linger = {TRUE, 0};
	setsockopt(parm_socket, SOL_SOCKET, SO_LINGER, (char FAR *)&l_linger, sizeof(l_linger));
	closesocket(parm_socket);
}
