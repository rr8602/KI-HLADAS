#include "StdAfx.h"
#include "SerialBoardNew.h"
#define TIMER_READ_BOARD	10
//#include "HLTBoardCommDlg.h"
#include "ViewAlign.h"
#include "ViewMain.h"
#include "ViewMesure.h"
#include "ViewResult.h"
#define ADD_OUT_0 50
#define ADD_OUT_1 51
#define ADD_OUT_2 52
#define ADD_OUT_3 53
#define ADD_OUT_4 54
#define ADD_OUT_5 55
#define ADD_OUT_6 56
#define ADD_OUT_7 57

#define ADD_OUT_0_INIT 50
#define ADD_OUT_1_CALC 51
#define ADD_OUT_2_LAJ1 52
#define ADD_OUT_3_LAJ2 53

#define ADD_MESURE_DISTANCE	58
#define ADD_ENCODER_RESET	59

#define ADD_ENC	60
#define ADD_ROL	62



//HWND hCommWndBoard ;
CSerialBoardNEW::CSerialBoardNEW(void)
{
	m_bPortInit = FALSE;
	::ZeroMemory(m_bOutPut, sizeof(m_bOutPut)) ;
	m_bFirst = TRUE ;

}


CSerialBoardNEW::~CSerialBoardNEW(void)
{
}

BEGIN_MESSAGE_MAP(CSerialBoardNEW, CWnd)
	
	ON_MESSAGE(WM_COMM_READ , OnCommunication) 

	ON_WM_TIMER()
END_MESSAGE_MAP()

BOOL CSerialBoardNEW::ResetData()
{
	for ( int ni = 0  ; ni < 15 ; ni++)
	{
		m_bOutPut[ni] = 0 ;
	}
	return TRUE ;
}
BOOL CSerialBoardNEW::InitComm() 
{
	BOOL bRes = TRUE ;
	if (!::IsWindow(GetSafeHwnd()))
	{
		if (!CreateSimpleWnd(*this,"c",NULL,NULL))
		{
			return FALSE;
		}
	}
	m_ComuPort.m_hWndThis = GetSafeHwnd() ;
	return TRUE ;
}
BOOL CSerialBoardNEW::OpenPort(int nPortNum, int nBaudRate)
{
	if (nPortNum == 0 ) return TRUE ;
	InitComm() ;
	if ( m_bPortInit ) return TRUE ;

	CString portStr;
	portStr.Format("COM%d",nPortNum) ;
	if (m_ComuPort.OpenPort(portStr, nBaudRate, 8, 0, 0) == TRUE)
	{	
		return TRUE ;
	}
	else
		return FALSE ;

	//SetTimer(1, 100, NULL) ;

	

}
BOOL CSerialBoardNEW::ClosePort()
{
	if(m_ComuPort.m_bConnected == TRUE)
	{	
		m_ComuPort.ClosePort();	
	}
	m_bPortInit = FALSE ;
	KillTimer(1) ;
	return TRUE ;
}



long CSerialBoardNEW::OnCommunication(WPARAM wParam, LPARAM lParam)
{
	m_bPortInit = TRUE ;
	//입력 스위치 안씀

	
	return 1;
}
void CSerialBoardNEW::ReceiveData(CString strDAta)
{
	//ma->ReceiveBoardData(strDAta) ;
	
}

CString CSerialBoardNEW::SendBoardData()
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

void CSerialBoardNEW::SendReadAll()
{
	BYTE byData[7] ;
	byData[0] = 0x02 ;//stx
	byData[1] = 0x4D ;//'M'
	byData[2] = 0x52 ;//'R'
	byData[3] = 0x00 ;//Add
	byData[4] = 0x14 ;//Count = 20 ;
	byData[5] = ( byData[1] ^ byData[2] ^ byData[3] ^ byData[4]) & 0xff;
	byData[6] = 0x03 ;

	m_ComuPort.WriteComm(byData, 7) ;

}
void CSerialBoardNEW::SendReadInput()
{
}


BYTE SendData[100] ;
BYTE SendTemp[100] ;
WORD SendCnt=0;

byte ChekeSum(void){
	BYTE val=0 ;
	WORD i;
	for(i=0; i<SendCnt; i++){  val ^= SendData[i];	}
	return val;
}

void CSerialBoardNEW::SendArray()
{
	WORD i,cnt=0 ;
	SendTemp[cnt++]=0x02;
	for(i=0; i<SendCnt; i++){  
		if((SendData[i]==0x02)||(SendData[i]==0x03)||(SendData[i]==0x10)){
			SendTemp[cnt++] = 0x10;  SendTemp[cnt++] = SendData[i] ^ 0x20;
		}else{
			SendTemp[cnt++] = SendData[i];
		}
	}
	SendTemp[cnt++]=0x03;
	m_ComuPort.WriteComm(SendTemp, cnt) ;
}

void CSerialBoardNEW::SendLaserON(BOOL bON)
{
	SendCnt=0;
	SendData[SendCnt++] = 0x4D ;//Command1;
	SendData[SendCnt++] = 0x57 ;//Command2 'Write';
	SendData[SendCnt++] = 52 ;//Address;
	SendData[SendCnt++] = 2 ;//Length
	SendData[SendCnt++] = bON ;
	SendData[SendCnt++] = bON ;
	SendData[SendCnt++] = ChekeSum();

	SendArray() ;
	
}

void CSerialBoardNEW::SendAllOnOff(BOOL bON)
{
	SendCnt=0;
	SendData[SendCnt++] = 0x4D ;//Command1;
	SendData[SendCnt++] = 0x57 ;//Command2 'Write';
	SendData[SendCnt++] = 50 ;//Address;
	SendData[SendCnt++] = 4 ;//Length
	SendData[SendCnt++] = bON ;
	SendData[SendCnt++] = bON ;
	SendData[SendCnt++] = bON ;
	SendData[SendCnt++] = bON ;
	SendData[SendCnt++] = ChekeSum();

	SendArray() ;

}

void CSerialBoardNEW::SendWriteOUTPUT(int nOUTPUTAdd, BOOL bRes)
{
	//BYTE byData[8] ;
	SendCnt=0;
	//SendData[SendCnt++] = 0x02 ;//stx;
	SendData[SendCnt++] = 0x4D ;//Command;
	SendData[SendCnt++] = 0x57 ;//'Write ';
	SendData[SendCnt++] = nOUTPUTAdd ;//Address
	SendData[SendCnt++] = 1 ; // Length
	SendData[SendCnt++] = bRes ; //Data
	SendData[SendCnt++] = ChekeSum();
	//SendData[SendCnt++] = 0x03 ;


	SendArray() ;

	TRACE("") ;
	//m_ComuPort.WriteComm(SendData, SendCnt) ;

}
// 
// 
// void CSerialBoardNEW::SendWriteOUTPUT(int nOUTPUTAdd, BOOL bRes)
// {
// 	BYTE byData[8] ;
// 	byData[0] = 0x02 ;//stx;
// 	byData[1] = 0x4D ;//Command;
// 	byData[2] = 0x57 ;//Address;
// 	byData[3] = nOUTPUTAdd ;//Length
// 	byData[4] = 1 ;
// 	byData[5] = bRes ;
// 	byData[6] = ( byData[1] ^ byData[2] ^ byData[3] ^ byData[4] ^ byData[5]) & 0xff;
// 	byData[7] = 0x03 ;
// 
// 	TRACE("") ;
// 	m_ComuPort.WriteComm(byData, 8) ;
// 
// }

void CSerialBoardNEW::SendWriteStart(BOOL bStart)
{
	BYTE byData[8] ;
	byData[0] = 0x02 ;//stx;
	byData[1] = 0x4D ;//M;
	byData[2] = 0x57 ;//W;
	byData[3] = ADD_MESURE_DISTANCE ;//
	byData[4] = 1 ;
	byData[5] = bStart ;
	byData[6] = ( byData[1] ^ byData[2] ^ byData[3] ^ byData[4] ^ byData[5]) & 0xff;
	byData[7] = 0x03 ;

	TRACE("") ;
	m_ComuPort.WriteComm(byData, 8) ;

}

void CSerialBoardNEW::SendWriteReset()
{
	BYTE byData[8] ;
	byData[0] = 0x02 ;//stx;
	byData[1] = 0x4D ;//M;
	byData[2] = 0x57 ;//W;
	byData[3] = ADD_ENCODER_RESET ;//
	byData[4] = 1 ;
	byData[5] = 0 ;
	byData[6] = (  byData[1] ^ byData[2] ^ byData[3] ^ byData[4] ^ byData[5]) & 0xff;
	byData[7] = 0x03 ;


	TRACE("") ;
	m_ComuPort.WriteComm(byData, 8) ;

}

BYTE CSerialBoardNEW::Ret_WordByte(int word , BYTE pMode )
{
	BYTE byTemp ;
	if (pMode == 0)	{
		byTemp = word % 256;//  '나머지 하위
	}
	else			{
		byTemp = (BYTE)(word / 256);    //'목     상위
	}
	return byTemp ;
}

void CSerialBoardNEW::SendWriteEnc(int nEnc)
{
	BYTE byData[9] ;
	byData[0] = 0x02 ;//stx;
	byData[1] = 0x4D ;//M;
	byData[2] = 0x57 ;//W;
	byData[3] = ADD_ENC ;//
	byData[4] = 2 ; //Count ;
	byData[5] = Ret_WordByte(nEnc, 1) ;
	byData[6] = Ret_WordByte(nEnc, 0) ;
	byData[7] = (  byData[1] ^ byData[2] ^ byData[3] ^ byData[4] ^ byData[5] ^ byData[6]) & 0xff;
	byData[8] = 0x03 ;

	BYTE data[100] ;
	int cnt = 0;	
	data[cnt++] = 0x02;
	for (int i = 1; i < 8; i++)
	{
		
		if ((byData[i] == 0x02) || (byData[i] == 0x03) || (byData[i] == 0x10))
		{
			data[cnt++] = 0x10; data[cnt++] = (byte)(byData[i] ^ 0x20);
		}
		else { data[cnt++] = byData[i]; }

	}
	data[cnt++] = 0x03;


	TRACE("") ;
	m_ComuPort.WriteComm(data, cnt) ;

}

void CSerialBoardNEW::SendWriteRol(int nRol)
{
	BYTE byData[9] ;
	byData[0] = 0x02 ;//stx;
	byData[1] = 0x4D ;//M;
	byData[2] = 0x57 ;//W;
	byData[3] = ADD_ROL ;//
	byData[4] = 2 ; //Count ;
	byData[5] = Ret_WordByte(nRol, 1) ;
	byData[6] = Ret_WordByte(nRol, 0) ;
	byData[7] = (  byData[1] ^ byData[2] ^ byData[3] ^ byData[4] ^ byData[5] ^ byData[6]) & 0xff;
	byData[8] = 0x03 ;

	BYTE data[100] ;
	int cnt = 0;
	data[cnt++] = 0x02;
	for (int i = 1; i < 8; i++)
	{

		if ((byData[i] == 0x02) || (byData[i] == 0x03) || (byData[i] == 0x10))
		{
			data[cnt++] = 0x10; data[cnt++] = (byte)(byData[i] ^ 0x20);
		}
		else { data[cnt++] = byData[i]; }

	}
	data[cnt++] = 0x03;


	TRACE("") ;
	m_ComuPort.WriteComm(data, cnt) ;
}

void CSerialBoardNEW::OnTimer(UINT_PTR nIDEvent)
{
	if ( nIDEvent == TIMER_READ_BOARD)
	{
		SendReadAll() ;
	}
	CWnd::OnTimer(nIDEvent);
}

BOOL CSerialBoardNEW::CreateSimpleWnd(CWnd& rwnd,CString sWndClsName,DWORD dwStyle,CWnd* rpwndParent,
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





BOOL CSerialBoardNEW::SendMeasureString(CString strKind, CString strLorR,CString strLux,CString strLuxPan,
	CString strUD, CString strUDPan, CString strLR, CString strLRPan)
{
	CString strRes ; 
	strRes = strKind + "N" + strLorR + strLux + strLuxPan + "2" + strUD + strUDPan + "2" + strLR + strLRPan +"F" + "00000000000000000000000000000000000000" ;
	CString strSend;
	strSend.Format("%c%s%c", 0x02, strRes, 0x03);
	TRACE(strSend) ;

	m_ComuPort.WriteComm((BYTE*)strSend.GetBuffer(), strSend.GetLength()) ;
	return TRUE ;
}

BOOL CSerialBoardNEW::SendMoveString(CString strKind, CString strLEFT )
{
	//H1ML0000000000000000000F00000000000000000000000000000000000000
	//H2ML0000000000000000000F00000000000000000000000000000000000000


	CString strSend;
	strSend.Format("%c%sM%s0000000000000000000F00000000000000000000000000000000000000%c", 0x02, strKind, strLEFT, 0x03);
	TRACE(strSend) ;

	int nLen  =  strSend.GetLength() ;
	m_ComuPort.WriteComm((unsigned char*)(LPCTSTR)strSend,strSend.GetLength());

	return TRUE ;

}

BOOL CSerialBoardNEW::SendEndString(CString strKind, CString strLorR,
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

	TRACE(strSend) ;

	m_ComuPort.WriteComm((BYTE*)strSend.GetBuffer(), strSend.GetLength()) ;
	return TRUE ;
}

BOOL CSerialBoardNEW::SendString(CString strSend)
{
	m_ComuPort.WriteComm((BYTE*)strSend.GetBuffer(), strSend.GetLength()) ;
	return TRUE ;

}