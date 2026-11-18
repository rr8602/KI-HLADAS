#pragma once
#include "resource.h"
#include "afxwin.h"
#include "afxcmn.h"
#include "SubList.h"
#include "ColorStatic.h"
#include "ColorButton.h"
class CViewMain : public CViewMng
{
	DECLARE_DYNCREATE(CViewMain)
public:
	CViewMain();           
	virtual ~CViewMain();

public:
	enum { IDD = IDD_VIEW_MAIN };

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    
	virtual void OnInitialUpdate();
	DECLARE_MESSAGE_MAP()
	
	CStatic m_PB_LIST;
	CStatic m_PB_DATE;
	CListCtrl m_ListCar;
	CString m_strDateDisplay ;

	int		m_nHorL_BeamFilter ;
	int					m_nSelectList ;

public:
	void UpdateListData();
	void ListView_SetSelect(HWND hWnd, int itemPos, BOOL bEnsureVisible = TRUE) ;
	void InitUI() ;
	void	ListDN();
	void	ListUP();
	void	SelectListData(int nIndex) ;
	void	Refresh2RDDS(int nDS) ;
	void	SetCenterPosition(Point2f p0) ;
	void	SetMeasureData(Point2f p0) ;
	void	DisplayMeasureData(Point pt , int nValue)  ;
	void	DisplayMeasureDataLow(Point pt , int nValue) ;
	void	RefreshModel(CString strModel) ;
	//CStatic m_ST_DATE;
	CButton m_CHK_FILTER;
	CButton m_RD_KIMD_H;
	CButton m_RD_KIMD_L;
	CButton m_RD_DS2;
	CButton m_RD_DS4;
	
	CBitmapButton m_BT_End;
	CBitmapButton m_BT_DEL;
	CBitmapButton m_BT_RESEND;
	CBitmapButton m_BT_REPORT;
	CBitmapButton m_BT_DataFind;
	CBitmapButton m_BT_Config;
	CBitmapButton m_BT_RUN;

	CColorStatic	 m_ST_STATE_CAM_IN;
	CColorStatic	 m_ST_STATE_CAM_OUT;
	CColorStatic	 m_ST_STATE_SVR;
	CColorStatic	 m_ST_STATE_CTR;

	CColorButton	m_BT_REMOTE;
	CColorButton	m_BT_TESTCAR;
	CButton m_CHK_BIKE;

	CBitmap				m_bitmap_Find_OFF;
	CBitmap				m_bitmap_Find_ON;

	CBitmap				m_bitmap_DS1_OFF;
	CBitmap				m_bitmap_DS1_ON;

	CBitmap				m_bitmap_DS2_OFF;
	CBitmap				m_bitmap_DS2_ON;
	CBitmap				m_bitmap_DS4_OFF;
	CBitmap				m_bitmap_DS4_ON;
	CBitmap				m_bitmap_LIGHT_H_OFF;
	CBitmap				m_bitmap_LIGHT_H_ON;
	CBitmap				m_bitmap_LIGHT_L_OFF;
	CBitmap				m_bitmap_LIGHT_L_ON;

	int				m_nDS;		// 0 = 2등식 1 = 4등식 or 1등식;
	int				m_nHorL_Beam;	// 0 = 상향등 1 =  하향등 2 = 상,하향등;

	CFont				m_font;
	CFont				m_fontCB;

	//BOOL				m_nDS ;
	
	int					m_nResCD ;
	int					m_nOrinCD ;


	CString				m_strCD ;
	Point				m_ptHotPoing ;


	CString			m_strBUHOX ;
	CString			m_strBUHOY ;

	CString			m_strX ;
	CString			m_strY ;

	CString			m_strData ;
	CStatic			m_ST_DATA ;

	double		m_dResCMX ;
	double		m_dResCMY ;
	CStatic m_ST_MODEL;
	
	CButton m_CHK_F_LINE;
	CButton m_CHK_S_LINE;
	CStatic m_ST_IN;
	CStatic m_ST_OUT;
	CStatic m_ST_ALIGN;
	CStatic m_ST_MEASURE;
	CEdit m_ED_OUT;
	CEdit m_ED_IN;
	CEdit m_ED_BOARD;

	Point2f m_oldPos ;

	CHeadlampFC	*m_hlFC ;
	CHeadlampPA	*m_hlPA ;




	BOOL		m_bEnableWindow ;
	void CViewMain::EnableControls(BOOL bEnable);
	void CViewMain::RefreshModel()  ;


	
public:
	afx_msg void OnBnClickedBtStart();
	afx_msg void OnBnClickedBtConfig();
	afx_msg void OnPaint();
	afx_msg void OnBnClickedBtReport();
	afx_msg void OnBnClickedBtTerminate();
	afx_msg void OnBnClickedBtDatafind();
	afx_msg void OnBnClickedChkFilter();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBnClickedBtDel();
	afx_msg void OnLvnItemchangedListRecv(NMHDR *pNMHDR, LRESULT *pResult);
	afx_msg void OnBnClickedBtResend();
	afx_msg void OnBnClickedRdDs2();
	afx_msg void OnBnClickedRdDs4();
	
	
	afx_msg void OnBnClickedBtRemote();
	afx_msg void OnBnClickedRdKindH();
	afx_msg void OnBnClickedRdKindL();
	afx_msg void OnBnClickedBtTestcar();
	afx_msg void OnTimer(UINT_PTR nIDEvent);
	
	afx_msg void OnBnClickedChkBike();
	
	afx_msg void OnBnClickedBtRun4();
	
	afx_msg void OnBnClickedBtRun2();
	afx_msg void OnBnClickedBtRun5();
	afx_msg void OnBnClickedButton3();
	afx_msg void OnStnDblclickStTemp1();
	afx_msg void OnBnClickedBtRun3();
	afx_msg void OnBnClickedBtSaveOut();
	afx_msg void OnBnClickedBtSaveIn();
	afx_msg void OnBnClickedBtLoadA();
	afx_msg void OnBnClickedBtLoadM();
	afx_msg void OnBnClickedBtCalc();
	
	afx_msg void OnBnClickedBtLaserOff();
	afx_msg void OnBnClickedBtLaserOn();
	afx_msg void OnBnClickedChkFLine();
	afx_msg void OnBnClickedBtCalc2();
	
	
	afx_msg void OnBnClickedBtGridOn();
	afx_msg void OnBnClickedBtGridOff();
	afx_msg void OnBnClickedBtTargetOn();
	afx_msg void OnBnClickedBtTargetOff();
	afx_msg void OnBnClickedBtDataOn();
	afx_msg void OnBnClickedBtDataOff();
	afx_msg void OnBnClickedBtGridOn2();
	afx_msg void OnBnClickedBtGridOff2();
	afx_msg void OnBnClickedBtTargetOn2();
	afx_msg void OnBnClickedBtTargetOff2();
	afx_msg void OnBnClickedBtDataOn2();
	afx_msg void OnBnClickedBtDataOff2();
	afx_msg void OnStnDblclickStModel();
	CComboBox m_CBO_MODEL;
	afx_msg void OnCbnSelchangeCboModel();
};
