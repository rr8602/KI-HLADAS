#pragma once
class CSerialBoard : public CWnd
{
public:
	CSerialBoard(void);
	~CSerialBoard(void);

	CCommThread m_ComuPort;
	CString m_strData ;

	int m_iSize;
	int m_iCount;
	BOOL m_bPortInit  ;


	CString portStr;
	DECLARE_MESSAGE_MAP()
public:

	BOOL InitComm() ;
	BOOL OpenPort(int nPortNum, int nBaudRate);
	BOOL ClosePort() ;

	void ReceiveData(CString strData) ;
	BOOL CSerialBoard::ResetData() ;
	afx_msg long OnCommunication(WPARAM wParam, LPARAM lParam); // add function

	BOOL m_bOutPut[16] ;
	CString SendBoardData() ;
	afx_msg void OnTimer(UINT_PTR nIDEvent);

	// New Board
public:
	void SendRead() ;

};

