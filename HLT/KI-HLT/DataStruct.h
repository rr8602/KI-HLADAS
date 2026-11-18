#pragma once


struct stParam
{
public:
	stParam()
	{

		nHot_Count  = 50;
		nHot_Th = 30;

		nCut_Count = 50;
		nCut_Th = 30;

		nHotAlgorizm = AVR5X5 ;
		bUseBefore = TRUE ;
		nBeforeDataCount = 20 ;
		nCopy_3rdLine = 3 ;
		nTry_FindLine = 200 ;
		dtol_FindLine = 3 ;
		strModel_NM = "EG" ;
		
		
		nOFFSET_XL = 0  ;
		nOFFSET_YL = 0  ;

		nOFFSET_XR = 0  ;
		nOFFSET_YR = 0  ;

		dExposure = 10 ;



	}
	int	nHot_Count ;
	int	nHot_Th ;

	int	nCut_Count ;
	int	nCut_Th ;

	int nHotAlgorizm;
	int nCutAlgorizm;
	BOOL bUseBefore ;
	int  nBeforeDataCount ;
	double	dExposure ;
	double	dExposureOut ;

	int			nCopy_3rdLine ;
	double		dtol_FindLine ;
	int32_t		nTry_FindLine ;
	CString		strModel_NM ;
	
	int			nOFFSET_XL ;
	int			nOFFSET_YL ;

	int			nOFFSET_XR ;
	int			nOFFSET_YR ;

	int			nXOffset;
	int			nYOffset ;
	Rect rtROI ;


};

enum FC_Algorizm
{
	FC_UP = 0 ,
	FC_DN,
	FC_LE,
	FC_RI,
	FC_BIG,
	FC_SMALL,
	FC_BOUNDARY,
	FC_CENTROID
};

struct stParamAlign
{
public:
	stParamAlign()
	{
		nFC_Count  = 50;
		nFC_Th = 30;

		
		nFCAlgorizm = AVR5X5 ;
		bUseBefore = TRUE ;
		nBeforeDataCount = 20 ;
		
	}
	int	nFC_Count ;
	int	nFC_Th ;

	int	 nFCAlgorizm;
	BOOL bUseBefore ;
	int  nBeforeDataCount ;
	int	 nBoundary_X;
	int	 nBoundary_Y;

};

struct stConfig
{
public:
	stConfig()
	{
		strIP="" ;
		strPort="8511";
		strPriority = "0" ;
		strDisplayType = "0";
		strBoardPort = "0" ;
		strPCPort = "0" ;
		strIn_CamID = "1" ;
		strOutCamID = "2" ;
		strSaveImage = "0" ;
		strDBPath = "../System/Data.mdb" ;
	}
public:
	CString		strIP	     ;
	CString	    strPort	     ;
	CString		strPriority    ; // 좌선행 = 0 ; 우선행 =1
	CString		strDisplayType ; //0 도 1 cm
	CString		strBoardPort ;
	CString		strPCPort ;
	CString		strBike ;
	CString		strModelNM ;
	CString		strBoardType ;
	CString		strIn_CamID ;
	CString		strOutCamID ;
	CString		strSaveImage ;//0 안함, 1 저장
	CString		strDBPath ;

};

struct stStdData
{
public:
	int		nHIGH_2DS       	;
	int		nHIGH_4DS       	;
	int		nHIGH_LEFT_U    	;
	int		nHIGH_LEFT_D    	;
	int		nHIGH_LEFT_L    	;
	int		nHIGH_LEFT_R    	;
	int		nHIGH_RIGHT_U   	;
	int		nHIGH_RIGHT_D   	;
	int		nHIGH_RIGHT_L   	;
	int		nHIGH_RIGHT_R   	;
	int		nLOW_MAX        	;
	int		nLOW_MIN        	;
	int		nLOW_HORI_MIN   	;
	int		nLOW_HORI_MAX   	;
	int		nLOW_CUTOFF_MIN 	;
	int		nLOW_CUTOFF_MAX 	;
	int		nLOW_HEIGHT_MIN1	;
	int		nLOW_HEIGHT_MAX1	;
	int		nLOW_HEIGHT_MIN2	;
	int		nLOW_HEIGHT_MAX2	;
	int		nLOW_HEIGHT_MIN3	;
	int		nLOW_HEIGHT_MAX3	;
	double	dLOW_RANGE_MIN1 	;
	double	dLOW_RANGE_MAX1 	;
	double	dLOW_RANGE_MIN2 	;
	double	dLOW_RANGE_MAX2 	;
	double	dLOW_RANGE_MIN3 	;
	double	dLOW_RANGE_MAX3 	;


	int		nLOW_STD_MIN1 ;
	int		nLOW_STD_MIN2 ;
	int		nLOW_STD_MAX1 ;
	int		nLOW_STD_MAX2 ;

};

struct stCamset
{
	stCamset()
	{
		nOutCamNum =0 ;
		nIn_CamNum =1 ;
		dOutScope = 2;
		dIn_Scope = 1 ;
	}
	int	nOutCamNum ;
	int nIn_CamNum ;
	double	dOutScope ;
	double	dIn_Scope ;
};

struct stCalibration
{
	int		nHIGH_CD[10] ;
	int		nLOW__CD[10] ;
	int		nHIGH_CD_ZERO ;

	int		nHIGH_ZERO_X ;
	int		nHIGH_ZERO_Y ;

	int		nHIGH_ANGLE_L1_X ;
	int		nHIGH_ANGLE_L1_Y ;
	int		nHIGH_ANGLE_L2_X ;
	int		nHIGH_ANGLE_L2_Y ;


	int		nHIGH_ANGLE_R1_X ;
	int		nHIGH_ANGLE_R1_Y ;
	int		nHIGH_ANGLE_R2_X ;
	int		nHIGH_ANGLE_R2_Y ;

	int		nHIGH_ANGLE_U1_X ;
	int		nHIGH_ANGLE_U1_Y ;
	int		nHIGH_ANGLE_U2_X ;
	int		nHIGH_ANGLE_U2_Y ;

	int		nHIGH_ANGLE_D1_X ;
	int		nHIGH_ANGLE_D1_Y ;
	int		nHIGH_ANGLE_D2_X ;
	int		nHIGH_ANGLE_D2_Y ;

	int		nLOW_CD_ZERO ;
	int		nLOW_CD_2000 ;
	int		nLOW_CD_5000 ;
	int		nLOW_CD_8000 ;
	int		nLOW_CD_10000 ;
	int		nLOW_CD_15000 ;
			 
	int		nLOW_ZERO_X ;
	int		nLOW_ZERO_Y ;
			 
	int		nLOW_ANGLE_L1_X ;
	int		nLOW_ANGLE_L1_Y ;

	int		nLOW_ANGLE_L2_X ;
	int		nLOW_ANGLE_L2_Y ;

	int		nLOW_ANGLE_R1_X ;
	int		nLOW_ANGLE_R1_Y ;

	int		nLOW_ANGLE_R2_X ;
	int		nLOW_ANGLE_R2_Y ;
			 
	int		nLOW_ANGLE_U1_X ;
	int		nLOW_ANGLE_U1_Y ;

	int		nLOW_ANGLE_U2_X ;
	int		nLOW_ANGLE_U2_Y ;
			 
	int		nLOW_ANGLE_D1_X ;
	int		nLOW_ANGLE_D1_Y ;

	int		nLOW_ANGLE_D2_X ;
	int		nLOW_ANGLE_D2_Y ;

};