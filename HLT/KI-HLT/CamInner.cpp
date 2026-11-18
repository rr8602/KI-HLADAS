#include "StdAfx.h"
#include "CamInner.h"
#include "CHeadlampPA.h"
#include "ViewMesure.h"
#include "ViewMain.h"


CCamInner::CCamInner(void)
{
	m_bManual = FALSE ;
	m_nImageMode = 0  ;

	m_BeforCountCount = 0 ;
}


CCamInner::~CCamInner(void)
{
}

// 
// void on_mouse(int event, int x, int y, int flags, void*);
// void on_mouse(int event, int x, int y, int flags, void* pParam)
// {
// 	CCamInner *pThis = (CCamInner*)pParam;
// 	int nValue = 0 ;
// 	Point pt ;
// 	Mat TempMat ;
// 	switch (event) {
// 
// 	case EVENT_LBUTTONUP:
// 
// 		pt.x = x ;
// 		pt.y = y ;
// 
// 		cvtColor(pThis->dstColor, TempMat, COLOR_BGR2GRAY) ;
// 		ma->DisplayCamSetClick(pt, TempMat.at<uchar>(y, x)) ;
// 		//		cout << "EVENT_LBUTTONUP: x = " << x << ", y = " << y << endl;
// 		break;
// 	case EVENT_LBUTTONDBLCLK:
// 		{
// 			if ( pThis->m_nImageMode == 3 ) pThis->m_nImageMode = 0 ;
// 			else pThis->m_nImageMode++ ;
// 
// 		}
// 		break;
// 	default:
// 		break;
// 	}
// }

BOOL CCamInner::InitThread(int nCamNo, CString strWndName, BOOL bManual )
{
	m_strWndName = strWndName ;
	m_strWndName1 = m_strWndName + "1";
	m_nCamNO = nCamNo ;
	m_bManual = bManual ;
	CWinThread *p1 = NULL ;

	p1 = AfxBeginThread(ThreadCamRead_IN, this) ;
	if ( p1 == NULL) 	{
		AfxMessageBox("Thread Error!!") ;
		return FALSE ;
	}
	return TRUE ;
}


void CCamInner::ThreadFunc() 
{
	

	if ( !m_bManual )
	{
		if ( !ma->m_IDSCam.OpenCamera(1) ) return ;
		//m_frameOdd.create(ma->m_IDSCam.m_imageSize.s32Height, ma->m_IDSCam.m_imageSize.s32Width, CV_8UC1) ;
		//m_frameEven.create(ma->m_IDSCam.m_imageSize.s32Height, ma->m_IDSCam.m_imageSize.s32Width, CV_8UC1) ;
	}
	if (ma->m_IDSCam.m_nBitsPerPixel == 8 )
	{
		m_frameOdd.create(ma->m_IDSCam.m_imageSize.s32Height, ma->m_IDSCam.m_imageSize.s32Width, CV_8UC1) ;
		m_frameEven.create(ma->m_IDSCam.m_imageSize.s32Height, ma->m_IDSCam.m_imageSize.s32Width, CV_8UC1) ;
	}
	else
	{
		m_frameOdd.create(ma->m_IDSCam.m_imageSize.s32Height, ma->m_IDSCam.m_imageSize.s32Width, CV_8UC4) ;
		m_frameEven.create(ma->m_IDSCam.m_imageSize.s32Height, ma->m_IDSCam.m_imageSize.s32Width, CV_8UC4) ;
	}

	m_bOpen = TRUE ;


	if ( atoi(ma->m_stConfig.strOutCamID) == 0)
		ma->SetTimer(2, 100, NULL) ;

// 	if (ma->m_IDSCam.m_nBitsPerPixel == 8 )
// 	{
// 		m_frameOdd.create(ma->m_IDSCam.m_imageSize.s32Height, ma->m_IDSCam.m_imageSize.s32Width, CV_8UC1) ;
// 		m_frameEven.create(ma->m_IDSCam.m_imageSize.s32Height, ma->m_IDSCam.m_imageSize.s32Width, CV_8UC1) ;
// 	}
// 	else
// 	{
// 		m_frameOdd.create(ma->m_IDSCam.m_imageSize.s32Height, ma->m_IDSCam.m_imageSize.s32Width, CV_8UC4) ;
// 		m_frameEven.create(ma->m_IDSCam.m_imageSize.s32Height, ma->m_IDSCam.m_imageSize.s32Width, CV_8UC4) ;
// 	}	



	unsigned int oldFrameNum = 0;
	ma->m_IDSCam.m_Oimgbuf = (char *)m_frameOdd.data;
	ma->m_IDSCam.m_Eimgbuf = (char *)m_frameEven.data;

	if ( !ma->m_IDSCam.StartVideo() ) return ;

	//int64 t1, t2;
//	double ms;
	ma->m_IDSCam.m_FrameNum = 0 ;

	Point2i p0 ;
	Point2f pf0, pf1, pf2, pf3, pf4, pf5, pf6;
	Point2f pfr, pfr1, pfr2, pfr3, pfr4;

	//ma->m_LogClient.LogInfo("1") ;
	//CHeadlampPA hlPA(Size2i(ma->m_IDSCam.m_imageSize.s32Width,ma->m_IDSCam.m_imageSize.s32Height));
	Size2i imgsize = Size2i(ma->m_IDSCam.m_imageSize.s32Width,ma->m_IDSCam.m_imageSize.s32Height) ;


	m_hlPA.initial(imgsize);
	m_hlFC.initial(imgsize);

	m_hlFC.m_bInCam = TRUE ;// IN Cam not Boundary ;
	m_hlPA.SetAvgHotPosParm(ma->m_stParam.nHot_Count, ma->m_stParam.nHot_Th) ;
	m_hlPA.SetAvgCrossPointParm(ma->m_stParam.nCut_Count , ma->m_stParam.nCut_Th ) ;
	m_hlFC.SetAvgPosParm(ma->m_stParam.nHot_Count , ma->m_stParam.nHot_Th ) ;

	

	m_BeforCountCount = 0 ;
	int nOffsetCount = 0  ;
	
	CString strSend ;
	while (!m_bFinish)
	{
		if (!m_bReadCam ) 
		{
			ma->SLEEPS(1) ;
			continue ;
		}

		//if ( ma->m_nCurrentView == VIEW_CAMSET || ma->m_nCurrentView == VIEW_MEASURE  )
			//if (!::IsWindow(m_pWnd->GetSafeHwnd())) continue ;
		if (m_bManual ) m_src = m_MatManual.clone() ;
		else				    
		{
			// 1. Mat operator overloading
//			t1 = getTickCount();
			if(ma->m_IDSCam.m_FrameNum!=0 /*&& ma->m_IDSCam.m_FrameNum!= oldFrameNum*/)
			{
				oldFrameNum = ma->m_IDSCam.m_FrameNum;
				if (ma->m_IDSCam.m_FrameNum % 2) { // Odd
					m_src = m_frameOdd.clone() ;
				}
				else {

					m_src = m_frameEven.clone() ;
				}
			}
			else
				continue ;

		}

		if ( m_src.rows == 0 || m_src.cols == 0 ) continue ;

		if (ma->m_IDSCam.m_nBitsPerPixel == 32 )
			cvtColor(m_src, m_src, COLOR_BGR2GRAY) ;
		
		//imshow("ggg", m_src) ;
		int nMarjin = 200 ;
		
		m_hlPA.SetImage(m_src);
		m_hlFC.SetImage(m_src);

		int nValue = m_hlPA.SearchHotPos(AVR5X5);
		
		p0 = m_hlPA.GetAvgHotPos() ;
		int num = m_hlFC.SearchLampCenter() ;

		Point2f pfT ;
		pfT = m_hlFC.GetLampCenterSizeOrder(0) ;

		if (ma->m_stParam.nHotAlgorizm == 0)
			p0 = pfT ;

		ma->m_stParam.rtROI.x = 100;
		ma->m_stParam.rtROI.y = p0.y - 200 ;
		ma->m_stParam.rtROI.width = m_src.cols-400;
		//ma->m_stParam.rtROI.width = 400 ;
		ma->m_stParam.rtROI.height =	200 ;

		int	nRes ;
		nRes = m_hlPA.SearchCutoffLines(AVR5X5) ;

		if ( ma->m_nHorL_Beam == N01)
		{
			if ( ma->m_stParam.nCutAlgorizm == CUT_ALGO_NONE   )
			{
	
				if ( ma->m_nLorR == 0 )
				{
					pf0.x = p0.x + ma->m_stParam.nOFFSET_XL ;
					pf0.y = p0.y + ma->m_stParam.nOFFSET_YL ;

				}
				else
				{
					pf0.x = p0.x + ma->m_stParam.nOFFSET_XR ;
					pf0.y = p0.y + ma->m_stParam.nOFFSET_YR ;

				}

			}
			else if ( ma->m_stParam.nCutAlgorizm == CUT_ALGO_EDGE )
			{
				
				pf0 = m_hlPA.GetAvgCrossPoint() ;
				//pf0 = m_hlPA.GetCrossPoint() ;


				if ( nRes == 0 ) // 못찾았을 시 ;
				{
					if ( ma->m_stParam.bUseBefore ) // 이전데이터 사용시 ;
					{
						if ( ma->m_stParam.nBeforeDataCount >= m_BeforCountCount) // 지정 갯수 > 이전데이터 갯수
						{
							if ( m_BeforCountCount >= MAXINT - N01 ) m_BeforCountCount = 0  ;

							m_BeforCountCount++ ;
						}
						else
						{
							pf0 = Point2f(0,0) ;
						}
					}
					else
					{
						pf0 = Point2f(0,0) ;
					}
				}
				else
					m_BeforCountCount = 0  ;


				if ( ma->m_nLorR == 0 )
				{
					pf0.x = pf0.x + ma->m_stParam.nOFFSET_XL ;
					pf0.y = pf0.y + ma->m_stParam.nOFFSET_YL ;

				}
				else
				{
					pf0.x = pf0.x + ma->m_stParam.nOFFSET_XR ;
					pf0.y = pf0.y + ma->m_stParam.nOFFSET_YR ;


				}
		

			}
			else if ( ma->m_stParam.nCutAlgorizm == CUT_ALGO__FOG )
			{

				
				Point2f pfz = m_hlPA.GetAvgCrossPoint() ;
				pf1.x = pf3.x = pf6.x = m_src.cols - 1.0;

				pf0.y = m_hlPA.Get1stLineY(pf0.x);
				pf1.y = m_hlPA.Get1stLineY(pf1.x);

				//pfr.y =  ;
				float xA, yA, xB, yB, xC, yC; 
				xA = pf0.x ;
				yA = pf0.y ;

				xB = pf1.x ;
				yB = pf1.y ;

				xC = p0.x ;
				yC = p0.y ;

				pfr.x = p0.x ;
				pfr.y =  (((xB- xC) * (yA - yB )) / (xB - xA)) + yB ;

				if ( nRes != 0 ) pfr.y = pfz.y;

				if ( ma->m_nLorR == 0 )
				{
					pf0.x = pfr.x + ma->m_stParam.nOFFSET_XL ;
					pf0.y = pfr.y + ma->m_stParam.nOFFSET_YL ;

				}
				else
				{
					pf0.x = pfr.x + ma->m_stParam.nOFFSET_XR ;
					pf0.y = pfr.y + ma->m_stParam.nOFFSET_YR ;
				}

				//pf0 = pfr ;	
			}
			else if ( ma->m_stParam.nCutAlgorizm == CUT_ALGO_ALIN ) 
			{	
								
				if ( ma->m_nLorR == 0 )
				{
					pf0.x = p0.x + ma->m_stParam.nOFFSET_XL ;
					pf0.y = p0.y + ma->m_stParam.nOFFSET_YL ;

				}
				else
				{
					pf0.x = p0.x + ma->m_stParam.nOFFSET_XR ;
					pf0.y = p0.y + ma->m_stParam.nOFFSET_YR ;

				}
	
			}
			else if ( ma->m_stParam.nCutAlgorizm == CUT_ALGO_COMB)
			{
				if ( ma->m_bFinishMakeOffset )
				{

				}
				else
				{
					nOffsetCount ++ ;
					Point2f pfz = m_hlPA.GetAvgCrossPoint() ;

					if ( m_hlPA.m_max_org.max_value > 1500 && nOffsetCount > 5 )
					{
						int nOffsetX = pfz.x - p0.x ;
						if ( abs(nOffsetX) < 100 )
							ma->MakeOffset(nOffsetX, 0) ;
						else
							ma->MakeOffset(50, 0) ;
						CString strMsg ;

						strMsg.Format("%d", nOffsetX) ;
						//AfxMessageBox(strMsg) ;

						ma->m_bFinishMakeOffset = TRUE ;
						nOffsetCount = 0  ;
					}
				}

				Point2f pfz = m_hlPA.GetAvgCrossPoint() ;
				pf1.x = pf3.x = pf6.x = m_src.cols - 1.0;

				pf0.y = m_hlPA.Get1stLineY(pf0.x);
				pf1.y = m_hlPA.Get1stLineY(pf1.x);

				//pfr.y =  ;
				float xA, yA, xB, yB, xC, yC; 
				xA = pf0.x ;
				yA = pf0.y ;

				xB = pf1.x ;
				yB = pf1.y ;

				xC = p0.x ;
				yC = p0.y ;

				pfr.x = p0.x ;
				pfr.y =  (((xB- xC) * (yA - yB )) / (xB - xA)) + yB ;

				if ( nRes != 0 ) pfr.y = pfz.y;


				if ( ma->m_nLorR == 0 )
				{
					pf0.x = pfr.x + ma->m_stParam.nOFFSET_XL ;
					pf0.y = pfr.y + ma->m_stParam.nOFFSET_YL ;

				}
				else
				{
					pf0.x = pfr.x + ma->m_stParam.nOFFSET_XR ;
					pf0.y = pfr.y + ma->m_stParam.nOFFSET_YR ;

				}

// 				pfr.x = pfr.x + ma->m_stParam.nXOffset ;
// 				pfr.y = pfr.y + ma->m_stParam.nYOffset ;
// 
// 				pf0 = pfr ;	

			}
		}
		
		nValue = m_hlPA.m_max_org.max_value ;
		SwitchImageMode(&m_src, m_nImageMode) ;

		//if ( pf0.x > p0.x ) continue ;

		dstColor = Mat(m_src.rows, m_src.cols, CV_8UC3) ;		
		cvtColor(m_src, dstColor, COLOR_GRAY2BGR) ;

		if ( ma->m_bLineIN )
		{
			ma->m_bCalcMode = FALSE;
			if ( ma->m_bCalcMode )
				ma->m_ImageProcess.DrawCenter1(dstColor, Scalar(255), 3) ;
			else
				ma->m_ImageProcess.DrawCenter(dstColor, Scalar(255), 3) ;
		}

		//ma->m_ImageProcess.DrawHotZone(dstColor, p0) ;


		
		
		if ( ma->m_bTargetIn )
			ma->m_ImageProcess.DrawHotZone(dstColor, p0) ;
		Mat FinalMat ;
		if ( ma->m_nCurrentView == VIEW_CAMSET)
		{
			//ma->m_ImageProcess.DrawHotZone(dstColor, p0) ;
			//ma->m_ImageProcess.DrawCutOff(dstColor, pf0) ;
			imshow((LPCTSTR)m_strWndName, dstColor) ;
			ma->DisplayCamSet(p0, nValue) ;
		}
		
		else if ( ma->m_nCurrentView == VIEW_CALC_HIGH)
		{
			//Point2d ptCM = ma->m_ImageProcess.ConvertWinPosToCM(dst, pt) ;
			
			ma->DisplayCalcValue(p0, nValue) ;

			imshow((LPCTSTR)m_strWndName, dstColor) ;

// 			if ( ma->m_pDlgInCam->m_bShow)
// 			{
// 				ma->m_pDlgInCam->SetData(p0.x, p0.y, nValue) ;
// 				imshow((LPCTSTR)m_strWndName, dstColor) ;
// 			}
		}
		else if ( ma->m_nCurrentView == VIEW_CALC_LOW)
		{
			//Point2d ptCM = ma->m_ImageProcess.ConvertWinPosToCM(dst, pt) ;
			
			if ( ma->m_bTargetIn )
					ma->m_ImageProcess.DrawCutOff(dstColor, pf0) ;

			ma->DisplayCalcValueLow(pf0, nValue) ;

			imshow((LPCTSTR)m_strWndName, dstColor) ;

// 			if ( ma->m_pDlgInCam->m_bShow)
// 			{
// 				ma->m_pDlgInCam->SetData(p0.x, p0.y, nValue) ;
// 				imshow((LPCTSTR)m_strWndName, dstColor) ;
// 			}
		}

		else
		{
			//ma->m_ImageProcess.DrawRect(dstColor) ;

			CViewMain *pView = (CViewMain *)ma->m_pFormView[VIEW_MAIN] ;
			if ( !pView) continue ;


			//rectangle(dstColor, ma->m_stParam.rtROI, Scalar(255,255,255), 2) ;
			

			if ( ma->m_nHorL_Beam == N01 )
			{

				//ma->m_ImageProcess.DrawLine(dstColor, &m_hlPA) ;

				pf0.x = ma->m_ImageProcess.SortDataF(m_fSortX, pf0.x, 5) ;
				pf0.y = ma->m_ImageProcess.SortDataF(m_fSortY, pf0.y, 5) ;

				if ( ma->m_bTargetIn )
					ma->m_ImageProcess.DrawCutOff(dstColor, pf0) ;
				
				pView->DisplayMeasureData(pf0, nValue) ;
				//pView->DisplayMeasureDataLow(pf0, nValue) ;

				if ( ma->m_bIn_DataShow )
				{
					int nXDiff = pf0.x - m_src.cols/2 ;
					int nYDiff = pf0.y - m_src.rows/2;
					ma->m_ImageProcess.ShowDiffText(dstColor, nXDiff, nYDiff) ;
				}


			}
			else
			{
				p0.x = ma->m_ImageProcess.SortData(m_nSortX, p0.x, 5, 30) ;
				p0.y = ma->m_ImageProcess.SortData(m_nSortY, p0.y, 5, 30) ;

				pView->DisplayMeasureData(p0, nValue) ;

				if ( ma->m_bIn_DataShow )
				{
					int nXDiff = p0.x - m_src.cols/2 ;
					int nYDiff = p0.y - m_src.rows/2;

					ma->m_ImageProcess.ShowDiffText(dstColor, nXDiff, nYDiff) ;
				}

			}
			
			
			imshow((LPCTSTR)m_strWndName, dstColor) ;
		}

		ma->SLEEPS(10) ;

	}
}
Point2i CCamInner::MakeOffset(Point2i p0 ,Point2f pf0 )
{
	ma->m_nCutOffLineCount++ ;

	if ( ma->m_nCutOffLineCount > 50 ) 
	{
		
		p0.x = p0.x - ma->m_nXOffset ;
		p0.y = p0.y - ma->m_nYOffset ;

		return p0 ;
	}
	else
	{
		ma->m_nXOffset = p0.x - pf0.x ;
		ma->m_nYOffset = p0.y - pf0.y ;

		return pf0 ;

	}
	
}
void CCamInner::SwitchImageMode(Mat *pImageSrc, int nMode)
{
	
	switch(nMode)
	{
	case 0: // 기본;
		return ;	
	case 1: // 등고선;
		myThreshold2(pImageSrc, 0) ;
		break;
	case 2: // Black & White
		myThreshold(pImageSrc, 50) ;
		break;
	case 3:
		AllAt(pImageSrc, 0) ;
		break;
	default:
		return ;
	}

	
}


void CCamInner::myThreshold(Mat *psrc, int th)
{
// 	Mat dst ;
// 	CV_Assert(!src.empty());
// 
// 	if (dst.empty() ||
// 		(src.rows != dst.rows || src.cols != dst.cols || dst.type() != CV_8U))
// 		dst = Mat::zeros(src.rows, src.cols, CV_8U);

	for (int j = 0; j < psrc->rows; j++) {
		for (int i = 0; i < psrc->cols; i++) {
			if (psrc->at<uchar>(j, i) <= th)
				psrc->at<uchar>(j, i) = 0;
			else
				psrc->at<uchar>(j, i) = 255;
		}
	}

	//return dst ;

}


void CCamInner::AllAt(Mat* psrc, uchar ucValue)
{
	for (int j = 0; j < psrc->rows; j++) 
	{
		for (int i = 0; i < psrc->cols; i++) 
		{
			psrc->at<uchar>(j, i) = ucValue;
		}
	}
}
void CCamInner::myThreshold2(Mat* psrc, int nCount)
{
// 	Mat dst;
// 	CV_Assert(!src.empty());
// 
// 	if (dst.empty() ||
// 		(src.rows != dst.rows || src.cols != dst.cols || dst.type() != CV_8U))
// 		dst = Mat::zeros(src.rows, src.cols, CV_8U);



	for (int j = 0; j < psrc->rows; j++) 
	{
		for (int i = 0; i < psrc->cols; i++) 
		{
			if (psrc->at<uchar>(j, i) >= 0 && psrc->at<uchar>(j, i) <= 10 )
				psrc->at<uchar>(j, i) = 00;
			else if (psrc->at<uchar>(j, i) >=11 && psrc->at<uchar>(j, i) <= 20 )
				psrc->at<uchar>(j, i) = 00;
			else if (psrc->at<uchar>(j, i) >=21 && psrc->at<uchar>(j, i) <= 30 )
				psrc->at<uchar>(j, i) = 00;
			else if (psrc->at<uchar>(j, i) >=31 && psrc->at<uchar>(j, i) <= 40 )
				psrc->at<uchar>(j, i) = 0;
			else if (psrc->at<uchar>(j, i) >=41 && psrc->at<uchar>(j, i) <= 50 )
				psrc->at<uchar>(j, i) = 0;
			else if (psrc->at<uchar>(j, i) >=51 && psrc->at<uchar>(j, i) <= 60 )
				psrc->at<uchar>(j, i) = 255;
			else if (psrc->at<uchar>(j, i) >=61 && psrc->at<uchar>(j, i) <= 70 )
				psrc->at<uchar>(j, i) = 0;
			else if (psrc->at<uchar>(j, i) >=71 && psrc->at<uchar>(j, i) <= 80 )
				psrc->at<uchar>(j, i) = 255;
			else if (psrc->at<uchar>(j, i) >=81 && psrc->at<uchar>(j, i) <= 90 )
				psrc->at<uchar>(j, i) = 0;
			else if (psrc->at<uchar>(j, i) >=91 && psrc->at<uchar>(j, i) <= 100 )
				psrc->at<uchar>(j, i) = 255;
			else if (psrc->at<uchar>(j, i) >=101 && psrc->at<uchar>(j, i) <= 110 )
				psrc->at<uchar>(j, i) = 0;
			else if (psrc->at<uchar>(j, i) >=111 && psrc->at<uchar>(j, i) <= 120 )
				psrc->at<uchar>(j, i) = 255;
			else if (psrc->at<uchar>(j, i) >=121 && psrc->at<uchar>(j, i) <= 130 )
				psrc->at<uchar>(j, i) = 0;
			else if (psrc->at<uchar>(j, i) >=131 && psrc->at<uchar>(j, i) <= 140 )
				psrc->at<uchar>(j, i) = 255;
			else if (psrc->at<uchar>(j, i) >=141 && psrc->at<uchar>(j, i) <= 150 )
				psrc->at<uchar>(j, i) = 0;
			else if (psrc->at<uchar>(j, i) >=151 && psrc->at<uchar>(j, i) <= 160 )
				psrc->at<uchar>(j, i) = 255;
			else if (psrc->at<uchar>(j, i) >=161 && psrc->at<uchar>(j, i) <= 170 )
				psrc->at<uchar>(j, i) = 0;
			else if (psrc->at<uchar>(j, i) >=171 && psrc->at<uchar>(j, i) <= 180 )
				psrc->at<uchar>(j, i) = 255;
			else if (psrc->at<uchar>(j, i) >=181 && psrc->at<uchar>(j, i) <= 190 )
				psrc->at<uchar>(j, i) = 0;
			else
				psrc->at<uchar>(j, i) = 255;
		}
	}

}



UINT CCamInner::ThreadCamRead_IN(LPVOID _mothod)                                       
{
	CCamInner *pThis = (CCamInner*)_mothod;
	if ( !pThis ) return 0;
	pThis->ThreadFunc() ;
	return 0 ;
}
