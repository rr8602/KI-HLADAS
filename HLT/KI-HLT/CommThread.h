#pragma once

#define BUFF_SIZE 8192          // Thread와 부모 프로세스가 데이터를 주고 받을 버퍼 크기
#define WM_COMM_READ (WM_USER+1)  // Thread가 부모 프로세스에 보낼 메시지
#define WM_COMM_READ1 (WM_USER+2)  // Thread가 부모 프로세스에 보낼 메시지

class CQueue
{
public:
	BYTE CQbuff[BUFF_SIZE];  
	int m_iHead, m_iTail;  
	CQueue();
	void Clear();		   
	int GetSize();		   
	BOOL PutByte(BYTE b);  
	BOOL GetByte(BYTE *pb);
};

class	CCommThread
{
public:

	CCommThread();
	~CCommThread();
	//--------- 환경 변수 -----------------------------------------//
	BOOL        check;
	HANDLE		m_hComm;				// 통신 포트 파일 핸들
	CString		m_sPortName;			// 포트 이름 (COM1 ..)
	BOOL		m_bConnected;			// 포트가 열렸는지 유무를 나타냄.
	OVERLAPPED	m_osRead, m_osWrite;	// 포트 파일 Overlapped structure
	HANDLE		m_hThreadWatchComm;		// Watch함수 Thread 핸들.
	WORD		m_wPortID;				// WM_COMM_READ와 함께 보내는 인수.
	CQueue      m_QueueRead;			//큐버퍼
	//--------- 외부 사용 함수 ------------------------------------//
	BOOL	OpenPort(CString strPortName, 
		DWORD dwBaud, BYTE byData, BYTE byStop, BYTE byParity );//포트 열기 
	void	ClosePort();				//포트 닫기
	DWORD	WriteComm(BYTE *pBuff, DWORD nToWrite);//포트에 데이터 쓰기

	//--------- 내부 사용 함수 ------------------------------------//
	DWORD	ReadComm(BYTE *pBuff, DWORD nToRead);//포트에서 데이터 읽어오기
public:
	HWND		m_hWndThis ;

};
static DWORD	ThreadWatchComm(CCommThread* pComm);

// Thread로 사용할 함수 


