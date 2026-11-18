#pragma once
#include "afxwin.h"

#define MAX_CLIENT_COUNT    1000

class CTcpManager : public CWnd
{
public:
	CTcpManager(void);
	~CTcpManager(void);
	
private:
	SOCKET mh_listen_socket;
	
	SOCKET mh_client_socket[MAX_CLIENT_COUNT];
	
	char mh_client_ip[MAX_CLIENT_COUNT][24];
	
	

public:
	int				m_client_index;
	BOOL			InitTCP(CString strIP, int nPort)  ;
	void			Close();

	void			RecvData(CString strRecv);
	void			RecvDataEach(CString strTemp) ;
	int				GetFindCharCount(CString parm_string, char parm_find_char) ;
	void			DestroySocket(SOCKET parm_socket);
	
	int				SendToClient(CString sMsg);
	BOOL			IsConnect();


	BOOL		CreateSimpleWnd(CWnd& rwnd,CString sWndClsName,DWORD dwStyle,CWnd* rpwndParent,	CRect rc =CRect(0,0,0,0),DWORD dwExStyle =NULL);
	LRESULT OnServerMessage(WPARAM wParam, LPARAM lParam);
	DECLARE_MESSAGE_MAP()
	BOOL			m_bAccept	 ;
public:
	void			GetPattern(CString strData) ;
	void			GetSpec(CString strData) ;
	void			GetMDB(CString strData) ;

	void			GetMove(CString strData) ;
	void			GetTest(CString strData) ;
	void			GetResult(CString strData) ;
	void			GetJudge(CString strData) ;
	void			GetStop(CString strData) ;
	void			GetCal(CString strData) ;
	void			GetLaser(CString strData) ;
	void			GetL(CString strData) ;
	void			GetVersion(CString strData) ;
	void			GetMode(CString strData) ;
	void			GetPass(CString strPass) ;
	void			GetCalc(CString strCalc) ;
	void			GetModel(CString strModel) ;
	void			GetCamera(CString strTemp) ;
	

};
