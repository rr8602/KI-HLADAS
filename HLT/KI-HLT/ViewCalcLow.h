#pragma once
#include "afxext.h"
#include "ColorStatic.h"
#include "ColorButton.h"

// CViewCalcLow 폼 뷰입니다.

class CViewCalcLow : public CViewMng
{
	DECLARE_DYNCREATE(CViewCalcLow)

public:
	CViewCalcLow();           // 동적 만들기에 사용되는 protected 생성자입니다.
	virtual ~CViewCalcLow();

public:
	enum { IDD = IDD_VIEW_CALC_LOW };
#ifdef _DEBUG
	virtual void AssertValid() const;
#ifndef _WIN32_WCE
	virtual void Dump(CDumpContext& dc) const;
#endif
#endif

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 지원입니다.
	virtual void OnInitialUpdate();
	DECLARE_MESSAGE_MAP()
public:
	afx_msg void OnPaint();
	afx_msg void OnBnClickedBtMain2();
	
	afx_msg void OnBnClickedBtAngleSave();
	afx_msg void OnBnClickedBtCam();
	afx_msg void OnBnClickedBtAngleZero();
	afx_msg void OnTimer(UINT_PTR nIDEvent);
	afx_msg void OnBnClickedBtLuxZero();
public:
	void CViewCalcLow::DisplayCalcData(Point pt , int nValue)  ;
	void InitUI() ;
	void CViewCalcLow::ClickCalcCDBtn(CColorStatic	*pStatic, int nIndex) ;
	void CViewCalcLow::SetButtonColor(CColorStatic	*pStatic, int nStatus);
	void CViewCalcLow::ClickCalcAngle(CColorStatic *pStatic, int nIndex);
public:
	
	int			m_nResCD ;
	Point		m_ptCutoff ;

	stCalibration		m_stOldData ;
	int					m_nBTStatus[10] ;	// 0 = 안쓸때 1= 기본 2=저장;


	CBitmapButton m_BT_MAIN;
	CBitmapButton m_BT_CAM;

	CColorStatic	 m_ST_UD;
	CColorStatic	 m_ST_LR;
	CColorStatic	 m_ST_CD;
	CColorStatic	 m_ST_HEIGHT;
	
	CColorButton	m_BT_LUX_INIT;
	CColorButton	m_BT_LUX_ZERO ;
	CColorButton	m_BT_LUX_SAVE;

	CButton			 m_BT_UNIT;

	CColorButton			m_BT_ANGLE_SAVE	 ;
	CColorButton			m_BT_ANGLE_INIT	 ;
	
	CString			m_strX ;
	CString			m_strY ;
	CString			m_strCD ;
	CString			m_strHeight ;

	double		m_dResCMX ;
	double		m_dResCMY  ;


	CColorStatic		m_ST_CALC_CD[10];
	CColorStatic		m_ST_CALC_ANGLE[8] ;
	CColorStatic		m_ST_CALC_ANGLE_ZERO ;

	afx_msg void OnStnClickedSt2000();
	afx_msg void OnBnClickedBtLuxInit();
	afx_msg void OnStnClickedSt5000();
	afx_msg void OnStnClickedSt8000();
	afx_msg void OnStnClickedSt10000();
	afx_msg void OnStnClickedSt15000();
	afx_msg void OnStnClickedSt20000();
	afx_msg void OnStnClickedSt25000();
	afx_msg void OnStnClickedSt30000();
	afx_msg void OnStnClickedSt35000();
	afx_msg void OnStnClickedSt40000();
	afx_msg void OnStnClickedStLe05();
	afx_msg void OnStnClickedStRi05();
	afx_msg void OnStnClickedStUp05();
	afx_msg void OnStnClickedStDn05();
	afx_msg void OnStnClickedStLe01();
	afx_msg void OnStnClickedStRi01();
	afx_msg void OnStnClickedStUp01();
	afx_msg void OnStnClickedStDn01();
	afx_msg void OnStnClickedStAngleZero01();
	afx_msg void OnBnClickedBtAngleInit();
	afx_msg void OnBnClickedBtLuxSave();
};