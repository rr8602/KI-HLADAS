#pragma once
#include "afxwin.h"
#include "ColorButton.h"
#include "ColorStatic.h"
#include "StaticEx.h"
#include "afxcmn.h"

// CViewCamSet 폼 뷰입니다.

class CViewCamSet : public CViewMng
{
	DECLARE_DYNCREATE(CViewCamSet)

public:
	CViewCamSet();           // 동적 만들기에 사용되는 protected 생성자입니다.
	virtual ~CViewCamSet();

public:
	enum { IDD = IDD_VIEW_CAM_SET };

	
public:
	CColorStatic	 m_ST_NAME;

	CStatic	 m_ST_TEMP1;
	CStatic	 m_ST_TEMP2;
	CStatic	 m_ST_TEMP3;
	CColorStatic	 m_ST_LOG;
	CColorStatic	 m_ST_HORI;
	CColorStatic	 m_ST_VETY;
	CColorStatic	 m_ST_CD;
	CColorStatic	m_ST_EXPOSURE;
	CColorStatic	m_ST_EXPOSURE2;

	CBitmapButton	 m_BT_MAIN;

	CColorButton	 m_BT_CONFIG;
	CColorButton	 m_BT_CENTER;
	CColorButton	 m_BT_RELOAD;
	CColorButton	 m_BT_SAVE;
	CColorButton	 m_BT_RESET;


	CBitmapButton m_BT_ZOOMIN;
	CBitmapButton m_BT_ZOOMOUT;

	CColorButton m_BT_UP;
	CColorButton m_BT_DN;
	CColorButton m_BT_LASER;

	Point2d			m_oldPt ;
	int			  m_nOldValue ;
	BOOL			m_bFirst ;

	CString m_strX;
	CString m_strY ;
	CString m_strCD;

	CStatic			m_ST_IMAGE;
	
	double			m_dbExposure ;

	BOOL			m_bLaser ;


	

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 지원입니다.
	virtual void OnInitialUpdate();
	afx_msg void OnPaint();
	DECLARE_MESSAGE_MAP()
public:
	afx_msg void OnBnClickedBtMain();
	afx_msg void OnBnClickedBtMain2();
	afx_msg void OnBnClickedBtConfig();
	afx_msg void OnBnClickedBtImageLoad();
	void InitUI(); 
	void DisplayCamSet(Point pt , int nValue)  ;
	void DisplayCamSetClick(Point pt , int nValue)  ;
	
	
	void DisplayCamSet()  ;

	afx_msg void OnBnClickedBtZoomin();
	afx_msg void OnBnClickedBtZoomout();
	afx_msg void OnBnClickedBtCenter();
	afx_msg void OnBnClickedBtLoadparam();
	afx_msg void OnBnClickedBtExposure();
	afx_msg void OnBnClickedBtGetExposure();
	afx_msg void OnBnClickedButton2();
	afx_msg void OnBnClickedBtSave();
	
	afx_msg void OnBnClickedBtUp();
	afx_msg void OnBnClickedBtDn();
	
	
	

	afx_msg void OnTimer(UINT_PTR nIDEvent);
	
	afx_msg void OnBnClickedBtLaser();
	afx_msg void OnStnDblclickStParam();
	afx_msg void OnStnDblclickStHori();
};


