#include "stdafx.h"
#include "CHeadlampFC.h"
#pragma warning(disable:4018)



/**
 * @fn	CHeadlampFC::CHeadlampFC(Size2i size)
 *
 * @brief	Constructor
 *
 * @author	Ryu
 * @date	2019-11-25
 *
 * @param	size	input image size.
 */

CHeadlampFC::CHeadlampFC()
{

}


CHeadlampFC::CHeadlampFC(Size2i size)
{
	SetAvgPosParm(1, 0.0); // 램프 위치 average하지 않도록 초기화
	SetImgSize(size);
	CreateBinaryBufs(size);

	m_bInCam = FALSE ;

}

void CHeadlampFC::initial(Size2i size)
{
	SetAvgPosParm(1, 0.0); // 램프 위치 average하지 않도록 초기화
	SetImgSize(size);
	CreateBinaryBufs(size);
	m_bInCam = FALSE ;
}

/**
 * @fn	CHeadlampFC::~CHeadlampFC()
 *
 * @brief	destructor
 *
 * @author	Ryu
 * @date	2019-11-25
 *
 */

CHeadlampFC::~CHeadlampFC()
{
	if (m_PA) delete m_PA;
}

/**
 * @fn	void CHeadlampFC::SetImage(cv::Mat& img)
 *
 * @brief	Sets input images into the member variables
 *
 * @author	Ryu
 * @date	2019-11-25
 *
 * @param [in,out]	img	The input image.
 */

void CHeadlampFC::SetImage(cv::Mat& img)
{
	// assign input image into our member variable
	m_Img = img;
}


/**
 * @fn	bool CHeadlampFC::GetHistogram(uint8_t step)
 *
 * @brief	히스토그램 및 관련 정보 구하기 (hist_info 구조체 정보 채우기)
 *			히스토그램, 누적 히스토그램, 최대/최소 픽셀값, 전체 픽셀 수
 *
 * @author	Ryu
 * @date	2019-10-07
 *
 * @param	step 	샘플링해서 히스토그램을 구하기 위한 jump값 ( >0)
 * @returns	true: 성공, false: 실패
 */

bool CHeadlampFC::GetHistogram(uint8_t step)
{
	int32_t loop;
	int32_t col, row;
	uint32_t idx, count = 0;
	uint32_t* hist = m_hist.hist;
	uint32_t* cumul = m_hist.cumul;

	if (step <= 0) return false;

	// clear histogram buffer
	for (loop = 0; loop < 256; loop++)
		hist[loop] = 0;

	/* 히스토그램 구하기 */
	uchar* img = m_Img.data;
	for (row = step - 1; row < m_inSize.height; row += step) {
		idx = m_inSize.width * row;
		for (col = step - 1; col < m_inSize.width; col += step) {
			hist[*(img + idx + col)]++;
			count++;
		}
	}

	/* 최대 픽셀값 찾기 */
	m_hist.max_pixel = 0;
	for (loop = 255; loop >= 0; loop--) {
		if (hist[loop] && (loop > m_hist.max_pixel)) {
			m_hist.max_pixel = loop;
			break;
		}
	}
	/* 최소 픽셀값 찾기 */
	m_hist.min_pixel = 255;
	for (loop = 0; loop < 256; loop++) {
		if (hist[loop] && (loop < m_hist.min_pixel)) {
			m_hist.min_pixel = loop;
			break;
		}
	}
	m_hist.samples = count;

	/* 누적 히스토그램 구하기 */
	count = cumul[0] = hist[0];
	for (loop = 1; loop < 256; loop++) {
		count += hist[loop];
		cumul[loop] = count;
	}

	return true;
}


/**
 * @fn	int32_t CHeadlampFC::GetPercentPixel(double percent)
 *
 * @brief	상위 몇 퍼센트 이상의 포함되는 픽셀값 찾기
 *
 * @author	Ryu
 * @date	2019-10-07
 *
 * @param	percent 상위 몇 % (100%이면 모든 픽셀 다 포함되어야 함)
 * @returns	-1: 실패,
 *			other: 상위 몇 %가 들어가게 하는 임계 픽셀값
 *				   임계값을 포함하여 그 보다 큰 픽셀값이 상위 몇 % 이상이 됨
 */

int32_t CHeadlampFC::GetPercentPixel(double percent) {
	int32_t loop;
	uint32_t* cumul = m_hist.cumul;

	if (percent > 100.0 || percent < 0.0)
		return -1;

	uint32_t num = (uint32_t)((100.0 - percent) / 100.0 * (m_hist.samples));
	for (loop = 255; loop >= 0; loop--) {
		if (cumul[loop] < num)
			break;
	}

	return (loop > 0) ? loop : 1;
}

/**
 * @fn	void CHeadlampFC::MakeBinary(int32_t th)
 *
 * @brief	바이너리 이미지 생성
 *
 * @author	Ryu
 * @date	2019-10-07
 *
 * @param	th 바이너리 이미지 생성용 임계치
 * @returns	void
 *
 */

void CHeadlampFC::MakeBinary(int32_t th) {
	uchar* src = m_Img.data;
	uchar* dst = m_BinImg.data;

	uint32_t loop;
	for (loop = 0; loop < m_inSize.width * m_inSize.height; loop++) {
		if (*(src + loop) >= th) *(dst + loop) = 255;
		else *(dst + loop) = 0;
	}

	return;
}

void CHeadlampFC::MakeMarJin(int nMarjin) 
{
	
	int nValue = 0 ;
	for (int nY = 0  ; nY < m_Img.rows; nY++) 
	{

		for (int nX = 0; nX < nMarjin; nX++) 
		{
			m_Img.at<uchar>(nY, nX) = nValue;
		}
	}

	for (int nY = 0  ; nY < m_Img.rows; nY++) 
	{

		for (int nX = m_Img.cols - nMarjin; nX < m_Img.cols; nX++) 
		{
			m_Img.at<uchar>(nY, nX) = nValue;
		}

	}


	for (int nY = 0  ; nY < nMarjin; nY++) 
	{

		for (int nX = 0; nX < m_Img.cols; nX++) 
		{
			m_Img.at<uchar>(nY, nX) = nValue;
		}
	}

	for (int nY = m_Img.rows - nMarjin  ; nY < m_Img.rows; nY++) 
	{

		for (int nX = 0; nX < m_Img.cols; nX++) 
		{
			m_Img.at<uchar>(nY, nX) = nValue;
		}
	}



}

void CHeadlampFC::MakeBoundary(int32_t th_X, int32_t th_Y) 
{
	if ( th_X == 0 && th_Y == 0 ) return ;

	
	int nValue = 0 ;
	for (int nY = m_Img.rows /2  ; nY < m_Img.rows; nY++) 
	{

		for (int nX = 0; nX < m_Img.cols; nX++) 
		{
			if ( nY < m_Img.rows /2 + th_Y )
			{
				if ( nX >= m_Img.cols /2 - th_X  && nX <= m_Img.cols /2 + th_X)
				{
					continue;
				}
			}

			m_Img.at<uchar>(nY, nX) = nValue;
		}

	}
}


Mat CHeadlampFC::MakeHistogramAndBinary()
{
	bool ans;
	Point2i center(-1, -1);
	int32_t pixelvalue;

	ans = GetHistogram(4);  // histogram 구하기
	//if (ans == false)
		//return 0;

	pixelvalue = GetPercentPixel(1.3); // 상위 몇 %를 포함하는 최대 pixel 값

	// 찾아진 최고 픽셀값의 일정수준 이하로 이진 이미지 생성
	pixelvalue *= 0.90;
	if (pixelvalue <= 0) pixelvalue = 1;
	MakeBinary(pixelvalue);

	Mat dst;
	dst = m_BinImg.clone() ;

	return dst ;


}
/**
 * @fn	int32_t CHeadlampFC::SearchLampCenter(void)
 *
 * @brief	램프 중심점 찾기(정대 위치 찾기)
 *
 * @author	Ryu
 * @date	2019-10-07
 *
 * @returns	찾은 램프 개수 (찾기 실패 시 0)
 *
 */

int32_t CHeadlampFC::SearchLampCenter(BOOL bMarjin)
{
 	if ( bMarjin )
 	{
 		MakeBoundary(ma->m_stParamAlign.nBoundary_X, ma->m_stParamAlign.nBoundary_Y) ;
 		MakeMarJin(40) ;
 	}




	bool ans;
	Point2i center(-1, -1);
	int32_t pixelvalue;

	ans = GetHistogram(4);  // histogram 구하기
	if (ans == false)
		return 0;

	pixelvalue = GetPercentPixel(1.3); // 상위 몇 %를 포함하는 최대 pixel 값

	// 찾아진 최고 픽셀값의 일정수준 이하로 이진 이미지 생성
	pixelvalue *= 0.90;
	if (pixelvalue <= 0) pixelvalue = 1;
	MakeBinary(pixelvalue);

	m_Img = m_BinImg ;

	imshow("이진화", m_BinImg) ;
	// 모폴로지 필터링
	Mat SOpenShape = getStructuringElement(MORPH_RECT, Size(5, 5));
	Mat OpenShape = getStructuringElement(MORPH_RECT, Size(33, 33));
	Mat CloseShape = getStructuringElement(MORPH_RECT, Size(55, 55));
	//m_ProcessImg = m_BinImg.clone();

	morphologyEx(m_BinImg, m_BinImg, MORPH_OPEN, SOpenShape);
	morphologyEx(m_BinImg, m_ProcessImg, MORPH_CLOSE, CloseShape);
	morphologyEx(m_ProcessImg, m_ProcessImg, MORPH_OPEN, OpenShape);
	morphologyEx(m_ProcessImg, m_ProcessImg, MORPH_CLOSE, CloseShape);
	
	//imshow("모폴로지21", m_ProcessImg) ;
	
	// 레이블링-1
	Mat labels, stats, centroids;
	m_center.num = connectedComponentsWithStats(m_ProcessImg, labels, stats, centroids);
	int32_t i, j, count = 0;
	int32_t left, top, width, height;
	for (i = 0; i < m_center.num; i++) {
		left = stats.at<int>(i, CC_STAT_LEFT);
		top = stats.at<int>(i, CC_STAT_TOP);
		width = stats.at<int>(i, CC_STAT_WIDTH);
		height = stats.at<int>(i, CC_STAT_HEIGHT);
		// 물체 영역이 이미지 경계에 닿아 있으면 제외 -> 배경을 잘 못 찾음
		if ((left == 0) || (top == 0) || (left + width == m_inSize.width) || (top + height == m_inSize.height))
			continue;

		m_center.rect[count].x = left;
		m_center.rect[count].y = top;
		m_center.rect[count].width = width;
		m_center.rect[count].height = height;
		m_center.area[count] = stats.at<int>(i, CC_STAT_AREA);
		m_center.center[count].x = centroids.at<double>(i, 0);
		m_center.center[count++].y = centroids.at<double>(i, 1);

		if (count >= MAX_LAMP_NUM) break;
	}
	m_center.num = count; // 배경은 제외

	// 램프별 중심위치 면적 순 계산
	for (i = 0; i < MAX_LAMP_NUM; i++) // 초기화: -1
		m_center.order[i] = -1;
	for (i = 0; i < m_center.num; i++) {
		count = 0;
		for (j = 0; j < m_center.num; j++) {
			if (i == j) continue;
			if (m_center.area[i] < m_center.area[j])
				count++;
		}
		// 일단 temp에 해당 인덱스 램프가 몇번째로 큰 램프인지 기입
		m_center.order[MAX_LAMP_NUM + i] = count;
	}
	// 큰 램프 우선 순위로 램프 정보 인덱스를 저장(동일 사이즈 중복 처리 포함)
	int32_t idx = 0;
	for (i = 0; i < m_center.num; i++) {
		for (j = 0; j < m_center.num; j++) {
			if (m_center.order[MAX_LAMP_NUM + j] == i)
				m_center.order[idx++] = j;
		}
	}

	// 레이블링-2
	count = connectedComponentsWithStats(m_BinImg, labels, stats, centroids);
	// 임계치들 설정
	int32_t roi_left = 50, roi_top = 50;
	int32_t roi_right = m_inSize.width - 50 * 2, roi_bottom = m_inSize.height - 50 * 2;
	int32_t th_area = 225; // 15x15보다는 큰 사이즈를 갖아야 함

	int32_t area, right, bottom;
	Point2f centroid;
	int32_t bd_left = m_inSize.width;
	int32_t bd_top = m_inSize.height;
	int32_t bd_right = 0;
	int32_t bd_bottom = 0;
	int32_t sum_area = 0;
	m_center.centroid.x = m_center.centroid.y = 0.0;
	for (i = 0; i < count; i++) {
		left = stats.at<int>(i, CC_STAT_LEFT);
		top = stats.at<int>(i, CC_STAT_TOP);
		right = left + stats.at<int>(i, CC_STAT_WIDTH);
		bottom = top + stats.at<int>(i, CC_STAT_HEIGHT);
		// 물체 영역이 ROI에 닿아 있으면 제외 -> 배경에서 잘못 찾음
		if ((left < roi_left) || (top < roi_top) || (right > roi_right) || (bottom >roi_bottom))
			continue;
		// 크기가 일정 이하면 램프가 아님	   
		area = stats.at<int>(i, CC_STAT_AREA);
		if (area < th_area)
			continue;

		centroid.x = centroids.at<double>(i, 0);
		centroid.y = centroids.at<double>(i, 1);

		// 램프의 외곽 사각형 구하기
		if (bd_left > left) bd_left = left;
		if (bd_top > top) bd_top = top;
		if (bd_right < right) bd_right = right;
		if (bd_bottom < bottom) bd_bottom = bottom;

		// 램프들의 무게 중심 구하기
		m_center.centroid.x = (m_center.centroid.x * sum_area + centroid.x * area) / (sum_area + area);
		m_center.centroid.y = (m_center.centroid.y * sum_area + centroid.y * area) / (sum_area + area);
		sum_area += area;
	}
	// 램프를 모두 포함하는 사각형의 rect형 구하기
	m_center.boundary.x = bd_left;
	m_center.boundary.y = bd_top;
	m_center.boundary.width = bd_right - bd_left;
	m_center.boundary.height = bd_bottom - bd_top;

	// 찾은 lamp center 위치에 대해 moving average 적용
	CalcAvgLampPositions();

	return m_center.num;
}



int32_t CHeadlampFC::SearchLampCenter1(void)
{
	bool ans;
	Point2i center(-1, -1);
	int32_t pixelvalue;

	ans = GetHistogram(4);  // histogram 구하기
	if (ans == false)
		return 0;

	pixelvalue = GetPercentPixel(1.0); // 상위 몇 %를 포함하는 최대 pixel 값

	// 찾아진 최고 픽셀값의 일정수준 이하로 이진 이미지 생성
	pixelvalue *= 0.90;
	if (pixelvalue <= 0) pixelvalue = 1;
	MakeBinary(pixelvalue);

	imshow("이진화", m_BinImg) ;
	// 모폴로지 필터링
	Mat SOpenShape = getStructuringElement(MORPH_RECT, Size(5, 5));
	Mat OpenShape = getStructuringElement(MORPH_RECT, Size(33, 33));
	Mat CloseShape = getStructuringElement(MORPH_RECT, Size(55, 55));

	morphologyEx(m_BinImg, m_BinImg, MORPH_OPEN, SOpenShape);
	morphologyEx(m_BinImg, m_ProcessImg, MORPH_CLOSE, CloseShape);
	morphologyEx(m_ProcessImg, m_ProcessImg, MORPH_OPEN, OpenShape);
	morphologyEx(m_ProcessImg, m_ProcessImg, MORPH_CLOSE, CloseShape);

	imshow("모폴로지21", m_ProcessImg) ;

	// 레이블링-1
	Mat labels, stats, centroids;
	m_center.num = connectedComponentsWithStats(m_ProcessImg, labels, stats, centroids);
	int32_t i, j, count = 0;
	int32_t left, top, width, height;
	for (i = 0; i < m_center.num; i++) {
		left = stats.at<int>(i, CC_STAT_LEFT);
		top = stats.at<int>(i, CC_STAT_TOP);
		width = stats.at<int>(i, CC_STAT_WIDTH);
		height = stats.at<int>(i, CC_STAT_HEIGHT);
		// 물체 영역이 이미지 경계에 닿아 있으면 제외 -> 배경을 잘 못 찾음
		if ((left == 0) || (top == 0) || (left + width == m_inSize.width) || (top + height == m_inSize.height))
			continue;

		m_center.rect[count].x = left;
		m_center.rect[count].y = top;
		m_center.rect[count].width = width;
		m_center.rect[count].height = height;
		m_center.area[count] = stats.at<int>(i, CC_STAT_AREA);
		m_center.center[count].x = centroids.at<double>(i, 0);
		m_center.center[count++].y = centroids.at<double>(i, 1);

		if (count >= MAX_LAMP_NUM) break;
	}
	m_center.num = count; // 배경은 제외

	// 램프별 중심위치 면적 순 계산
	for (i = 0; i < MAX_LAMP_NUM; i++) // 초기화: -1
		m_center.order[i] = -1;
	for (i = 0; i < m_center.num; i++) {
		count = 0;
		for (j = 0; j < m_center.num; j++) {
			if (i == j) continue;
			if (m_center.area[i] < m_center.area[j])
				count++;
		}
		// 일단 temp에 해당 인덱스 램프가 몇번째로 큰 램프인지 기입
		m_center.order[MAX_LAMP_NUM + i] = count;
	}
	// 큰 램프 우선 순위로 램프 정보 인덱스를 저장(동일 사이즈 중복 처리 포함)
	int32_t idx = 0;
	for (i = 0; i < m_center.num; i++) {
		for (j = 0; j < m_center.num; j++) {
			if (m_center.order[MAX_LAMP_NUM + j] == i)
				m_center.order[idx++] = j;
		}
	}

	// 레이블링-2
	count = connectedComponentsWithStats(m_BinImg, labels, stats, centroids);
	// 임계치들 설정
	int32_t roi_left = 50, roi_top = 50;
	int32_t roi_right = m_inSize.width - 50 * 2, roi_bottom = m_inSize.height - 50 * 2;
	int32_t th_area = 225; // 15x15보다는 큰 사이즈를 갖아야 함

	int32_t area, right, bottom;
	Point2f centroid;
	int32_t bd_left = m_inSize.width;
	int32_t bd_top = m_inSize.height;
	int32_t bd_right = 0;
	int32_t bd_bottom = 0;
	int32_t sum_area = 0;
	m_center.centroid.x = m_center.centroid.y = 0.0;
	for (i = 0; i < count; i++) {
		left = stats.at<int>(i, CC_STAT_LEFT);
		top = stats.at<int>(i, CC_STAT_TOP);
		right = left + stats.at<int>(i, CC_STAT_WIDTH);
		bottom = top + stats.at<int>(i, CC_STAT_HEIGHT);
		// 물체 영역이 ROI에 닿아 있으면 제외 -> 배경에서 잘못 찾음
		if ((left < roi_left) || (top < roi_top) || (right > roi_right) || (bottom >roi_bottom))
			continue;
		// 크기가 일정 이하면 램프가 아님	   
		area = stats.at<int>(i, CC_STAT_AREA);
		if (area < th_area)
			continue;

		centroid.x = centroids.at<double>(i, 0);
		centroid.y = centroids.at<double>(i, 1);

		// 램프의 외곽 사각형 구하기
		if (bd_left > left) bd_left = left;
		if (bd_top > top) bd_top = top;
		if (bd_right < right) bd_right = right;
		if (bd_bottom < bottom) bd_bottom = bottom;

		// 램프들의 무게 중심 구하기
		m_center.centroid.x = (m_center.centroid.x * sum_area + centroid.x * area) / (sum_area + area);
		m_center.centroid.y = (m_center.centroid.y * sum_area + centroid.y * area) / (sum_area + area);
		sum_area += area;
	}
	// 램프를 모두 포함하는 사각형의 rect형 구하기
	m_center.boundary.x = bd_left;
	m_center.boundary.y = bd_top;
	m_center.boundary.width = bd_right - bd_left;
	m_center.boundary.height = bd_bottom - bd_top;

	// 찾은 lamp center 위치에 대해 moving average 적용
	CalcAvgLampPositions();

	return m_center.num;
}


/**
 * @fn	Point2f CHeadlampFC::GetLampCenterLeft(bool isAppliedAvg)
 *
 * @brief	좌측 램프 중심 위치 얻기
 *
 * @author	Ryu
 * @date	2019-10-07
 *
 * @param	isAppliedAvg	average filter 적용된 위치을 받을지 아닐지
 *							true or false(default value)
 * @returns	좌측 램프 중심 위치 (램프가 없으면 (-1.0, -1.0))
 *
 */

Point2f CHeadlampFC::GetLampCenterLeft(bool isAppliedAvg/* = false*/) {
	if (m_center.num <= 0)
		return Point2f(-1.0, -1.0);

	int32_t loop, ans = 0;
	for (loop = 1; loop < m_center.num; loop++) {
		if (m_center.center[ans].x > m_center.center[loop].x)
			ans = loop;
	}

	if (isAppliedAvg)
		return m_center.avg_center[ans];
	else
		return m_center.center[ans];
}

/**
 * @fn	Point2f CHeadlampFC::GetLampCenterRight(bool isAppliedAvg)
 *
 * @brief	우측 램프 중심 위치 얻기
 *
 * @author	Ryu
 * @date	2019-10-07
 *
 * @param	isAppliedAvg	average filter 적용된 위치을 받을지 아닐지
 *							true or false(default value)
 * @returns	우측 램프 중심 위치 (램프가 없으면 (-1.0, -1.0))
 *
 */

Point2f CHeadlampFC::GetLampCenterRight(bool isAppliedAvg/* = false*/) {
	if (m_center.num <= 0)
		return Point2f(-1.0, -1.0);

	int32_t loop, ans = 0;
	for (loop = 1; loop < m_center.num; loop++) {
		if (m_center.center[ans].x < m_center.center[loop].x)
			ans = loop;
	}

	if (isAppliedAvg)
		return m_center.avg_center[ans];
	else
		return m_center.center[ans];
}

/**
 * @fn	Point2f CHeadlampFC::GetLampCenterTop(bool isAppliedAvg)
 *
 * @brief	상단 램프 중심 위치 얻기
 *
 * @author	Ryu
 * @date	2019-10-07
 *
 * @param	isAppliedAvg	average filter 적용된 위치을 받을지 아닐지
 *							true or false(default value)
 * @returns	상단 램프 중심 위치 (램프가 없으면 (-1.0, -1.0))
 *
 */

Point2f CHeadlampFC::GetLampCenterTop(bool isAppliedAvg/* = false*/) {
	if (m_center.num <= 0)
		return Point2f(-1.0, -1.0);

	int32_t loop, ans = 0;
	for (loop = 1; loop < m_center.num; loop++) {
		if (m_center.center[ans].y > m_center.center[loop].y)
			ans = loop;
	}

	if (isAppliedAvg)
		return m_center.avg_center[ans];
	else
		return m_center.center[ans];
}

/**
 * @fn	Point2f CHeadlampFC::GetLampCenterBottom(bool isAppliedAvg)
 *
 * @brief	하단 램프 중심 위치 얻기
 *
 * @author	Ryu
 * @date	2019-10-07
 *
 * @param	isAppliedAvg	average filter 적용된 위치을 받을지 아닐지
 *							true or false(default value)
 * @returns	하단 램프 중심 위치 (램프가 없으면 (-1.0, -1.0))
 *
 */

Point2f CHeadlampFC::GetLampCenterBottom(bool isAppliedAvg/* = false*/) {
	if (m_center.num <= 0)
		return Point2f(-1.0, -1.0);

	int32_t loop, ans = 0;
	for (loop = 1; loop < m_center.num; loop++) {
		if (m_center.center[ans].y < m_center.center[loop].y)
			ans = loop;
	}

	if (isAppliedAvg)
		return m_center.avg_center[ans];
	else
		return m_center.center[ans];
}

/**
 * @fn	void CHeadlampFC::SetAvgPosParm(int len, double th)
 *
 * @brief	램프 위치 moving average를 위한 파라메터 세팅
 *
 * @author	Ryu
 * @date	2019-12-01
 *
 * @param	len average할 샘플의 개수
 * @param	th average할 범위를 벗어났다고 판단할 거리 임계치
 * @returns	void
 *
 *
 */

void CHeadlampFC::SetAvgPosParm(int len, double th) {
	
	m_avg_window_len = len; 
	m_th_avg = th;
	for (int loop = 0; loop < MAX_LAMP_NUM + 2; loop++) {
		m_center.avg_sample_num[loop] = 0;
		m_center.avg_center[loop].x = 0.0;
		m_center.avg_center[loop].y = 0.0;
	}
}

/**
 * @fn	void CHeadlampFC::CalcAvgLampPositions(void)
 *
 * @brief	램프 위치 moving average 하기
 *
 * @author	Ryu
 * @date	2019-12-04
 *
 * @returns	void
 *
 *
 */

void CHeadlampFC::CalcAvgLampPositions(void) {
	double dist;
	int idx;
	// moving average를 못 구할 파라미터 세팅이면 현재 hot position 리턴
	if (m_avg_window_len < 0 || m_center.num <= 0 || m_th_avg < 0.0)
		return;

	for (idx = 0; idx < m_center.num; idx++) {
		// 윈도우보다 작게 샘플이 모였을 경우 위도우 크기 조절하며 average 구하려 샘플 개수 조절
		if (m_center.avg_sample_num[idx] < m_avg_window_len)
			m_center.avg_sample_num[idx]++;

		if (m_center.avg_sample_num[idx] == 1) { // 첫 번째 샘플일 경우 지금 검색된 hot position으로 결정
			m_center.avg_center[idx] = m_center.center[idx];
		}
		else {
			dist = sqrt((m_center.avg_center[idx].x - m_center.center[idx].x) * (m_center.avg_center[idx].x - m_center.center[idx].x)
				+ (m_center.avg_center[idx].y - m_center.center[idx].y) * (m_center.avg_center[idx].y - m_center.center[idx].y));
			// 이번 샘플이 일정거리 이내이면 recursive formula로 moving average 구하기 
			if (dist <= m_th_avg) {
				m_center.avg_center[idx].x = 
					(float)((m_center.avg_center[idx].x) * (m_center.avg_sample_num[idx] - 1) + m_center.avg_center[idx].x) / (float)m_center.avg_sample_num[idx];
				m_center.avg_center[idx].y = 
					(float)((m_center.avg_center[idx].y) * (m_center.avg_sample_num[idx] - 1) + m_center.avg_center[idx].y) / (float)m_center.avg_sample_num[idx];
			}
			else { // 임계거리를 벗어나면 새로운 위치를 시작점으로 다시 시작
				m_center.avg_center[idx] = m_center.center[idx];
				m_center.avg_sample_num[idx] = 1;
			}
		}
	}

	// boundary center case
	Point2f pt = GetBoundaryCenter();
	idx = MAX_LAMP_NUM;
	// 윈도우보다 작게 샘플이 모였을 경우 위도우 크기 조절하며 average 구하려 샘플 개수 조절
	if (m_center.avg_sample_num[idx] < m_avg_window_len)
		m_center.avg_sample_num[idx]++;

	if (m_center.avg_sample_num[idx] == 1) { // 첫 번째 샘플일 경우 지금 검색된 hot position으로 결정
		m_center.avg_center[idx] = pt;
	}
	else {
		dist = sqrt((m_center.avg_center[idx].x - pt.x) * (m_center.avg_center[idx].x - pt.x)
			+ (m_center.avg_center[idx].y - pt.y) * (m_center.avg_center[idx].y - pt.y));
		// 이번 샘플이 일정거리 이내이면 recursive formula로 moving average 구하기 
		if (dist <= m_th_avg) {
			m_center.avg_center[idx].x =
				(float)((m_center.avg_center[idx].x) * (m_center.avg_sample_num[idx] - 1) + pt.x) / (float)m_center.avg_sample_num[idx];
			m_center.avg_center[idx].y =
				(float)((m_center.avg_center[idx].y) * (m_center.avg_sample_num[idx] - 1) + pt.y) / (float)m_center.avg_sample_num[idx];
		}
		else { // 임계거리를 벗어나면 새로운 위치를 시작점으로 다시 시작
			m_center.avg_center[idx] = pt;
			m_center.avg_sample_num[idx] = 1;
		}
	}

	// centroid case
	idx = MAX_LAMP_NUM+1;
	pt = m_center.centroid;
	// 윈도우보다 작게 샘플이 모였을 경우 위도우 크기 조절하며 average 구하려 샘플 개수 조절
	if (m_center.avg_sample_num[idx] < m_avg_window_len)
		m_center.avg_sample_num[idx]++;

	if (m_center.avg_sample_num[idx] == 1) { // 첫 번째 샘플일 경우 지금 검색된 hot position으로 결정
		m_center.avg_center[idx] = pt;
	}
	else {
		dist = sqrt((m_center.avg_center[idx].x - pt.x) * (m_center.avg_center[idx].x - pt.x)
			+ (m_center.avg_center[idx].y - pt.y) * (m_center.avg_center[idx].y - pt.y));
		// 이번 샘플이 일정거리 이내이면 recursive formula로 moving average 구하기 
		if (dist <= m_th_avg) {
			m_center.avg_center[idx].x =
				(float)((m_center.avg_center[idx].x) * (m_center.avg_sample_num[idx] - 1) + pt.x) / (float)m_center.avg_sample_num[idx];
			m_center.avg_center[idx].y =
				(float)((m_center.avg_center[idx].y) * (m_center.avg_sample_num[idx] - 1) + pt.y) / (float)m_center.avg_sample_num[idx];
		}
		else { // 임계거리를 벗어나면 새로운 위치를 시작점으로 다시 시작
			m_center.avg_center[idx] = pt;
			m_center.avg_sample_num[idx] = 1;
		}
	}
}


/**
 * @fn	Point2f CHeadlampFC::GetLampCenter(uint32_t idx, bool isAppliedAvg)
 *
 * @brief	인덱스에 해당하는 램프 중심점 찾기
 *
 * @author	Ryu
 * @date	2019-12-04
 *
 * @param	idx				찾고자 하는 램프 index
 * @param	isAppliedAvg	average filter 적용된 위치을 받을지 아닐지 
 *							true or false(default value)
 * @returns	Point2f			램프 중심 위치
 *
 *
 */

Point2f CHeadlampFC::GetLampCenter(uint32_t idx, bool isAppliedAvg/*=false*/) {
	if(isAppliedAvg && m_center.num>0)
		return m_center.avg_center[(idx < m_center.num) ? idx : 0];
	else
		return m_center.center[(idx < m_center.num) ? idx : 0]; 
}


/**
 * @fn	Point2f CHeadlampFC::GetLampCenterSizeOrder(uint32_t order, bool isAppliedAvg)
 *
 * @brief	램프 불빛의 크기 순으로 램프 위치 받기
 *
 * @author	Ryu
 * @date	2019-12-04
 *
 * @param	order			램프 불빛의 크기 순(0이 제일 큼>1>2... >n)
 * @param	isAppliedAvg	average filter 적용된 위치을 받을지 아닐지
 *							true or false(default value)
 * @returns	Point2f			램프 중심 위치
 *
 *
 */

Point2f CHeadlampFC::GetLampCenterSizeOrder(uint32_t order, bool isAppliedAvg/*=false*/) {
	if (isAppliedAvg && m_center.num > 0)
		return m_center.avg_center[m_center.order[(order < m_center.num) ? order : 0]];
	else
		return m_center.center[m_center.order[(order < m_center.num) ? order : 0]];
}

/**
 * @fn	Point2f CHeadlampFC::GetBoundaryCenter(bool isAppliedAvg)
 *
 * @brief	램프를 전부 포함하는 사각박스의 중심점 찾기
 *
 * @author	Ryu
 * @date	2019-12-04
 *
 * @param	isAppliedAvg	average filter 적용된 위치을 받을지 아닐지
 *							true or false(default value)
 * @returns	Point2f			램프 중심 위치
 *
 *
 */

Point2f CHeadlampFC::GetBoundaryCenter(bool isAppliedAvg/*=false*/) {
	if (isAppliedAvg && m_center.num > 0)
		return m_center.avg_center[MAX_LAMP_NUM];
	else
	{
		if ( m_center.boundary.x == m_inSize.width && m_center.boundary.y == m_inSize.height )
			return GetLampCenterSizeOrder(0) ;
		else
			return Point2f(m_center.boundary.x + m_center.boundary.width / 2, m_center.boundary.y + m_center.boundary.height / 2);
	}
}


/**
 * @fn	Point2f CHeadlampFC::GetLampCentroid(bool isAppliedAvg)
 *
 * @brief	찾아진 모든 램프의 무게 중심점 찾기
 *
 * @author	Ryu
 * @date	2019-12-04
 *
 * @param	isAppliedAvg	average filter 적용된 위치을 받을지 아닐지
 *							true or false(default value)
 * @returns	Point2f			램프 중심 위치
 *
 *
 */

Point2f CHeadlampFC::GetLampCentroid(bool isAppliedAvg/*=false*/) {
	if (isAppliedAvg && m_center.num > 0)
		return m_center.avg_center[MAX_LAMP_NUM+1];
	else
		return m_center.centroid;
}
