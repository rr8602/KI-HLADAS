// xLog.h
/////////////////////////////////////////////////////////////////////////////
#if !defined(__XLOG_H)
#define __XLOG_H
#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

class CxLog  
{
public:
enum
{
	spAppend=0,
	spDay=1,
	spWeek=7,
	spBeforeAfter=15,
	spMonth=31
}spLogfileDay;
	// Constructor & destructor
	CxLog();
	// Functions
	void LogDebug(LPCTSTR pFormat, ...);
	void LogInfo(LPCTSTR pFormat, ...);
	void LogWarning(LPCTSTR pFormat, ...);
	void LogError(LPCTSTR pFormat, ...);
	BOOL WriteLog(LPCTSTR pLog, int nLevel);
	int GetLogLevel(){return m_nLogLevel;};
	void SetLogLevel(int nLogLevel){m_nLogLevel = nLogLevel;};
	void EnableTimestamp(BOOL bEnable = TRUE){m_bEnableTimestamp = bEnable;};
	void SetLogPath(CString strLogPath){m_strLogPath = strLogPath;};
	void SetLogAppName(CString strLogAppName){m_strLogAppName = strLogAppName;};
	void SetLogExt(CString strLogExt){m_strLogExt = strLogExt;};
	void SetLogFileDay(int nLogFileDay){m_nLogFileDay = nLogFileDay;};
	void SetLogDelimiter(CString strLogDelimiter);
	// Variables
private:
	// Functions
	CString GetTime();
	CString GetLogFileName();

	// Variables
	int		m_nLogLevel;
	BOOL	m_bEnableTimestamp;
	int		m_nLogFileDay;
	CString m_strLogPath;
	CString m_strLogAppName;
	CString m_strLogExt;
	CString m_strLogDelimiter;
};

#endif // !defined(__XLOG_H)