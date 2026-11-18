#pragma once
#include "stdafx.h"
#include "hlm_defines.h"
#define _USE_MATH_DEFINES
#include <math.h>

#include "CHeadlampPA.h"

#define MAX_LAMP_NUM		(10)	/** 램프 위치를 저장할 최대 개 수 */

#define HOTPOINT_LEN		(50)	/** 최대 밝은점을 찾을 때의 average 임계치들 */
#define HOTPOINT_TH			(30.0)

typedef struct _hist_info {
	uint32_t hist[256];		/* histogram */
	uint32_t cumul[256];	/* cumulated histogram */
	uint32_t max_pixel;
	uint32_t min_pixel;
	uint32_t samples;
} hist_info;

typedef struct _center_info {			// 램프 중심점을 저장할 저장소
	uint32_t area[MAX_LAMP_NUM];		// 면적
	Rect	rect[MAX_LAMP_NUM];			// 대상을 포함하는 사각형 영역
	Point2f center[MAX_LAMP_NUM];		// 중심점 위치
	int32_t order[MAX_LAMP_NUM * 2];	// 해당 인덱스가 몇번째로 큰 것인지 알림(0: 가장 큼, -1: 존재하지 않음)
	Rect	boundary;
	Point2f centroid;
	int32_t	num;						// 저장된 램프 개수
	Point2f avg_center[MAX_LAMP_NUM + 2];		// MAX_LAMP_NUM + boundary center + centroid
	int32_t avg_sample_num[MAX_LAMP_NUM + 2];	// 현재까지 모인 샘플의 수(average에 쓸 수 있게)
} lamp_center;


class CHeadlampFC
{
public:
	CHeadlampPA* m_PA ;

	Size2i m_inSize; // Input Image size
	Mat m_Img;
	Mat m_BinImg;
	Mat m_ProcessImg;

	int m_avg_window_len; /* = 1 */	// average할 샘플 개 수
	double m_th_avg; /* = 0.0 */	// average로 구하지 않을 거리 임계치
	// 일정 거리 이상으로 멀어지면 램프가 움직인 것으로 생각하고 jump 허용

	hist_info m_hist;
	lamp_center m_center;
	Point2f m_borderlamp_center;	// 경계에 붙어있는 램프
	Point2f m_hotlamp_center;		// 가장 밝은 위치
	BOOL	m_bInCam ; // InCam = TRUE ;
	CHeadlampFC() ;
	CHeadlampFC(Size2i size);	/// 생성자
	~CHeadlampFC();				/// 파괴자

	void SetImage(cv::Mat& img);
	void SetAvgPosParm(int len, double th);


	void initial(Size2i size) ;
	int32_t SearchLampCenter(BOOL bMarjin=FALSE);
	int32_t SearchLampCenter1(void);
	int32_t GetLampNum(void) { return m_center.num; }
	Point2f GetLampCenter(uint32_t idx, bool isAppliedAvg = false);
	Point2f GetLampCenterLeft(bool isAppliedAvg = false);
	Point2f GetLampCenterRight(bool isAppliedAvg = false);
	Point2f GetLampCenterTop(bool isAppliedAvg = false);
	Point2f GetLampCenterBottom(bool isAppliedAvg = false);
	Point2f GetLampCenterSizeOrder(uint32_t order, bool isAppliedAvg = false);
	Point2f GetBoundaryCenter(bool isAppliedAvg = false);
	Point2f GetLampCentroid(bool isAppliedAvg = false);
	Point2f GetBorderlampCenter(void) { return m_borderlamp_center; }
	Rect	GetLampBoundary(void) { return m_center.boundary; } // (-1, -1): 오류
	Point2i GetHotPos(cv::Mat& img) { // 영상상의 가장 밝은 위치 찾기(CHeadlampPA 클래스 사용)
		m_PA->SetImage(img); m_PA->SearchHotPos(AVR9X9); return m_PA->GetAvgHotPos();
	}
	void CHeadlampFC::MakeBoundary(int32_t th_X, int32_t th_Y) ;
	void CHeadlampFC::MakeMarJin(int nMarjin)  ;

	Mat CHeadlampFC::MakeHistogramAndBinary();
protected:
	void SetImgSize(Size2i size) { m_inSize = size; }
	void SetImgSize(int width, int height) { m_inSize.width = width; m_inSize.height = height; }

	bool GetHistogram(uint8_t step);  // histogram 구하기
	int32_t GetPercentPixel(double percent); // 
	void CreateBinaryBufs(Size2i size) { m_BinImg.create(size.height, size.width, CV_8UC1); m_ProcessImg.create(size.height, size.width, CV_8UC1);
	} // binary image buffer 생성
	void MakeBinary(int32_t th);
	void GetBinaryImage(Mat& img) { img = m_BinImg; }

	void CalcAvgLampPositions(void);
};

