#include "StdAfx.h"
#include "TcpClient.h"
#include "ViewMain.h"
CTcpClient::CTcpClient(void)
{
	mh_my_socket = NULL;
	m_bConnect = FALSE ;
}
CTcpClient::~CTcpClient(void)
{	
}
BEGIN_MESSAGE_MAP(CTcpClient, CWnd)
	ON_MESSAGE(10001, OnClientMessage)
END_MESSAGE_MAP()
BOOL CTcpClient::IsConnect()
{
	return m_bConnect ;
}
BOOL CTcpClient::InitClient(CString strIP, int nPort)
{
	BOOL bRes = TRUE ;
	
	if (!::IsWindow(GetSafeHwnd()))
	{
		if (!ma->CreateSimpleWnd(*this,"c",NULL,NULL))
		{
			return FALSE;
		}
	}

	WSADATA data;
	WSAStartup(0x0202, &data);
	mh_my_socket = socket(AF_INET, SOCK_STREAM, 0);
	struct sockaddr_in srv_addr;
	memset(&srv_addr, 0, sizeof(struct sockaddr_in));
	srv_addr.sin_family = AF_INET;
	srv_addr.sin_addr.s_addr = inet_addr(strIP);;
	srv_addr.sin_port = htons(nPort);
	WSAAsyncSelect(mh_my_socket, m_hWnd, 10001, FD_CONNECT);
	int nRes = connect(mh_my_socket, (LPSOCKADDR)&srv_addr, sizeof(struct sockaddr_in));

	return TRUE ;
}
void CTcpClient::RecvData(CString strData)
{
	CString strJSNO, strCarNO ;
	AfxExtractSubString(strJSNO, strData,   1, '/');  // 접수번호;
	AfxExtractSubString(strCarNO, strData,  2, '/');  // 차량번호;



	CString strTemp ;
	strTemp.Format("%s/%s", strJSNO, strCarNO) ;
	if ( strData.Find("HC010S02") >= 0) 
	{
		SendListAck(strTemp) ;
		//CString sQuery ;
		//sQuery.Format("delete from CARLIST where JSNO = '%s'",strJSNO );
		//CppSQLite3Query stmt = pMain->m_DB.execQuery(sQuery);
		ma->m_Database.DeleteDBItem("tbl_CarInfo", "JSNO", strJSNO);
		ma->m_Database.InsertCarList(strJSNO, strCarNO) ;
		ma->UpdateList() ;
		return ;
	}
	if ( strData.Find("HC060S02") >= 0)
	{
		ma->m_Database.DeleteList(strJSNO) ;
		return ;
		// 갱신;
		//SendDeleteAck(strTemp) ;
	}


	
	if ( ma->m_bKimcServer )
	{
		strData.Replace(">","");
		strData.Replace("<","");
		CString strToken[10];
		AfxExtractSubString(strToken[0]    , strData,   0, '/');   // REG
		if ( strToken[0] == "REG")
		{
			AfxExtractSubString(strToken[1]    , strData,   1, '/');   // 접수번호
			AfxExtractSubString(strToken[2]    , strData,   2, '/');   // 작업지시번호

			ma->m_Database.DeleteDBItem("tbl_CarInfo", "JSNO", strJSNO);
			ma->m_Database.InsertCarList(strToken[1], strToken[2]) ;
			ma->UpdateList() ;
		}
	}

	

	return ;
}
// 10000 이란 메세지가 들어왔을경우 호출되는 함수
// WPARAM : 호출한 소켓의 핸들값;
// LPARAM : 호출한 소켓의 이벤트 정보 / 에러 정보;
LRESULT CTcpClient::OnClientMessage(WPARAM wParam, LPARAM lParam)
{
	char byData[1024];
	memset(byData, 0, 1024) ;

	CString strLog ;
	switch(WSAGETSELECTEVENT(lParam))
	{
	case FD_CONNECT:
		if(WSAGETSELECTERROR(lParam) == 0)
		{
			WSAAsyncSelect(mh_my_socket, m_hWnd, 10001, FD_READ | FD_CLOSE);
			strLog = ">> Client 접속 완료" ;
			ma->m_LogClient.LogInfo(strLog) ;
//			pMain->ServerStatus(TRUE) ;
			m_bConnect = TRUE ;

			if ( ma->m_bKimcServer )
				SendToServer("<CON/HLT>") ;
		} 
		else 
		{
			strLog = ">> Client 접속 실패" ;
			ma->m_LogClient.LogInfo(strLog) ;
			//AfxMessageBox("조합 서버 접속에 실패하였습니다.");
			m_bConnect = FALSE ;
		}
		break;

	case FD_READ:
		{
			WSAAsyncSelect(mh_my_socket, m_hWnd, 10001, FD_CLOSE);
			recv(mh_my_socket, byData, 4096, 0);
			CString strData ;
			strData.Format("%s", byData) ;
			strLog.Format(" >> Recv : %s",strData) ;
			ma->m_LogClient.LogInfo(strLog) ;

			RecvData(strData) ;

			WSAAsyncSelect(mh_my_socket, m_hWnd, 10001, FD_READ | FD_CLOSE);
		}
		break;
	case FD_CLOSE:
		DestroySocket(mh_my_socket);
		mh_my_socket = NULL;
		strLog = ">> Client Disconnect" ;
		ma->m_LogClient.LogInfo(strLog) ;
		//pMain->ServerStatus(FALSE) ;
		m_bConnect = FALSE ;
		break;
	}
	return 1;
}
void CTcpClient::DestroySocket(SOCKET parm_socket)
{
	// 제거할 소켓이 유효한 소켓인지 체크한다.;
	if(parm_socket == INVALID_SOCKET) return;

	// Linger옵션을 걸어주기 위해 구조체 변수 선언;
	LINGER l_linger = {TRUE, 0};
	// 소켓에 옵션을 걸어 준다.;
	// setsockopt(옵션을 걸 소켓, level, 걸어줄 옵션, 옵션의 정보가 저장된 변수, 옵션의 정보가 저장된 공간의 크기);;
	setsockopt(parm_socket, SOL_SOCKET, SO_LINGER, (char FAR *)&l_linger, sizeof(l_linger));

	// 소켓을 제거한다.;
	closesocket(parm_socket);
}


int CTcpClient::SendToServer(CString strData)
{
	//AfxMessageBox("1") ;
	if ( !mh_my_socket ) return 0 ;
	//AfxMessageBox("2") ;
	

	int nRes = send(mh_my_socket, strData, strData.GetLength(), 0) ;
	CString strLog ;
	strLog.Format(">> Send : %s", strData) ;
	ma->m_LogClient.LogInfo(strLog) ;

	return  nRes;
}

void CTcpClient::SendListAck(CString strData)
{

	CString strSend;
	BYTE byTemp ;
	byTemp = 0x02;
	strSend.Empty() ;

	strSend.Format("%cCH010O02/", byTemp) ;

	CString strTotalSend ;

	strTotalSend.Format("%s%s%c", strSend,  strData, 0x03) ;
	SendToServer(strTotalSend) ;
	//TRACE(strTotalSend);

}
int CTcpClient::SendResult(CString strData)
{
	CString strSend;
	strSend.Format("%cCH030S02/", 0x02) ;
	CString strTemp;
	strSend += strTemp ;
	strSend.Format("%s%c", strSend, 0x03) ;
	//CH030S02/O139201500600042/97너6285     /000000000000000000000000000000001
	SendToServer(strSend) ;

	return 0 ;
}
void CTcpClient::SendDeleteAck(CString strData)
{

	CString strSend;
	BYTE byTemp ;
	byTemp = 0x02;
	strSend.Empty() ;

	strSend.Format("%cCH060O02/", byTemp) ;

	CString strTotalSend ;

	strTotalSend.Format("%s%s%c", strSend,  strData, 0x03) ;
	SendToServer(strTotalSend) ;
	//TRACE(strTotalSend);

}
