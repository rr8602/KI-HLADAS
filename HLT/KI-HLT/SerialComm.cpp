#include "StdAfx.h"
#include "SerialComm.h"


HWND hCommWnd ;
CSerialComm::CSerialComm(void)
{
	m_bPortInit = FALSE;
}
CSerialComm::~CSerialComm(void)
{
}
BEGIN_MESSAGE_MAP(CSerialComm, CWnd)
	//{{AFX_MSG_MAP(CdyTcpSet)
	ON_MESSAGE(WM_COMM_READ , OnCommunication) //add
	ON_WM_TIMER()
	//}}AFX_MSG_MAP

END_MESSAGE_MAP()
BOOL CSerialComm::InitComm() 
{
	BOOL bRes = TRUE ;
	if (!::IsWindow(GetSafeHwnd()))
	{
		if (!ma->CreateSimpleWnd(*this,"c",NULL,NULL))
		{
			return FALSE;
		}
	}
	hCommWnd = GetSafeHwnd() ;

	return TRUE ;



}



BOOL CSerialComm::OpenPort(int nPortNum, int nBaudRate)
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
BOOL CSerialComm::CloseRpmPort()
{
	if(m_ComuPort.m_bConnected == TRUE)
	{	
		m_ComuPort.ClosePort();	

	}
	m_bPortInit = FALSE ;
	KillTimer(1) ;

	return TRUE ;

}

long CSerialComm::OnCommunication(WPARAM wParam, LPARAM lParam)
{

	CString str = "";
	CString result;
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
		str.Format("%02X", aByte);
		m_strData = m_strData + str ;

	}

	
	return 1;
}


BOOL CSerialComm::ReceiveData(CString strData) 
{
	CString strJSNO, strCarNO ;
	AfxExtractSubString(strJSNO, strData,   1, '/');  // 접수번호;
	AfxExtractSubString(strCarNO, strData,  2, '/');  // 차량번호;



	CString strTemp ;
	strTemp.Format("%s/%s", strJSNO, strCarNO) ;
	if ( strData.Find("HC010S02") >= 0) 
	{
		
		//CString sQuery ;
		//sQuery.Format("delete from CARLIST where JSNO = '%s'",strJSNO );
		//CppSQLite3Query stmt = pMain->m_DB.execQuery(sQuery);
		ma->m_Database.DeleteDBItem("tbl_CarInfo", "JSNO", strJSNO);
		ma->m_Database.InsertCarList(strJSNO, strCarNO) ;
		ma->UpdateList() ;
	}
	if ( strData.Find("HC060S02") >= 0)
	{
		ma->m_Database.DeleteList(strJSNO) ;
		// 갱신;
		//SendDeleteAck(strTemp) ;
	}


	return TRUE ;
}


BOOL CSerialComm::SendMeasureString(CString strKind, CString strLorR,CString strLux,CString strLuxPan,
									CString strUD, CString strUDPan, CString strLR, CString strLRPan)
{
	CString strRes ; 
	strRes = strKind + "N" + strLorR + strLux + strLuxPan + "2" + strUD + strUDPan + "2" + strLR + strLRPan +"F" + "00000000000000000000000000000000000000" ;
	CString strSend;
	strSend.Format("%c%s%c", 0x02, strRes, 0x03);
	//TRACE(strSend) ;
	
	m_ComuPort.WriteComm((BYTE*)strSend.GetBuffer(), strSend.GetLength()) ;
	return TRUE ;
}

BOOL CSerialComm::SendMoveString(CString strKind, CString strLEFT )
{
	//H1ML0000000000000000000F00000000000000000000000000000000000000
	//H2ML0000000000000000000F00000000000000000000000000000000000000


	CString strSend;
	strSend.Format("%c%sM%s0000000000000000000F00000000000000000000000000000000000000%c", 0x02, strKind, strLEFT, 0x03);
	//TRACE(strSend) ;
	
	m_ComuPort.WriteComm((unsigned char*)(LPCTSTR)strSend,strSend.GetLength());

	return TRUE ;

}

BOOL CSerialComm::SendEndString(CString strKind, CString strLorR,
							    CString strL_Lux,CString strL_LuxPan,	CString strL_UD, CString strL_UDPan, CString strL_LR, CString strL_LRPan, 
								CString strR_Lux,CString strR_LuxPan,	CString strR_UD, CString strR_UDPan, CString strR_LR, CString strR_LRPan)
{
	CString strRes ;
	
	//H1ER0000000000000000000T001900F2-192T2+612F002200F2-318F2+612F
	//H2ER0000000000000000000T001900F2-192F2+612F002200F2-311F2+612F

	strRes = strKind + "E" + strLorR + "0000000000000000000T" + 
			  strL_Lux + strL_LuxPan + "2" + strL_UD + strL_UDPan + "2" +strL_LR + strL_LRPan + 
			  strR_Lux + strR_LuxPan + "2" + strR_UD + strR_UDPan + "2" +strR_LR + strR_LRPan ; 

			 
	CString strSend ;
	strSend.Format("%c%s%c", 0x02,  strRes, 0x03);

	//TRACE(strSend) ;
	
	m_ComuPort.WriteComm((BYTE*)strSend.GetBuffer(), strSend.GetLength()) ;
	return TRUE ;
}



void CSerialComm::OnTimer(UINT_PTR nIDEvent)
{
	
}

