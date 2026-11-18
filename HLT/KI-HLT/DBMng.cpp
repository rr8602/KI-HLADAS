#include "StdAfx.h"
#include "DBMng.h"
#include "ViewMain.h"
CDBMng::CDBMng() 
{
	// 	m_strTblName="";
	// 	m_bCreate=FALSE;
	// 	m_bOpen=FALSE;
}

CDBMng::~CDBMng(void)
{

}
//
//// OpenDBFile()
//// db파일을 열어준다 
BOOL CDBMng::OpenDBFile(CString strDbPath)
{
	m_bOpen =  InitDB(strDbPath);
	return m_bOpen;
}

// InitDB()
// DB 설정을 초기화 한다 
BOOL CDBMng::InitDB(CString strDbPath, CString strDbName, BOOL bCrateDB)
{ 
	CString	strDir, sTbl;
	m_strTblName = strDbName;

	m_bCreate=FALSE;

	m_bCreate = OpenDB(strDbPath);
	return m_bCreate;
}

BOOL CDBMng::CloseDB()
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
		m_pRs = NULL;
	}

	return TRUE;
}


BOOL CDBMng::DeleteDBItem(CString sTable, CString sID, int nValue)
{
	CString sQuery;

	sQuery.Format("DELETE * FROM %s WHERE %s = %d ", sTable, sID, nValue);

	//DB Write 성공
	if(SelectSQL(sQuery))
	{	
		return TRUE;
	}
	else
		return FALSE;

}

BOOL CDBMng::DeleteDBItem(CString sTable, CString sID, CString sValue)
{
	CString sQuery;

	sQuery.Format("DELETE * FROM %s WHERE %s = '%s' ", sTable, sID, sValue);

	//DB Write 성공
	if(SelectSQL(sQuery))
	{	
		return TRUE;
	}
	else
		return FALSE;

}

// ReadDBLoginTbl()
// DB에서 Login 정보를 불러온다 
BOOL CDBMng::ReadDBLoginTbl()
{



	return TRUE;
}

// SendSqpStringInsert()
// DB에 해당 Table에 데이터를 Write해준다.
BOOL CDBMng::SendSqpStringInsert(CString sTable, CStringArray& arrName, CStringArray& arrVal)
{
	CString sStr;

	sStr.Format("INSERT INTO %s (", sTable);

	for(int i=0; i<arrName.GetSize(); i++)
	{
		sStr += arrName.GetAt(i);
		sStr += ",";
	}

	sStr = sStr.Left(sStr.GetLength()-1);
	sStr += ") values (";

	for(int i=0; i<arrVal.GetSize(); i++)
	{
		sStr += "'";

		if(arrVal.GetAt(i)=="" || arrVal.GetAt(i)=="-")
			sStr += "0";
		else
			sStr += arrVal.GetAt(i);

		sStr += "',";
	}

	sStr = sStr.Left(sStr.GetLength()-1);
	sStr += ")";
	TRACE(sStr);
	//DB Write 성공
	if(SelectSQL(sStr))
	{	
		return TRUE;
	}
	else
		return FALSE;
}

BOOL CDBMng::SendSqpStringInsert1(CString sTable, CStringArray& arrName, CStringArray& arrVal)
{
	CString sStr;

	sStr.Format("INSERT INTO %s (", sTable);

	for(int i=0; i<arrName.GetSize(); i++)
	{
		sStr += arrName.GetAt(i);
		sStr += ",";
	}

	sStr = sStr.Left(sStr.GetLength()-1);
	sStr += ") values (";

	for(int i=0; i<arrVal.GetSize(); i++)
	{
		CString strTemp ;
		if ( i== 0 ) 
		{	
			strTemp.Format("%s, ", arrVal.GetAt(i));
			sStr += strTemp;
			continue;
		}


		sStr += "'";

		if(arrVal.GetAt(i)=="" || arrVal.GetAt(i)=="-")
			sStr += "";
		else
			sStr += arrVal.GetAt(i);

		sStr += "',";
	}

	sStr = sStr.Left(sStr.GetLength()-1);
	sStr += ")";

	//DB Write 성공
	if(SelectSQL(sStr))
	{	
		return TRUE;
	}
	else
		return FALSE;
}


// SendSqpStringUpdate()
// DB 에 해당 데이터를 수정해준다 
BOOL CDBMng::SendSqpStringUpdate(CString sTable, CStringArray& arrName, CStringArray& arrVal, CString strNumber)
{
	CString sStr;

	sStr.Format("UPDATE %s SET ", sTable);
	int i;
	for( i=0; i<arrName.GetSize() ; i++)
	{
		sStr += arrName.GetAt(i);
		sStr += "= '";

		if(arrVal.GetAt(i)=="")
			sStr += "0";
		else
			sStr += arrVal.GetAt(i);

		sStr += "', ";
	}

	sStr = sStr.Left(sStr.GetLength()-2);
	sStr += " WHERE ";

	sStr += "JSNO = '";

	sStr += strNumber;
	sStr +="'";

	//DB Write 성공
	if(SelectSQL(sStr))
	{	
		return TRUE;
	}
	else
		return FALSE;
}


BOOL CDBMng::SendSqpStringUpdateList(CString sTable, CStringArray& arrName, CStringArray& arrVal, CString strWhere, CString strValue)
{
	CString sStr;

	sStr.Format("UPDATE %s SET ", sTable);
	int i;
	for( i=0; i<arrName.GetSize() ; i++)
	{
		sStr += arrName.GetAt(i);
		sStr += "= '";

		if(arrVal.GetAt(i)=="")
			sStr += "0";
		else
			sStr += arrVal.GetAt(i);

		sStr += "', ";
	}

	sStr = sStr.Left(sStr.GetLength()-2);
	sStr += " WHERE ";

	CString strQuary;
	strQuary.Format("%s %s = '", sStr, strWhere);

	strQuary += strValue + "'";


	//DB Write 성공
	if(SelectSQL(strQuary))
	{	
		return TRUE;
	}
	else
		return FALSE;
}

// IsExistData()
// DB에서 해당 데이터가 존재하는지 여부 
BOOL CDBMng::IsExistData(CString sTable, CString sID, CString sVal)
{
	CString sQuery;
	BOOL bExist;

	bExist=FALSE;
	sQuery.Format("SELECT * FROM %s WHERE %s='%s'", sTable, sID, sVal);

	if(SelectSQL(sQuery))
	{
		try
		{
			while(!m_pRs->adoEOF)
			{
				bExist=TRUE;
				m_pRs->MoveNext();    
			}
			m_pRs->Close();           
		}
		catch (...)
		{
			return FALSE;
		}
	}
	else
		return FALSE;
	return bExist;
}


int CDBMng::ResTodayCount() 
{
	BOOL bRes = TRUE ;
	CString sQuery;
	CString strToday;

	CTime cCurrentTime = CTime::GetCurrentTime(); 
	strToday.Format("%04d%02d%02d",cCurrentTime.GetYear(), cCurrentTime.GetMonth(), cCurrentTime.GetDay());

	sQuery.Format("SELECT * FROM tbl_CarInfo WHERE JSNO like '%%%s%%' ", strToday);
	//TRACE(sQuery) ;
	int nCount = 0 ;
	if(SelectSQL(sQuery))
	{
		try
		{
			while(!m_pRs->adoEOF)
			{
				nCount++;
				m_pRs->MoveNext() ;
			}

			m_pRs->Close();
		}
		catch (...)
		{
			return -1 ;
		}
	}
	else
		return -1 ;

	return nCount ;
}

BOOL CDBMng::FindCarInfo( Ctbl_CarInfo *pData, CString strJSNO) 
{
	BOOL bRes = TRUE ;
	CString sQuery;


	sQuery.Format("SELECT * FROM tbl_CarInfo WHERE JSNO = '%s' ", strJSNO);

	if(SelectSQL(sQuery))
	{
		try
		{
			while(!m_pRs->adoEOF)
			{
				Ctbl_CarInfo cData ;
				GetFieldValue("JSNO" , pData->strJSNO );
				GetFieldValue("C_NO" , pData->strC_NO );
				GetFieldValue("STEP" , pData->strSTEP);
				GetFieldValue("TEST_DATE" , pData->strDATE);
				GetFieldValue("_PAN" , pData->str_PAN);

				return TRUE ;
				m_pRs->MoveNext() ;
			}
			m_pRs->Close();
		}
		catch (...)
		{
			return FALSE ;
		}
	}
	else
		return FALSE ;

	return FALSE ;
}

BOOL CDBMng::FindCarInfo(CArray<Ctbl_CarInfo, Ctbl_CarInfo&> *pDataArr, CString strSQL, int nType, CString strSTEP) 
{
	BOOL bRes = TRUE ;
	CString sQuery;

	if (nType == 0)
		sQuery.Format("SELECT * FROM tbl_CarInfo WHERE TEST_DATE like '%%%s%%' and STEP = '%s' order by JSNO DESC", strSQL, strSTEP);
	else
		sQuery.Format("SELECT * FROM tbl_CarInfo WHERE C_NO like '%%%s%%' ", strSQL);

	if(SelectSQL(sQuery))
	{
		try
		{
			while(!m_pRs->adoEOF)
			{
				Ctbl_CarInfo cData ;

				GetFieldValue("JSNO" , cData.strJSNO );
				GetFieldValue("C_NO" , cData.strC_NO );
				GetFieldValue("STEP" , cData.strSTEP);
				GetFieldValue("DATE" , cData.strDATE);
				GetFieldValue("PANJ" , cData.str_PAN);

				m_pRs->MoveNext() ;
				pDataArr->Add(cData) ;
			}

			m_pRs->Close();
		}
		catch (...)
		{
			return FALSE ;
		}
	}
	else
		return FALSE ;
	return TRUE ;
}


BOOL CDBMng::FindHLTDataFromJSNO(Ctbl_Result *pData, CString strJSNO, int nHighLow)
{
	BOOL bRes = TRUE ;
	CString sQuery;
	CString strHighLow ;
	if (nHighLow==0) strHighLow = "tbl_HLTHigh";
	else			 strHighLow = "tbl_HLT_Low";

	sQuery.Format("SELECT * FROM %s WHERE JSNO = '%s'  ",strHighLow, strJSNO);


	if(SelectSQL(sQuery))
	{
		try
		{
			while(!m_pRs->adoEOF)
			{
				GetFieldValue("JSNO",	  pData->strJSNO);
				GetFieldValue("C_NO",	  pData->strC_NO);
				GetFieldValue("KIND",	  pData->strKIND);
				GetFieldValue("TYPE",	  pData->strTYPE);
				GetFieldValue("L_CD",	  pData->strL_CD);
				GetFieldValue("L_UD",	  pData->strL_UD);
				GetFieldValue("L_LR",	  pData->strL_LR);
				GetFieldValue("R_CD",	  pData->strR_CD);
				GetFieldValue("R_UD",	  pData->strR_UD);
				GetFieldValue("R_LR",	  pData->strR_LR);
				GetFieldValue("L_CD_PAN", pData->strL_CD_PAN);
				GetFieldValue("L_UD_PAN", pData->strL_UD_PAN);
				GetFieldValue("L_LR_PAN", pData->strL_LR_PAN);
				GetFieldValue("R_CD_PAN", pData->strR_CD_PAN);
				GetFieldValue("R_UD_PAN", pData->strR_UD_PAN);
				GetFieldValue("R_LR_PAN", pData->strR_LR_PAN);
				GetFieldValue("TOTALPAN", pData->strTOTALPAN);
				GetFieldValue("HEIGHT_L",	  pData->strHEIGHT_L);
				GetFieldValue("HEIGHT_R",	  pData->strHEIGHT_R);
				GetFieldValue("SEND",	  pData->strSEND);
				GetFieldValue("TEST_DATE",	  pData->strDATE);
				m_pRs->MoveNext() ;
				return TRUE ;
			}


			m_pRs->Close();

			return TRUE ;

		}
		catch (...)
		{
			return FALSE ;
		}
	}
	else
		return FALSE ;


	return FALSE ;
}



BOOL CDBMng::FindHLTData(Ctbl_Result *pData, CString strCNO, int nHighLow)
{
	BOOL bRes = TRUE ;
	CString sQuery;
	CString strHighLow ;
	if (nHighLow==0) strHighLow = "tbl_HLTHigh";
	else			 strHighLow = "tbl_HLT_Low";

	sQuery.Format("SELECT * FROM %s WHERE C_NO like '%%%s%%' ",strHighLow, strCNO);


	if(SelectSQL(sQuery))
	{
		try
		{
			while(!m_pRs->adoEOF)
			{
				GetFieldValue("JSNO",	  pData->strJSNO);
				GetFieldValue("C_NO",	  pData->strC_NO);
				GetFieldValue("KIND",	  pData->strKIND);
				GetFieldValue("TYPE",	  pData->strTYPE);
				GetFieldValue("L_CD",	  pData->strL_CD);
				GetFieldValue("L_UD",	  pData->strL_UD);
				GetFieldValue("L_LR",	  pData->strL_LR);
				GetFieldValue("R_CD",	  pData->strR_CD);
				GetFieldValue("R_UD",	  pData->strR_UD);
				GetFieldValue("R_LR",	  pData->strR_LR);
				GetFieldValue("L_CD_PAN", pData->strL_CD_PAN);
				GetFieldValue("L_UD_PAN", pData->strL_UD_PAN);
				GetFieldValue("L_LR_PAN", pData->strL_LR_PAN);
				GetFieldValue("R_CD_PAN", pData->strR_CD_PAN);
				GetFieldValue("R_UD_PAN", pData->strR_UD_PAN);
				GetFieldValue("R_LR_PAN", pData->strR_LR_PAN);
				GetFieldValue("TOTALPAN", pData->strTOTALPAN);
				GetFieldValue("HEIGHT_L",	  pData->strHEIGHT_L);
				GetFieldValue("HEIGHT_R",	  pData->strHEIGHT_R);
				GetFieldValue("SEND",	  pData->strSEND);
				GetFieldValue("TEST_DATE",	  pData->strDATE);
				m_pRs->MoveNext() ;
				return TRUE ;
			}


			m_pRs->Close();

			return TRUE ;

		}
		catch (...)
		{
			return FALSE ;
		}
	}
	else
		return FALSE ;


	return FALSE ;
}





BOOL CDBMng::FindHLTDataToday(CArray<Ctbl_Result, Ctbl_Result&> *pDataArr, int nHighLow)
{
	BOOL bRes = TRUE ;
	CString sQuery;

	CString strHighLow;

	if (nHighLow==0) strHighLow = "tbl_HLTHigh";
	else			 strHighLow = "tbl_HLT_Low";

	CTime cCurrentTime = CTime::GetCurrentTime(); 

	CString strToday;
	strToday.Format("%04d%02d%02d",cCurrentTime.GetYear(), cCurrentTime.GetMonth(), cCurrentTime.GetDay());

	sQuery.Format("select * from %s WHERE JSNO like '%%%s%%' order by JSNO DESC" , strHighLow, strToday);


	if(SelectSQL(sQuery))
	{
		try
		{
			while(!m_pRs->adoEOF)
			{
				Ctbl_Result cData;


				GetFieldValue("JSNO", cData.strJSNO);
				GetFieldValue("C_NO", cData.strC_NO);
				GetFieldValue("KIND", cData.strKIND);
				GetFieldValue("TYPE", cData.strTYPE);
				GetFieldValue("L_CD", cData.strL_CD);
				GetFieldValue("L_UD", cData.strL_UD);
				GetFieldValue("L_LR", cData.strL_LR);
				GetFieldValue("R_CD", cData.strR_CD);
				GetFieldValue("R_UD", cData.strR_UD);
				GetFieldValue("R_LR", cData.strR_LR);
				GetFieldValue("L_CD_PAN", cData.strL_CD_PAN);
				GetFieldValue("L_UD_PAN", cData.strL_UD_PAN);
				GetFieldValue("L_LR_PAN", cData.strL_LR_PAN);
				GetFieldValue("R_CD_PAN", cData.strR_CD_PAN);
				GetFieldValue("R_UD_PAN", cData.strR_UD_PAN);
				GetFieldValue("R_LR_PAN", cData.strR_LR_PAN);
				GetFieldValue("TOTALPAN", cData.strTOTALPAN);
				GetFieldValue("HEIGHT_L", cData.strHEIGHT_L);
				GetFieldValue("HEIGHT_R", cData.strHEIGHT_R);
				GetFieldValue("SEND",	  cData.strSEND);
				GetFieldValue("TEST_DATE", cData.strDATE);


				pDataArr->Add(cData);
				m_pRs->MoveNext();

			}

			m_pRs->Close();
		}
		catch (...)
		{
			return FALSE ;
		}
	}
	else
		return FALSE ;


	return TRUE ;
}



BOOL CDBMng::FindHLTDataDate(CArray<Ctbl_Result, Ctbl_Result&> *pDataArr, int nHighLow, CString strStart, CString strEnd)
{
	BOOL bRes = TRUE ;
	CString sQuery;

	CString strHighLow;

	if (nHighLow==0) strHighLow = "tbl_HLTHigh";
	else			 strHighLow = "tbl_HLT_Low";

	CTime cCurrentTime = CTime::GetCurrentTime(); 

	CString strToday;
	strToday.Format("%04d%02d%02d",cCurrentTime.GetYear(), cCurrentTime.GetMonth(), cCurrentTime.GetDay());

	sQuery.Format("select * from %s WHERE mid(JSNO,5,8) >= '%s' and mid(JSNO,5,8) <= '%s' order by JSNO DESC" , strHighLow, strStart, strEnd);

	if(SelectSQL(sQuery))
	{
		try
		{
			while(!m_pRs->adoEOF)
			{
				Ctbl_Result cData;
				GetFieldValue("JSNO",	  cData.strJSNO);
				GetFieldValue("C_NO",	  cData.strC_NO);
				GetFieldValue("KIND",	  cData.strKIND);
				GetFieldValue("TYPE",	  cData.strTYPE);
				GetFieldValue("L_CD",	  cData.strL_CD);
				GetFieldValue("L_UD",	  cData.strL_UD);
				GetFieldValue("L_LR",	  cData.strL_LR);
				GetFieldValue("R_CD",	  cData.strR_CD);
				GetFieldValue("R_UD",	  cData.strR_UD);
				GetFieldValue("R_LR",	  cData.strR_LR);
				GetFieldValue("L_CD_PAN", cData.strL_CD_PAN);
				GetFieldValue("L_UD_PAN", cData.strL_UD_PAN);
				GetFieldValue("L_LR_PAN", cData.strL_LR_PAN);
				GetFieldValue("R_CD_PAN", cData.strR_CD_PAN);
				GetFieldValue("R_UD_PAN", cData.strR_UD_PAN);
				GetFieldValue("R_LR_PAN", cData.strR_LR_PAN);
				GetFieldValue("TOTALPAN", cData.strTOTALPAN);
				GetFieldValue("HEIGHT_L",	  cData.strHEIGHT_L);
				GetFieldValue("HEIGHT_R",	  cData.strHEIGHT_R);
				GetFieldValue("SEND",	  cData.strSEND);
				GetFieldValue("TEST_DATE",	  cData.strDATE);



				pDataArr->Add(cData);
				m_pRs->MoveNext();

			}

			m_pRs->Close();
		}
		catch (...)
		{
			return FALSE ;
		}
	}
	else
		return FALSE ;


	return TRUE ;
}




void CDBMng::DeleteList(CString strJSNO)
{
	// 	CString sQuery ;
	// 	sQuery.Format("delete from RESULT where JSNO = '%s'",strJSNO );
	// 	
	// 	CppSQLite3Query stmt = pMain->m_DB.execQuery(sQuery);
	// 
	// 	sQuery.Format("delete from CARLIST where JSNO = '%s'",strJSNO );
	// 	pMain->m_DB.execQuery(sQuery);


	DeleteDBItem("tbl_HLTHigh", "JSNO", strJSNO);
	DeleteDBItem("tbl_CarInfo", "JSNO", strJSNO);

	//CMainPageView *pView = (CMainPageView *)m_pFormView[PAGE_MAIN] ;
	//pView->UpdateListData() ;

}


void CDBMng::InsertCarList(CString strJSNO, CString strCARNO)
{


	Ctbl_CarInfo cInfo;
	BOOL bInfo ; 
	bInfo = FindCarInfo(&cInfo, strJSNO);
	CTime time = CTime::GetCurrentTime() ;
	CString strDate ;
	strDate.Format("%04d-%02d-%02d", time.GetYear(), time.GetMonth(), time.GetDay()) ;

	strJSNO.Replace(" ", "") ;

	if ( bInfo == FALSE )
	{
		CStringArray arrName, arrVal;
		

		arrName.Add("JSNO"); arrVal.Add(strJSNO);
		arrName.Add("C_NO"); arrVal.Add(strCARNO);
		arrName.Add("STEP"); arrVal.Add("0");
		arrName.Add("TEST_DATE"); arrVal.Add(strDate);
		arrName.Add("PANJ");	arrVal.Add("N");
		if ( SendSqpStringInsert("tbl_CarInfo", arrName, arrVal) )
		{
			//AfxMessageBox("성공!") ;
		}
		else
		{
			//AfxMessageBox("실패!") ;
		}
		
		
		//pMain->UpdateList() ;
 		CViewMain *pView = (CViewMain *)ma->m_pFormView[VIEW_MAIN] ;
 		if ( pView ) 
 			pView->UpdateListData() ;

	}

}
void CDBMng::FinishTest(CString strSTEP)
{
	if ( ma->m_tbl_CarInfo.strJSNO == "TESTKINT") return  ;
//	CGlobalData*	pGlobal = GLOBALDATA ; ASSERT(pGlobal) ;
	//CString sQuery;
	//sQuery.Format("update carlist set STEP = '2' where CARNO = '%s' ", pGlobal->g_selectCarName) ;	
	//CppSQLite3Query stmt = m_DB.execQuery(sQuery);


	CStringArray arrName, arrVal;
	arrName.Add("STEP");			arrVal.Add("1");
	SendSqpStringUpdate("tbl_CarInfo", arrName, arrVal, ma->m_tbl_CarInfo.strJSNO);

}
void CDBMng::SendYN(CString strJSNO, int nHorR)
{
	CString strTable ;
	if ( nHorR == 0 ) strTable = "tbl_HLTHigh" ;
	CStringArray arrName, arrVal;
	arrName.Add("SEND");			arrVal.Add("Y");
	SendSqpStringUpdate("tbl_CarInfo", arrName, arrVal, strJSNO);

}

void CDBMng::InsertResult(Ctbl_Result *pData, int nHorL )
{
	CString strTable ;

	if ( nHorL == 0 ) strTable = "tbl_HLTHigh" ;
	else			  strTable = "tbl_HLT_Low" ;

	DeleteDBItem(strTable, "JSNO", pData->strJSNO);

	CStringArray arrName, arrVal;
	arrName.Add("JSNO");			arrVal.Add(pData->strJSNO);
	arrName.Add("C_NO");			arrVal.Add(pData->strC_NO);
	arrName.Add("KIND");			arrVal.Add(pData->strKIND);
	arrName.Add("TYPE");			arrVal.Add(pData->strTYPE);
	arrName.Add("L_CD");			arrVal.Add(pData->strL_CD);
	arrName.Add("L_UD");			arrVal.Add(pData->strL_UD);
	arrName.Add("L_LR");			arrVal.Add(pData->strL_LR);
	arrName.Add("R_CD");			arrVal.Add(pData->strR_CD);
	arrName.Add("R_UD");			arrVal.Add(pData->strR_UD);
	arrName.Add("R_LR");			arrVal.Add(pData->strR_LR);
	arrName.Add("L_CD_PAN");		arrVal.Add(pData->strL_CD_PAN);
	arrName.Add("L_UD_PAN");		arrVal.Add(pData->strL_UD_PAN);
	arrName.Add("L_LR_PAN");		arrVal.Add(pData->strL_LR_PAN);
	arrName.Add("R_CD_PAN");		arrVal.Add(pData->strR_CD_PAN);
	arrName.Add("R_UD_PAN");		arrVal.Add(pData->strR_UD_PAN);
	arrName.Add("R_LR_PAN");		arrVal.Add(pData->strR_LR_PAN);
	arrName.Add("TOTALPAN");		arrVal.Add(pData->strTOTALPAN);
	arrName.Add("HEIGHT_L");		arrVal.Add(pData->strHEIGHT_L);
	arrName.Add("HEIGHT_R");		arrVal.Add(pData->strHEIGHT_R);
	arrName.Add("SEND");			arrVal.Add(pData->strSEND);
	arrName.Add("TEST_DATE");		arrVal.Add(pData->strDATE);

	DeleteDBItem(strTable, "JSNO", pData->strJSNO) ;
	SendSqpStringInsert(strTable, arrName, arrVal) ;
	
}

BOOL CDBMng::FindSTDData(Ctbl_StdDAta *pData, CString Model_NM)
{
	BOOL bRes = TRUE ;
	CString sQuery;
	
	sQuery.Format("SELECT * FROM tbl_StdData WHERE MODEL_NM = '%s' ",Model_NM);

	if(SelectSQL(sQuery))
	{
		try
		{
			GetFieldValue("MODEL_NM",	pData->MODEL_NM	) ;
			GetFieldValue("H_CD_1DS",	pData->H_CD_1DS	) ;
			GetFieldValue("H_CD_2DS",	pData->H_CD_2DS	) ;
			GetFieldValue("H_CD_4DS",	pData->H_CD_4DS	) ;
			GetFieldValue("H_AN_L_U",	pData->H_AN_L_U	) ;
			GetFieldValue("H_AN_L_D",	pData->H_AN_L_D	) ;
			GetFieldValue("H_AN_L_L",	pData->H_AN_L_L	) ;
			GetFieldValue("H_AN_L_R",	pData->H_AN_L_R	) ;
			GetFieldValue("H_AN_R_U",	pData->H_AN_R_U	) ;
			GetFieldValue("H_AN_R_D",	pData->H_AN_R_D	) ;
			GetFieldValue("H_AN_R_L",	pData->H_AN_R_L	) ;
			GetFieldValue("H_AN_R_R",	pData->H_AN_R_R	) ;
			GetFieldValue("L_CD_MAX",	pData->L_CD_MAX	) ;
			GetFieldValue("L_CD_MIN",	pData->L_CD_MIN	) ;
			GetFieldValue("L_AN_L_U",	pData->L_AN_L_U	) ;
			GetFieldValue("L_AN_L_D",	pData->L_AN_L_D	) ;
			GetFieldValue("L_AN_H_U",	pData->L_AN_H_U	) ;
			GetFieldValue("L_AN_H_D",	pData->L_AN_H_D	) ;


			GetFieldValue("S_AN_L_U",	pData->S_AN_L_U	) ;
			GetFieldValue("S_AN_L_D",	pData->S_AN_L_D	) ;
			GetFieldValue("S_AN_L_L",	pData->S_AN_L_L	) ;
			GetFieldValue("S_AN_L_R",	pData->S_AN_L_R	) ;
			GetFieldValue("S_AN_R_U",	pData->S_AN_R_U	) ;
			GetFieldValue("S_AN_R_D",	pData->S_AN_R_D	) ;
			GetFieldValue("S_AN_R_L",	pData->S_AN_R_L	) ;
			GetFieldValue("S_AN_R_R",	pData->S_AN_R_R	) ;

			m_pRs->Close();
			return TRUE ;

		}
		catch (...)
		{
			return FALSE ;
		}
	}
	else
		return FALSE ;

	return TRUE ;
}


BOOL CDBMng::FindStdArra(CArray<Ctbl_StdDAta, Ctbl_StdDAta&> *pDataArr) 
{
	BOOL bRes = TRUE ;
	CString sQuery;

	sQuery.Format("SELECT * FROM tbl_StdData");

	if(SelectSQL(sQuery))
	{
		try
		{
			while(!m_pRs->adoEOF)
			{
				Ctbl_StdDAta cData;
				
				GetFieldValue("MODEL_NM",	cData.MODEL_NM	) ;
				GetFieldValue("H_CD_1DS",	cData.H_CD_1DS	) ;
				GetFieldValue("H_CD_2DS",	cData.H_CD_2DS	) ;
				GetFieldValue("H_CD_4DS",	cData.H_CD_4DS	) ;
				GetFieldValue("H_AN_L_U",	cData.H_AN_L_U	) ;
				GetFieldValue("H_AN_L_D",	cData.H_AN_L_D	) ;
				GetFieldValue("H_AN_L_L",	cData.H_AN_L_L	) ;
				GetFieldValue("H_AN_L_R",	cData.H_AN_L_R	) ;
				GetFieldValue("H_AN_R_U",	cData.H_AN_R_U	) ;
				GetFieldValue("H_AN_R_D",	cData.H_AN_R_D	) ;
				GetFieldValue("H_AN_R_L",	cData.H_AN_R_L	) ;
				GetFieldValue("H_AN_R_R",	cData.H_AN_R_R	) ;
				GetFieldValue("L_CD_MAX",	cData.L_CD_MAX	) ;
				GetFieldValue("L_CD_MIN",	cData.L_CD_MIN	) ;
				GetFieldValue("L_AN_L_U",	cData.L_AN_L_U	) ;
				GetFieldValue("L_AN_L_D",	cData.L_AN_L_D	) ;
				GetFieldValue("L_AN_H_U",	cData.L_AN_H_U	) ;
				GetFieldValue("L_AN_H_D",	cData.L_AN_H_D	) ;

				pDataArr->Add(cData);
				m_pRs->MoveNext();

			}

			m_pRs->Close();
		}
		catch (...)
		{
			return FALSE ;
		}
	}
	else
		return FALSE ;

	return TRUE ;
}

BOOL CDBMng::FindModelParam(CTbl_Model *pData, CString strModel) 
{
	BOOL bRes = TRUE ;
	CString sQuery;

	sQuery.Format("SELECT * FROM tbl_Spec WHERE MODEL_NM = '%s' ",strModel);

	if(SelectSQL(sQuery))
	{
		try
		{
			GetFieldValue("MODEL_NM",	pData->MODEL_NM	) ;
			GetFieldValue("A_HP_CNT",	pData->A_HP_CNT	) ;
			GetFieldValue("A_HP_THE",	pData->A_HP_THE	) ;
			GetFieldValue("A_BE_CNT",	pData->A_BE_CNT	) ;
			GetFieldValue("A_ALGORI",	pData->A_ALGORI	) ;
			GetFieldValue("M_HP_CNT",	pData->M_HP_CNT	) ;
			GetFieldValue("M_HP_THE",	pData->M_HP_THE	) ;
			GetFieldValue("M_CL_CNT",	pData->M_CL_CNT	) ;
			GetFieldValue("M_CL_THE",	pData->M_CL_THE	) ;
			GetFieldValue("M_OFF_XL",	pData->M_OFF_XL	) ;
			GetFieldValue("M_OFF_YL",	pData->M_OFF_YL	) ;
			GetFieldValue("M_OFF_XR",	pData->M_OFF_XR	) ;
			GetFieldValue("M_OFF_YR",	pData->M_OFF_YR	) ;

			GetFieldValue("M_BE_CNT",	pData->M_BE_CNT	) ;
			GetFieldValue("M_ALGORI",	pData->M_ALGORI	) ;
			GetFieldValue("C_ALGORI",	pData->C_ALGORI	) ;
			GetFieldValue("M_EXPOSU",	pData->M_EXPOSU	) ;
			GetFieldValue("A_EXPOSU",	pData->A_EXPOSU	) ;

			GetFieldValue("A_XMARJI",	pData->A_XMARJI	) ;
			GetFieldValue("A_YMARJI",	pData->A_YMARJI	) ;
			GetFieldValue("E_HDLPOS",	pData->E_HDLPOS	) ;




			
			m_pRs->Close();
			return TRUE ;

		}
		catch (...)
		{
			return FALSE ;
		}
	}
	else
		return FALSE ;

	return TRUE ;


}
BOOL CDBMng::FindModelParam(CArray<CTbl_Model, CTbl_Model&> *pDataArr) 
{
	BOOL bRes = TRUE ;
	CString sQuery;
	sQuery.Format("SELECT * FROM tbl_Spec");
	if(SelectSQL(sQuery))
	{
		try
		{
			while(!m_pRs->adoEOF)
			{
				CTbl_Model cData;
				GetFieldValue("MODEL_NM",	cData.MODEL_NM	) ;
				GetFieldValue("A_HP_CNT",	cData.A_HP_CNT	) ;
				GetFieldValue("A_HP_THE",	cData.A_HP_THE	) ;
				GetFieldValue("A_BE_CNT",	cData.A_BE_CNT	) ;
				GetFieldValue("A_ALGORI",	cData.A_ALGORI	) ;
				GetFieldValue("M_HP_CNT",	cData.M_HP_CNT	) ;
				GetFieldValue("M_HP_THE",	cData.M_HP_THE	) ;
				GetFieldValue("M_CL_CNT",	cData.M_CL_CNT	) ;
				GetFieldValue("M_CL_THE",	cData.M_CL_THE	) ;
				GetFieldValue("M_OFF_XL",	cData.M_OFF_XL	) ;
				GetFieldValue("M_OFF_YL",	cData.M_OFF_YL	) ;
				GetFieldValue("M_OFF_XR",	cData.M_OFF_XR	) ;
				GetFieldValue("M_OFF_YR",	cData.M_OFF_YR	) ;
				GetFieldValue("M_BE_CNT",	cData.M_BE_CNT	) ;
				GetFieldValue("M_ALGORI",	cData.M_ALGORI	) ;
				GetFieldValue("C_ALGORI",	cData.C_ALGORI	) ;
				GetFieldValue("M_EXPOSU",	cData.M_EXPOSU	) ;
				GetFieldValue("A_EXPOSU",	cData.A_EXPOSU	) ;
				GetFieldValue("E_HDLPOS",	cData.E_HDLPOS	) ;

				pDataArr->Add(cData);
				m_pRs->MoveNext();
			}
			m_pRs->Close();
		}
		catch (...)
		{
			return FALSE ;
		}
	}
	else
		return FALSE ;
	return TRUE ;
}