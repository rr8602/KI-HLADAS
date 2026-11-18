#pragma once
#include "CommThread.h"
class CSerialComm : public CWnd
{
public:
	CSerialComm(void);
	~CSerialComm(void);
public:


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
	BOOL CloseRpmPort() ;

	BOOL ReceiveData(CString strData) ;
	BOOL SendMeasureString(CString strKind,  CString strLorT,CString strLux,CString strLuxPan,CString strUorD, CString strUorDPan, CString strLorR, CString strLorRPan) ;

	BOOL SendMoveString(CString strKind, CString LorR  ) ;
	BOOL SendEndString(CString strKind,  CString strLEFT,
					   CString strL_Lux,CString strL_LuxPan,	CString strL_UD, CString strL_UDPan, CString strL_LR, CString strL_LRPan, 
					   CString strR_Lux,CString strR_LuxPan,	CString strR_UD, CString strR_UDPan, CString strR_LR, CString strR_LRPan);

	afx_msg long OnCommunication(WPARAM wParam, LPARAM lParam); // add function
	afx_msg void OnTimer(UINT_PTR nIDEvent);

};

