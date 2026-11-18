#pragma once
#include "CamShow.h"
#include "CHeadlampFC.h"
class CCamOuter : public CCamShow
{
public:
	CCamOuter(void);
	~CCamOuter(void);
public:

public:
	BOOL			InitThread(int nCamNo, CString strWndName , CWnd *pWnd = NULL) ;
	CHeadlampFC		*m_hlFC ;
private:
	static UINT ThreadCamReadOut(LPVOID _pParam) ;


	void ThreadFunc() ;





};

