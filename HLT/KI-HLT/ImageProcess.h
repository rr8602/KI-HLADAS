#pragma once
#include "opencv2/opencv.hpp"
using namespace cv;
#include "CHeadlampPA.h"
class CImageProcess
{
public:
	CImageProcess(void);
	~CImageProcess(void);

	void DrawMat(HDC hDC, cv::Mat& img);
	void DrawMat(HDC hDC, cv::Mat& img, int x, int y, int dw, int dh);

	void Zoom(cv::Mat image1, cv::Mat &image2, double scale) ;
	void ZoomOutcam(cv::Mat image1, cv::Mat &Image2, double scale) ;
	void DisplayImage(CWnd *pWnd, cv::Mat targetMat) ;
	void SetWindowMat(CString strWinName, CWnd *pWnd) ;
	int  nSumValue(cv::Mat inImage, int nCol , int nRow ) ;
	void CropImage(Mat src, Mat &dst, int nWidth, int nHeight) ; // 원본 크기에서 중심 기준으로 Width, Height 만큼 자른다. ;
	void GetHotPoint(Mat src, Point &pt, int &nValue) ;
	void GetHotPoint2(Mat src, Point &pt, int &nValue);
	void DrawCM(Mat &dst);
	void DrawDegree(Mat &dst) ;
	void DrawHotZone(Mat &dst, Point pt) ;
	void DrawCenter(Mat &dst, Scalar sCal, int nWidth) ;
	void CImageProcess::DrawCenter1(Mat &dst, Scalar sCal, int nWidth) ;
	void DrawRect(Mat &dst) ;
	//Point2f ConvertWinPosToCM(Mat dst, Point pt) ;
	void GetHotPointTh(Mat inImage, Point &pt) ;
	void myThreshold(const Mat& src, Mat& dst, int th) ;
	void DrawCenterImage(Mat &dst, Scalar sCal, int nWidth);
	void ShowDiffText(Mat &dst, int nX, int nY);
	Rect GetROI(Mat src) ;
	Rect GetROI2(Mat src) ;
	
	void GetHotPoint3(Mat src, Point &pt, int &nValue) ;
	Rect m_ROI ;

	int AverageData(std::vector<int> &vecData, int nData, int nCount, int th) ;
	int SortData(std::vector<int> &vecData, int nData, int nCount, int th) ;

	std::vector<int> m_nVecX ;
	std::vector<int> m_nVecY ;
	std::vector<int> m_nVecCD ;

	std::vector<int> m_nSortX ;
	std::vector<int> m_nSortY ;
	std::vector<int> m_nSortCD ;
	
	std::vector<float> m_fVecX ;
	std::vector<float> m_fVecY ;

	std::vector<float> m_fSortX ;
	std::vector<float> m_fSortY ;


	Mat  CutImage(Mat src, int nCols, int nRows) ;
	void DrawCutOff(Mat& src, Point2f pf0) ;
	void DrawCrossLine(Mat& src, CHeadlampPA* pHlpa) ;
	void DrawEdeg(Mat& src, CHeadlampPA* pHlpa) ;
	float AverageDataF(std::vector<float> &vecData, int nData, int nCount) ;
	float SortDataF(std::vector<float> &vecData, float fData, int nCount) ;
	void DrawLine(Mat& src, CHeadlampPA *phlPA) ;

	double getAngle(Point p1, Point p2, Point p3) ;
	double getAngleF(Point2f p1, Point2f p2, Point2f p3) ;

	Rect CImageProcess::MakeStdRect(Mat dst) ;



};

