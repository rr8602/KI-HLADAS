// xLog.cpp
/////////////////////////////////////////////////////////////////////////////
#include "stdafx.h"
#include "xLog.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

CxLog::CxLog()
{
	m_nLogLevel = 4;//(0=None,1=Error,2=Warning,3=Information,4=Debug)
	m_bEnableTimestamp = TRUE;
	m_strLogPath = _T(".");
	m_strLogAppName = _T("");
	m_strLogExt = _T("log");
	m_nLogFileDay = CxLog::spDay;
	m_strLogDelimiter = _T("_");
}
void CxLog::LogDebug(LPCTSTR pFormat, ...)
{
	if(m_nLogLevel<4) return ;

	va_list args;
	va_start(args, pFormat);

	static _TCHAR buffer[2048] = {0,};
	wvsprintf(buffer, pFormat, args);

	va_end(args);
	
	WriteLog(buffer,4);
}
void CxLog::LogInfo(LPCTSTR pFormat, ...)
{
	if(m_nLogLevel<3) return ;

	va_list args;
	va_start(args, pFormat);

	static _TCHAR buffer[2048] = {0,};
	wvsprintf(buffer, pFormat, args);

	va_end(args);
	
	WriteLog(buffer,3);
}
void CxLog::LogWarning(LPCTSTR pFormat, ...)
{
	if(m_nLogLevel<2) return ;

	va_list args;
	va_start(args, pFormat);

	static _TCHAR buffer[2048] = {0,};
	wvsprintf(buffer, pFormat, args);

	va_end(args);
	
	WriteLog(buffer,2);
}
void CxLog::LogError(LPCTSTR pFormat, ...)
{
	if(m_nLogLevel<1) return ;

	va_list args;
	va_start(args, pFormat);

	static _TCHAR buffer[2048] = {0,};
	wvsprintf(buffer, pFormat, args);

	va_end(args);
	
	WriteLog(buffer,1);
}
BOOL CxLog::WriteLog(LPCTSTR pLog, int nLevel)
{
	CString sText;
	switch(nLevel)
	{
	case 1:
		sText.Format(_T("[E] %s"),pLog);
		break;
	case 2:
		sText.Format(_T("[W] %s"),pLog);
		break;
	case 3:
		sText.Format(_T("[I] %s"),pLog);
		break;
	case 4:
		sText.Format(_T("[D] %s"),pLog);
		break;
	}
	
	CStdioFile fw;
	BOOL bOpen = fw.Open(GetLogFileName(),CFile::modeCreate|CFile::modeNoTruncate|CFile::modeWrite|CFile::typeText);
	if(bOpen==FALSE)
		return FALSE;
	fw.SeekToEnd();

	// Should we add time to beginning of string
	if (m_bEnableTimestamp)
	{
		sText.Insert(0, GetTime() + _T(" "));
	}

	// Add \n\r to end of text
	sText.Insert(sText.GetLength(), _T("\r\n"));

	fw.WriteString(sText);
	fw.Close();

	return TRUE;
}
CString CxLog::GetTime()
{
	// Declare variables
	SYSTEMTIME time;
	CString sTime;

	// Get time
	GetLocalTime(&time);

	// Set up time
	sTime.Format(_T("%02d:%02d:%02d.%03d"), time.wHour, time.wMinute, time.wSecond, time.wMilliseconds);

	// Return value
	return sTime;
}

CString CxLog::GetLogFileName()
{
	SYSTEMTIME time;
	// Get time
	GetLocalTime(&time);

	CString strFilePath = m_strLogPath;
	CString strFileName=_T("");
	CString strFileExt=_T("");
	if(strFilePath.IsEmpty())
	{
		strFilePath = _T("C:\\");
	}
	if(strFilePath.GetAt(strFilePath.GetLength()-1)!=_T('\\'))
		strFilePath+=_T('\\');

	strFileExt = m_strLogExt;
	if(strFileExt.IsEmpty())
	{
		strFileExt = _T("log");
	}
	CString strDelimiter=m_strLogDelimiter;
	switch(m_nLogFileDay)
	{
	case CxLog::spAppend://Append
		strFileName.Format(_T("%s%s.%s"), strFilePath, m_strLogAppName, strFileExt);
		break;
	case CxLog::spDay://Day
		strFileName.Format(_T("%s%04d%s%02d%s%02d%s%s.%s"), strFilePath, time.wYear, strDelimiter,  time.wMonth, strDelimiter,  time.wDay, strDelimiter, m_strLogAppName, strFileExt);
		break;
	case CxLog::spWeek://Week
		strFileName.Format(_T("%s%s%04d%s%02d%s%02dWeek.%s"), strFilePath, m_strLogAppName, time.wYear, strDelimiter, time.wMonth, strDelimiter, time.wDay/spWeek+1, strFileExt);
		break;
	case CxLog::spBeforeAfter://BeforeAfter
		if(time.wDay<=15)
			strFileName.Format(_T("%s%s%04d%s%02dBefore.%s"), strFilePath, m_strLogAppName, time.wYear, strDelimiter, time.wMonth, strFileExt);
		else
			strFileName.Format(_T("%s%s%04d%s%02dAfter.%s"), strFilePath, m_strLogAppName, time.wYear, strDelimiter, time.wMonth, strFileExt);
		break;
	case CxLog::spMonth://Month
		strFileName.Format(_T("%s%s%04d%s%02dMonth.%s"), strFilePath, m_strLogAppName, time.wYear, strDelimiter, time.wMonth, strFileExt);
		break;
	default:
		strFileName.Format(_T("%s%s.%s"), strFilePath, m_strLogAppName, strFileExt);
		break;
	}
	return strFileName;
}
void CxLog::SetLogDelimiter(CString strLogDelimiter)
{
	BOOL bFailed = FALSE;
	if(strLogDelimiter.Find(_T("\\"))==0)		bFailed = TRUE;
	else if(strLogDelimiter.Find(_T("/"))==0)	bFailed = TRUE;
	else if(strLogDelimiter.Find(_T(":"))==0)	bFailed = TRUE;
	else if(strLogDelimiter.Find(_T("*"))==0)	bFailed = TRUE;
	else if(strLogDelimiter.Find(_T("?"))==0)	bFailed = TRUE;
	else if(strLogDelimiter.Find(_T("\""))==0)	bFailed = TRUE;
	else if(strLogDelimiter.Find(_T("<"))==0)	bFailed = TRUE;
	else if(strLogDelimiter.Find(_T(">"))==0)	bFailed = TRUE;
	else if(strLogDelimiter.Find(_T("|"))==0)	bFailed = TRUE;
	
	if(bFailed)
	{
		CString strMsg=_T("Delimiter charactor is not allowed .\r\n \\ / :  * ? \" < > | ");
		AfxMessageBox(strMsg);
		return;
	}
	m_strLogDelimiter = strLogDelimiter;
};