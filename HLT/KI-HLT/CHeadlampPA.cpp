#include "stdafx.h"
#include "CHeadlampPA.h"


/** @brief	Discrete approximation to Gaussian function with sigma=1.0 (1/16) */
int32_t gau3_coef[9] = { 1, 2, 1, 2, 4, 2, 1, 2, 1 };

/** @brief	Discrete approximation to Gaussian function with sigma=1.0 (1/273) */
int32_t gau5_coef[25] = { 1, 4, 7, 4, 1, 4, 16, 26, 16, 4, 7, 26, 41, 26, 7, 4, 16, 26, 16, 4, 1, 4, 7, 4, 1 };


/**
 * @fn	CHeadlampPA::CHeadlampPA(Size2i size)
 *
 * @brief	Constructor
 *
 * @author	Ryu
 * @date	2019-07-26
 *
 * @param	size	input image size.
 */

CHeadlampPA::CHeadlampPA(Size2i size)
{
	m_nPrLv = 0; // Maximum Pyramid level (0~4, 0: no buffer)
	m_hp_avg_window_len = 1;	 // hot position을 average할 샘플 개 수
	m_hp_avg_sample_num = 0;	 // 현재까지 모인 샘플의 수(hot position을 average에 쓸 수 있게)
	m_hp_th_avg = 0.0;			 //  hot position의 average로 구하지 않을 거리 임계치
	// 일정 거리 이상으로 멀어지면 램프가 움직인 것으로 생각하고 hot position jump 허용

	m_cp_avg_window_len = 1; // Cross point를 average할 샘플 개 수
	m_cp_avg_sample_num = 0; // 현재까지 모인 샘플의 수(Cross point을 average에 쓸 수 있게)
	m_cp_th_avg = 0.0;	 //  Cross point의 average로 구하지 않을 거리 임계치
	// 일정 거리 이상으로 멀어지면 램프가 움직인 것으로 생각하고 Cross point jump 허용

	SetImgSize(size);
	GenPyramidBuf();
//	CreateBinaryBuf(size);
	srand(time(NULL)); // for init. rand()
}

CHeadlampPA::CHeadlampPA()
{
	m_nPrLv = 0; // Maximum Pyramid level (0~4, 0: no buffer)
	m_hp_avg_window_len = 1;	 // hot position을 average할 샘플 개 수
	m_hp_avg_sample_num = 0;	 // 현재까지 모인 샘플의 수(hot position을 average에 쓸 수 있게)
	m_hp_th_avg = 0.0;			 //  hot position의 average로 구하지 않을 거리 임계치
	// 일정 거리 이상으로 멀어지면 램프가 움직인 것으로 생각하고 hot position jump 허용

	m_cp_avg_window_len = 1; // Cross point를 average할 샘플 개 수
	m_cp_avg_sample_num = 0; // 현재까지 모인 샘플의 수(Cross point을 average에 쓸 수 있게)
	m_cp_th_avg = 0.0;	 //  Cross point의 average로 구하지 않을 거리 임계치
}
void CHeadlampPA::initial(Size2i size)
{
	m_nPrLv = 0; // Maximum Pyramid level (0~4, 0: no buffer)
	m_hp_avg_window_len = 1;	 // hot position을 average할 샘플 개 수
	m_hp_avg_sample_num = 0;	 // 현재까지 모인 샘플의 수(hot position을 average에 쓸 수 있게)
	m_hp_th_avg = 0.0;			 //  hot position의 average로 구하지 않을 거리 임계치
	// 일정 거리 이상으로 멀어지면 램프가 움직인 것으로 생각하고 hot position jump 허용

	m_cp_avg_window_len = 1; // Cross point를 average할 샘플 개 수
	m_cp_avg_sample_num = 0; // 현재까지 모인 샘플의 수(Cross point을 average에 쓸 수 있게)
	m_cp_th_avg = 0.0;	 //  Cross point의 average로 구하지 않을 거리 임계치
	// 일정 거리 이상으로 멀어지면 램프가 움직인 것으로 생각하고 Cross point jump 허용

	SetImgSize(size);
	GenPyramidBuf();
	//CreateBinaryBuf(size);
	srand(time(NULL)); // for init. rand()
}

/**
 * @fn	CHeadlampPA::~CHeadlampPA()
 *
 * @brief	destructor
 *
 * @author	Ryu
 * @date	2019-07-26
 *
 */

CHeadlampPA::~CHeadlampPA()
{

}

/**
 * @fn	void CHeadlampPA::SetImage(cv::Mat& img)
 *
 * @brief	Sets input images into the member variables
 *
 * @author	Ryu
 * @date	2019-07-26
 *
 * @param [in,out]	img	The input image.
 */

void CHeadlampPA::SetImage(cv::Mat& img)
{
	// assign input image into our member variable
	m_ImgPyramid[0] = img;
}

/**
 * @fn	void CHeadlampPA::GenPyramidBuf()
 *
 * @brief	Generates pyramid buffers
 *
 * @author	Ryu
 * @date	2019-07-26
 */

void CHeadlampPA::GenPyramidBuf()
{
	int32_t w, h;
	if (m_inSize.width <= 0 || m_inSize.height <= 0)
		return;
		
	w = m_inSize.width; h = m_inSize.height;

	/// buffer generation
	m_nPrLv = 0;
	for (int loop = 1; loop < MAX_LV_PYRAMID; loop++) {
		w = w >> 1; h = h >> 1;
		if (w > 0 && h > 0) {
			m_ImgPyramid[loop].create(h, w, CV_16UC1); /// unsigend 16bits int with ch 1
			m_nPrLv = loop;
		}
	}
}

/**
 * @fn	bool CHeadlampPA::GenPyramid()
 *
 * @brief	Generates pyramid images
 *
 * @author	Ryu
 * @date	2019-07-26
 *
 * @returns	True if it succeeds, false if it fails.
 */

bool CHeadlampPA::GenPyramid()
{
	if (m_ImgPyramid[0].empty() || m_ImgPyramid[0].rows != m_inSize.height || m_ImgPyramid[0].cols != m_inSize.width || m_nPrLv==0)
		return false;

	uchar* src1_data;
	uint16_t* src2_data;
	uint16_t* dst_data;
	uint16_t* pbackup;
	int32_t cols, rows;
	int32_t isOdd;
	int32_t r, c;
	
	/// generate Lv1 from Lv0
	isOdd = m_ImgPyramid[0].cols % 2; /// source image width가 홀수인지 검사
	src1_data = m_ImgPyramid[0].data;
	dst_data = (uint16_t*)m_ImgPyramid[1].data;
	cols = m_ImgPyramid[1].cols;
	rows = m_ImgPyramid[1].rows;

	for (r = 0; r < rows; r++){
		pbackup = dst_data;
		for (c = 0; c < cols; c++) {
			*dst_data = *(src1_data++);
			*(dst_data++) += *(src1_data++);

		}
		if (isOdd) src1_data++;
		dst_data = pbackup;
		for (c = 0; c < cols; c++) {
			*dst_data += *(src1_data++);
			*(dst_data++) += *(src1_data++);
		}
		if (isOdd) src1_data++;
	}
	/// generate Lv2 to LvN
	for (int loop = 2; loop <= m_nPrLv; loop++) {
		isOdd = cols % 2; /// 지난번 dst image가 src가 되므로... src width가 홀수인지 검사
		src2_data = (uint16_t*)m_ImgPyramid[loop - 1].data;
		dst_data = (uint16_t*)m_ImgPyramid[loop].data;
		cols = m_ImgPyramid[loop].cols;
		rows = m_ImgPyramid[loop].rows;

		for (int r = 0; r < rows; r++) {
			pbackup = dst_data;
			for (int c = 0; c < cols; c++) {
				*dst_data = *(src2_data++);
				*(dst_data++) += *(src2_data++);

			}
			if (isOdd) src2_data++;
			dst_data = pbackup;
			for (int c = 0; c < cols; c++) {
				*dst_data += *(src2_data++);
				*(dst_data++) += *(src2_data++);
			}
			if (isOdd) src2_data++;
		}
	}

	return true;
}

/**
 * @fn	int32_t CHeadlampPA::SearchHotPos(kernel_type type, uint32_t margin)
 *
 * @brief	가장 밝은 위치 찾기(복수 검색 가능)
 * 			내부적으로 피라미드 이미지를 생성하여 단일 픽셀로 후보위치를 찾고 찾아진 후보 위치 주변을 kernel을 적용 검색하여 가장 밝은 위치 결정
 *
 * @author	Ryu
 * @date	2019-07-28
 *
 * @param	type  	convolution kernel의 type(AVR3X3,AVR5X5,	AVR7X7,AVR9X9,GAU3X3,GAU5X5)
 * 					e.g, AVR3X3: average filter kernel 3x3, GAU3X3: Gaussian filter kernel 3x3.
 * @param	margin	검색 영역 margin, 0(=default)이면 알고리즘 찾은 검색영역에 마진없이 검색.
 *
 * @returns	밝은 픽셀의 수(최대 밝기와 같은 위치의 수)
 */

int32_t CHeadlampPA::SearchHotPos(kernel_type type, uint32_t margin/*=0*/)
{
	// No Pyramid buffers are not available
	if (m_nPrLv == 0) return 0;
	// Genenate Pyramid Images
	if (!GenPyramid()) return 0;
	// Find Maximum value and the position(s) from entire image of the LvN

	 ;


	Rect roi = Rect(0 >> m_nPrLv, 0 >> m_nPrLv, m_inSize.width >> m_nPrLv, m_inSize.height >> m_nPrLv);

	//Rect roi = Rect(ma->m_stParam.rtROI.x >> m_nPrLv, ma->m_stParam.rtROI.y >> m_nPrLv, 
//		            ma->m_stParam.rtROI.width >> m_nPrLv, ma->m_stParam.rtROI.height >> m_nPrLv);


	//imshow("0", m_ImgPyramid[0]) ;
	//imshow("1", m_ImgPyramid[1]) ;
	//imshow("2", m_ImgPyramid[2]) ;
	//imshow("3", m_ImgPyramid[3]) ;


	int32_t max_value = FindMax(m_nPrLv, roi, m_max_hlevel);
	if (max_value < 0) return 0;

	m_max_org.max_value = -1;
	Rect rect;
	for (int loop = 0; loop < m_max_hlevel.num_pos; loop++) {
		rect = GetSearchArea(m_nPrLv, 0, margin, m_max_hlevel.pos[loop]);
		max_value = FindMaxWindow(rect, type, m_max_org);
	}

	return m_max_org.num_pos; // return # of pos
}

/**
 * @fn	int32_t CHeadlampPA::FindMax(int32_t level, Rect roi, max_position& max_pos)
 *
 * @brief	Searches for the maximum pixel value and its position (including the tie pixels)
 *
 * @author	Ryu
 * @date	2019-07-27
 *
 * @param 		  	level  	The image level
 * @param 		  	roi	   	ROI(search area)
 * @param [in,out]	max_pos	The maximum position
 * 							같은 maximum value를 갖는 다수의 위치를 저장(최대 TIE_NUM까지)
 *
 * @returns	The found maximum.
 */

int32_t CHeadlampPA::FindMax(int32_t level, Rect roi, max_position& max_pos)
{
	Mat img = m_ImgPyramid[level];
	int32_t img_width = img.cols;
	/// ROI영역이 이미지 영역을 벗어나면 이미지 전체영역을 검색 대상으로 Set
	if (roi.x < 0 || roi.y < 0 || roi.width <= 0 || roi.height <= 0 || roi.x + roi.width >  img.cols || roi.y + roi.height > img.rows) {
		roi.x = roi.y = 0;
		roi.width = img_width;
		roi.height = img.rows;
	}

	int32_t r, c, offset; /// 
	
	int32_t max_value = -1;
	int32_t value;
	int32_t pos_idx=0;

	if (level == 0) { // original -> 1byte data
		uchar* data = img.data;
		offset = (roi.y - 1) * img_width;
		for (r = roi.y; r < roi.height; r++) {
			offset += img_width;
			for (c = roi.x; c < roi.width; c++) {
				value = *(data + offset + c);
				if (value > max_value) {
					max_value = value;
					pos_idx = 0;
					max_pos.pos[pos_idx].x = c;
					max_pos.pos[pos_idx].y = r;
				}
				else if (value == max_value) {
					pos_idx++;
					if (pos_idx < MAX_LV_PYRAMID) {
						max_pos.pos[pos_idx].x = c;
						max_pos.pos[pos_idx].y = r;
					}
				}
			}
		}
	}
	else { // Lv1 or higher -> 2bytes data
		uint16_t* data = (uint16_t *)img.data;
		offset = (roi.y - 1) * img_width;
		for (r = roi.y; r < roi.y + roi.height; r++) {
			offset += img_width;
			for (c = roi.x; c < roi.x + roi.width; c++) {
				value = *(data + offset + c);
				if (value > max_value) {
					max_value = value;
					pos_idx = 0;
					max_pos.pos[pos_idx].x = c;
					max_pos.pos[pos_idx].y = r;
				}
				else if (value == max_value) {
					pos_idx++;
					if (pos_idx < MAX_LV_PYRAMID) {
						max_pos.pos[pos_idx].x = c;
						max_pos.pos[pos_idx].y = r;
					}
				}
			}
		}
	}

	max_pos.max_value = max_value;
	max_pos.num_pos = pos_idx+1;
	
	return max_value;
}

/**
 * @fn	Rect CHeadlampPA::GetSearchArea(uint32_t src_lv, uint32_t dst_lv, uint32_t margin, Point2i pos, Rect roi)
 *
 * @brief	다른 피라미드 이미지 레벨에서의 pos가 포함되는 영역과 margin을 더하여 검색구간으로 결정하는 함수
 *
 * @author	Ryu
 * @date	2019-07-27
 *
 * @param	src_lv	Pyramid level of Source image
 * @param	dst_lv	Pyramid level of Destination image(image to be serarched)
 * @param	margin	The search margin.
 * @param	pos   	검색구간을 결정하기 위한 soruce image상의 위치
 * @param	roi   	The roi.
 *
 * @returns	결정된 dst에서의 검색 영역(이미지 영역을 벗어나는지는 확인되지 않음)
 */

Rect CHeadlampPA::GetSearchArea(uint32_t src_lv, uint32_t dst_lv, uint32_t margin, Point2i pos)
{
	Rect rect;
	int32_t diff;
	if (src_lv > dst_lv) { /// dst가 src보다 고해상도
		diff = src_lv - dst_lv;
		rect.x = (pos.x << diff) -margin;
		rect.y = (pos.y << diff) - margin;
		rect.width = rect.height = (1 << diff) +margin;
	}
	else if (src_lv == dst_lv) { /// dst와 src가 같은 해상도
		rect.x = pos.x - margin;
		rect.y = pos.y - margin;
		rect.width = rect.height = margin;
	}
	else { // / dst가 src보다 저해상도
		diff = dst_lv - src_lv;
		rect.x = (pos.x >> diff) - margin;
		rect.y = (pos.y >> diff) - margin;
		rect.width = rect.height = margin;
	}

	return rect;
}

/**
 * @fn	int32_t CHeadlampPA::FindMaxWindow(Rect rect, kernel_type type, max_position& out)
 *
 * @brief	Searches for the first maximum window
 * 			검색구간(rect)에 kernel에 의한 convolution값이 최대인 첫번째 위치를 out 위치에 저장
 * 			out에 미리 저장된 max_value보다 작은 경우 저장되지 않고 큰 경우는 기존 max_value를 대체하고 저장, 
 * 			max_value와 같은 경우 버퍼공간내에서 저장됨
 * 			kernel은 연산의 효율성을 위해서 normalization되지 않았으므로 복수개의 위치를 순차적으로 검색하는 경우 
 * 			동일한 type을 사용하여야 	정확하게 max_value와 그 위치를 찾을 수 있음
 * 			out은 최초 이 함수 사용시 max_value를 음수로 초기화 하여야 정상적으로 최대값을 찾을 수 있음
 *
 * @author	Ryu
 * @date	2019-07-28
 *
 * @param 		  	rect	이미지에서의 검색 영역
 * @param 		  	type	convolution kernel의 type(AVR3X3,AVR5X5,	AVR7X7,AVR9X9,GAU3X3,GAU5X5)
 * 							e.g, AVR3X3: average filter kernel 3x3, GAU3X3: Gaussian filter kernel 3x3
 * @param [in,out]	out 	(검색한 maximum값이 out의 현재 max_value보다 큰 경우) 검색한 maximum window값 저장소
 * 							주의! out이 적당히 초기화 되어 있어야 정상적으로 최대값을 저장할 수 있음
 *
 * @returns	The found maximum window.
 */

int32_t CHeadlampPA::FindMaxWindow(Rect rect, kernel_type type, max_position& out)
{
	uchar* data = m_ImgPyramid[0].data;
	int32_t img_width = m_ImgPyramid[0].cols;
	Rect img_rect(0, 0, img_width, m_ImgPyramid[0].rows);
	int32_t half_size;
	int32_t* kernel = NULL;
	int32_t r, c, i, j;
	int32_t value, max_value = -1; 
	int32_t offset, kernel_idx;
	Point2i pos;
	int32_t ret_flag = -1; // 검색에서 찾은 max값이 out에 저장되지 못하는 경우 -max_value를 출력하기 위한 flag

	switch (type){
	case AVR3X3:
		half_size = 1;
		break;
	case AVR5X5:
		half_size = 2;
		break;
	case AVR7X7:
		half_size = 3;
		break;
	case AVR9X9:
		half_size = 4;
		break;
	case GAU3X3:
		half_size = 1;
		kernel = gau3_coef;
		break;
	case GAU5X5:
		half_size = 2;
		kernel = gau5_coef;
		break;
	default:
		return -1; // No kernel defined
	}

	/// filter 검색 구간 정의(이미지 영역 넘지 않도록 조절 포함)
	Rect sch_rect(rect.x - half_size, rect.y - half_size, rect.width+2*half_size, rect.height+2*half_size);
	sch_rect &= img_rect;
	// kernel 씌워서 최대값 위치 찾기, 속도를 조금이라도 빠르게 하기 위해서 kernel에 따라 코드 풀어서 작성
	if (kernel == NULL) { // Kernel이 average인 경우
		for (r = sch_rect.y + half_size; r < sch_rect.y + sch_rect.height -half_size; r++) {
			for (c = sch_rect.x + half_size; c < sch_rect.x + sch_rect.width - half_size; c++) {
				value = 0;
				for (i = -half_size; i <= half_size; i++) {
					offset = (r + i) * img_width + c;
					for (j = -half_size; j <= half_size; j++) {
						value += *(data + offset + j);
					}
				}
				if (value > max_value) {
					max_value = value;
					pos.x = c;
					pos.y = r;
				}
			}
		}
	}
	else { // Gaussian Kernel
		for (r = sch_rect.y + half_size; r < sch_rect.y + sch_rect.height - half_size; r++) {
			for (c = sch_rect.x + half_size; c < sch_rect.x + sch_rect.width - half_size; c++) {
				value = kernel_idx = 0;
				for (i = -half_size; i <= half_size; i++) {
					offset = (r + i) * img_width + c;
					for (j = -half_size; j <= half_size; j++) {
						value += *(data + offset + j)*kernel[kernel_idx++];
					}
				}
				if (value > max_value) {
					max_value = value;
					pos.x = c;
					pos.y = r;
				}
			}
		}
	}
	// out에 저장된 max_value보다 크거나 같은 경우만 위치 저장
	if (out.max_value < max_value) {
		out.max_value = max_value;
		out.num_pos = 1;
		out.pos[0].x = pos.x;
		out.pos[0].y = pos.y;
		ret_flag = 1; // 검색에서 찾은 max값이 out에 저장되었으므로 + flag로 전환
	}
	// max_value와 같은 값이고 저장 공간이 있는 경우만 저장 시도
	else if ((out.max_value == max_value) && (out.num_pos < TIE_NUM)) {
		j = 1; // 같은 위치가 저장된 적이 있는지 확인하기 위한 변수로 사용
		for (i = 0; i < out.num_pos; i++) {
			if (out.pos[i].x == pos.x && out.pos[i].y == pos.y) {
				j = 0; // 동일 위치 발견
				break;
			}
		}
		if (j) { // 동일 위치가 저장되지 않은 경우 -> 위치 저장, 저장 개수 증가
			out.pos[out.num_pos].x = pos.x;
			out.pos[out.num_pos].y = pos.y;
			out.num_pos++;
			ret_flag = 1; // 검색에서 찾은 max값이 out에 저장되었으므로 + flag로 전환
		}
	}

	return ret_flag*max_value;
}

/**
 * @fn	bool CHeadlampPA::FindHREdge(int32_t level, int32_t step, kernel_type type, edge_info& einfo)
 *
 * @brief	Search Horizontal Rising Edge(search in vertial direction to find horizontal edge)
 * 			
 * @author	Ryu
 * @date	2019-08-15
 *
 * @param 		  	level	Pyramid image level
 * @param 		  	step	x방향으로 몇 픽셀씩 뛰면서 에지 검사할지
 *							1이면 1픽셀씩 이동하면서(즉 모든 컬럼 검사) 검사, 2부터 샘플 검사가 됨
 * @param 		  	type	convolution kernel의 type(supported kernels: AVR3X3, AVR5X5, NONE)
 * 							e.g, AVR3X3: average filter kernel 3x3으로 정의된 값이지만 1-D로 검사하므로 3x1에 해당함
 *								 NONE은 필터에 의한 필터링 없이 픽셀값 그대로 사용
 * @param [out]		einfo 	세로방향으로 검색한 최대 edge위치 정보가 저장되는 저장소
 * 							EDGE_POS_NUM(=1280)개 까지만 저장됨(버퍼 넘는지 검사 안함)
 *
 * @returns	성공: true, 실패: false
 */

bool CHeadlampPA::FindHREdge(int32_t level, Rect roi, int32_t step, kernel_type type, edge_info& einfo)
{
	if (level == 0)
		return FindHREdgeLv0(step, roi, type, einfo);

	int32_t k_size, half_size;
	Mat img = m_ImgPyramid[level];
	int32_t img_width = img.cols;
	int32_t img_height = img.rows;
	uint16_t* data = (uint16_t*)img.data;
	int32_t idx = 0;
	int32_t max_diff = 0;
	int32_t x, y, max, diff;

	int32_t c, r, loop;
	int32_t p0, p1;

	/// ROI영역이 이미지 영역을 벗어나면 이미지 전체영역을 검색 대상으로 Set
	if (roi.x < 0 || roi.y < 0 || roi.width <= 0 || roi.height <= 0 || roi.x + roi.width >  img_width || roi.y + roi.height > img_height) {
		roi.x = roi.y = 0;
		roi.width = img_width;
		roi.height = img_height;
	}

	switch (type) {
	case AVR3X3:

		k_size = 3;
		half_size = 1;
		break;
	case AVR5X5:
		k_size = 5;
		half_size = 2;
		break;
	case NONE:
		k_size = 0;
		half_size = 0;
		break;
	default:
		return false;
	}

	for (c = roi.x; c < roi.x+ roi.width; c += step) {
		//  커널 사이즈 고려한 p0, p1 초기화
		p0 = p1 = 0;
		for (loop = 0; loop < k_size; loop++) {
			p0 += *(data + loop * img_width + c);
			p1 += *(data + (loop+1) * img_width + c);
		}
		// 1차 미분 & 최대 diff를 갖는 위치 찾기
		max = -1;
		for (r = roi.y+half_size; r < roi.y+roi.height-2-half_size; r++) {
			diff = p1 - p0;
			if (diff > max) {
				max = diff; x = c; y = r;
			}
			p0 += *(data + (r + half_size + 1) * img_width + c) -*(data + (r - half_size) * img_width + c);
			p1 += *(data + (r + half_size + 2) * img_width + c) - *(data + (r - half_size + 1) * img_width + c);
		}
		diff = p1 - p0;
		if (diff > max) {
			max = diff; x = c; y = r;
		}
		if (max > 0) {
			einfo.pos[idx].x = x;
			einfo.pos[idx].y = y;
			einfo.diff[idx++] = diff;
			if (max > max_diff)
				max_diff = max;
		}
	}
	einfo.num = idx;
	einfo.max_diff = max_diff;
	
	return true;
}

/**
 * @fn	bool CHeadlampPA::FindHREdgeLv0(int32_t step, kernel_type type, edge_info& einfo)
 *
 * @brief	Search Horizontal Rising Edge at Pyramid level 0(search in vertial direction to find horizontal edge)
 *			피라이드 이미지 level 0 (원본 영상)에서 가로성분 edge 검출 (rising 에지만 검색)
 *
 * @author	Ryu
 * @date	2019-08-15
 *
 * @param 		  	step	x방향으로 몇 픽셀씩 뛰면서 에지 검사할지
 *							1이면 1픽셀씩 이동하면서(즉 모든 컬럼 검사) 검사, 2부터 샘플 검사가 됨
 * @param 		  	type	convolution kernel의 type(AVR3X3,AVR5X5,	NONE)
 * 							e.g, AVR3X3: average filter kernel 3x3으로 정의된 값이지만 1-D로 검사하므로 3x1에 해당함
 *								 NONE은 필터에 의한 필터링 없이 픽셀값 그대로 사용
 * @param [out]		einfo 	세로방향으로 검색한 최대 edge위치 정보가 저장되는 저장소
 * 							EDGE_POS_NUM(=1024)개 까지만 저장됨(버퍼 넘는지 검사 안함)
 *
 * @returns	성공: true, 실패: false
 */

bool CHeadlampPA::FindHREdgeLv0(int32_t step, Rect roi, kernel_type type, edge_info& einfo)
{
	int32_t k_size, half_size;
	Mat img = m_ImgPyramid[0];
	int32_t img_width = img.cols;
	int32_t img_height = img.rows;
	uint8_t* data = (uint8_t*)img.data;
	int32_t idx = 0;
	int32_t max_diff = 0;
	int32_t x, y, max, diff;

	int32_t c, r, loop;
	int32_t p0, p1;

	/// ROI영역이 이미지 영역을 벗어나면 이미지 전체영역을 검색 대상으로 Set
	if (roi.x < 0 || roi.y < 0 || roi.width <= 0 || roi.height <= 0 || roi.x + roi.width >  img_width || roi.y + roi.height > img_height) {
		roi.x = roi.y = 0;
		roi.width = img_width;
		roi.height = img_height;
	}

	switch (type) {
	case AVR3X3:
		k_size = 3;
		half_size = 1;
		break;
	case AVR5X5:
		k_size = 5;
		half_size = 2;
		break;
	case NONE:
		k_size = 0;
		half_size = 0;
		break;
	default:
		return false;
	}


	for (c = roi.x; c < roi.x + roi.width; c += step) {
		//  커널 사이즈 고려한 p0, p1 초기화
		p0 = p1 = 0;
		for (loop = 0; loop < k_size; loop++) {
			p0 += *(data + loop * img_width + c);
			p1 += *(data + (loop + 1) * img_width + c);
		}
		// 1차 미분 & 최대 diff를 갖는 위치 찾기
		max = -1;
		for (r = roi.y + half_size; r < roi.y + roi.height - 2 - half_size; r++) {
			diff = p1 - p0;
			if (diff > max) {
				max = diff; x = c; y = r;
			}
			p0 += *(data + (r + half_size + 1) * img_width + c) - *(data + (r - half_size) * img_width + c);
			p1 += *(data +	(r + half_size + 2) * img_width + c) - *(data + (r - half_size + 1) * img_width + c);
		}
		diff = p1 - p0;
		if (diff > max) {
			max = diff; x = c; y = r;
		}
		if (max > 0) {
			einfo.pos[idx].x = x;
			einfo.pos[idx].y = y;
			einfo.diff[idx++] = max;
			if (max > max_diff)
				max_diff = max;
		}
	}
	einfo.num = idx;
	einfo.max_diff = max_diff;

	return true;
}

/**
 * @fn	void CHeadlampPA::FilterEdge(edge_info& einfo, kernel_type type)
 *
 * @brief	edge 검출 결과의 y방향 위치값 average 필터링
 *			
 *
 * @author	Ryu
 * @date	2019-08-15
 *
 * @param [in,out]	einfo 	세로방향으로 검색한 최대 edge위치 정보가 저장되는 저장소
 * 							필터링하여 업데이트 됨
 * @param 		  	type	convolution kernel의 type(AVR3X3,AVR5X5,	NONE)
 * 							e.g, AVR3X3: average filter kernel 3x3으로 정의된 값이지만 1-D로 검사하므로 3x1에 해당함
 *								 NONE은 필터에 의한 필터링 없이 픽셀값 그대로 사용
 *
 * @returns	None
 */

void CHeadlampPA::FilterEdge(edge_info& einfo, kernel_type type) {

	int32_t k_size, half_size, prev_size, loop;
	double avgY = 0.0;

	switch (type) {
	case AVR3X3:
		k_size = 3;
		half_size = 1;
		break;
	case AVR5X5:
		k_size = 5;
		half_size = 2;
		break;
	case NONE:
		k_size = 0;
		half_size = 0;
		break;
	default:
		return;
	}

	// 필터링이 필요없음
	if ((einfo.num < k_size) || (k_size == 0))
		return;

	prev_size = k_size - 1;

	// recursive formula로 moving average 구하기 
	for (loop = 0; loop < k_size - 1; loop++) {
		avgY += einfo.pos[loop].y;
	}
	avgY = avgY / (double)prev_size;
	for (loop = k_size - 1; loop < einfo.num; loop++) {
		avgY = (double)(avgY * prev_size + einfo.pos[loop].y) / (double)k_size;
		einfo.pos[loop - half_size].y = (int32_t)avgY;
	}

}


/**
 * @fn	int32_t CHeadlampPA::RemoveWeakEdge(edge_info& einfo, int32_t th_diff, int32_t th_Yjump)
 *
 * @brief	임계치 th보다 diff가 작으면 edge정보에서 삭제
 *			
 *
 * @author	Ryu
 * @date	2019-08-15
 *
 * @param [in, out]	einfo 		검색된 edge정보가 저장되어 있는 저장소
 * 								임계치보다 크거나 같은 edge정보는 einfo에 그대로 남겨짐
 * @param 		  	th_diff		임계치, th_diff보다 작은 1차미분 값을 갖는 edge 정보는 삭제됨
 * @param 		  	th_Yjump	임계치, 좌우 에지 Y 위치와 편차가 큰 에지를 삭제하기 위한 값(in PIXEL)
 *
 * @returns	삭제되지 않고 남은 edge정보의 개수
 */
 
int32_t CHeadlampPA::RemoveWeakEdge(edge_info& einfo, int32_t th_diff, int32_t th_Yjump) {
	
	// edge정보의 개수가 3개 이하이면 처리 안함
	if (einfo.num < 3)
		return einfo.num;
	//  임계치 th가 max_diff보다 크면 모두 삭제
	if (th_diff > einfo.max_diff) {
		einfo.num = 0; einfo.max_diff = 0;
		return 0;
	}
	// 임계치 th보다 큰 edge만 남기고 삭제
	int32_t loop;
	int32_t diffY1, diffY2;
	if (einfo.diff[0] < th_diff) {
		einfo.pos[0].x *= -1;
	}
	// 옆 에지와 많이 튀는 에지는 제외코자 비교
	diffY1 = einfo.pos[0].y - einfo.pos[1].y;
	if (diffY1 < 0) diffY1 = -diffY1;
	if (diffY1 >= th_Yjump)
		einfo.pos[0].x *= -1;

	for (loop = 1; loop < einfo.num-1; loop++) {
		if (einfo.diff[loop] < th_diff) {
			einfo.pos[loop].x *= -1;
			continue;
		}
		// 옆 에지와 많이 튀는 에지는 제외코자 비교
		diffY1 = einfo.pos[loop - 1].y - einfo.pos[loop].y;
		if (diffY1 < 0) diffY1 = -diffY1;
		diffY2 = einfo.pos[loop + 1].y - einfo.pos[loop].y;
		if (diffY2 < 0) diffY2 = -diffY2;
		if(diffY1 >= th_Yjump || diffY2 >= th_Yjump)
		{
			einfo.pos[loop].x *= -1;
		}
	}
	if (einfo.diff[loop] < th_diff) {
		einfo.pos[loop].x *= -1;
	}
	// 옆 에지와 많이 튀는 에지는 제외코자 비교
	diffY1 = einfo.pos[loop].y - einfo.pos[loop-1].y;
	if (diffY1 < 0) diffY1 = -diffY1;
	if (diffY1 >= th_Yjump)
		einfo.pos[loop].x *= -1;

	// 남겨질 edge info만 복사
	int32_t idx = 0, max_diff = 0;
	for (loop = 0; loop < einfo.num; loop++) {
		if (einfo.pos[loop].x > 0) {
			einfo.diff[idx] = einfo.diff[loop];
			einfo.pos[idx].x = einfo.pos[loop].x;
			einfo.pos[idx++].y = einfo.pos[loop].y;
			if (max_diff < einfo.diff[loop]) {
				max_diff = einfo.diff[loop];
			}
		}
	}
	einfo.num = idx;
	einfo.max_diff = max_diff;

	return idx;
}

/**
 * @fn	int32_t CHeadlampPA::MoveEdges(edge_info& source, edge_info& target, int32_t l_pos, int32_t r_pos, int32_t margin, direction dir)
 *
 * @brief	주어진 영역내의 edge는 target으로 옮겨지고 source에서 삭제됨
 *			margin과 그 margin 방향성 인자에 의하여 source에도 이동되는 경계에 해당하는 edge정보는 target과 중복해서 보관할 수 있음
 *
 *
 * @author	Ryu
 * @date	2019-08-15
 *
 * @param [in, out]	source 	source edge정보가 저장되어 있는 저장소
 * 							target에 옮겨지고 남은 source만 저장되게 됨
 * @param [out]		target 	source에서 옮겨져서 저장되는 edge정보가 저장소
 * 							target에 옮겨지고 남은 source만 저장되게 됨
 * @param 		  	l_pos	이동될 좌측 col위치 (l_pos보다 같거나 크면 이동)
 * @param 		  	r_pos	이동될 좌측 col위치 (r_pos보다 같거나 작으면 이동)
 *							l_pos <= 대상 에지 정보 <= r_pos
 * @param 		  	margin	source와 target이 중첩해서 가지고 있을 경계상의 edge개수
 *							0이면 중첩 없음
 * @param 		  	dir		margin을 부여할 방향(enum LEFT, RIGHT, BOTH)
 *
 * @returns	target에 복사된 edge정보 수
 */

int32_t CHeadlampPA::MoveEdges(edge_info& source, edge_info& target, int32_t l_pos, int32_t r_pos, int32_t margin, direction dir) {

	// 영역내 edge정보를 target에 복사
	int32_t nCopy;
	nCopy = CopyEdges(source, target, l_pos, r_pos);

	int32_t l_del = l_pos;
	int32_t r_del = r_pos;
	// source에서 지울 떄 남겨둘 마진 계산
	if ((margin > 0) && ((dir == LEFT) || (dir == BOTH))) {
		if(margin < nCopy)
			l_del = target.pos[margin].x;
	}
	if ((margin > 0) && ((dir == RIGHT) || (dir == BOTH))) {
		if((nCopy - margin - 1) >= 0)
			r_del = target.pos[nCopy - margin-1].x;
	}
	// source에서 (마진 제외하고) target에 복사된 edge정보 삭제
	DeleteEdges(source, l_del, r_del);
	
	// target에 복사된 edge정보 수 반환
	return nCopy;
}

/**
 * @fn	int32_t CHeadlampPA::CopyEdges(edge_info& source, edge_info& target, int32_t l_pos, int32_t r_pos)
 *
 * @brief	주어진 영역내의 edge를 source에서 target으로 복사
 *			(source에도 그대로 남겨짐)
 *
 *
 * @author	Ryu
 * @date	2019-08-15
 *
 * @param [in]		source 	source edge정보가 저장되어 있는 저장소
 * @param [out]		target 	source에서 복사되어 저장될 edge정보 저장소
 * @param 		  	l_pos	복사될 좌측 col위치 (l_pos보다 같거나 크면 복사)
 * @param 		  	r_pos	복사될 좌측 col위치 (r_pos보다 같거나 작으면 복사)
 *							l_pos <= 대상 에지 정보 <= r_pos
 *
 * @returns	target에 복사된 edge정보 수
 */

int32_t CHeadlampPA::CopyEdges(edge_info& source, edge_info& target, int32_t l_pos, int32_t r_pos) {

	int32_t loop;
	int32_t idx = 0;
	int32_t x;
	int32_t diff;
	int32_t max_diff = 0;

	for (loop = 0; loop < source.num; loop++) {
		x = source.pos[loop].x;
		// 영역 밖이면 복사 안 함
		if (x < l_pos || x > r_pos) {
			continue;
		}
		// target에 복사
		target.pos[idx].x = x;
		target.pos[idx].y = source.pos[loop].y;
		diff = source.diff[loop];
		target.diff[idx++] = diff;
		if (diff > max_diff) max_diff = diff;
	}
	target.max_diff = max_diff;
	target.num = idx;

	return idx;
}

/**
 * @fn	int32_t CHeadlampPA::DeleteEdges(edge_info& einfo, int32_t l_pos, int32_t r_pos)
 *
 * @brief	주어진 영역내의 edge 정보 삭제
 *
 *
 * @author	Ryu
 * @date	2019-08-15
 *
 * @param [in, out]	einfo 	source edge정보가 저장되어 있는 저장소
 * @param 		  	l_pos	삭제될 좌측 col위치 (l_pos보다 같거나 크면 삭제)
 * @param 		  	r_pos	삭제될 좌측 col위치 (r_pos보다 같거나 작으면 삭제)
 *							l_pos <= 대상 에지 정보 <= r_pos
 *
 * @returns	남은 edge정보 수
 */

int32_t CHeadlampPA::DeleteEdges(edge_info& einfo, int32_t l_pos, int32_t r_pos) {

	int32_t loop;
	int32_t idx = 0;
	int32_t x;
	int32_t diff;
	int32_t max_diff = 0;

	for (loop = 0; loop < einfo.num; loop++) {
		x = einfo.pos[loop].x;
		// 영역내에 있으면 복사 안 함 -> 삭제됨
		if (x >= l_pos && x <= r_pos) {
			continue;
		}
		// 삭제할 영역 밖이면 복사해서 보존
		einfo.pos[idx].x = x;
		einfo.pos[idx].y = einfo.pos[loop].y;
		diff = einfo.diff[loop];
		einfo.diff[idx++] = diff;
		if (diff > max_diff) max_diff = diff;
	}
	einfo.max_diff = max_diff;
	einfo.num = idx;

	return idx;
}

/**
 * @fn	int32_t CHeadlampPA::FindLine(edge_info& einfo, line_segment& line, double th_dist, int32_t nTry)
 *
 * @brief	RANSAC으로 edge로부터 직선 찾기
 *
 *
 * @author	Ryu
 * @date	2019-08-15
 *
 * @param			einfo 	source edge정보가 저장되어 있는 저장소
 * @param [in, out]	line	검색된 직선 정보 저장소
 * @param 		  	th_dist	직선에 포함된다고 인정하기위한 임계치(for RANSAC algo.)
 * @param 		  	nTry	무작위로 직선을 검색할 회수(for RANSAC algo.)
 *
 * @returns	찾아진 샘플에 포함된 edge 정보의 개수
 */

int32_t CHeadlampPA::FindLine(edge_info& einfo, line_segment& line, double th_dist, int32_t nTry) {
	
	int32_t idx[2][EDGE_POS_NUM];

	int32_t loop1, loop2;
	int32_t samples = einfo.num;
	Point2i p1, p2;
	double a, b, c;
	double dist, temp, sum_dist;
	Point2i* pos = einfo.pos;
	int32_t nFound;
	int32_t* TryIdx = idx[0];

	int32_t nMaxFound = 0;
	double max_a, max_b, max_c;
	double max_sum_dist;
	int32_t* MaxIdx = idx[1];
	int32_t* TempIdx;

	if (samples < RANSAC_SMALL_SAMPLES)
		return 0;

	// 직선 추정하기
	b = 1.0;
	for (loop1 = 0; loop1 < nTry; loop1++) {
		// two points random selection
		p1 = pos[rand() % samples];
		p2 = pos[rand() % samples];
		if (p1.x == p2.x)
			continue;

		// 직선의 식 계산 ax + by + c = 0
		// y-y1 = ((y2-y1)/(x2-x1))*(x-x1)
		// m = (y2-y1)/(x2-x1)
		// a = -m, b = 1, c = m*x1-y1
		a = (double)(p1.y - p2.y) / (double)(p2.x - p1.x);
		c = -a * p1.x - p1.y;

		// 직선에 속하는 샘플 조사
		// 직선과 점(xp,yp)의 거리
		// dist = |a*xp+b*yp+c|/sqrt(a*a+b*b)
		temp = sqrt(a * a + 1);
		nFound = 0;
		sum_dist = 0.0;
		for (loop2 = 0; loop2 < samples; loop2++) {
			// 직선까지 거리 계산
			dist = abs(a * pos[loop2].x + pos[loop2].y/*b=1.0*/ + c)/temp;
			// 거리가 임계치 이내면 개수를 세고, 처음과 끝 index 기록
			if (dist <= th_dist) {
				TryIdx[nFound++] = loop2;
				sum_dist += dist;
			}
		}

		// 가장 샘플을 많이 포함하는 직선의 식 보관
		if (nFound > nMaxFound && nFound > (TryIdx[nFound-1]-TryIdx[0])*0.8) {
			max_a = a;
			max_b = b;
			max_c = c;
			nMaxFound = nFound;
			max_sum_dist = sum_dist;
			// 찾아진 샘플 index를 버퍼 swap(MaxIdx <-> TryIdx)으로 보관
			TempIdx = MaxIdx;
			MaxIdx = TryIdx;
			TryIdx = TempIdx;
		}
	}

	if (nMaxFound) {
		line.a = max_a;
		line.b = max_b;
		line.c = max_c;
		line.avg_dist = max_sum_dist / (double)nMaxFound;
		line.samples_in = nMaxFound;
		line.samples_out = (MaxIdx[nMaxFound - 1] - MaxIdx[0] + 1) - nMaxFound;
		line.left = pos[MaxIdx[0]];
		line.right = pos[MaxIdx[nMaxFound-1]];
		// 추정된 직선으로부터 최적 직선 계산
		CalcLine(einfo, line, MaxIdx);
		// 선분상의 통계치 구하기
		CalcLineStat(einfo, line, MaxIdx);

	}

	return nMaxFound;
}

/**
 * @fn	void AdjustEdges3rdLine(edge_info& org_edge, edge_info& edge_3rd, int32_t nCopy,  line_segment& line1, line_segment& line2, edge_info& edge1, edge_info& edge2)
 *
 * @brief	3번째 선분을 찾는 경우 중앙 선분 정보를 찾는 것을 돕기 위하여 좌우 선분에 속해있는 중앙쪽 에지정보를 중앙 에지정보에도 복사하기
 *
 *
 * @author	Ryu
 * @date	2019-08-15
 *
 * @param			org_edge 	전체 edge정보가 저장된 edge 저장소
 * @param [in, out]	edge_3rd	line1,2에 속하지 않은 edge정보가 저장된 현재 3번째 에지 찾을 저장소
 *								이 함수에서 line1,2의 일부 에지 정보가 더해져 저장됨
 * @param			nCopy		line1,2에서 복사해 올 에지정보의 수
 * @param			line1		첫번째 찾은 직선 선분
 * @param			line2		두번째 찾은 직선 선분
 * @param			edge1		첫번째 선분에 속한 edge 정보 저장소
 * @param			edge2		두번째 선분에 속한 edge 정보 저장소
 *
 * @returns	찾아진 샘플에 포함된 edge 정보의 개수
 */

void CHeadlampPA::AdjustEdges3rdLine(edge_info& org_edge, edge_info& edge_3rd, int32_t nCopy,  line_segment& line1, line_segment& line2, edge_info& edge1, edge_info& edge2)
{
	char samples[EDGE_POS_NUM];
	line_segment* lline, * rline; // 선분 좌측, 우측
	edge_info* ledge, * redge;
	float leftX, rightX;
	int32_t loop, num, index, maxdiff, diff;

	// line1, 2이 좌우 구분
	if (line1.stat.center.x < line2.stat.center.x) {
		lline = &line1; rline = &line2;
		ledge = &edge1; redge = &edge2;
		leftX = line1.stat.center.x;
		rightX = line2.stat.center.x;
	}
	else {
		lline = &line2; rline = &line1;
		ledge = &edge2; redge = &edge1;
		leftX = line2.stat.center.x;
		rightX = line1.stat.center.x;
	}

	// 복사할 정보 표시하기 위한 배렬 0으로 초기화
	memset(samples, 0, EDGE_POS_NUM);

	// left line segment의 우측 nCopy개 에지 정보 복사하기로 결정
	num = 0;
	for (loop = ledge->num-1; loop >= 0; loop--) {
		// 좌우측 선분의 무게중심 내에 존재하는 경우이 제3 선분 주변 에지로 가정하고 복사대상으로 표시
		if ((num < nCopy) && (leftX <= ledge->pos[loop].x) && (ledge->pos[loop].x < rightX)) {
			index = _FindIndex(org_edge, ledge->pos[loop].x);
			if (index >= 0) {
				samples[index] = 1;
				num++;
			}
		}
	}

	// right line segment의 좌측 nCopy개 에지 정보 복사하기로 결정
	num = 0;
	for (loop = 0; loop < redge->num; loop++) {
		// 좌우측 선분의 무게중심 내에 존재하는 경우이 제3 선분 주변 에지로 가정하고 복사대상으로 표시
		if ((num < nCopy) && (leftX < redge->pos[loop].x) && (redge->pos[loop].x <= rightX)) {
			index = _FindIndex(org_edge, redge->pos[loop].x);
			if (index >= 0) {
				samples[index] = 1;
				num++;
			}
		}
	}

	// line1, 2에 속하지 않고 남아있던 edge정보는 모두 복사하기로 결정
	for (loop = 0; loop < edge_3rd.num; loop++) {
		index = _FindIndex(org_edge, edge_3rd.pos[loop].x);
		if (index >= 0) {
			samples[index] = 1;
		}
	}

	// 복사하기로 한 에지정보 모두 복사
	num = 0; maxdiff = 0;
	for (loop = 0; loop < EDGE_POS_NUM; loop++) {
		if (samples[loop]) {
			edge_3rd.pos[num].x = org_edge.pos[loop].x;
			edge_3rd.pos[num].y = org_edge.pos[loop].y;
			diff = org_edge.diff[loop];
			edge_3rd.diff[num++] = diff;
			if (maxdiff < diff)
				maxdiff = diff;
		}
	}
	edge_3rd.num = num;
	edge_3rd.max_diff = maxdiff;

}

/**
 * @fn	int32_t CHeadlampPA::_FindIndex(edge_info& edgeInfo, int32_t x)
 *
 * @brief	edge_info에서 x좌표에 해당되는 index 찾기
 *
 *
 * @author	Ryu
 * @date	2019-08-15
 *
 * @param			einfo 	edge정보가 저장되어 있는 저장소
 * @param			x		찾고자 하는 edge의 x 좌표
 *
 * @returns	찾아진 x 좌표가 저장되어 있는 배열 index
 *			찾지 못할 경우 -1
 */

int32_t CHeadlampPA::_FindIndex(edge_info& eInfo, int32_t x)
{
	int32_t loop;
	for (loop = 0; loop < eInfo.num; loop++) {
		if (eInfo.pos[loop].x == x)
			return loop;
	}
	return -1;
}

/**
 * @fn	bool CHeadlampPA::CalcLine(edge_info& einfo, line_segment& line, int32_t* idx)
 *
 * @brief	RANSAC으로 찾아진 직선에 포함된 샘플들로 최적 직선방정식 계산
 *
 *
 * @author	Ryu
 * @date	2019-08-15
 *
 * @param			einfo 	source edge정보가 저장되어 있는 저장소
 * @param [in, out]	line	RANSAC에 의해 검색된 직선 정보 저장소
 *							LMS로 최소 에러를 갖는 직선의 식이 업데이트 되어 저장됨
 * @param 		  	idx		직선의 방정식을 구하기 위해 사용할 edge정보 index
 *
 * @returns	찾아진 샘플에 포함된 edge 정보의 개수
 */

bool CHeadlampPA::CalcLine(edge_info& einfo, line_segment& line, int32_t* idx) {
	
	int32_t loop;
	int32_t samples = line.samples_in;
	Point2i* pos = einfo.pos;
	double _a = 0.0;
	double _b = 0.0;
	double _c = 0.0;
	double _d = 0.0;
	double x, y, a, b;
	double temp;

	// sample 개수가 3개 미만이면 LMS로 구할 이유가 없음
	if (samples < 3)
		return false;

	// LMS로 직선의 식 계산
	for (loop = 0; loop < samples; loop++) {
		x = (double)pos[idx[loop]].x;
		y = (double)pos[idx[loop]].y;
		_a += x * x;
		_b += x;
		_c += x * y;
		_d += y;
	}
	temp = _a * samples - _b * _b;
	if (temp == 0.0) // 식이 계산 안됨
		return false;

	a = (samples * _c - _b * _d) / temp;
	b = (-_b * _c + _a * _d) / temp;

	// ax + bx + c = 0에 맞게 저장
	line.a = a;
	line.b = -1.0;
	line.c = b;

	return true;
}

/**
 * @fn	bool CHeadlampPA::CalcLineStat(edge_info& einfo, line_segment& line, int32_t* idx)
 *
 * @brief	선분상의 통계치 구하기
 *
 *
 * @author	Ryu
 * @date	2019-08-15
 *
 * @param			einfo 	세로방향으로 검색한 최대 edge위치 정보가 저장된 저장소
 * @param [in, out]	line	RANSAC에 의해 검색된 직선 정보 저장소
 *							직선에 대한 통계 정보가 이 함수에서 업데이트 됨
 * @param 		  	idx		직선의 방정식을 구하기 위해 사용할 edge정보 index
 * @returns	None
 */

bool CHeadlampPA::CalcLineStat(edge_info& einfo, line_segment& line, int32_t* idx)
{
	int32_t loop;
	int32_t samples = line.samples_in;
	Point2i* pos = einfo.pos;
	double x = 0.0;
	double dx, dy;

	// sample 개수가 2개 미만이면 직선이 형성안됨
	if (samples < 2) {
		line.stat.center = Point2i(0, 0);
		line.stat.left = Point2i(0, 0);
		line.stat.right = Point2i(0, 0);
		line.stat.degree = 0.0;
		return false;
	}

	// 선분의 x 좌표 무게중심 구하기
	for (loop = 0; loop < samples; loop++) {
		x += (double)pos[idx[loop]].x;
	}
	// 선분상의 위치 구하기(무게중심, 최 좌측/우측 샘플 위치)
	line.stat.center.x = x/samples;
	line.stat.center.y = GetLineY(line.stat.center.x, line);

	line.stat.left.x = (double)pos[idx[0]].x;
	line.stat.left.y = GetLineY(line.stat.left.x, line);

	line.stat.right.x = (double)pos[idx[samples-1]].x;
	line.stat.right.y = GetLineY(line.stat.right.x, line);

	dx = line.stat.right.x - line.stat.left.x;
	dy = line.stat.right.y - line.stat.left.y;
	line.stat.degree = atan2(dy, dx) * 180.0 / M_PI;

	return true;
}

/**
 * @fn	int32_t CHeadlampPA::EvalTwoLines(line_segment& line1, line_segment& line2, Point2f cp)
 *
 * @brief	두 선분과 그 교점의 관계가 cutoff line의 교점으로 인정할만 한지 검사
 *
 *
 * @author	Ryu
 * @date	2019-08-15
 *
 * @param			line1 	직선 선분 1
 * @param			line2	직선 선분 2
 * @param 		  	cp		line1과 line2의 교점 정보
 * @returns	0: cutoff line 교점이 아님
 *          LAMP_RHT: Right-hand traffic lamp (우리나라,미국... 운전방향)
 *			LAMP_LHT: Left-hand traffic lamp (영국,일본,호주 ...)
 *			LAMP_UND: cutoff line 교점으로 인정되나, 좌우측 통행램프 구분 못함
 */

int32_t CHeadlampPA::EvalTwoLines(line_segment& line1, line_segment& line2, Point2f cp) {
	line_segment* lline, * rline;
//	edge_info* ledge, * redge;
	double ldy, rdy;
	double angle;
	
	// 중심 x 위치 활용하여 좌우 구분
	if (line1.stat.center.x < line2.stat.center.x) {
		lline = &line1;
		rline = &line2;
	}
	else {
		lline = &line2;
		rline = &line1;
	}

	// 교점이 두 선분의 중심 영역 밖에 존재하면 교점이 잘못 정의된 것
	if ((cp.x < lline->stat.center.x) || (cp.x > rline->stat.center.x))
		return 0;

	// 두 선분의 사잇각이 너무 작으면(즉 두 선분의 기울기가 엇비슷하면) 선분이 잘못 결정될 것
	angle = _angle(lline->stat.degree, rline->stat.degree);
	//if (angle < TH_ANGLE)
	if (angle < 4)
		return 0;

	ldy = _abs(lline->stat.center.y - cp.y)/_max(cp.x - lline->stat.center.x, 1.0);
	rdy = _abs(rline->stat.center.y - cp.y)/_max(rline->stat.center.x - cp.x, 1.0);

	/*        ---------- 이런 형상의 경우 제외되어야 함
	         /
	        /                                            */
	if ((lline->stat.center.y > rline->stat.center.y) && (ldy > rdy))
		return 0;

	/*      ---------- 좌측통행 헤드램프이면서 잘못 교점잢은 경우 => 제외 되어야 함
	                  \
	                   \                                */
	if ((lline->stat.center.y < rline->stat.center.y) && (ldy < rdy))
		return 0;

	/*             /  Right-hand traffic lamp (우리나라,미국... 운전방향)
			      /
		----------                                     */
	if ((lline->stat.center.y > rline->stat.center.y) && (ldy < rdy))
		return LAMP_RHT;

	/*    \    Left-hand traffic lamp (영국,일본,호주 ...)
		   \
			----------                                */
	if ((lline->stat.center.y < rline->stat.center.y) && (ldy > rdy))
		return LAMP_LHT;


	// 모든 검사 규칙을 통과했으면 적당히 찾은 cross point 임
	// 다만 좌우측 통행램프 구분을 못함
	return LAMP_UND;
}

/**
 * @fn	bool CHeadlampPA::EvalCP(edge_info& einfo, Point2f cp, double th_dist)
 *
 * @brief	cross point와 edge정보거리를 기반으로 Cross point가 평가(에지에서 멀면 신뢰 못함)
 *
 *
 * @author	Ryu
 * @date	2019-08-15
 *
 * @param			einfo 	edge정보 저장소
 * @param			cp		line1과 line2의 교점 정보
 * @param 		  	th_dist	임계거리 (edge정보와 임계거리 이내이어야 적합한 교점)
 * @returns	true: 교점이 적합함, false: 교점이 적합하지 않음
 *			
 */

bool CHeadlampPA::EvalCP(edge_info& einfo, Point2f cp, double th_dist) {
	int32_t count = 0;
	int32_t loop, idx, idx0, idx1;
	double dist, dist0, dist1, min_dist;
	// 가장 가까운 x 위치 찾기
	min_dist = 1000.0;
	for (loop = 0; loop < einfo.num; loop++) {
		dist = _abs(einfo.pos[loop].x - cp.x);
		if (dist < min_dist) {
			min_dist = dist;
			idx = loop;
		}
	}
	// y 거리가 임계내 인지 판단
	idx0 = (idx > 0) ? idx - 1 : 0;
	idx1 = (idx < einfo.num - 1) ? idx + 1 : einfo.num - 1;
	dist = _abs(cp.y - einfo.pos[idx].y);
	dist0 = _abs(cp.y - einfo.pos[idx0].y);
	dist1 = _abs(cp.y - einfo.pos[idx1].y);
	if (dist < th_dist) count++;
	if (dist0 < th_dist) count++;
	if (dist1 < th_dist) count++;
	// 2개 이상 에지와 임계 거리이내면 OK
	if (count > 1)
		return true;

	return false;
}


/**
 * @fn	int32_t CHeadlampPA::CountEdges(edge_info& einfo, int32_t l_pos, int32_t r_pos)
 *
 * @brief	l_pos와 r_pos사이에 있는 에지정보의 개수 카운트
 *
 *
 * @author	Ryu
 * @date	2019-08-15
 *
 * @param			einfo 	edge정보가 저장되어 있는 저장소
 * @param			l_pos	검색 구간의 좌측 x 좌표
 * @param 		  	r_pos	검색 구간의 우측 x 좌표
 *							
 *
 * @returns	좌우측 x 좌표내(같거나)에 존재하는 edge의 수 
 */

int32_t CHeadlampPA::CountEdges(edge_info& einfo, int32_t l_pos, int32_t r_pos) {
	int32_t nCount = 0;
	int32_t loop;
	Point2i* pos = einfo.pos;

	for (loop = 0; loop < einfo.num; loop++) {
		if ((pos[loop].x >= l_pos) && (pos[loop].x <= r_pos))
			nCount++;
	}

	return nCount;
}

/**
 * @fn	bool CHeadlampPA::SearchCutoffLines(kernel_type type, double tol)
 *
 * @brief	영상에서 cut-off line을 검색
 *
 *
 * @author	Ryu
 * @date	2019-08-15
 *
 * @param 		  	type	convolution kernel의 type(AVR3X3,AVR5X5,	NONE)
 * 							e.g, AVR3X3: average filter kernel 3x3으로 정의된 값이지만 1-D로 검사하므로 3x1에 해당함
 *								 NONE은 필터에 의한 필터링 없이 픽셀값 그대로 사용
 * @param			tol		edge가 직선에 포함되는지를 인정하기 위한 거리 허용치
 *							디폴트 값 설정되어 있음(4.0 = 4픽셀 거리)
 *
 *
 * @returns	0: cutoff line 검색 실패
 *			나머지 아래 값들은 cutoff line 검색에 성공했고 그 lamp의 통행방향 타입을 나타냄
 *          LAMP_RHT: Right-hand traffic lamp로 검출 (우리나라,미국... 운전방향)
 *			LAMP_LHT: Left-hand traffic lamp (영국,일본,호주 ...)
 *			LAMP_UND: 좌우측 통행램프 구분 못함
 */

int32_t CHeadlampPA::SearchCutoffLines(kernel_type type, double tol/* = 3.0*/, int32_t maxiter /* = 10 */) {

	bool ans;
	int32_t nOrg, nOrg1, n1st, n2nd, n3rd;
	int32_t nLeft, nRight;
	int32_t l_pos, r_pos;
	int32_t pos_code;
	direction dir;
	Point2f cp1, cp2, cpTmp;
	line_segment* lline, * cline, *rline; // 3선분이 있는경우 좌측, 중앙, 우측 선분
	edge_info temp_einfo;
	int32_t eval, eval_ret;
	bool is1st = true;
//	double CPfilter[CP_HALF_SIZE * 2 + 1];

	m_cross_point_num = 0; // 아직 찾은 cross point가 없다고 초기화
	
	
	Point2i p0 = GetAvgHotPos() ;

	

	// 가로방향 성분의 에지 검사(roi를 줄여서 검색)
	// ans = FindHREdge(0, Rect(0, 0, m_inSize.width, m_inSize.height), 6, type, m_org_edge);


	//ans = FindHREdge(0, Rect(200, 200, m_inSize.width - 400, m_inSize.height - 300), EDGE_STEP_SIZE, type, m_org_edge);

	ans = FindHREdge(0, ma->m_stParam.rtROI, EDGE_STEP_SIZE, type, m_org_edge);


	//ans = FindHREdge(0, ma->m_stParam.rtROI, EDGE_STEP_SIZE, type, m_org_edge);

	if (!ans) return 0;

	// 주변 에지와 달리 튀는 것, 선명하지 않은 것 제거
 	nOrg = RemoveWeakEdge(m_org_edge, 1, 15);
 	nOrg1 = RemoveWeakEdge(m_org_edge, 1, 15);
  	while (nOrg != nOrg1) {
  		nOrg = nOrg1;
  		nOrg1 = RemoveWeakEdge(m_org_edge, 1, 15);
  	}
	// edge의 y값 필터링, 함수 인자인 filter type 공통으로 사용
	FilterEdge(m_org_edge, AVR5X5);
//	FilterEdge(m_org_edge, AVR3X3);

	// 반복 처리에 대비해서 edge 정보 복사
	CopyEdgeInfo(m_org_edge, temp_einfo);

	//tol = 1.0;
	do {
		if (is1st) is1st = false;
		else {
			// 반복 처리에 위해 edge 정보 복원
			CopyEdgeInfo(temp_einfo, m_org_edge);
		}

		/// 첫번째 직선 찾기
		n1st = FindLine(m_org_edge, m_1st_line, tol, RANSAC_TRY_NUM);
		if (n1st < RANSAC_SMALL_SAMPLES)
			continue;
		// 첫번째 직선에 포함됨 edge정보를 원본에서 제거(original에서 1st_edge로 옮기기)
		l_pos = m_1st_line.left.x;
		r_pos = m_1st_line.right.x;
		nLeft = CountEdges(m_org_edge, 0, l_pos - 1);
		nRight = CountEdges(m_org_edge, r_pos + 1, m_inSize.width);
		if (nLeft < nRight) dir = RIGHT;
		else dir = LEFT;
		n1st = MoveEdges(m_org_edge, m_1st_edge, l_pos, r_pos, 2, dir);

		/// 두번째 직선 찾기
		n2nd = FindLine(m_org_edge, m_2nd_line, tol, RANSAC_TRY_NUM);
		if (n2nd < RANSAC_SMALL_SAMPLES)
			continue;
		// 2번째 직선에 포함된 edge정보 원본에서 제거(margin 없이)
		n2nd = MoveEdges(m_org_edge, m_2nd_edge, m_2nd_line.left.x, m_2nd_line.right.x, 0, dir);

		// 두 직선의 교점 구하기
		cp1 = FindCrossPoint(m_1st_line, m_2nd_line);

		// cross point와 두 선분과의 관계로 잘 찾은 것인지 검사
		eval = EvalTwoLines(m_1st_line, m_2nd_line, cp1);
		m_nDir = eval ;
		
		CString strTemp;
		//strTemp.Format("방향 = %d\n", eval) ;
		//TRACE(strTemp) ;
		if (eval && !EvalCP(temp_einfo, cp1, 3.0)) {
			continue;
		}
		if (eval) { // cross point와 두 선분과의 관계성이 좋은 경우 -> cp 등록 후 리턴
			m_cross_point[0] = cp1;
			m_cross_point_num = 1;
			return eval;
		}

		// 관계성이 만족안되면 추가로 직선 검색
		//  1. 3번째 직선 검색을 하기 전에 좌우 선분에서 인접 에지정보 복사(좌우 3개씩)
		AdjustEdges3rdLine(temp_einfo, m_org_edge, 3, m_1st_line, m_2nd_line, m_1st_edge, m_2nd_edge);
		//  2. 3번째 직선 검색
		n3rd = FindLine(m_org_edge, m_3rd_line, 0.5*tol, RANSAC_TRY_NUM);
		if (n3rd < RANSAC_SMALL_SAMPLES)
			continue;
		// 3선분의 중심 x좌표을 기준으로 좌우중앙 위치 선분 결정
		pos_code = FindLineLoc(m_1st_line.stat, m_2nd_line.stat, m_3rd_line.stat);
		switch (pos_code) {
		case 123:
			lline = &m_1st_line; cline = &m_2nd_line; rline = &m_3rd_line; break;
		case 132:
			lline = &m_1st_line; cline = &m_3rd_line; rline = &m_2nd_line; break;
		case 213:
			lline = &m_2nd_line; cline = &m_1st_line; rline = &m_3rd_line; break;
		case 231:
			lline = &m_2nd_line; cline = &m_3rd_line; rline = &m_1st_line; break;
		case 312:
			lline = &m_3rd_line; cline = &m_1st_line; rline = &m_2nd_line; break;
		default: // case 321:
			lline = &m_3rd_line; cline = &m_2nd_line; rline = &m_1st_line; break;
		}
		cp1 = FindCrossPoint(*lline, *cline);
		cp2 = FindCrossPoint(*cline, *rline);

		// cross point와 두 선분과의 관계로 잘 찾은 것인지 검사
		eval = EvalTwoLines(*lline, *cline, cp1);
		if (eval && !EvalCP(temp_einfo, cp1, 3.0)) {
			continue;
		}
		if (eval) { // cross point와 두 선분과의 관계성이 좋은 경우 -> cp 등록 후 리턴
			if ( m_cross_point_num >=2 ) m_cross_point_num = 0 ;
			m_cross_point[m_cross_point_num++] = cp1;
			eval_ret = eval;
		}
		eval = EvalTwoLines(*cline, *rline, cp2);
		if (eval && !EvalCP(temp_einfo, cp2, 3.0)) {
			continue;
		}
		if (eval) { // cross point와 두 선분과의 관계성이 좋은 경우 -> cp 등록 후 리턴
			if ( m_cross_point_num >=2 ) m_cross_point_num = 0 ;
			m_cross_point[m_cross_point_num++] = cp2;
			if (m_cross_point_num == 1)
				eval_ret = eval;
		}

		if (m_cross_point_num)
			return eval_ret;

	} while (--maxiter);

	return 0;
}

/**
 * @fn	int32_t CHeadlampPA::FindLineLoc(line_stat& line1, line_stat& line2, line_stat& line3)
 *
 * @brief	세 선분이 상대적으로 있는 위치 판단
 *
 *
 * @author	Ryu
 * @date	2019-08-15
 *
 * @param			line1 	직선 선분 1
 * @param			line2	직선 선분 2
 * @param			line3	직선 선분 3
 * 
 * @returns	직선위치 숫자 코드
 *			예: 반환값이 132이면: 좌측 line1, 중앙 line3, 우측 line2
 */

int32_t CHeadlampPA::FindLineLoc(line_stat& line1, line_stat& line2, line_stat& line3) {
	double x1 = line1.center.x;
	double x2 = line2.center.x;
	double x3 = line3.center.x;

	if ((x1 < x2) && (x2 < x3)) return 123;
	if ((x1 < x3) && (x3 < x2)) return 132;
	if ((x2 < x1) && (x1 < x3)) return 213;
	if ((x2 < x3) && (x3 < x1)) return 231;
	if ((x3 < x1) && (x1 < x2)) return 312;
	if ((x3 < x2) && (x2 < x1)) return 321;

	return 123 ;

}


/**
 * @fn	CHeadlampPA::GetAvgHotPos(void)
 *
 * @brief	moving average로 필터링된 Hot position 얻기(index 0에 대해서만 적용됨)
 *			(SetAvgHotPosParm()로 미리 필터링 파라미터 초기화 되어야 함)
 *
 * @author	Ryu
 * @date	2019-08-15
 *
 * @param 	none	  	
 *
 * @returns	moving average로 필터링된 Hot position
 *			
 */

Point2i CHeadlampPA::GetAvgHotPos(void)
{
	Point2i curr = GetHotPos();
	double dist;
	// moving average를 못 구할 파라미터 세팅이면 현재 hot position 리턴
	if (m_hp_avg_window_len < 1 || m_hp_avg_sample_num < 0 || m_hp_th_avg < 0.0)
		return (Point2i)curr;
	// 윈도우보다 작게 샘플이 모였을 경우 위도우 크기 조절하며 average 구하려 샘플 개수 조절
	if (m_hp_avg_sample_num < m_hp_avg_window_len)
		m_hp_avg_sample_num++;

	if (m_hp_avg_sample_num == 1) { // 첫 번째 샘플일 경우 지금 검색된 hot position으로 결정
		m_avgHotPos = (Point2f)curr;
	}
	else {
		dist = sqrt((m_avgHotPos.x - curr.x) * (m_avgHotPos.x - curr.x)
			+ (m_avgHotPos.y - curr.y) * (m_avgHotPos.y - curr.y));
		// 이번 샘플이 일정거리 이내이면 recursive formula로 moving average 구하기 
		if(dist <= m_hp_th_avg){
			m_avgHotPos.x = (float)((m_avgHotPos.x) * (m_hp_avg_sample_num - 1) + curr.x) / (float)m_hp_avg_sample_num;
			m_avgHotPos.y = (float)((m_avgHotPos.y) * (m_hp_avg_sample_num - 1) + curr.y) / (float)m_hp_avg_sample_num;
		}
		else { // 임계거리를 벗어나면 새로운 위치를 시작점으로 다시 시작
			m_avgHotPos = (Point2f)curr;
			m_hp_avg_sample_num = 1;
		}
	}

	return m_avgHotPos;
}

/**
 * @fn	Point2f CHeadlampPA::GetAvgCrossPoint(void)
 *
 * @brief	moving average로 필터링된 cross point얻기(index 0에 대해서만 적용됨)
 *			(SetAvgCrossPointParm()로 미리 필터링 파라미터 초기화 되어야 함)
 *
 * @author	Ryu
 * @date	2019-08-15
 *
 * @param 	none
 *
 * @returns	moving average로 필터링된 cross point
 *
 */

Point2f CHeadlampPA::GetAvgCrossPoint(void) {

	Point2f curr = GetCrossPoint();
	double dist;
	// moving average를 못 구할 파라미터 세팅이면 현재 hot position 리턴
	if (m_cp_avg_window_len < 1 || m_cp_avg_sample_num < 0 || m_cp_th_avg < 0.0)
		return curr;
	// 윈도우보다 작게 샘플이 모였을 경우 위도우 크기 조절하며 average 구하려 샘플 개수 조절
	if (m_cp_avg_sample_num < m_cp_avg_window_len)
		m_cp_avg_sample_num++;

	if (m_cp_avg_sample_num == 1) { // 첫 번째 샘플일 경우 지금 검색된 hot position으로 결정
		m_avgCrossPoint = curr;
	}
	else {
		dist = sqrt((m_avgCrossPoint.x - curr.x) * (m_avgCrossPoint.x - curr.x)
			+ (m_avgCrossPoint.y - curr.y) * (m_avgCrossPoint.y - curr.y));
		// 이번 샘플이 일정거리 이내이면 recursive formula로 moving average 구하기 
		if (dist <= m_cp_th_avg) {
			m_avgCrossPoint.x = (float)((m_avgCrossPoint.x) * (m_cp_avg_sample_num - 1) + curr.x) / (float)m_cp_avg_sample_num;
			m_avgCrossPoint.y = (float)((m_avgCrossPoint.y) * (m_cp_avg_sample_num - 1) + curr.y) / (float)m_cp_avg_sample_num;
		}
		// 임계거리를 벗어났고 핫포인트도 새 위치로 움직였으면 새로운 위치를 시작점으로 다시 시작
		//  -> 하지만, 핫포인트가 움직이지 않았으면 기존 결정한 cross point로 반환
		else if (m_hp_avg_sample_num < 2) {
			m_avgCrossPoint = curr;
			m_cp_avg_sample_num = 1;
		}
	}

	return m_avgCrossPoint;

}


/**
 * @fn	Point2f CHeadlampPA::FindCrossPoint(line_segment line1, line_segment line2)
 *
 * @brief	두 직선의 교점 계산
 *
 *
 * @author	Ryu
 * @date	2019-08-15
 *
 * @param 		  	line1	첫번째 직선식 정보
 * @param			line2	두번째 직선식 정보
 *
 *
 * @returns	두 직선의 교점
 *			교점을 구할 수 없을 때(평행일 때), (0,0) 반환
 */

Point2f CHeadlampPA::FindCrossPoint(line_segment line1, line_segment line2) {

	double a1, b1, c1;
	double a2, b2, c2;
	double temp;
	Point2f cp(0.0,0.0);

	a1 = line1.a;
	b1 = line1.b;
	c1 = line1.c;

	a2 = line2.a;
	b2 = line2.b;
	c2 = line2.c;

	temp = a1 * b2 - a2 * b1;
	if (temp == 0.0 || b1 == 0.0) // 연산 불가
		return cp;
	// 교점 계산
	cp.x = (b1 * c2 - b2 * c1) / temp;
	cp.y = -(a1 / b1) * ((b1 * c2 - b2 * c1) / temp) - c1 / b1;

	return cp;
}

/**
 * @fn	void CHeadlampPA::CopyEdgeInfo(edge_info& src, edge_info& dst)
 *
 * @brief	에지 정보 복사
 *
 *
 * @author	Ryu
 * @date	2019-08-15
 *
 * @param 		  	src	복사될 원본 에지 정보 저장소
 * @param			dst	복사될 타겟 에지 정보 저장소
 *
 *
 * @returns	없음
 *			
 */

void CHeadlampPA::CopyEdgeInfo(edge_info& src, edge_info& dst) {
	int32_t loop;

	for (loop = 0; loop < src.num; loop++) {
		dst.pos[loop] = src.pos[loop];
		dst.diff[loop] = src.diff[loop];
	}
	dst.max_diff = src.max_diff;
	dst.num = src.num;
}

/**
 * @fn	double CHeadlampPA::_angle(double deg1, double deg2)
 *
 * @brief	두 선분의 기울기로 사잇각 계산
 *
 *
 * @author	Ryu
 * @date	2019-10-05
 *
 * @param			deg1 	직선 선분 1의 기울기
 * @param			deg2	직선 선분 2의 기울기
 * @returns	두 선분의 사잇각(in degree)
 */

double CHeadlampPA::_angle(double deg1, double deg2)
{
	double ang = _abs(deg1 - deg2);
	if (ang > 180.0) ang = 360.0 - ang;
	if (ang > 90.0) ang = 180.0 - ang;
	return ang;
}

