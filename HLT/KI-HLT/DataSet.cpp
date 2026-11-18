// usDataSet.cpp: implementation of the CusDataSet class.
//
//////////////////////////////////////////////////////////////////////


#include "stdafx.h"
#include "DataSet.h"
//#include <math.h>

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////


CDataSet::CDataSet()
{
	::CoInitialize(NULL);

	m_pConn = NULL;
	m_pRs = NULL;

	/* Catalog(Database), Table, Column의 Object에 대한 ADOX Object 포인터 정의*/
	m_pCatalog = NULL;
	m_pTable = NULL;
	m_pColumn = NULL;
	m_pIndex = NULL;
}

CDataSet::~CDataSet()	
{
	if(m_pConn) 
	{
		if( m_pConn->GetState() == ADODB::adStateOpen )
		{
			m_pConn->Close();
		}
		m_pConn.Release();
	}

	if(m_pRs != NULL)
	{
		if(m_pRs->GetState() == ADODB::adStateOpen )
		{
			m_pRs->Close();
			m_pRs->Release();
		}
		m_pRs = NULL;
	}
	::CoUninitialize();
}

BOOL CDataSet::OpenDB(CString strDbPath)
{   
	CString strConn = "";
	HRESULT hr = S_OK;

	::CoInitialize(NULL);

	strConn.Format("Provider=Microsoft.Jet.OLEDB.4.0;Data Source= %s;User Id=admin;Jet OLEDB:Database Password=kimc1234", strDbPath);

	try
	{
		if(m_pConn==NULL)
		{
			hr = m_pConn.CreateInstance(__uuidof(Connection));
			m_pRs.CreateInstance(__uuidof(Recordset));
		}
		else
		{
			if( m_pConn->GetState() == ADODB::adStateOpen )
			{
				m_pConn->Close();
			}
		}	
		
		m_pRs->CursorType = adOpenDynamic;

		m_pComm = NULL;
		m_pConn->Provider = "Microsoft.Jet.OLEDB.4.0";
		m_pConn->ConnectionString = strConn.GetBuffer(0);  // 접속 스트링 설정.

		m_pConn->Open("","","", adConnectUnspecified);

		m_pComm.CreateInstance(__uuidof(Command));
		m_pComm->ActiveConnection = m_pConn;
		m_pComm->CommandType = adCmdText;

	}
	catch(...)
	{
		return FALSE;
	}

	return TRUE;
}


BOOL CDataSet::SelectSQL(CString strSQL)
{
	try
	{
		m_pComm->CommandText = (const char *)strSQL;
		/* 트랜잭션 시작*/
		m_pRs = m_pComm->Execute(NULL,NULL,adCmdText);  // 저장된 select문을 수행합니다.
		/* 트랜잭션 종료*/
	}
	catch(...)
	{   // 에러일 경우 메세지 박스를 출력하고 조회 작업을 종료해 버립니다.(에러가 날 경우는 거의 없습니다.)
		//MessageBox("조회 오류!", "SIMPLEDB", MB_ICONSTOP);
		return FALSE;
	}

	return TRUE;
}

BOOL CDataSet::SendSQL(CString strSQL)
{
	try
	{
		m_pComm->CommandText = (const char *)strSQL;
		/* 트랜잭션 시작*/
		m_pRs = m_pComm->Execute(NULL,NULL,adCmdText);  // 저장된 select문을 수행합니다.
		/* 트랜잭션 종료*/
	}
	catch(...)
	{   // 에러일 경우 메세지 박스를 출력하고 조회 작업을 종료해 버립니다.(에러가 날 경우는 거의 없습니다.)
		//MessageBox("조회 오류!", "SIMPLEDB", MB_ICONSTOP);
		return FALSE;
	}
	
	return TRUE;
}

bool CDataSet::GetFieldValue(CString strFieldName, int& nValue)
{
	 int val = NULL;
	 _variant_t vtFld;

	 try
	 {
		  vtFld = m_pRs->Fields->GetItem(LPSTR(LPCTSTR(strFieldName)))->Value;
		  switch (vtFld.vt)
		  {
		  case VT_BOOL :
		   val = vtFld.boolVal;
		   break;
		  case VT_I2 :
		  case VT_UI1 :
		   val = vtFld.iVal;
		   break;
		  case VT_INT :
		   val = vtFld.intVal;
		   break;
		  case VT_NULL :
		  case VT_EMPTY :
		   val = 0;
		   break;
		  default:
		   val = vtFld.iVal;
	  } 

	  nValue = val;
	 }
	 catch (...)
	 {
		return false;
	 }

	 return true;

}

//순서를 잘 봐야함! 순서가 틀려지면 잘 못읽어 오는 경우가 있음
bool CDataSet::GetFieldValue(CString strFieldName, CString& strValue)
{
	  CString str;
	 _variant_t vtFld;

	 try
	 {
		  vtFld = m_pRs->Fields->GetItem(LPSTR(LPCTSTR(strFieldName)))->Value;
		  if (vtFld.vt != VT_NULL && vtFld.vt != VT_EMPTY)
		  {
			if(vtFld.vt == VT_DATE)
			{
				strValue = COleDateTime(vtFld).Format("%Y-%m-%d %H:%M:%S"); ;
			}
			else
			{
				str = vtFld.bstrVal;
				strValue = str;
			}
		   
		  }
	 }
	 catch (...)
	 {
		return false;
	 }

	 return true;
}



bool CDataSet::GetFieldValue(CString strFieldName, bool& bValue)
{
	_variant_t vtFld;
	
	try
	{
		vtFld = m_pRs->Fields->GetItem(LPSTR(LPCTSTR(strFieldName)))->Value;
		if (vtFld.vt != VT_NULL && vtFld.vt != VT_EMPTY)
		{
			bValue = vtFld.boolVal == VARIANT_TRUE ? true : false;
		}
		else
		{
			bValue = false;
		}
	}
	catch (...)
	{
		return false;
	}
	
	return true;
}


bool CDataSet::GetFieldValue(CString strFieldName, double& dbValue)
{
	double val = (double)NULL;
	_variant_t vtFld;
	
	try
	{
		vtFld = m_pRs->Fields->GetItem(LPSTR(LPCTSTR(strFieldName)))->Value;
		switch (vtFld.vt)
		{
		case VT_R4 :
			val = vtFld.fltVal;
			break;
		case VT_R8 :
			val = vtFld.dblVal;
			break;
		case VT_DECIMAL :
			val = vtFld.decVal.Lo32;
			val *= (vtFld.decVal.sign == 128) ? -1 : 1;
			val /= pow((float)10, (int)vtFld.decVal.scale);
			break;
		case VT_UI1 :
			val = vtFld.iVal;
			break;
		case VT_I2 :
		case VT_I4 :
			//val = (double)vtFld.llVal;
			break;				   
		case VT_INT :
			val = vtFld.intVal;
			break;
		case VT_CY :
			vtFld.ChangeType(VT_R8);
			val = vtFld.dblVal;
			break;
		case VT_NULL :
		case VT_EMPTY :
			val = 0;
			break;
		default :
			val = vtFld.dblVal;
		}
		
		dbValue = val;
	}
	catch (...)
	{
		return false;
	}
	
	return true;
}