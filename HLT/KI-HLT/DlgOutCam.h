#pragma once
#include "afxwin.h"
#include "colorbutton.h"


// CDlgOutCam 대화 상자입니다.

class CDlgOutCam : public CDialogEx
{
	DECLARE_DYNAMIC(CDlgOutCam)

public:
	CDlgOutCam(CWnd* pParent = NULL);   // 표준 생성자입니다.
	virtual ~CDlgOutCam();

// 대화 상자 데이터입니다.
	enum { IDD = IDD_CAM_OUT };

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 지원입니다.

	DECLARE_MESSAGE_MAP()
public:
	afx_msg void OnBnClickedBtZoomin();
	afx_msg void OnBnClickedBtZoomout();
	afx_msg void OnBnClickedOk();
	virtual BOOL OnInitDialog();
	afx_msg void OnTimer(UINT_PTR nIDEvent);
	CStatic m_ST_IMAGE;
	CRect m_rect ;
	CRect m_WinRect ;
	afx_msg void OnDestroy();
	CBitmapButton m_BT_ZOOMIN;
	CBitmapButton m_BT_ZOOMOUT;
	afx_msg void OnBnClickedChkLaser();
	CButton m_CHK_LASER;
	CColorButton m_BT_LASER;
	CColorButton m_BT_OK;
	afx_msg void OnBnClickedBtLaser();

	BOOL m_bLaser ;

	VideoCapture	m_VideoCapture ;
	Mat				m_frameEven ;
	Mat				m_ImageRes ;
	void DrawMat(HDC hDC, cv::Mat& img);
	void DrawMat(HDC hDC, cv::Mat& img, int x, int y, int dw, int dh);

	afx_msg void OnPaint();

};
