#pragma once
#include "afxwin.h"
#include "ColorButton.h"


#include "ColorButton.h"
#include "ColorStatic.h"
#include "StaticEx.h"
class CViewMesure : public CViewMng
{
	DECLARE_DYNCREATE(CViewMesure)

public:
	CViewMesure();           // 동적 만들기에 사용되는 protected 생성자입니다.
	virtual ~CViewMesure();

public:
	enum { IDD = IDD_VIEW_MESURE };

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 지원입니다.
	virtual void OnInitialUpdate();
	DECLARE_MESSAGE_MAP()

public:
	void InitUI()  ;
public:
	afx_msg void OnBnClickedBtMain();
	afx_msg void OnPaint();
	
	afx_msg void OnBnClickedBtNext();
	afx_msg void OnStnDblclickStName();

	CColorStatic	m_ST_NAME;
	CString			m_strNAME;

	CBitmapButton			m_BT_MAIN;
	CBitmapButton			m_BT_NEXT;
	CBitmapButton			m_BT_ZOOMIN;
	CBitmapButton			m_BT_ZOOMOUT;
	CColorStatic		m_ST_TEMP1 ;
	CColorStatic		m_ST_TEMP2 ;
	CColorStatic		m_ST_TEMP3 ;
	CColorStatic		m_ST_TEMP4 ;

	CColorStatic		m_ST_UD ;
	CColorStatic		m_ST_LR ;
	CColorStatic		m_ST_CD ;
	CColorStatic		m_ST_HE ;

	CColorStatic		m_ST_RESULT_CD;
	CColorStatic		m_ST_RESULT_UD;
	CColorStatic		m_ST_RESULT_LR;
	
	int				m_nDegLR ;
	int				m_nMinLR ;
	int				m_nDegUD ;
	int				m_nMinUD ;

	double			m_dDegreen ;

	//int				m_nCD ;

	int				m_nSTD_UP ;
	int				m_nSTD_DN ;
	int				m_nSTD_LE ;
	int				m_nSTD_RI ;
	int				m_nSTD_CD ;


	CString			m_strBUHOX;
	CString			m_strBUHOY ;

	

	CString			m_strUD ;
	CString			m_strLR ;
	CString			m_strCD ;

	CString			m_strCDPAN ;
	CString			m_strUDPAN ;
	CString			m_strLRPAN ;

	int			m_nResCD ;
	Point		m_ptHotPoing ;

	CString			m_strX ;
	CString			m_strY ;

	CString			m_strData ;
	CStatic			m_ST_DATA ;

	double		m_dResCMX ;
	double		m_dResCMY ;

public:
	void MakeResultData(Ctbl_Result *pData, int nLorR) ;
	void UpdateDisplay() ;
	void UpdatePanjung() ;
	void InitLowLamp();
	void InitHighLamp();

	void UpdateDisplayCm()  ;
	void UpdateDisplayDeg() ;
	void NextButton() ;

	void SetData(float nX, float nY, int nXHot, int nYHot , int nValue)  ;
	void DisplayMeasureData(Point pt , int nValue)  ;
	void ColorChangeCD(CDC *pDC, CWnd *pWnd) ;
	void ColorChangeUD(CDC *pDC, CWnd *pWnd) ;
	void ColorChangeLR(CDC *pDC, CWnd *pWnd) ;


	afx_msg void OnBnClickedBtChangeUnit();
	afx_msg void OnBnClickedButton2();
	CStatic m_ST_IMAGE;
	afx_msg void OnTimer(UINT_PTR nIDEvent);
	afx_msg void OnStnClickedStName();
	afx_msg void OnBnClickedButton3();
	afx_msg void OnBnClickedButton4();
	afx_msg void OnBnClickedBtZoomin();
	afx_msg void OnBnClickedBtZoomout();
	afx_msg void OnStnDblclickStHe();
	afx_msg void OnStnDblclickStUd();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
};