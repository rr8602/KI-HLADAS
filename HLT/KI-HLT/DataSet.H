// tsDataSet.h: interface for the CtsDataSet class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_USDATASET_H__11488272_CD3A_4660_AE92_404DCD5F8B42__INCLUDED_)
#define AFX_USDATASET_H__11488272_CD3A_4660_AE92_404DCD5F8B42__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000


#pragma warning(push)                         //ado 버그로 인한 컴파일시 경고 뜨는것 방지.
#pragma warning(disable:4146)
/* DB 사용을 위한 설정*/
#import "C:\Program Files\Common Files\System\ADO\msado15.dll" rename("EOF", "adoEOF")
/* DB 파일 생성을 위한 설정*/
#import "c:\Program Files\Common Files\system\ado\msadox.dll"
using namespace ADODB;
using namespace ADOX;
#pragma warning(pop) 

class CDataSet  
{
public:
	CDataSet();
	virtual ~CDataSet();

	ADODB::_ConnectionPtr m_pConn;
	ADODB::_RecordsetPtr m_pRs;
	ADODB::_CommandPtr m_pComm;

	/* Catalog(Database), Table, Column의 Object에 대한 ADOX Object 포인터 정의*/
	ADOX::_CatalogPtr m_pCatalog;
	ADOX::_TablePtr m_pTable;
	ADOX::_ColumnPtr m_pColumn;
	ADOX::_IndexPtr m_pIndex;

	BOOL OpenDB(CString strDbPath);
	BOOL SelectSQL(CString strSQL);
	BOOL SendSQL(CString strSQL);
		
	bool GetFieldValue(CString strFieldName, int& nValue);
	bool GetFieldValue(CString strFieldName, CString& strValue);
	bool GetFieldValue(CString strFieldName, bool& bValue);
	bool GetFieldValue(CString strFieldName, double& dbValue);
};

#endif // !defined(AFX_USDATASET_H__11488272_CD3A_4660_AE92_404DCD5F8B42__INCLUDED_)
