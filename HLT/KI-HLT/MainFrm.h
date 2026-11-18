#pragma once
#include "ViewMng.h"
#include "xLog.h"
#include "TcpClient.h"
#include "TcpManager.h"
#include "DBMng.h"

#include "CommThread.h"
#include "SerialComm.h"
#include "SerialBoard.h"
#include "DlgSimulator.h"
#include "DlgInCam.h"
#include "ImageProcess.h"
#include "CamOuter.h"
#include "DataStruct.h"
#include "CIDSCamSet.h"
#include "CamInner.h"
#include "DlgInCam.h"
#include "DlgBoardComm.h"
#include "DlgParamSet.h"
#include "DlgParamAlign.h"
#include "DlgModelParam.h"
#include "SerialBoardNew.h"
class CKIHLTView;
class CMainFrame : public CFrameWnd
{
	
protected: 
	CMainFrame();
	virtual ~CMainFrame();
	DECLARE_DYNCREATE(CMainFrame)


	virtual BOOL PreCreateWindow(CREATESTRUCT& cs);

public:
	DECLARE_MESSAGE_MAP()

public:

	int						m_nCurrentView;
	CKIHLTView*				m_pMainView;
	CViewMng*				m_pFormView[TOTALVIEW] ;
	CViewMng*				m_pCurrentWnd ;

	CDlgSimulator*			m_pDlgSimul ;
	CDlgBoardComm*			m_pDlgBoard ;
	CDlgParamSet*			m_pDlgParam ;
	CDlgParamAlign*			m_pDlgAlign	;
	CDlgInCam*				m_pDlgInCam ;
	CDlgModelParam*			m_pDlgModel ;
	CDBMng					m_Database;	//DB 변수	
	CxLog					m_LogClient;
	CxLog					m_LogServer;
	CTcpClient				m_TcpClient;
	CTcpManager				m_TcpServer;
	
	CCommThread				m_CommThread;
	stReceiveData			m_stBoard ;
	
	//CSerialComm				m_SerialComm ;
	CSerialBoard			m_SerialBoard ;
	CString					m_strProgramPath;

	stConfig				m_stConfig ;
	//stStdData				m_stSTDData ;
	Ctbl_StdDAta			m_stSTDData ;
	stCamset				m_stCamSet ;
	stParam					m_stParam ;
	stParamAlign			m_stParamAlign ;
	stCalibration			m_stCalibration ;

	CString					m_selectCarName ;

	CIDSCamSet				m_IDSCam ;
	CIDSCamSet				m_IDSCam_OUT ;

	int						m_nStep ; // 0 ; 대기 1 : 좌 or 우 2 : 좌 or 우;

	int						m_nDS ; // 0 2등식 1 4등식;
	int						m_nHorL_Beam ; // 0 상향 1 하향;

	int						m_nCalcHorL ;

	int						m_nLorR ; // L 0 R 1

	CString					m_strHeader ;
	CString					m_strDS ;
	CString					m_strHorL ;
	CString					m_strLorR ;

	double					m_fUD ;  // 기본 단위는 cm으로 되어있음.;
	double					m_fLR ;  // 기본 단위는 cm으로 되어있음.;
	ULONG					m_ulCD ;

	Ctbl_CarInfo			m_tbl_CarInfo ;
	Ctbl_Result				m_tbl_ResultH ;
	Ctbl_Result				m_tbl_ResultL ;

	CCamOuter				m_CamOut ;
	CCamInner				m_Cam_In ;
	CImageProcess			m_ImageProcess ;

	BOOL					m_bBike ;
	BOOL					m_bCalcMode ;

	int						m_nAlignWidth;
	int						m_nAlignHeight;

	int						m_nMeasureWidth;
	int						m_nMeasureHeight;
	Point2f					m_oldPos ;
	int						m_nCutLHDorRRD ;


	BOOL					m_bLineOut ;
	BOOL					m_bLineIN ;

	BOOL					m_bTargetOut ;
	BOOL					m_bTargetIn ;

	BOOL					m_bIn_DataShow ;
	BOOL					m_bOutDataShow ;

	int	nXOffset;
	int nYOffset ;
	CTbl_Model				m_cCurModel  ;
public:
	afx_msg void OnTimer(UINT_PTR nIDEvent);
	afx_msg int OnCreate(LPCREATESTRUCT lpCreateStruct);
	afx_msg void OnClose() ;
	afx_msg LRESULT OnTrayMessage(WPARAM wParam, LPARAM lParam);

public:
	void		InitalPage() ;
	void		ShowSelectedView(int index);
	BOOL		CreateDir(CString dir) ;
	BOOL		CreateSimpleWnd(CWnd& rwnd,CString sWndClsName,DWORD dwStyle,CWnd* rpwndParent,	CRect rc =CRect(0,0,0,0),DWORD dwExStyle =NULL);
	CString		GetProgramPath();
	void		ConnectSocketServer();
	CString		GetInstancePath(HINSTANCE hInstance);
	void		UpdateList();

	
	BOOL CMainFrame::SendResData(CString strJSNO, CString strCARNO ,CString  L_UD, CString L_LR, CString L_LUX,
		CString R_UD, CString R_LR,CString R_LUX, CString strKIND, BOOL bSerial = TRUE) ;
	BOOL CMainFrame::SendResDataKimc(Ctbl_Result *pData) ;

	CString ReadInIValue(CString strSecsion, CString strKey, CString strFile="config.ini") ;
	int     ReadInIValueInt(CString strSecsion, CString strKey, CString strFile="config.ini") ;
	double	ReadInIValueDouble(CString strSecsion, CString strKey, CString strFile="config.ini");
	void	WriteInIValue(CString strSecsion, CString strKey, CString strValue, CString strFlie = "config.ini");
	void	WriteInIValue(CString strSecsion, CString strKey, int nValue, CString strFlie = "config.ini");
	void CMainFrame::TrayStateSetup(int parm_command, const char *parm_tip_string) ;
	void	ReadIniFile() ;
	void	ReadStdFile() ;
	void	ReadCamFile(); 
	void	ReadPARAMFile() ;
	void	ReadPARAMFileAlign() ;
	void	ReadCalFileHighCD() ;
	void	ReadCalFileHighAngle() ;

	void	ReadCalFileLowCD() ;
	void	ReadCalFileLowAngle() ;


	void	LoadParamFromModel(CString strModel) ;
	void	SaveCamFile() ;
	void	WriteIniFile();
	void	UpdateDisplay() ;
	void	SetCD(ULONG ulCD) {m_ulCD = ulCD;} 
	void	SetUD(double fUD) {m_fUD = fUD;}  
	void	SetLR(double fLR) {m_fLR = fLR;}  
	ULONG   GetCD(){return m_ulCD ;}
	double	GetUD(){return m_fUD ;}
	double	GetLR(){return m_fLR ;}
		
	double	DegreeToCM(double dDeg ) ;
	double	CMToDegree(double dCM ) ;
	double	DegreeMinToCM(double dDegMin) ;
	double	DegreeMinToCM(int nDeg, int nMin) ;
	void	DegreeToDegMin(IN double dDeg , OUT int &nResDeg, OUT int &nMin) ;
	void	ClearInfoDB() ;
	void	ClearResDB() ;
	
	void	GetLowStdValue(IN int nHeight, OUT int &nMIN, int &nMAX) ;
	void	OuterCamShow(cv::Mat srcImage) ;

	void	DisplayCamSet(Point pt, int nValue) ;
	void	DisplayCalcValue(Point pt, int nValue) ;
	void	DisplayCalcValueLow(Point pt, int nValue) ;
	void	DisplayCamSetClick(Point pt, int nValue) ;
	void	DisplayMeasureValue(Point pt, int nValue) ;

	void    ReceiveBoardData(CString strData) ;
	void	RefreshCalcData() ;
	void	RefreshCalcDataLow()  ;
	void	RefreshAngleData() ;
	void	RefreshAngleDataLow() ;
	void	RegistTestNum() ;
	void	SS_InvalidTextUpdate(CWnd *pWnd) ;
	//Calibration

	double  GetPixcelToCMX_L() ;
	double  GetPixcelToCMY_U() ;

	double  GetPixcelToCMX_R() ;
	double  GetPixcelToCMY_D() ;

	Point2f ConvertWinPosToCM( Point pt ) ;

	double	dCalcDataL(int nInputData) ;
	double	dCalcDataR(int nInputData);
	double	dCalcDataU(int nInputData) ;
	double	dCalcDataD(int nInputData) ;


	double	dCalcDataL_Low(int nInputData) ;
	double	dCalcDataR_Low(int nInputData);
	double	dCalcDataU_Low(int nInputData) ;
	double	dCalcDataD_Low(int nInputData) ;

	

	void	SetArrayCalcCDHigh() ;
	BOOL	CheckBettery()  ;
	void	DoEvents() ;
	void	SLEEPS(int Wtv) ;

	int		GetSpanValue(int nReadValue, int nKey, int nValue, double Span) ;
	int		GetCalcLux(int nRealvalue) ;
	int		GetCalcLuxLow(int nRealvalue) ;
	void	LASER_OnOff(BOOL bON); 
	CSerialBoardNEW			m_SerialBoardNew;
	int		m_nAng_Key[3] ;

	int		m_nH_Ang_Val_L[3] ;
	int		m_nH_Ang_Val_R[3] ;

	int		m_nH_Ang_Val_U[3] ;
	int		m_nH_Ang_Val_D[3] ;
	

	
	int		m_nL_Ang_Val_L[3] ;
	double	m_dL_Ang_Span_L[2] ;

	int		m_nL_Ang_Val_R[3] ;
	double	m_dL_Ang_Span_R[2] ;


	int		m_nL_Ang_Val_U[3] ;
	double	m_dL_Ang_Span_U[2] ;


	int		m_nL_Ang_Val_D[3] ;
	double	m_dL_Ang_Span_D[2] ;


public: 
	int		m_nCalcCount ;
	int		m_nCalcCountLow ;

	int		m_arrKey[10] ;
	int		m_arrValue[10] ;
	double	m_dArrSpanvalue[10] ;


	int		m_arrKeyLow[10] ;
	int		m_arrValueLow[10] ;
	double	m_dArrSpanvalueLow[10] ;

	CString				m_arrHIGHCD[10] ;
	CString				m_arrLOW_CD[10] ;
	BOOL				m_bFinishMakeOffset ;

	BOOL	m_bKimcServer ;

	int		m_nCutOffLineCount ;
	int					m_nXOffset ;
	int					m_nYOffset ;

	BOOL	m_nCutOffLorR ;

	void		CalibrationHighCD(int nIndex, int nValue) ;
	void		Calibration_LowCD(int nIndex, int nValue) ;

	int			GetIndexHighCD(int nCalcSTD);
	int			GetIndex_LowCD(int nCalcSTD);
	
	virtual BOOL PreTranslateMessage(MSG* pMsg);

	void		SaveCalcAngle();
	void		SaveCalcLux() ;
	void		MakeOffset(int nX, int nY) ;

};