#include "StdAfx.h"
#include "ImageProcess.h"



#ifdef _DEBUG
#pragma comment(lib, "opencv_highgui340d.lib")//살림
#pragma comment(lib, "opencv_imgcodecs340d.lib")//살림
#pragma comment(lib, "opencv_core340d.lib")//살림
#pragma comment(lib, "opencv_video340d.lib")
#pragma comment(lib, "opencv_videoio340d.lib")
#pragma comment(lib, "opencv_videostab340d.lib")
#pragma comment(lib, "opencv_calib3d340d.lib")
#pragma comment(lib, "opencv_dnn340d.lib")
#pragma comment(lib, "opencv_features2d340d.lib")
#pragma comment(lib, "opencv_flann340d.lib")
#pragma comment(lib, "opencv_imgproc340d.lib")
#pragma comment(lib, "opencv_ml340d.lib")
#pragma comment(lib, "opencv_objdetect340d.lib")
#pragma comment(lib, "opencv_photo340d.lib")
#pragma comment(lib, "opencv_shape340d.lib")
#pragma comment(lib, "opencv_stitching340d.lib")
#pragma comment(lib, "opencv_superres340d.lib")

#else
#pragma comment(lib, "opencv_highgui340.lib")
#pragma comment(lib, "opencv_core340.lib")
#pragma comment(lib, "opencv_imgcodecs340.lib")
#pragma comment(lib, "opencv_calib3d340.lib")
#pragma comment(lib, "opencv_dnn340.lib")
#pragma comment(lib, "opencv_features2d340.lib")
#pragma comment(lib, "opencv_flann340.lib")
#pragma comment(lib, "opencv_imgproc340.lib")
#pragma comment(lib, "opencv_ml340.lib")
#pragma comment(lib, "opencv_objdetect340.lib")
#pragma comment(lib, "opencv_photo340.lib")
#pragma comment(lib, "opencv_shape340.lib")
#pragma comment(lib, "opencv_stitching340.lib")
#pragma comment(lib, "opencv_superres340.lib")
#pragma comment(lib, "opencv_video340.lib")
#pragma comment(lib, "opencv_videoio340.lib")
#pragma comment(lib, "opencv_videostab340.lib")
#endif

#define MASKCOUNT		15
#pragma warning (disable:4244)


using namespace std;
using namespace cv;

CImageProcess::CImageProcess(void)
{
}


CImageProcess::~CImageProcess(void)
{
}



string intToString(int n)
{
	stringstream s;s << n;return s.str() ;
}


void CImageProcess::DrawMat(HDC hDC, cv::Mat& img)
{
	CV_Assert(!img.empty() && hDC != NULL);
	int ws = (img.cols + 3) & ~3;
	DrawMat(hDC, img, 0, 0, ws, img.rows);
}

// 디스플레이 함수
void CImageProcess::DisplayImage(CWnd *pWnd_ImageTraget, Mat targetMat)
{
	IplImage* targetIplImage = new IplImage(targetMat);
	if(targetIplImage!=nullptr)
	{
		CClientDC dcImageTraget(pWnd_ImageTraget);
		RECT rcImageTraget;
		pWnd_ImageTraget->GetClientRect(&rcImageTraget);

		BITMAPINFO bitmapInfo;
		memset(&bitmapInfo, 0, sizeof(bitmapInfo));
		bitmapInfo.bmiHeader.biSize = sizeof(BITMAPINFOHEADER);
		bitmapInfo.bmiHeader.biPlanes = 1;
		bitmapInfo.bmiHeader.biCompression = BI_RGB;
		bitmapInfo.bmiHeader.biWidth = targetIplImage->width;
		bitmapInfo.bmiHeader.biHeight = -targetIplImage->height;

		IplImage *tempImage = nullptr;

		if (targetIplImage->nChannels == 1)
		{
			tempImage = cvCreateImage(cvSize(targetIplImage->width, targetIplImage->height), IPL_DEPTH_8U, 3);
			cvCvtColor(targetIplImage, tempImage, CV_GRAY2BGR);
		}
		else if (targetIplImage->nChannels == 3)
		{
			tempImage = cvCloneImage(targetIplImage);
		}

		bitmapInfo.bmiHeader.biBitCount = tempImage->depth * tempImage->nChannels;

		dcImageTraget.SetStretchBltMode(COLORONCOLOR);
		::StretchDIBits(dcImageTraget.GetSafeHdc(), rcImageTraget.left, rcImageTraget.top, rcImageTraget.right, rcImageTraget.bottom,	
			0, 0, tempImage->width, tempImage->height, tempImage->imageData, &bitmapInfo, DIB_RGB_COLORS, SRCCOPY);

		cvReleaseImage(&tempImage);
	}
}



void CImageProcess::DrawMat(HDC hDC, cv::Mat& img, int x, int y, int dw, int dh)
{
	CV_Assert(!img.empty() && hDC != NULL);

	int bpp = (int)(8 * img.elemSize());
	CV_Assert((bpp == 8 || bpp == 24 || bpp == 32));

	int padding = 0;
	if (bpp < 32) padding = 4 - (img.cols % 4);
	if (padding == 4) padding = 0;

	if (padding > 0 || img.isContinuous() == false) {
		cv::copyMakeBorder(img, img, 0, 0, 0, padding, cv::BORDER_CONSTANT, 0);
	}

	uchar buffer[sizeof(BITMAPINFO) + 255 * sizeof(RGBQUAD)];
	BITMAPINFO* binfo = (BITMAPINFO*)buffer;

	BITMAPINFOHEADER* bmih = &(binfo->bmiHeader);
	memset(bmih, 0, sizeof(*bmih));
	bmih->biSize = sizeof(BITMAPINFOHEADER);
	bmih->biWidth = img.cols;
	bmih->biHeight = -abs(img.rows);
	bmih->biPlanes = 1;
	bmih->biBitCount = (unsigned short)bpp;
	bmih->biCompression = BI_RGB;

	if (img.channels() == 1) {
		RGBQUAD* palette = binfo->bmiColors;
		for (int i = 0; i < 256; i++) {
			palette[i].rgbBlue = palette[i].rgbGreen = palette[i].rgbRed = (uchar)i;
			palette[i].rgbReserved = 0;
		}
	}

	if (img.cols == dw && img.rows == dh) {
		::SetDIBitsToDevice(hDC,	// hdc
			x,				// DestX
			y,				// DestY
			img.cols,		// nSrcWidth
			img.rows,		// nSrcHeight
			0,				// SrcX
			0,				// SrcY
			0,				// nStartScan
			img.rows,		// nNumScans
			img.data,		// lpBits
			binfo,			// lpBitsInfo
			DIB_RGB_COLORS);	// wUsage
	}
	else {
		SetStretchBltMode(hDC, COLORONCOLOR);
		::StretchDIBits(hDC,
			x, y, dw, dh,
			0, 0, img.cols, img.rows,
			img.data, binfo, DIB_RGB_COLORS, SRCCOPY);
	}
}





void CImageProcess::DrawCenter(Mat &dst, Scalar sCal, int nWidth)
{
	line(dst, Point(0 , ma->m_stCalibration.nHIGH_ZERO_Y), Point(dst.cols, ma->m_stCalibration.nHIGH_ZERO_Y), sCal, nWidth) ;
	line(dst, Point(ma->m_stCalibration.nHIGH_ZERO_X, 0 ), Point(ma->m_stCalibration.nHIGH_ZERO_X, dst.rows), sCal, nWidth) ;
}

void CImageProcess::DrawCenter1(Mat &dst, Scalar sCal, int nWidth)
{
	line(dst, Point(0 , dst.rows/2), Point(dst.cols, dst.rows/2), sCal, nWidth) ; //가로
	line(dst, Point(dst.cols/2, 0 ), Point(dst.cols/2, dst.rows), sCal, nWidth) ;
}


void CImageProcess::DrawCenterImage(Mat &dst, Scalar sCal, int nWidth)
{
	int nMarjin = 40;
	line(dst, Point(0+nMarjin , dst.rows/2), Point(dst.cols - nMarjin, dst.rows/2), sCal, nWidth) ;
	line(dst, Point(dst.cols/2, 0 + nMarjin ), Point(dst.cols/2, dst.rows - nMarjin), sCal, nWidth) ;
}

void CImageProcess::DrawRect(Mat &dst)
{
	if ( ma->m_stConfig.strDisplayType == "0")
	{
		DrawDegree(dst) ;
	}
	else
	{
		DrawCM(dst) ;
	}
}


Rect CImageProcess::MakeStdRect(Mat dst)
{
	double dL, dWidth ;
	double dU, dHeight ;


	CString strLog ;

	//strLog.Format("1 = %.1f , %.1f", dPixelX, dPixelY) ;
	//ma->m_LogClient.LogInfo(strLog) ;



	if ( ma->m_nHorL_Beam == 0 )
	{
		if (ma->m_nLorR == 0 )
		{
			dL =  atof(ma->m_stSTDData.H_AN_L_L) ;
			dU =  atof(ma->m_stSTDData.H_AN_L_U) ;  ;
			dWidth =  atof(ma->m_stSTDData.H_AN_L_R) ;
			dHeight =   atof(ma->m_stSTDData.H_AN_L_D) ;

			//strLog.Format("2 = %.1f , %.1f, %.1f , %.1f", dL, dU, dWidth, dHeight) ;
			//ma->m_LogClient.LogInfo(strLog) ;
		}
		else
		{
			dL = atof(ma->m_stSTDData.H_AN_R_L )  ;
			dU = atof(ma->m_stSTDData.H_AN_R_U ) ;
			dWidth =   atof(ma->m_stSTDData.H_AN_R_R );
			dHeight =  atof(ma->m_stSTDData.H_AN_R_D );

			//strLog.Format("3 = %.1f , %.1f, %.1f , %.1f", dL, dU, dWidth, dHeight) ;
			//ma->m_LogClient.LogInfo(strLog) ;
		}
	}
	else
	{
		if (ma->m_nLorR == 0 )
		{
			dL =  atof(ma->m_stSTDData.S_AN_L_L) ;
			dU =  atof(ma->m_stSTDData.S_AN_L_U) ;  ;
			dWidth =  atof(ma->m_stSTDData.S_AN_L_R) ;
			dHeight =  atof(ma->m_stSTDData.S_AN_L_D) ;
		}
		else
		{
			dL = atof(ma->m_stSTDData.S_AN_R_L )  ;
			dU = atof(ma->m_stSTDData.S_AN_R_U ) ;
			dWidth =   atof(ma->m_stSTDData.S_AN_R_R );
			dHeight =  atof(ma->m_stSTDData.S_AN_R_D );
		}

	}



	double dPixelX_L = ma->GetPixcelToCMX_L()  ;
	double dPixelY_U = ma->GetPixcelToCMY_U()  ;
	double dPixelX_R = ma->GetPixcelToCMX_R()  ;
	double dPixelY_D = ma->GetPixcelToCMY_D()  ;


	//nXDiff = abs(ma->m_stCalibration.nHIGH_ZERO_X - ma->m_stCalibration.nHIGH_ANGLE_L1_X) ;
	//fPixPerCm =  nXDiff /DEGTOCM  ;
	//nX = ma->m_stCalibration.nHIGH_ZERO_X - fPixPerCm * 10 ;
	//nY = ma->m_stCalibration.nHIGH_ZERO_Y ;

	Rect stdRt ;

	stdRt.x =  (int)((ma->m_stCalibration.nHIGH_ZERO_X  - (dL*dPixelX_L)));
	stdRt.y =  (int)((ma->m_stCalibration.nHIGH_ZERO_Y  - (dU*dPixelY_U)));


	int nRight, nBottom ;
	nRight =  (int)((ma->m_stCalibration.nHIGH_ZERO_X  + (dWidth*dPixelX_R)));
	nBottom =  (int)((ma->m_stCalibration.nHIGH_ZERO_Y  + (dHeight*dPixelY_D)));


	stdRt.width  = nRight - stdRt.x;
	stdRt.height = nBottom - stdRt.y;


	//strLog.Format("4 = %d , %d, %d, %d", stdRt.y, stdRt.x, stdRt.width, stdRt.height) ;
	//ma->m_LogClient.LogInfo(strLog) ;


	return stdRt ;


}


// 기준치를 그려주는 함수;
void CImageProcess::DrawCM(Mat &dst)
{

	int nXDiff ;
	int nX ;
	int nY ;
	int nLength = 5 ;
	float fFontSize = 0.3f ;
	float fPixPerCm ;
	int nFontFace =FONT_HERSHEY_DUPLEX ;
	int nYMar = 10 ;
	int nXMar = 8 ;

	//////////////////////////////////////////////////////////////////////////
	// 좌
	////////////////////////////////////////////////////////////////////

	nXDiff = abs(ma->m_stCalibration.nHIGH_ZERO_X - ma->m_stCalibration.nHIGH_ANGLE_L1_X) ;
	fPixPerCm =  nXDiff /DEGTOCM  ;

	nX = ma->m_stCalibration.nHIGH_ZERO_X - fPixPerCm * 10 ;
	nY = ma->m_stCalibration.nHIGH_ZERO_Y ;
	line(dst, Point(nX  , ma->m_stCalibration.nHIGH_ZERO_Y - nLength), Point(nX , ma->m_stCalibration.nHIGH_ZERO_Y + nLength), Scalar(255,255,255), 1) ;
	putText(dst, "10", Point(nX , nY + nYMar),nFontFace, fFontSize, Scalar(255,255,255)) ; 


	nX =  ma->m_stCalibration.nHIGH_ZERO_X -fPixPerCm * 20 ;
	line(dst, Point(nX  , ma->m_stCalibration.nHIGH_ZERO_Y - nLength), Point(nX , ma->m_stCalibration.nHIGH_ZERO_Y + nLength), Scalar(255,255,255), 1) ;
	putText(dst, "20", Point(nX , nY + nYMar),nFontFace, fFontSize, Scalar(255,255,255)) ; 

	nX =  ma->m_stCalibration.nHIGH_ZERO_X - fPixPerCm * 30 ;
	line(dst, Point(nX  , ma->m_stCalibration.nHIGH_ZERO_Y - nLength), Point(nX , ma->m_stCalibration.nHIGH_ZERO_Y + nLength), Scalar(255,255,255), 1) ;
	putText(dst, "30", Point(nX , nY + nYMar),nFontFace, fFontSize, Scalar(255,255,255)) ; 

	//////////////////////////////////////////////////////////////////////////
	// 우
	////////////////////////////////////////////////////////////////////

	nXDiff = abs(ma->m_stCalibration.nHIGH_ZERO_X - ma->m_stCalibration.nHIGH_ANGLE_R1_X) ;
	fPixPerCm =  nXDiff /DEGTOCM  ;

	nX = ma->m_stCalibration.nHIGH_ZERO_X + fPixPerCm * 10 ;
	nY = ma->m_stCalibration.nHIGH_ZERO_Y ;
	line(dst, Point(nX, ma->m_stCalibration.nHIGH_ZERO_Y - nLength), Point(nX , ma->m_stCalibration.nHIGH_ZERO_Y + nLength), Scalar(255,255,255), 1) ;
	putText(dst, "10", Point(nX , nY + nYMar),nFontFace, fFontSize, Scalar(255,255,255)) ; 

	nX = ma->m_stCalibration.nHIGH_ZERO_X + fPixPerCm * 20 ;
	nY = ma->m_stCalibration.nHIGH_ZERO_Y ;
	line(dst, Point(nX, ma->m_stCalibration.nHIGH_ZERO_Y - nLength), Point(nX , ma->m_stCalibration.nHIGH_ZERO_Y + nLength), Scalar(255,255,255), 1) ;
	putText(dst, "20", Point(nX , nY + nYMar),nFontFace, fFontSize, Scalar(255,255,255)) ; 

	nX = ma->m_stCalibration.nHIGH_ZERO_X + fPixPerCm * 30 ;
	nY = ma->m_stCalibration.nHIGH_ZERO_Y ;
	line(dst, Point(nX, ma->m_stCalibration.nHIGH_ZERO_Y - nLength), Point(nX , ma->m_stCalibration.nHIGH_ZERO_Y + nLength), Scalar(255,255,255), 1) ;
	putText(dst, "30", Point(nX , nY + nYMar),nFontFace, fFontSize, Scalar(255,255,255)) ; 


	//////////////////////////////////////////////////////////////////////////
	// 상
	////////////////////////////////////////////////////////////////////

	nXDiff = abs(ma->m_stCalibration.nHIGH_ZERO_Y - ma->m_stCalibration.nHIGH_ANGLE_U1_Y) ;
	fPixPerCm =  nXDiff /DEGTOCM  ;

	nX = ma->m_stCalibration.nHIGH_ZERO_X  ;
	nY = ma->m_stCalibration.nHIGH_ZERO_Y - fPixPerCm * 10;
	line(dst, Point(ma->m_stCalibration.nHIGH_ZERO_X - nLength, nY), Point(ma->m_stCalibration.nHIGH_ZERO_X + nLength , nY), Scalar(255,255,255), 1) ;
	putText(dst, "10", Point(nX + nXMar , nY ),nFontFace, fFontSize, Scalar(255,255,255)) ; 

	nX = ma->m_stCalibration.nHIGH_ZERO_X  ;
	nY = ma->m_stCalibration.nHIGH_ZERO_Y - fPixPerCm * 20;
	line(dst, Point(ma->m_stCalibration.nHIGH_ZERO_X - nLength, nY), Point(ma->m_stCalibration.nHIGH_ZERO_X + nLength , nY), Scalar(255,255,255), 1) ;
	putText(dst, "20", Point(nX + nXMar , nY ),nFontFace, fFontSize, Scalar(255,255,255)) ; 

	nX = ma->m_stCalibration.nHIGH_ZERO_X  ;
	nY = ma->m_stCalibration.nHIGH_ZERO_Y - fPixPerCm * 30;
	line(dst, Point(ma->m_stCalibration.nHIGH_ZERO_X - nLength, nY), Point(ma->m_stCalibration.nHIGH_ZERO_X + nLength , nY), Scalar(255,255,255), 1) ;
	putText(dst, "30", Point(nX  + nXMar, nY ),nFontFace, fFontSize, Scalar(255,255,255)) ; 



	/////
	//하
	////

	nXDiff = abs(ma->m_stCalibration.nHIGH_ZERO_Y - ma->m_stCalibration.nHIGH_ANGLE_D1_Y) ;
	fPixPerCm =  nXDiff /DEGTOCM  ;

	nX = ma->m_stCalibration.nHIGH_ZERO_X  ;
	nY = ma->m_stCalibration.nHIGH_ZERO_Y + fPixPerCm * 10;
	line(dst, Point(ma->m_stCalibration.nHIGH_ZERO_X - nLength, nY), Point(ma->m_stCalibration.nHIGH_ZERO_X + nLength , nY), Scalar(255,255,255), 1) ;
	putText(dst, "10", Point(nX + nXMar , nY ),nFontFace, fFontSize, Scalar(255,255,255)) ; 

	nX = ma->m_stCalibration.nHIGH_ZERO_X  ;
	nY = ma->m_stCalibration.nHIGH_ZERO_Y + fPixPerCm * 20;
	line(dst, Point(ma->m_stCalibration.nHIGH_ZERO_X - nLength, nY), Point(ma->m_stCalibration.nHIGH_ZERO_X + nLength , nY), Scalar(255,255,255), 1) ;
	putText(dst, "20", Point(nX + nXMar , nY ),nFontFace, fFontSize, Scalar(255,255,255)) ; 

	nX = ma->m_stCalibration.nHIGH_ZERO_X  ;
	nY = ma->m_stCalibration.nHIGH_ZERO_Y + fPixPerCm * 30;
	line(dst, Point(ma->m_stCalibration.nHIGH_ZERO_X - nLength, nY), Point(ma->m_stCalibration.nHIGH_ZERO_X + nLength , nY), Scalar(255,255,255), 1) ;
	putText(dst, "30", Point(nX  + nXMar, nY ),nFontFace, fFontSize, Scalar(255,255,255)) ; 



	Rect stdRt  = MakeStdRect(dst) ;
	CRect rt ;
	rectangle(dst, stdRt, Scalar(0,0,255), 2) ;

	return ;

}

void CImageProcess::DrawDegree(Mat &dst)
{
	int nX ;
	int nY ;
	int nLength = 5 ;
	float fFontSize = 0.5 ;
	int nFontFace  = FONT_HERSHEY_DUPLEX ;
	int nYMar = 15 ;


	//////////////////////////////////////////////////////////////////////////
	// 좌
	////////////////////////////////////////////////////////////////////

	nX = ma->m_stCalibration.nHIGH_ANGLE_L1_X ;
	nY = ma->m_stCalibration.nHIGH_ZERO_Y ;
	line(dst, Point(nX  , ma->m_stCalibration.nHIGH_ZERO_Y - nLength), Point(nX , ma->m_stCalibration.nHIGH_ZERO_Y + nLength), Scalar(255,255,255), 1) ;
	putText(dst, "1", Point(nX , nY + nYMar),nFontFace, fFontSize, Scalar(255,255,255)) ; 


	nX = ma->m_stCalibration.nHIGH_ANGLE_L2_X ;
	nY = ma->m_stCalibration.nHIGH_ZERO_Y ;
	line(dst, Point(nX  , ma->m_stCalibration.nHIGH_ZERO_Y - nLength), Point(nX , ma->m_stCalibration.nHIGH_ZERO_Y + nLength), Scalar(255,255,255), 1) ;
	putText(dst, "2", Point(nX , nY + nYMar),nFontFace, fFontSize, Scalar(255,255,255)) ; 

	nX = ma->m_stCalibration.nHIGH_ANGLE_L2_X  - ( ma->m_stCalibration.nHIGH_ANGLE_L1_X - ma->m_stCalibration.nHIGH_ANGLE_L2_X);
	nY = ma->m_stCalibration.nHIGH_ZERO_Y ;
	line(dst, Point(nX  , ma->m_stCalibration.nHIGH_ZERO_Y - nLength), Point(nX , ma->m_stCalibration.nHIGH_ZERO_Y + nLength), Scalar(255,255,255), 1) ;
	putText(dst, "3", Point(nX , nY + nYMar),nFontFace, fFontSize, Scalar(255,255,255)) ; 


	//////////////////////////////////////////////////////////////////////////
	// 우
	////////////////////////////////////////////////////////////////////
	nX = ma->m_stCalibration.nHIGH_ANGLE_R1_X ;
	nY = ma->m_stCalibration.nHIGH_ZERO_Y ;
	line(dst, Point(nX  , ma->m_stCalibration.nHIGH_ZERO_Y - nLength), Point(nX , ma->m_stCalibration.nHIGH_ZERO_Y + nLength), Scalar(255,255,255), 1) ;
	putText(dst, "1", Point(nX , nY + nYMar),nFontFace, fFontSize, Scalar(255,255,255)) ; 


	nX = ma->m_stCalibration.nHIGH_ANGLE_R2_X ;
	nY = ma->m_stCalibration.nHIGH_ZERO_Y ;
	line(dst, Point(nX  , ma->m_stCalibration.nHIGH_ZERO_Y - nLength), Point(nX , ma->m_stCalibration.nHIGH_ZERO_Y + nLength), Scalar(255,255,255), 1) ;
	putText(dst, "2", Point(nX , nY + nYMar),nFontFace, fFontSize, Scalar(255,255,255)) ; 
	// 
	nX = ma->m_stCalibration.nHIGH_ANGLE_R2_X  - ( ma->m_stCalibration.nHIGH_ANGLE_R1_X - ma->m_stCalibration.nHIGH_ANGLE_R2_X);
	nY = ma->m_stCalibration.nHIGH_ZERO_Y ;
	line(dst, Point(nX  , ma->m_stCalibration.nHIGH_ZERO_Y - nLength), Point(nX , ma->m_stCalibration.nHIGH_ZERO_Y + nLength), Scalar(255,255,255), 1) ;
	putText(dst, "3", Point(nX , nY + nYMar),nFontFace, fFontSize, Scalar(255,255,255)) ; 


	//////////////////////////////////////////////////////////////////////////
	// 상
	////////////////////////////////////////////////////////////////////

	nX = ma->m_stCalibration.nHIGH_ZERO_X ;
	nY = ma->m_stCalibration.nHIGH_ANGLE_U1_Y ;
	line(dst, Point(ma->m_stCalibration.nHIGH_ZERO_X -nLength  , nY), Point(ma->m_stCalibration.nHIGH_ZERO_X +nLength , nY), Scalar(255,255,255), 1) ;
	putText(dst, "1", Point(nX + nYMar , nY ),nFontFace, fFontSize, Scalar(255,255,255)) ; 


	nX = ma->m_stCalibration.nHIGH_ZERO_X ;
	nY = ma->m_stCalibration.nHIGH_ANGLE_U2_Y  ;
	line(dst, Point(ma->m_stCalibration.nHIGH_ZERO_X -nLength  , nY), Point(ma->m_stCalibration.nHIGH_ZERO_X +nLength , nY), Scalar(255,255,255), 1) ;
	putText(dst, "2", Point(nX + nYMar , nY ),nFontFace, fFontSize, Scalar(255,255,255)) ; 


	nX = ma->m_stCalibration.nHIGH_ZERO_X ;
	nY = ma->m_stCalibration.nHIGH_ANGLE_U2_Y  -  ( ma->m_stCalibration.nHIGH_ANGLE_U1_Y - ma->m_stCalibration.nHIGH_ANGLE_U2_Y);
	line(dst, Point(ma->m_stCalibration.nHIGH_ZERO_X -nLength  , nY), Point(ma->m_stCalibration.nHIGH_ZERO_X +nLength , nY), Scalar(255,255,255), 1) ;
	putText(dst, "3", Point(nX + nYMar , nY ),nFontFace, fFontSize, Scalar(255,255,255)) ; 


	//////////////////////////////////////////////////////////////////////////
	// 상
	////////////////////////////////////////////////////////////////////

	nX = ma->m_stCalibration.nHIGH_ZERO_X ;
	nY = ma->m_stCalibration.nHIGH_ANGLE_D1_Y ;
	line(dst, Point(ma->m_stCalibration.nHIGH_ZERO_X -nLength  , nY), Point(ma->m_stCalibration.nHIGH_ZERO_X +nLength , nY), Scalar(255,255,255), 1) ;
	putText(dst, "1", Point(nX + nYMar , nY ),nFontFace, fFontSize, Scalar(255,255,255)) ; 


	nX = ma->m_stCalibration.nHIGH_ZERO_X ;
	nY = ma->m_stCalibration.nHIGH_ANGLE_D2_Y  ;
	line(dst, Point(ma->m_stCalibration.nHIGH_ZERO_X -nLength  , nY), Point(ma->m_stCalibration.nHIGH_ZERO_X +nLength , nY), Scalar(255,255,255), 1) ;
	putText(dst, "2", Point(nX + nYMar , nY ),nFontFace, fFontSize, Scalar(255,255,255)) ; 


	nX = ma->m_stCalibration.nHIGH_ZERO_X ;
	nY = ma->m_stCalibration.nHIGH_ANGLE_D2_Y  -  ( ma->m_stCalibration.nHIGH_ANGLE_D1_Y - ma->m_stCalibration.nHIGH_ANGLE_D2_Y);
	line(dst, Point(ma->m_stCalibration.nHIGH_ZERO_X -nLength  , nY), Point(ma->m_stCalibration.nHIGH_ZERO_X +nLength , nY), Scalar(255,255,255), 1) ;
	putText(dst, "3", Point(nX + nYMar , nY ),nFontFace, fFontSize, Scalar(255,255,255)) ; 



	Rect stdRt  = MakeStdRect(dst) ;
	rectangle(dst, stdRt, Scalar(0,0,255), 2) ;
	return ;
	// 
	// 	double scale = ma->m_stCamSet.dIn_Scope;
	// 	scale	 = 1 ;
	// 	
	// 	double dPixel = ma->GetPixcelToCM() *10 ;
	// 	
	// 	int nStep = (int)(17.4*dPixel * scale  );
	// 	int nYZero = dst.rows/2 - nStep * 3  ;
	// 	int nXZero = dst.cols/2 - nStep * 3 ;
	// 	int nNumText = -3 ;
	// 	for ( int ni= 0 ; ni <=6; ni++)
	// 	{
	// 		string strNum ;
	// 		int nText = abs(nNumText) ;
	// 		strNum = intToString(nText) ;
	// 		nNumText = nNumText+1 ;
	// 		if ( ni == 3 ) continue ;
	// 		int nYPos , nXPos;
	// 		nYPos = nYZero + ( ni * nStep ) ;
	// 		nXPos = nXZero + ( ni * nStep ) ;
	// 		line(dst, Point(dst.cols/2 - 10 , nYPos), Point(dst.cols/2 + 10, nYPos), Scalar(255,255,255), 1) ;
	// 		line(dst, Point(nXPos , dst.rows/2 -10), Point(nXPos, dst.rows/2 +10), Scalar(255,255,255), 1) ;
	// 		putText(dst, strNum, Point(dst.cols/2 +10 , nYPos + 20),nFontFace, 1, Scalar(255,255,255)) ; 
	// 		putText(dst, strNum, Point(nXPos , dst.rows/2 +20),nFontFace, 1, Scalar(255,255,255)) ; 
	// 	}
	// 
	// 	double dL, dWidth ;
	// 	double dU, dHeight ;
	// 	if (ma->m_nLorR == 0 )
	// 
	// 	{
	// 		dL =  atof(ma->m_stSTDData.H_AN_L_L) ;
	// 		dU =  atof(ma->m_stSTDData.H_AN_L_U) ;  ;
	// 		dWidth = dL + atof(ma->m_stSTDData.H_AN_L_R) ;
	// 		dHeight = dU +  atof(ma->m_stSTDData.H_AN_L_D) ;
	// 	}
	// 	else
	// 	{
	// 		dL = atof(ma->m_stSTDData.H_AN_R_L )  ;
	// 		dU = atof(ma->m_stSTDData.H_AN_R_U ) ;
	// 		dWidth =  dL + atof(ma->m_stSTDData.H_AN_R_R );
	// 		dHeight = dU + atof(ma->m_stSTDData.H_AN_R_D );
	// 	}


	// 	Rect stdRt ;
	// 	stdRt.y =  (int)((dst.rows/2  - (dU*dPixel * scale) ));
	// 	stdRt.x =  (int)((dst.cols/2  - (dL*dPixel * scale) ));
	// 	stdRt.width = (int)(dWidth*dPixel * scale) ;
	// 	stdRt.height = (int)(dHeight*dPixel * scale) ;

	//Rect stdRt  = MakeStdRect(dst) ;
	//stdRt
	//rectangle(dst, stdRt, Scalar(0,0,255), 2) ;
}

void CImageProcess::ZoomOutcam(cv::Mat image1, cv::Mat &Image2, double scale)
{
	// 	Mat TempImg ;
	// 	cv::resize( image1, TempImg, cv::Size( (int)(image1.cols*scale), (int)(image1.rows*scale) ), 0, 0, CV_INTER_NN ); 
	// 	
	// 	int nOffsetX = image1.cols ;
	// 	int nOffsetY = image1.rows ;
	// 	// 
	// 	// 
	// 	int nCenterY = image1.rows /2 ;
	// 	int nCenterX = image1.cols /2 ;
	// 	// 
	// 	Rect rt(nCenterX-nOffsetX/2, nCenterY-nOffsetY/2, nOffsetX, nOffsetY ) ;
	// 	Image2 = TempImg(rt) ;

	Mat TempImg ;
	cv::resize( image1, TempImg, cv::Size( (int)(image1.cols*scale), (int)(image1.rows*scale) ), 0, 0, CV_INTER_NN ); 

	int nOffsetX = 640 ;
	int nOffsetY = 480 ;
	// 
	// 
	int nCenterY = TempImg.rows /2 ;
	int nCenterX = TempImg.cols /2 ;
	// 
	Rect rt(nCenterX-nOffsetX/2, nCenterY-nOffsetY/2, nOffsetX, nOffsetY ) ;
	Image2 = TempImg(rt) ;

	return ;
}


void CImageProcess::Zoom(cv::Mat image1, cv::Mat &Image2, double scale)
	{
	Mat TempImg ;


	if ( scale == 1 ) 
	{
		Image2 = image1.clone() ;
		return ;
	}
	int nOffsetX = 800 ;
	int nOffsetY = 600 ;
	if ( scale == 2 )
	{
		nOffsetX = 800 ;
		nOffsetY = 600 ;
	}
	else if ( scale == 3)
	{
		nOffsetX = 700 ;
		nOffsetY = 500 ;
	}
	else if ( scale == 4)
	{
		nOffsetX = 600 ;
		nOffsetY = 400 ;
	}
	else if ( scale == 5)
	{
		nOffsetX = 300 ;
		nOffsetY = 250 ;
	}



	int nCenterY = image1.rows /2 ;
	int nCenterX = image1.cols /2 ;
	// 
	Rect rt(nCenterX-nOffsetX/2, nCenterY-nOffsetY/2, nOffsetX, nOffsetY ) ;
	Image2 = image1(rt) ;
	return ;
}

void CImageProcess::SetWindowMat(CString strWinName, CWnd *pWnd)
{
	if ( strWinName == "" ) return ;

	cvNamedWindow(strWinName, 0);
	HWND m_hMediaWindow = (HWND)cvGetWindowHandle(strWinName);

	// change style of the child HighGui window

	DWORD style = ::GetWindowLong(m_hMediaWindow, GWL_STYLE);
	style &= ~WS_OVERLAPPEDWINDOW;
	style |= WS_POPUP;
	::SetWindowLong(m_hMediaWindow, GWL_STYLE, style);
	// change style of the parent HighGui window

	HWND hParent = ::FindWindow(0, strWinName);
	style = ::GetWindowLong(hParent, GWL_STYLE);
	style &= ~WS_OVERLAPPEDWINDOW;
	style |= WS_POPUP;
	::SetWindowLong(hParent, GWL_STYLE, style);

#ifdef _DEBUG
	::SetWindowPos(hParent, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_SHOWWINDOW ) ;
#else
	::SetWindowPos(hParent, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_SHOWWINDOW ) ;
#endif

	if(::GetForegroundWindow() != hParent){ 
		HWND h_active_wnd = ::GetForegroundWindow(); 
		if(h_active_wnd != NULL){ 
			DWORD thread_id = GetWindowThreadProcessId(h_active_wnd, NULL); 
			DWORD current_thread_id = GetCurrentThreadId(); 
			if(current_thread_id != thread_id){ 
				if(AttachThreadInput(current_thread_id, thread_id, TRUE)){ 
					::BringWindowToTop(hParent) ; 
					AttachThreadInput(current_thread_id, thread_id, FALSE); 
				} 
			} 
		} 
	} 



}

// 
// void CImageProcess::SetWindowMat(CString strWinName, CWnd *pWnd)
// {
// 
// 	cvNamedWindow(strWinName, 0);
// 	HWND m_hMediaWindow = (HWND)cvGetWindowHandle(strWinName);
// 
// 	// change style of the child HighGui window
// 
// 	DWORD style = ::GetWindowLong(m_hMediaWindow, GWL_STYLE);
// 	style &= ~WS_OVERLAPPEDWINDOW;
// 	style |= WS_POPUP;
// 	::SetWindowLong(m_hMediaWindow, GWL_STYLE, style);
// 	// change style of the parent HighGui window
// 
// 	HWND hParent = ::FindWindow(0, strWinName);
// 	style = ::GetWindowLong(hParent, GWL_STYLE);
// 	style &= ~WS_OVERLAPPEDWINDOW;
// 	style |= WS_POPUP;
// 	::SetWindowLong(hParent, GWL_STYLE, style);
// 
// 
// 	::SetWindowPos(hParent, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_SHOWWINDOW ) ;
// 
// }

void CImageProcess::CropImage(Mat src, Mat &dst, int nWidth, int nHeight) 
{
	int nCropX = 640 ;
	int nCropY = 480 ;

	int nCenterY  = src.rows /2 ;
	int nCenterX  = src.cols /2 ;

	Rect rt(nCenterX-nCropX/2, nCenterY-nCropY/2, nCropX, nCropY ) ;
	dst = src(rt) ;

}



void CImageProcess::myThreshold(const Mat& src, Mat& dst, int th)
{
	CV_Assert(!src.empty());

	if (dst.empty() ||
		(src.rows != dst.rows || src.cols != dst.cols || dst.type() != CV_8U))
		dst = Mat::zeros(src.rows, src.cols, CV_8U);

	for (int j = 0; j < src.rows; j++) {
		for (int i = 0; i < src.cols; i++) {
			if (src.at<uchar>(j, i) <= th)
				dst.at<uchar>(j, i) = 0;
			else
				dst.at<uchar>(j, i) = 255;
		}
	}
}



void CImageProcess::GetHotPointTh(Mat inImage, Point &pt)
{
	Mat GausImage ;
	GaussianBlur(inImage, GausImage, Size(), 5.0) ;
	int nIndex = 0 ;
	int nMax = 0  ;

	for (int j = 0; j < GausImage.rows; j++) 
	{
		for (int i = 0; i < GausImage.cols; i++) 
		{
			unsigned char cData = GausImage.at<uchar>(j, i) ;

			if ( cData > nMax ) nMax = cData ;

		}
	}

	myThreshold(GausImage, GausImage, nMax - 10) ;



	Mat labels, stats, centroids;
	int num_labels = connectedComponentsWithStats(GausImage, labels, stats, centroids);

	for (int i = 0; i < num_labels; i++) 
	{
		int* pStats = stats.ptr<int>(i);

		if (pStats[CC_STAT_AREA] >(256 * 256) ||
			pStats[CC_STAT_AREA] < 100)
			continue;

		Rect rect(pStats[CC_STAT_LEFT], pStats[CC_STAT_TOP], pStats[CC_STAT_WIDTH], pStats[CC_STAT_HEIGHT]);

		pt.x = (int)centroids.at<double>(i, 0);
		pt.y = (int)centroids.at<double>(i, 1) ;

		//circle(inImage, center, 2, Scalar(0, 0, 255), 2);
	}

}


int CImageProcess::nSumValue(Mat inImage, int nCol , int nRow )
{
	int nTotalValue = 0 ;

	int nBox = 10 ;

	for (int nj = nRow - nBox ; nj < nRow + nBox; nj++)
	{
		if ( inImage.rows <= nj || nj <=0 ) break; ;
		for ( int ni = nCol - nBox ; ni < nCol + nBox ; ni++)
		{
			if ( inImage.cols <= ni || ni <=0 ) break; ;

			int nValue = inImage.at<uchar>(nj, ni) ;
			nTotalValue += nValue ;


		}
	}
	return nTotalValue ;
}


void CImageProcess::DrawHotZone(Mat &dst, Point pt) 
{
	Point ptRes  = pt ;
	if  ( ma->m_stCamSet.dIn_Scope > 1 )
	{
		Point2d ptCenter ;

		ptCenter.x = pt.x - dst.cols/2 ;
		ptCenter.y = pt.y - dst.rows/2 ;

		ptRes.x = (int)(dst.cols/2 + ptCenter.x );
		ptRes.y = (int)(dst.rows/2 + ptCenter.y) ;
	}

	line(dst, Point(ptRes.x -30, ptRes.y), Point(ptRes.x +30, ptRes.y), Scalar(0,0,255), 2) ;
	line(dst, Point(ptRes.x , ptRes.y-30), Point(ptRes.x , ptRes.y+30), Scalar(0,0,255), 2) ;
}

void CImageProcess::GetHotPoint(Mat src, Point &pt, int &nValue)
{


	// 1. Mat operator overloading
	//t1 = getTickCount();

	int nMax = 0 ;
	int nBox = 10 ;
	for (int nj = 0 ; nj < src.rows - nBox - 1; nj=nj+10)
	{

		for ( int ni = 0 ; ni < src.cols - nBox - 1 ; ni=ni+10)
		{
			int nValue  ; // = src.at<uchar>(nj, ni) ;
			nValue = nSumValue(src, ni, nj) ;
			if ( nValue > nMax )
			{
				nMax = nValue ;
				pt.y = nj ;
				pt.x = ni ;
			}
		}
	}


	nValue = nMax ;

	// 	t2 = getTickCount();
	// 	ms = (t2 - t1) * 1000 / getTickFrequency();

	// 	CString strTemp ;
	// 	strTemp.Format("HotPoint Time = %f\n", ms) ;
	// 	TRACE(strTemp) ;
}



void CImageProcess::GetHotPoint3(Mat src, Point &pt, int &nValue)
{

	int64 t1, t2;
	double ms;

	// 1. Mat operator overloading
	t1 = getTickCount();

	int nMax = 0 ;
	int nBox = 1 ;
	for (int nj = m_ROI.y ; nj <  m_ROI.y + m_ROI.height ; nj=nj+1)
	{
		for ( int ni = m_ROI.x ; ni < m_ROI.x + m_ROI.width ; ni=ni+1)
		{
			int nValue  ; // = src.at<uchar>(nj, ni) ;
			nValue = nSumValue(src, ni, nj) ;
			if ( nValue > nMax )
			{
				nMax = nValue ;
				pt.y = nj ;
				pt.x = ni ;
			}
		}
	}
	nValue = nMax ;


	t2 = getTickCount();
	ms = (t2 - t1) * 1000 / getTickFrequency();

	CString strTemp ;
	strTemp.Format("HotPoint Time = %f\n", ms) ;
	//TRACE(strTemp) ;
}

void CImageProcess::GetHotPoint2(Mat src, Point &pt, int &nValue)
{
	int nMax = 0 ;
	int64 t1, t2;
	double ms;

	// 1. Mat operator overloading
	t1 = getTickCount();


	//int nBox = 15 ;
	for (int nj = 0 ; nj < src.rows -  1; nj+=1)
	{
		for ( int ni = 0 ; ni < src.cols - 1 ; ni+=1)
		{
			int nValue = src.at<uchar>(nj, ni) ;

			//nValue = nSumValue(src, ni, nj) ;
			if ( nValue > nMax )
			{
				nMax = nValue ;
				pt.y = nj ;
				pt.x = ni ;
			}

		}
	}

	nValue = nMax ;
	t2 = getTickCount();
	ms = (t2 - t1) * 1000 / getTickFrequency();

	CString strTemp ;
	strTemp.Format("HotPoint Time = %f\n", ms) ;
	//TRACE(strTemp) ;

}

Rect CImageProcess::GetROI2(Mat src)
{
	Mat src_bin;
	threshold(src, src_bin, 0, 255, THRESH_BINARY | THRESH_OTSU);

	bool bContinue =true ;
	for (int nj = 0 ; nj < src_bin.rows - 10; nj++)
	{
		if ( !bContinue ) break;
		for ( int ni = 0 ; ni < src_bin.cols - 10 ; ni++)
		{
			int nValue = src_bin.at<uchar>(nj, ni) ;

			if ( nValue > 250 )
			{
				m_ROI.y  =nj;
				bContinue = false ;
				break;
			}

		}
	}
	if ( m_ROI.y == 0 ) return m_ROI ;
	bContinue = true ;


	for (int ni = 0 ; ni < src_bin.cols - 10; ni++)
	{
		if ( !bContinue ) break;
		for ( int nj = 0 ; nj < src_bin.rows - 10 ; nj++)
		{
			int nValue = src_bin.at<uchar>(nj, ni) ;

			if ( nValue > 250 )
			{
				m_ROI.x  =ni;
				bContinue = false ;
				break;
			}

		}
	}
	bContinue = true ;


	for (int nj = src_bin.rows- 10 ; nj > 10; nj--)
	{
		if ( !bContinue ) break;
		for ( int ni = src_bin.cols-10 ; ni > 10 ; ni--)
		{
			int nValue = src_bin.at<uchar>(nj, ni) ;

			if ( nValue > 250 )
			{
				m_ROI.height = nj - m_ROI.y;
				bContinue = false ;
				break;
			}

		}
	}
	bContinue = true ;

	for (int ni = src_bin.cols -10 ; ni >10; ni--)
	{
		if ( !bContinue ) break;
		for ( int nj = src_bin.rows -10; nj > 10 ; nj--)
		{
			int nValue = src_bin.at<uchar>(nj, ni) ;

			if ( nValue > 250 )
			{
				m_ROI.width  =ni - m_ROI.x ;
				bContinue = false ;
				break;
			}

		}
	}

	return m_ROI ;
}


Rect CImageProcess::GetROI(Mat src)
{
	Mat src_th ;
	GaussianBlur(src, src, Size(), 1.0) ;
	threshold(src, src_th, 128, 255, THRESH_BINARY_INV);
	//threshold(src, src_th, 0, 255, THRESH_BINARY | THRESH_OTSU);
	//erode(src_th, src_th, Mat());
	//dilate(src_th, src_th, Mat());

	m_ROI = Rect(0, 0, 0, 0) ;
	Mat labels, stats, centroids;
	int num_labels = connectedComponentsWithStats(src_th, labels, stats, centroids);

	for (int i = 0; i < num_labels; i++) 
	{
		int* pStats = stats.ptr<int>(i);

		if (pStats[CC_STAT_AREA] >(256 * 256) ||
			pStats[CC_STAT_AREA] < 100)
			continue;

		//Rect rect(pStats[CC_STAT_LEFT], pStats[CC_STAT_TOP], pStats[CC_STAT_WIDTH], pStats[CC_STAT_HEIGHT]);

		m_ROI = Rect(pStats[CC_STAT_LEFT], pStats[CC_STAT_TOP], pStats[CC_STAT_WIDTH], pStats[CC_STAT_HEIGHT]) ;


		//return rect ;

		//Point center(centroids.at<double>(i, 0), centroids.at<double>(i, 1));

		//rectangle(dst, rect, Scalar(0, 255, 255), 2);
		//circle(dst, center, 2, Scalar(0, 0, 255), 2);
	}
	//imshow("ddd", src_th) ;

	return m_ROI ;
}



// 



int CImageProcess::SortData(std::vector<int> &vecData, int nData, int nCount, int th)
{

	//int nRes ;
	int nSize =  (int)vecData.size() ;
	if (  nSize >= nCount ) 
	{
		vecData.erase(vecData.begin()) ;
	}

	vecData.push_back(nData) ;

	int nDiff = abs(vecData[0] - nData) ;
	if ( th < nDiff)
	{
		vecData.clear() ;
		return nData ;
	}


	int nRes  ;
	std::vector<int> vecTemp = vecData ;
	if ( vecData.size() == nCount ) 
	{
		sort(vecTemp.begin(), vecTemp.end()) ;

		int nIndex = (vecTemp.size() - 1) / 2 ;
		nRes = vecTemp[nIndex] ;
	}
	else
	{
		nRes = nData ;
	}

	CString strTemp ;
	strTemp.Format("정렬 %d\n", nRes ) ;
	//TRACE(strTemp) ;
	//AfxMessageBox(strTemp) ;

	return nRes ;

}

int CImageProcess::AverageData(std::vector<int> &vecData, int nData, int nCount, int th)
{



	int nRes ;
	int nSize =  (int)vecData.size() ;
	if (  nSize >= nCount ) 
	{
		vecData.erase(vecData.begin()) ;
	}

	vecData.push_back(nData) ;

	int nDiff = abs(vecData[0] - nData) ;
	if ( th < nDiff)
	{
		vecData.clear() ;
		return nData ;
	}

	int nHap = 0 ;
	for (std::vector<int>::size_type i = 0; i < vecData.size(); ++i)
	{
		nHap += vecData[i] ;
		//TRACE("[%d]=%d\n",i, vecData[i]) ;
	}

	nSize =  (int)vecData.size() ;
	nRes = nHap / nSize ;
	CString strTemp ;

	strTemp.Format("평균 %d\n", nRes ) ;
	TRACE(strTemp) ;
	//AfxMessageBox(strTemp) ;

	//SortData(m_nSortX, nData, nCount ) ;
	return nRes ;


}



void CImageProcess::DrawEdeg(Mat& src, CHeadlampPA* pHlpa)
{
	int loop = 0  ;
	/// Draw edges
	Point2i p0, p1, p2, p3, p4;
	for (loop = 0; loop < pHlpa->GetEdgeNum1stln(); loop++) {
		p0 = pHlpa->GetEdge1stln(loop);
		p1 = (p0 - Point2i(2, 0));
		p2 = (p0 + Point2i(2, 0));
		p3 = (p0 - Point2i(0, 2));
		p4 = (p0 + Point2i(0, 2));
		line(src, p1, p2, Scalar(127, 127, 127), 1);
		line(src, p3, p4, Scalar(127, 127, 127), 1);
	}
	for (loop = 0; loop < pHlpa->GetEdgeNum2ndln(); loop++) {
		p0 = pHlpa->GetEdge2ndln(loop);
		p1 = (p0 - Point2i(2, 0));
		p2 = (p0 + Point2i(2, 0));
		p3 = (p0 - Point2i(0, 2));
		p4 = (p0 + Point2i(0, 2));
		line(src, p1, p2, Scalar(200, 200, 200), 1);
		line(src, p3, p4, Scalar(200, 200, 200), 1);
	}
	for (loop = 0; loop < pHlpa->GetEdgeNumOthers(); loop++) {
		p0 = pHlpa->GetEdgeOthers(loop);
		p1 = (p0 - Point2i(2, 0));
		p2 = (p0 + Point2i(2, 0));
		p3 = (p0 - Point2i(0, 2));
		p4 = (p0 + Point2i(0, 2));
		line(src, p1, p2, Scalar(127, 127, 127), 2);
		line(src, p3, p4, Scalar(127, 127, 127), 2);
	}

}

void CImageProcess::DrawCrossLine(Mat& src, CHeadlampPA* pHlpa)
{

	Point2f pf0, pf1, pf2, pf3, pf4, pf5, pf6;
	/// Draw Cut-off lines & cross point
	pf0.x = pf2.x = pf5.x = 0.0;
	pf1.x = pf3.x = pf6.x = src.cols - 1.0;
	pf0.y = pHlpa->Get1stLineY(pf0.x);
	pf1.y = pHlpa->Get1stLineY(pf1.x);
	pf2.y = pHlpa->Get2ndLineY(pf2.x);
	pf3.y = pHlpa->Get2ndLineY(pf3.x);
	line(src, pf0, pf1, Scalar(0, 255, 0), 1); 
	line(src, pf2, pf3, Scalar(0, 255, 0), 1); 
	if (pHlpa->GetCrossPointNum() > 1) 
	{
		pf5.y = pHlpa->Get3rdLineY(pf5.x);
		pf6.y = pHlpa->Get3rdLineY(pf6.x);
		line(src, pf5, pf6, Scalar(0, 255, 0), 1); //
	}

}



void CImageProcess::DrawCutOff(Mat& src, Point2f pf0)
{
	Point2f pf1, pf2, pf3, pf4, pf5, pf6;

	

	if ( ma->m_cCurModel.E_HDLPOS == "1" )
	{
		pf1 = (pf0 - Point2f(50, 0));
		pf2 = (pf0 + Point2f(50, 0));
		pf3 = (pf0 - Point2f(0, 50));
		pf4 = (pf0 + Point2f(0, 50));
		pf5 = (pf3 - Point2f(50, -30));
		line(src, pf0, pf2, Scalar(20, 200, 200), 3); // cutoff
		line(src, pf0, pf5, Scalar(20, 200, 200), 3); // cutoff
		line(src, pf3, pf4, Scalar(20, 200, 200), 3); // cutoff
	}
	else
	{
		pf1 = (pf0 - Point2f(50, 0));
		pf2 = (pf0 + Point2f(50, 0));
		pf3 = (pf0 - Point2f(0, 50));
		pf4 = (pf0 + Point2f(0, 50));
		pf5 = (pf3 + Point2f(50, 30));
		line(src, pf1, pf0, Scalar(20, 200, 200), 3); // cutoff
		line(src, pf0, pf5, Scalar(20, 200, 200), 3); // cutoff
		line(src, pf3, pf4, Scalar(20, 200, 200), 3); // cutoff
	}

}


// 원본 파일의 센터에서 cols, rows 만큼 자른 mat 클래스 리턴
Mat CImageProcess::CutImage(Mat src, int nCols, int nRows)
{

	int nCenterY = src.rows /2 ;
	int nCenterX = src.cols /2 ;

	Mat crop = Mat(nRows,nCols, CV_8UC1) ;	
	int jValue = 0 ;
	int iValue = 0;
	for ( int nj = nCenterY-nRows/2 ;nj < nCenterY+nRows/2 ; nj++)
	{
		iValue = 0 ;
		for ( int ni = nCenterX-nCols/2 ; ni < nCenterX+nCols/2 ; ni++)
		{

			crop.at<uchar>(jValue, iValue) = src.at<uchar>(nj,ni) ;

			iValue++ ;
		}
		jValue++ ;
	}

	return crop	 ;
}





void CImageProcess::DrawLine(Mat& src, CHeadlampPA *phlPA)
{

	Point2f pf0, pf1, pf2, pf3, pf4, pf5;
	pf0.x = pf2.x = pf4.x =  0.0;
	pf1.x = pf3.x = pf5.x = src.cols - 1.0;
	pf0.y = phlPA->Get1stLineY(pf0.x);
	pf1.y = phlPA->Get1stLineY(pf1.x);
	pf2.y = phlPA->Get2ndLineY(pf2.x);
	pf3.y = phlPA->Get2ndLineY(pf3.x);

	pf4.y = phlPA->Get3rdLineY(pf4.x);
	pf5.y = phlPA->Get3rdLineY(pf5.x);

	line(src, pf0, pf1, Scalar(255, 255, 0),3);
	line(src, pf2, pf3, Scalar(0, 255, 0), 3);

	line(src, pf4, pf5, Scalar(0, 0, 255), 3);


}
float CImageProcess::SortDataF(std::vector<float> &vecData, float fData, int nCount)
{

	//int nRes ;
	int nSize =  (int)vecData.size() ;
	if (  nSize >= nCount ) 
	{
		vecData.erase(vecData.begin()) ;
	}

	vecData.push_back(fData) ;

	float fRes  ;
	std::vector<float> vecTemp = vecData ;
	if ( vecData.size() == nCount ) 
	{
		sort(vecTemp.begin(), vecTemp.end()) ;

		int nIndex = (vecTemp.size() - 1) / 2 ;
		fRes = vecTemp[nIndex] ;
	}
	else
	{
		fRes = fData ;
	}

	//CString strTemp ;
	//strTemp.Format("정렬 %d\n", nRes ) ;
	//TRACE(strTemp) ;
	//AfxMessageBox(strTemp) ;

	return fRes ;

}

float CImageProcess::AverageDataF(std::vector<float> &vecData, int nData, int nCount)
{
	float fRes ;
	int nSize =  (int)vecData.size() ;
	if (  nSize >= nCount ) 
	{
		vecData.erase(vecData.begin()) ;
	}

	vecData.push_back(nData) ;

	int nHap = 0 ;
	for (std::vector<float>::size_type i = 0; i < vecData.size(); ++i)
	{
		nHap += vecData[i] ;
		//TRACE("[%d]=%d\n",i, vecData[i]) ;
	}

	nSize =  (float)vecData.size() ;
	fRes = nHap / nSize ;
	//CString strTemp ;

	//strTemp.Format("평균 %d\n", nRes ) ;
	//TRACE(strTemp) ;
	//AfxMessageBox(strTemp) ;

	//SortData(m_nSortX, nData, nCount ) ;
	return fRes ;


}

void CImageProcess::ShowDiffText(Mat &dst, int nX, int nY)
{
	float fFontSize = 4 ;
	int nFontFace =FONT_HERSHEY_DUPLEX ;


	CString cs;
	cs.Format("X=%d,Y=%d", nX, nY) ;
	std::string s((LPCTSTR)cs);
	putText(dst, s, Point(190, 850) ,nFontFace, fFontSize, Scalar(0,255,255)) ; 

}
