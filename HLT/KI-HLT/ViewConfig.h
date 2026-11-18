#pragma once
#include "afxwin.h"
#include "MyStatic.h"

#include "ColorButton.h"
#include  "ColorStatic.h"

// CViewConfig 폼 뷰입니다.

class CViewConfig : public CViewMng
{
	DECLARE_DYNCREATE(CViewConfig)

public:
	CViewConfig();           // 동적 만들기에 사용되는 protected 생성자입니다.
	virtual ~CViewConfig();

public:
	enum { IDD = IDD_VIEW_CONFIG };

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 지원입니다.

	DECLARE_MESSAGE_MAP()
public:
	afx_msg void OnBnClickedBtMain();
	afx_msg void OnPaint();
	virtual void OnInitialUpdate();

	afx_msg void OnBnClickedBtSave();
	
	CColorButton	 m_BT_HIGH;
	CColorButton	 m_BT_LOW;
	CColorButton	 m_BT_CAM;
	CColorButton	 m_BT_CAM_IN ;
	
	CColorButton	 m_RD_MIN;
	CColorButton	 m_RD_CM;
	CColorButton	 m_RD_L;
	CColorButton	 m_RD_DEG;
	CColorButton	 m_RD_R;
	

	CColorStatic				m_ST_IP;
	CColorStatic				m_ST_PORT;
	CColorStatic				m_ST_COM_BOARD;
	CColorStatic				m_ST_COM_PC;

	
	CString				m_strIP ;
	CString				m_strPORT;
	CString				m_strCOM_BOARD ;
	CString				m_strCOM_PC ;

	int					m_nLeftRight ;
	int					m_nDisplayMode ;

	CBitmapButton		m_BT_SAVE;
	CBitmapButton		m_BT_MAIN;
	CComboBox		m_CB_ORDER;
	CComboBox		m_CB_UNIT;
	CColorButton	m_BT_STD;
	CColorButton	m_BT_REMOTE;
	CColorButton	m_BT_TESTCAR;

	CColorStatic	 m_ST_STATE_CAM_IN;
	CColorStatic	 m_ST_STATE_CAM_OUT;
	CColorStatic	 m_ST_STATE_SVR;
	CColorStatic	 m_ST_STATE_CTR;

	CColorStatic m_ST_TEMP1;
	CColorStatic m_ST_TEMP2;
	CColorStatic m_ST_TEMP3;
	CColorStatic m_ST_TEMP4;
	CColorStatic m_ST_TEMP5;


public: 
	void			RefreshUI() ;
	afx_msg void OnBnClickedBtCalibrationH();
	afx_msg void OnBnClickedBtCalibrationL();
	afx_msg void OnBnClickedBtCamSet();
	afx_msg void OnBnClickedBtCamSetIn();
	afx_msg void OnTimer(UINT_PTR nIDEvent);
	afx_msg void OnStnClickedStCom();
	afx_msg void OnStnClickedStIp();
	afx_msg void OnStnClickedStPort();
	
	
	afx_msg void OnBnClickedBtStd();
	

	afx_msg void OnBnClickedBtRemote();
	afx_msg void OnBnClickedBtTestcar();
	afx_msg void OnStnClickedStComPc();
	afx_msg void OnStnDblclickStTemp3();
	afx_msg void OnStnDblclickStTemp1();
};


