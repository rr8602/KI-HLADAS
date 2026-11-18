#pragma once

class CDlgManual : public CDialog
{
	DECLARE_DYNAMIC(CDlgManual)

public:
	CDlgManual(CWnd* pParent = NULL);   // 표준 생성자입니다.
	virtual ~CDlgManual();

// 대화 상자 데이터입니다.
	enum { IDD = IDD_DIALOG1 };

protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV 지원입니다.
	virtual BOOL OnInitDialog() ;
	CEdit				m_ED_HIGH_L_CD;
	CEdit				m_ED_HIGH_L_UD;
	CEdit				m_ED_HIGH_L_LR;
	CEdit				m_ED_HIGH_R_CD;
	CEdit				m_ED_HIGH_R_UD;
	CEdit				m_ED_HIGH_R_LR;

	CString				m_strHIGH_L_CD;
	CString				m_strHIGH_L_UD;
	CString				m_strHIGH_L_LR;
	CString				m_strHIGH_R_CD;
	CString				m_strHIGH_R_UD;
	CString				m_strHIGH_R_LR;
	int	m_n2DS ;

	Ctbl_Result m_cResult;
	DECLARE_MESSAGE_MAP()
public:
	afx_msg void OnBnClickedButton1();
};
