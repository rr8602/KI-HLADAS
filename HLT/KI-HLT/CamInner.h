#pragma once
#include "CHeadlampPA.h"
#include "CHeadlampFC.h"
#include "CamShow.h"

class CCamInner : public CCamShow
{
public:
	CCamInner(void);
	~CCamInner(void);
public:

	BOOL				m_bManual ;
	int					m_BeforCountCount ;
	Mat					m_MatManual ;
	

	
	//Mat					m_dst ;
	//Mat					CropImage ;
	
	//Mat					GrayImage ;
	BOOL				InitThread(int nCamNo, CString strWndName, BOOL bManual ) ;
	
	void				SwitchImageMode(Mat *pImageSrc, int nMode) ;
	Point2i				MakeOffset(Point2i p0 ,Point2f pf0 ) ;


	void				AllAt(Mat* psrc, uchar ucValue) ;
	void				myThreshold(Mat* psrc, int th) ;
	void				myThreshold2(Mat* psrc, int nCount) ;
	CHeadlampPA			m_hlPA ;
	CHeadlampFC			m_hlFC ;

	std::vector<int> m_nVecX ;
	std::vector<int> m_nVecY ;


	std::vector<int> m_nSortX ;
	std::vector<int> m_nSortY ;


	std::vector<float> m_fVecX ;
	std::vector<float> m_fVecY ;

	std::vector<float> m_fSortX ;
	std::vector<float> m_fSortY ;

private:
	static UINT ThreadCamRead_IN(LPVOID _pParam) ;
	void ThreadFunc() ;
};

