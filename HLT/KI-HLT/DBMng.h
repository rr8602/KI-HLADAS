#pragma once

#include "DataSet.H"
#include "DBTable.h"

class CDBMng : public CDataSet
{
public:
	CDBMng();
	virtual ~CDBMng();
	CString	m_strTblName;

	BOOL OpenDBFile(CString strDbPath);
	BOOL InitDB(CString strDbPath, CString strDbName="", BOOL bCrateDB=TRUE);
	BOOL CloseDB();

	BOOL ReadDBLoginTbl();
	BOOL DeleteDBItem(CString sTable, CString sID, int nValue);
	BOOL DeleteDBItem(CString sTable, CString sID, CString sValue);
	BOOL SendSqpStringInsert(CString sTable, CStringArray& arrName, CStringArray& arrVal);
	BOOL SendSqpStringInsert1(CString sTable, CStringArray& arrName, CStringArray& arrVal);
	BOOL SendSqpStringUpdate(CString sTable, CStringArray& arrName, CStringArray& arrVal, CString strNo);
	BOOL SendSqpStringUpdateList(CString sTable, CStringArray& arrName, CStringArray& arrVal, CString strWhere, CString strValue);


	BOOL IsExistData(CString sTable, CString sID, CString sVal);

	BOOL FindCarInfo( Ctbl_CarInfo *pData, CString strJSNO) ;
	BOOL FindCarInfo(CArray<Ctbl_CarInfo, Ctbl_CarInfo&> *pDataArr, CString strSQL, int nType, CString strSTEP) ;
	BOOL FindHLTData(Ctbl_Result *pData, CString strCNO, int nHighLow);
	BOOL FindHLTDataFromJSNO(Ctbl_Result *pData, CString strJSNO, int nHighLow) ;
	BOOL FindHLTDataToday(CArray<Ctbl_Result, Ctbl_Result&> *pDataArr, int nHighLow);
	BOOL FindHLTDataDate(CArray<Ctbl_Result, Ctbl_Result&> *pDataArr, int nHighLow, CString strStart, CString strEnd);
	BOOL FindSTDData(Ctbl_StdDAta *pData, CString Model_NM);
	BOOL FindStdArra(CArray<Ctbl_StdDAta, Ctbl_StdDAta&> *pDataArr) ;
	void InsertResult(CString L_UD, CString L_LR, CString L_LUX,
		CString R_UD, CString R_LR, CString R_LUX,CString strKIND, CString strTYPE, CString strPanjung,
		CString L_LUX_RES, CString L_UD_RES, CString L_LR_RES, 
		CString R_LUX_RES, CString R_UD_RES, CString R_LR_RES, CString strJSNO, CString strCARNO );

	int  ResTodayCount() ;

	void InsertCarList(CString strJSNO, CString strCARNO);
	void DeleteList(CString strJSNO);
	void FinishTest(CString strSTEP);

	BOOL	FindModelParam(CTbl_Model *pData, CString strModel) ; 
	BOOL	FindModelParam(CArray<CTbl_Model, CTbl_Model&> *pDataArr)  ;

	void CDBMng::InsertResult(Ctbl_Result *pData, int nHorL = 0 ) ;
	void CDBMng::SendYN(CString strJSNO, int nHorR);
	BOOL m_bCreate;
	BOOL m_bOpen;
};

