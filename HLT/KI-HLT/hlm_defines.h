#pragma once
#include <opencv2/core.hpp>
#include <opencv2/videoio.hpp>
#include <opencv2/highgui.hpp>
#include <stdint.h>

using namespace cv;

// 프로그램 동작 모드
#define FILE_MODE	(0x10)	// 이미지파일 입력, bit AND 확인
#define FILE_DEBUG	(0x11)	// 이미지파일 입력 & 디버그 출력 모드
#define FILE_TEST	(0x12)	// 이미지파일 입력 & 알고리즘 성능 테스트 모드(최소 출력)
#define VIDEO_MODE	(0x20)	// 비디오 입력, bit AND 확인 	
#define VIDEO_DEBUG	(0x21)	// 비디오 입력 & 디버그 출력 모드 
#define	VIDEO_TEST	(0x22)	// 비디오 입력 & 알고리즘 성능 테스트 모드(최소 출력)
#define MODE_UNDEF	(0x40)	// 정의되지 않은 프로그램 동작 모드
#define ARG_INVAILD	(0x80)	// 입력 argument가 규칙에서 벗어남

// 알고리즘 외부 입력 조건
#define BEAM_HI (1) // high beam
#define BEAM_LO	(2) // low beam
#define SIDE_RI	(1) // right
#define SIDE_LE	(2) // left
#define LNUM_2L	(1) // 2등식
#define LNUM_4L	(2) // 4등식
#define TASK_PA	(1)	// Pattern Analysis, 광축
#define TASK_FC	(2) // Find Center, 정대
#define UNDEF (3) // undefined

// 헤드램프 정의
#define LAMP_UND (1) // unidentified lamp 
#define LAMP_LHT (2) // left-hand traffic lamp
#define LAMP_RHT (4) // right-hand traffic lamp

typedef struct _algo_mode {
	int16_t id;			// 0~9999: 차량ID, -1: undefined, not from file but video
	int16_t seq;		// 0~999: sequence, -1: undefined, not from file but video
	uint8_t beam : 2;	// High beam, low beam
	uint8_t side : 2;	// left, right
	uint8_t lnum : 2;	// # of lamps: 2 or 4 
	uint8_t task : 2;	// PA
	int16_t expo;		// exposure 
} algo_mode;

// 이미지 파일 모드일때 인자 보관소
typedef struct _filenames {
	char path[1000];
	char imgfile[1000];
	char outfile[1000];
} filenames;

uint8_t parse_argument(int32_t argc, char* argv[]);
void print_usage();
void read_image_gray(Mat& img);
bool GetFilename();