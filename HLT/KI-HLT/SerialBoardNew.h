#pragma once
#include "CommThread.h"

#define INPUT00_NEXT 7
#define INPUT01_CHEK 6
#define INPUT02_STOP 5
#define INPUT03_2OR4 4
#define INPUT04_LORR 3
#define INPUT05_HORL 2
#define INPUT06_TMP1 1
#define INPUT07_TMP2 0
struct stReceiveData
{
public:
	stReceiveData()
	{
		for (int ni = 0  ;ni < 8 ; ni++)
		{
			by_OldInput[ni] = 0  ;
			by_Input[ni] = 0  ;
		}
		nDistanc = 0 ;
		byPressB = 0 ;
		nEncData = 0 ;
		nDistanc = 0 ;
		nEncPuls = 0 ;
		nRollerR = 0 ;


	}
public:
	BYTE	byAlData[200] ;
	BYTE	by_Input[8] ;
	BYTE	by_OldInput[8] ;


	BYTE	byPressB ; // 누르고 있는동안;
	int		nEncData ;
	int		nDistanc ;
	int		nEncPuls ;
	int		nRollerR;

};




class CSerialBoardNEW : public CWnd
{
public:
	CSerialBoardNEW(void);
	~CSerialBoardNEW(void);

	CCommThread m_ComuPort;
	CString m_strData ;

	int m_iSize;
	int m_iCount;
	BOOL m_bPortInit  ;

	BOOL m_bFirst ;


	CString portStr;
	DECLARE_MESSAGE_MAP()
public:

	BOOL InitComm() ;
	BOOL OpenPort(int nPortNum, int nBaudRate);
	BOOL ClosePort() ;

	void ReceiveData(CString strData) ;
	BOOL ResetData() ;
	afx_msg long OnCommunication(WPARAM wParam, LPARAM lParam); // add function
	
	BOOL m_bOutPut[16] ;
	CString SendBoardData() ;
	afx_msg void OnTimer(UINT_PTR nIDEvent);
	BOOL		CreateSimpleWnd(CWnd& rwnd,CString sWndClsName,DWORD dwStyle,CWnd* rpwndParent,	CRect rc =CRect(0,0,0,0),DWORD dwExStyle =NULL);
	// New Board ;
public:
	void SendReadAll() ;
	void SendAllOnOff(BOOL bON) ;
	void SendWriteOUTPUT(int nOUTPUT, BOOL bRes) ;
	void SendReadInput() ;
	void SendWriteRol(int nRol) ;
	void SendWriteEnc(int nEnc) ;
	void SendWriteStart(BOOL bStart) ;
	void SendWriteReset() ;
	BYTE Ret_WordByte(int word , BYTE pMode );
	void CSerialBoardNEW::SendLaserON(BOOL bON) ;
	void SerialISR(BYTE b)  ;// 1byte씩 받는 루틴  ;
	void CSerialBoardNEW::SendArray() ;
	BOOL CSerialBoardNEW::SendString(CString strSend);
	BOOL SendMeasureString(CString strKind,  CString strLorT,CString strLux,CString strLuxPan,CString strUorD, CString strUorDPan, CString strLorR, CString strLorRPan) ;
	BOOL SendMoveString(CString strKind, CString LorR  ) ;
	BOOL SendEndString(CString strKind,  CString strLEFT,
		CString strL_Lux,CString strL_LuxPan,	CString strL_UD, CString strL_UDPan, CString strL_LR, CString strL_LRPan, 
		CString strR_Lux,CString strR_LuxPan,	CString strR_UD, CString strR_UDPan, CString strR_LR, CString strR_LRPan);

	int	RcvCnt ;
	int RcvEvt ;
	int RcvCpr ;
	BYTE	RcvData[200] ;
public:
	
};

