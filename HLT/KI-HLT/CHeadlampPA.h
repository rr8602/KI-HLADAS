#pragma once
#include "stdafx.h"
#include "hlm_defines.h"
#define _USE_MATH_DEFINES
#include <math.h>

#define MAX_LV_PYRAMID			(5)		/** Maximum level for Pyramid images */
#define TIE_NUM					(30)	/** Maximum number of ties, can be stored in the buffer */
#define EDGE_POS_NUM			(1280)	/** Maximum # of evaluated edge points */ 
#define EDGE_STEP_SIZE			(4)		/** Step size for horiziontal edge search */
#define RANSAC_TRY_NUM			(200)	/** Number of try for RANSAC based line search */
#define RANSAC_SMALL_SAMPLES	(6)		/** RANSAC 알고리즘 동작시 너무 샘플이 작을 경우의 임계치 */
#define TH_DIST_HOT2CROSS		(150.0)	/** Hot Point와 Cross point가 근접거리에 있어야 하는 임계치*/
#define TH_ANGLE				(7.0)	/** 두 선분의 사잇각이이 임계치보다 커야 한다는 임계치*/
#define CP_HALF_SIZE			(10)	/** Cross Point 계산을 위한 필터 절반 사이즈 */

enum kernel_type {
	AVR3X3 = 0,
	AVR5X5,
	AVR7X7,
	AVR9X9,
	GAU3X3,
	GAU5X5,
	NONE
};

enum direction {
	LEFT = 0,
	RIGHT,
	BOTH
};

enum lamp_type {
	TWOLAMP = 0,	// 2등식
	FOURLAMP		// 4등식
};

enum beam_type {
	LOWBEAM = 0,
	HIGHBEAM
};

typedef struct _max_pos {
	int32_t max_value;
	int32_t	num_pos;
	Point2i pos[TIE_NUM];
} max_position;

typedef struct _edge_info {
	Point2i pos[EDGE_POS_NUM];  // edge position(x,y), having max rising difference
	int32_t diff[EDGE_POS_NUM]; // rising difference at the position(x,y)
	int32_t max_diff;			// max of diff[]
	int32_t num;				// number of edge data
} edge_info;

typedef struct _avg_edge_info {
	int32_t startX;				// 
	int32_t step;
	Point2f pos[EDGE_POS_NUM];  // edge position(x,y), having max rising difference
	int32_t curr_samples;		// current samples for average edge info.
	int32_t max_samples;		// max samples for averaging
	int32_t num;				// number of edge data(maximum possible edge samples)
} avg_edge_info;

typedef struct _line_stat {
	Point2f center;		// 직선상의 점 계산, 중심/좌측/우측 위치
	Point2f left;
	Point2f right;
	double degree;		// 기울기(in degree), 3시방향에서 반시계 방향으로 

} line_stat;

typedef struct _line_segment {
	double a; // 직선의 방정식: ax + by + c = 0
	double b;
	double c;
	Point2i left;		// 직선에 속한 sample중 최 좌측/우측 위치
	Point2i right;
	int32_t samples_in;	// 이 line segment에 속하는 sample의 수
	int32_t samples_out;//                   속하지 않는 sample의 수
	double avg_dist;	// 샘플과 직선사이 평균 거리 오차
	line_stat stat;		// 구해진 직선 선분에 대한 통계치
} line_segment;

class CHeadlampPA
{
public:
	Size2i m_inSize; // Input Image size
	Mat m_ImgPyramid[MAX_LV_PYRAMID];
	uint8_t m_nPrLv; /*= 0;*/ // Maximum Pyramid level (0~4, 0: no buffer)

	max_position m_max_hlevel;	/// 
	max_position m_max_org;		/// 

	int m_hp_avg_window_len; /*= 1;*/ // hot position을 average할 샘플 개 수
	int m_hp_avg_sample_num; /*= 0;*/ // 현재까지 모인 샘플의 수(hot position을 average에 쓸 수 있게)
	Point2f m_avgHotPos;
	double m_hp_th_avg; /*= 0.0;*/	//  hot position의 average로 구하지 않을 거리 임계치
								// 일정 거리 이상으로 멀어지면 램프가 움직인 것으로 생각하고 hot position jump 허용

	int m_cp_avg_window_len; /*= 1;*/ // Cross point를 average할 샘플 개 수
	int m_cp_avg_sample_num; /*= 0;*/ // 현재까지 모인 샘플의 수(Cross point을 average에 쓸 수 있게)
	Point2f m_avgCrossPoint;
	double m_cp_th_avg; /*= 0.0;*/	//  Cross point의 average로 구하지 않을 거리 임계치
								// 일정 거리 이상으로 멀어지면 램프가 움직인 것으로 생각하고 Cross point jump 허용

	edge_info m_org_edge;
	edge_info m_1st_edge;
	edge_info m_2nd_edge;

	line_segment m_1st_line;
	line_segment m_2nd_line;
	line_segment m_3rd_line;

	Point2f m_cross_point[2]; // 두 컷오프 라인이 만나는 교점, 최대 두개까지 저장
	int32_t m_cross_point_num;
	int32_t	m_nDir ;

	CHeadlampPA();	/// 생성자
	CHeadlampPA(Size2i size);	/// 생성자
	~CHeadlampPA();				/// 파괴자

	void initial(Size2i size);
	void SetImage(cv::Mat& img);
	int32_t SearchHotPos(kernel_type type, uint32_t margin = 0);

	int32_t SearchCutoffLines(kernel_type type, double tol = 3.0, int32_t maxiter = 10);
	Rect	GetLvRect(int32_t level, Rect Roi) ;
	// Input image에서 검색한 Hot point number and Position
	int32_t GetHotNum() { return m_max_org.num_pos; }
	Point2i GetHotPos(int32_t idx = 0) { return m_max_org.pos[(idx < m_max_org.num_pos)? idx: 0]; }
	void SetAvgHotPosParm(int len, double th) {	m_hp_avg_window_len = len; m_hp_th_avg = th; m_hp_avg_sample_num = 0; }
	Point2i GetAvgHotPos(void);
	// Pyramid image에서 검색한 Hot point number and Position
	int32_t GetHotNumPrImg() { return m_max_hlevel.num_pos; }
	Point2i GetHotPosPrImg(int32_t idx = 0) { return m_max_hlevel.pos[(idx < m_max_hlevel.num_pos) ? idx : 0]; }
	// Cutoff line에서의 x에 해당하는 y 위치
	double Get1stLineY(double x) { return GetLineY(x, m_1st_line); }
	double Get2ndLineY(double x) { return GetLineY(x, m_2nd_line); }
	double Get3rdLineY(double x) { return GetLineY(x, m_3rd_line); }
	// Cutoff line이 교점
	int32_t GetCrossPointNum(void) { return m_cross_point_num;  }
	Point2f GetCrossPoint(int32_t idx = 0) { return m_cross_point[(idx < m_cross_point_num) ? idx : 0]; }
	void SetAvgCrossPointParm(int len, double th) { m_cp_avg_window_len = len; m_cp_th_avg = th; m_cp_avg_sample_num = 0; }
	Point2f GetAvgCrossPoint(void);
	// edge 정보
	int32_t GetEdgeNum1stln(void) { return m_1st_edge.num; }
	int32_t GetEdgeNum2ndln(void) { return m_2nd_edge.num; }
	int32_t GetEdgeNumOthers(void) { return m_org_edge.num; }
	Point2i GetEdge1stln(int32_t idx) { return m_1st_edge.pos[idx]; }
	Point2i GetEdge2ndln(int32_t idx) { return m_2nd_edge.pos[idx]; }
	Point2i GetEdgeOthers(int32_t idx) { return m_org_edge.pos[idx]; }

protected:
	void SetImgSize(Size2i size) { m_inSize = size; }
	void SetImgSize(int width, int height) { m_inSize.width = width; m_inSize.height = height; }
	void GenPyramidBuf();
	bool GenPyramid();
	int32_t FindMax(int32_t level, Rect roi, max_position& max_pos);
	Rect GetSearchArea(uint32_t src_lv, uint32_t dst_lv, uint32_t margin, Point2i pos);
	int32_t FindMaxWindow(Rect rect, kernel_type type, max_position& out);

	bool FindHREdge(int32_t level, Rect roi, int32_t step, kernel_type type, edge_info& einfo);
	bool FindHREdgeLv0(int32_t step, Rect roi, kernel_type type, edge_info& einfo);

	int32_t RemoveWeakEdge(edge_info& einfo, int32_t th_diff, int32_t th_Yjump);
	void FilterEdge(edge_info& einfo, kernel_type type);
	int32_t MoveEdges(edge_info& source, edge_info& target, int32_t l_pos, int32_t r_pos, int32_t margin, direction dir);
	int32_t CopyEdges(edge_info& source, edge_info& target, int32_t l_pos, int32_t r_pos);
	int32_t DeleteEdges(edge_info& source, int32_t l_pos, int32_t r_pos);
	int32_t CountEdges(edge_info& einfo, int32_t l_pos, int32_t r_pos);

	int32_t FindLine(edge_info& einfo, line_segment& line, double th_dist, int32_t nTry);
	void AdjustEdges3rdLine(edge_info& org_edge, edge_info& edge_3rd, int32_t nCopy, line_segment& line1, line_segment& line2, edge_info& edge1, edge_info& edge2);
	int32_t _FindIndex(edge_info& eInfo, int32_t x);

	bool CalcLine(edge_info& einfo, line_segment& line, int32_t* idx);
	// 선분상의 통계치 구하기
	bool CalcLineStat(edge_info& einfo, line_segment& line, int32_t* idx);
	// 두 선분과 그 교점의 관계가 cutoff line의 교점으로 인정할만 한지 검사
	int32_t EvalTwoLines(line_segment& line1, line_segment& line2, Point2f cp);
	// cross point와 edge정보거리를 기반으로 Cross point가 평가(에지에서 멀면 신뢰 못함)
	bool EvalCP(edge_info& einfo, Point2f cp, double th_dist);
	// 세 선분이 상대적으로 있는 위치 판단
	int32_t FindLineLoc(line_stat& line1, line_stat& line2, line_stat& line3);

	double GetLineY(double x, line_segment line) { return (-line.a * x - line.c) / line.b; }
	Point2f FindCrossPoint(line_segment line1, line_segment line2);
	double _abs(double v) { if (v > 0.0) return v; else return -v; }
	double _max(double i, double j) { if (i > j) return i; else return j; }
	void CopyEdgeInfo(edge_info& src, edge_info& dst);

	double _angle(double deg1, double deg2);

};

