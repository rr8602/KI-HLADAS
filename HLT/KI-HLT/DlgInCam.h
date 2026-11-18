#pragma once
#include "stdafx.h"




class CDlgInCam : public CDialogEx
{
	DECLARE_DYNAMIC(CDlgInCam)

public:
	CDlgInCam(CWnd* pParent = NULL);   // 표준 생성자입니다.;
	virtual ~CDlgInCam();


	enum { IDD = IDD_CAM_IN };
	void ShowCam() ;

	BOOL m_bShow ;
protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 지원입니다.;

	DECLARE_MESSAGE_MAP()
public:
	virtual BOOL OnInitDialog();
	CStatic m_ST_IMAGE;
	afx_msg void OnBnClickedOk();
	afx_msg void OnClose();
	CStatic m_ST_DATA;
	CString m_strData;

	void SetData(int nX,int nY, int nValue)  ;
	afx_msg void OnBnClickedBtZoomin();
	virtual void PostNcDestroy();
};
