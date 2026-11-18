#include "StdAfx.h"
#include "SerialBoard.h"
#define TIMER_READ_BOARD	10
HWND hCommWndBoard ;
CSerialBoard::CSerialBoard(void)
{
	m_bPortInit = FALSE;
	::ZeroMemory(m_bOutPut, sizeof(m_bOutPut)) ;

}


CSerialBoard::~CSerialBoard(void)
{
}

BEGIN_MESSAGE_MAP(CSerialBoard, CWnd)


	ON_MESSAGE(WM_COMM_READ , OnCommunication) 

	ON_WM_TIMER()
END_MESSAGE_MAP()

BOOL CSerialBoard::ResetData()
{
	for ( int ni = 0  ; ni < 15 ; ni++)
	{
		m_bOutPut[ni] = 0 ;
	}
	return TRUE ;
}
BOOL CSerialBoard::InitComm() 
{
	BOOL bRes = TRUE ;
	if (!::IsWindow(GetSafeHwnd()))
	{
		if (!ma->CreateSimpleWnd(*this,"c",NULL,NULL))
		{
			return FALSE;
		}
	}
	hCommWndBoard = GetSafeHwnd() ;
	return TRUE ;
}





BOOL CSerialBoard::OpenPort(int nPortNum, int nBaudRate)
{
	InitComm() ;
	if ( m_bPortInit ) return TRUE ;

	CString portStr;
	portStr.Format("COM%d",nPortNum) ;
	if (m_ComuPort.OpenPort(portStr, nBaudRate, 8, 0, 0) == TRUE)
	{	
		m_bPortInit = TRUE;
	}
	else
		m_bPortInit = FALSE;

	//SetTimer(1, 100, NULL) ;

	return m_bPortInit ;

}
BOOL CSerialBoard::ClosePort()
{
	if(m_ComuPort.m_bConnected == TRUE)
	{	
		m_ComuPort.ClosePort();	

	}
	m_bPortInit = FALSE ;
	KillTimer(1) ;

	return TRUE ;

}


long CSerialBoard::OnCommunication(WPARAM wParam, LPARAM lParam)
{

	CString str = "";
	CString result = "";
	char size[128];
	BYTE aByte; //데이터를 저장할 변수 ;
	int iSize =  (m_ComuPort.m_QueueRead).GetSize(); //포트로 들어온 데이터 갯수 ;
	//SetCommState에 설정된 내용 때문에 거의 8개씩 들어옴 ;
	m_iSize=0;
	m_iSize += iSize;	//받은 데이터의 총 갯수를 설정창에 보여주기 위해 ;
	wsprintf(size,"Receive %d characters\r\n",m_iSize);
	if(iSize == 0)	return 0;

	for ( int ni = 0 ; ni < iSize ; ni++)
	{
		(m_ComuPort.m_QueueRead).GetByte(&aByte);//큐에서 데이터 한개를 읽어옴;
		str.Format("%c", aByte);
		result = result + str ;

	}
	ReceiveData(result) ;
	//AfxMessageBox(result) ;


	return 1;
}
void CSerialBoard::ReceiveData(CString strDAta)
{
	ma->ReceiveBoardData(strDAta) ;


}

CString CSerialBoard::SendBoardData()
{
	//<X1000000000000000>    // 수직 레이저;
	//<X1100000000000000>// 수평 레이저;
	//<X1110000000000000>// 초기 광도;
	//<X1111000000000000>// 광도교정;
	CString strOutput ;


	CString strSend ;
	strSend = "<X";
	for ( int ni = 0 ; ni < 16 ; ni++)
	{
		CString strData ;
		strData.Format("%d", m_bOutPut[ni]) ;
		strSend+= strData ;
	}
	strSend +=">";

	m_ComuPort.WriteComm((BYTE*)strSend.GetBuffer(), strSend.GetLength()) ;
	return strSend ;

}

void CSerialBoard::SendRead()
{
	BYTE byData[15] ;
	byData[0] = 0x02 ;//STX
	byData[1] = 0x4D ;//M
	byData[2] = 0x52 ;//R
	byData[3] = 0x32 ;
	byData[4] = 0x08 ;
	byData[5] = 0x00 ;
	byData[6] = 0x00 ;
	byData[7] = 0x00 ;
	byData[8] = 0x00 ;
	byData[9] = 0x00 ;
	byData[10] = 0x00 ;
	byData[11] = 0x00 ;
	byData[12] = 0x00 ;
	byData[13] = 0x25 ;
	byData[14] = 0x03 ;//ETX


	m_ComuPort.WriteComm(byData, 15) ;

}
void CSerialBoard::OnTimer(UINT_PTR nIDEvent)
{
	if ( nIDEvent == TIMER_READ_BOARD)
	{

	}

	CWnd::OnTimer(nIDEvent);
}
