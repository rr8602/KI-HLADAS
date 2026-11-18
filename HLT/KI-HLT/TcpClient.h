#pragma once

class CTcpClient : public CWnd
{
public:
	CTcpClient(void);
	~CTcpClient(void);

	SOCKET mh_my_socket;

	void DestroySocket(SOCKET parm_socket);
	LRESULT OnClientMessage(WPARAM wParam, LPARAM lParam);

	DECLARE_MESSAGE_MAP()
public:
	BOOL InitClient(CString strIP, int nPort) ;
	int SendToServer(CString strData);
	int SendResult(CString strData);
	void SendListAck(CString strData);
	void SendDeleteAck(CString strData);
	void RecvData(CString strDaTa);

	BOOL m_bConnect ;
	BOOL IsConnect();
};	

