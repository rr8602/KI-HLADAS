#pragma once
#include "afxwin.h"
#include "ColorStatic.h"
#include "ColorButton.h"



class CViewCalcHigh : public CViewMng
{
	DECLARE_DYNCREATE(CViewCalcHigh)

public:
	CViewCalcHigh();           // 동적 만들기에 사용되는 protected 생성자입니다.
	virtual ~CViewCalcHigh();

public:
	enum { IDD = IDD_VIEW_CALC_HIGH };

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 지원입니다.
	virtual void OnInitialUpdate();
	DECLARE_MESSAGE_MAP()
public:
	int m_nBTStatus[10] ;	// 0 = 안쓸때 1= 기본 2=저장;
	int m_nAngleStatus[8] ;	// 0 = 안쓸때 1= 기본 2=저장;
	int m_nAngleZeroStatus ;
	stCalibration		m_stOldData ;
	
	

	CColorStatic			 m_ST_NAME;
	
	CColorStatic	 m_ST_UD;
	CColorStatic	 m_ST_LR;
	CColorStatic	 m_ST_CD;
	CColorStatic	 m_ST_HEIGHT;
	CButton	 m_BT_UNIT;
	

	


	int			m_nResCD ;
	int			m_nOrinCD ;
	Point		m_ptHotPoing ;
	CButton			 m_BT_MAIN;
	CButton			 m_BT_CAM;
	
	
	
	CButton			m_BT_ANGLE_SAVE	 ;
	CButton			m_BT_ANGLE_INIT	 ;
	

	CColorStatic		m_ST_TEMP[10] ;
	CColorStatic		m_ST_CALC_CD[10];
	CColorStatic		m_ST_CALC_ANGLE[8] ;
	CColorStatic		m_ST_CALC_ANGLE_ZERO ;

	CButton	m_BT_LUX_INIT;
	CButton	m_BT_LUX_ZERO ;
	CButton	m_BT_LUX_SAVE;

	CString			m_strX ;
	CString			m_strY ;
	CString			m_strCD ;
	CString			m_strHeight ;

	double		m_dResCMX ;
	double		m_dResCMY  ;

public:
	void SetButtonColor(CColorStatic	*pStatic, int nStatus) ;
	void InitUI() ;
	void ClickCalcCDBtn(CColorStatic	*pStatic, int nStatus) ;
	void ClickCalcAngle(CColorStatic *pStatic, int nIndex);
	void DisplayCalcData(Point pt , int nValue)  ;

protected:
	afx_msg void OnPaint();
	afx_msg void OnBnClickedBtMain();
	afx_msg void OnBnClickedBtLuxSave();
	afx_msg void OnBnClickedBtCam();
	afx_msg void OnBnClickedBtAngleInit();
	afx_msg void OnBnClickedBtAngleSave();
	afx_msg void OnBnClickedBtLuxInit();
	afx_msg void OnBnClickedBtUnit();
	
	afx_msg void OnBnClickedBtLuxZero();
	afx_msg void OnTimer(UINT_PTR nIDEvent);
	
	afx_msg void OnStnClickedSt5000();

	
	afx_msg void OnStnClickedSt10000();
	afx_msg void OnStnClickedSt20000();
	afx_msg void OnStnClickedSt30000();
	afx_msg void OnStnClickedSt40000();
	afx_msg void OnStnClickedSt50000();
	afx_msg void OnStnClickedSt60000();
	afx_msg void OnStnClickedSt70000();
	afx_msg void OnStnClickedSt100000();
	afx_msg void OnStnClickedSt120000();
public:
	afx_msg void OnStnClickedStLe1();
	afx_msg void OnStnClickedStRi1();
	afx_msg void OnStnClickedStUp1();
	afx_msg void OnStnClickedStDn1();
	afx_msg void OnStnClickedStLe2();
	afx_msg void OnStnClickedStRi2();
	afx_msg void OnStnClickedStUp2();
	afx_msg void OnStnClickedStDn2();
	afx_msg void OnStnClickedStAngleZero();
	afx_msg void OnStnDblclickStMesureUd();
	afx_msg void OnStnClickedStMesureUd();
	afx_msg void OnBnClickedButton1();
	afx_msg void OnStnClickedSt80000();
	afx_msg void OnStnClickedSt90000();
};


