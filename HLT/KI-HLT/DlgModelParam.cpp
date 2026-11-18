// DlgModelParam.cpp : 구현 파일입니다.
//

#include "stdafx.h"
#include "KI-HLT.h"
#include "DlgModelParam.h"


// CDlgModelParam 대화 상자입니다.

IMPLEMENT_DYNAMIC(CDlgModelParam, CDialogEx)

CDlgModelParam::CDlgModelParam(CWnd* pParent /*=NULL*/)
	: CDialogEx(CDlgModelParam::IDD, pParent)
{
	TRACE("") ;
}

CDlgModelParam::~CDlgModelParam()
{
}

void CDlgModelParam::DoDataExchange(CDataExchange* pDX)
{
	CDialogEx::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_LIST_MODEL, m_List_Model);
	DDX_Control(pDX, IDC_MODEL_NM, m_ED_MODEL_NM);

	DDX_Control(pDX, IDC_A_HP_CNT, m_ED_A_HP_CNT);
	DDX_Control(pDX, IDC_A_HP_THE, m_ED_A_HP_THE);
	DDX_Control(pDX, IDC_A_BE_CNT, m_ED_A_BE_CNT);
	DDX_Control(pDX, IDC_A_ALGORI, m_CB_A_ALGORI);
	DDX_Control(pDX, IDC_M_HP_CNT, m_ED_M_HP_CNT);
	DDX_Control(pDX, IDC_M_HP_THE, m_ED_M_HP_THE);
	DDX_Control(pDX, IDC_M_CL_CNT, m_ED_M_CL_CNT);
	DDX_Control(pDX, IDC_M_CL_THE, m_ED_M_CL_THE);
	DDX_Control(pDX, IDC_M_OFF_XL, m_ED_M_OFF_XL);
	DDX_Control(pDX, IDC_M_OFF_YL, m_ED_M_OFF_YL);
	DDX_Control(pDX, IDC_M_OFF_XR, m_ED_M_OFF_XR);
	DDX_Control(pDX, IDC_M_OFF_YR, m_ED_M_OFF_YR);

	DDX_Control(pDX, IDC_M_BE_CNT, m_ED_M_BE_CNT);
	DDX_Control(pDX, IDC_M_ALGORI, m_CB_M_ALGORI);
	DDX_Control(pDX, IDC_C_ALGORI, m_CB_C_ALGORI);
	DDX_Control(pDX, IDC_M_EXPOSU, m_ED_M_EXPOSU);
	DDX_Control(pDX, IDC_A_EXPOSU, m_ED_A_EXPOSU);


	DDX_Text(pDX, IDC_MODEL_NM, m_strMODEL_NM);
	DDX_Text(pDX, IDC_A_HP_CNT, m_strA_HP_CNT);
	DDX_Text(pDX, IDC_A_HP_THE, m_strA_HP_THE);
	DDX_Text(pDX, IDC_A_BE_CNT, m_strA_BE_CNT);
	DDX_Text(pDX, IDC_M_HP_CNT, m_strM_HP_CNT);
	DDX_Text(pDX, IDC_M_HP_THE, m_strM_HP_THE);
	DDX_Text(pDX, IDC_M_CL_CNT, m_strM_CL_CNT);
	DDX_Text(pDX, IDC_M_CL_THE, m_strM_CL_THE);
	DDX_Text(pDX, IDC_M_OFF_XL, m_strM_OFF_XL);
	DDX_Text(pDX, IDC_M_OFF_YL, m_strM_OFF_YL);
	DDX_Text(pDX, IDC_M_OFF_XR, m_strM_OFF_XR);
	DDX_Text(pDX, IDC_M_OFF_YR, m_strM_OFF_YR);

	DDX_Text(pDX, IDC_M_BE_CNT, m_strM_BE_CNT);
	
	DDX_Text(pDX, IDC_M_EXPOSU, m_strM_EXPOSU);
	DDX_Text(pDX, IDC_A_EXPOSU, m_strA_EXPOSU);


	DDX_Control(pDX, IDC_A_X_MARJIN, m_ED_A_X_MARJIN);
	DDX_Control(pDX, IDC_A_Y_MARJIN, m_ED_A_X_MARJIN);
	
	DDX_Text(pDX, IDC_A_X_MARJIN, m_strA_X_MARJIN);
	DDX_Text(pDX, IDC_A_Y_MARJIN, m_strA_Y_MARJIN);

	DDX_Radio(pDX, IDC_RD_HLD_POS, m_nHDL_POS) ;

	
	
}


BEGIN_MESSAGE_MAP(CDlgModelParam, CDialogEx)
	ON_LBN_SELCHANGE(IDC_LIST_MODEL, &CDlgModelParam::OnLbnSelchangeList2)
	ON_BN_CLICKED(IDC_BT_ADD, &CDlgModelParam::OnBnClickedBtAdd)
	ON_BN_CLICKED(IDC_BT_EDT, &CDlgModelParam::OnBnClickedBtEdt)
	ON_BN_CLICKED(IDC_BT_DEL, &CDlgModelParam::OnBnClickedBtDel)
END_MESSAGE_MAP()





BOOL CDlgModelParam::OnInitDialog()
{
	CDialogEx::OnInitDialog();
	ShowParam() ;
	return TRUE;  
	
}

void CDlgModelParam::ShowParam()
{
	CArray<CTbl_Model, CTbl_Model&> cArr ;
	ma->m_Database.FindModelParam(&cArr) ;

	m_List_Model.ResetContent() ;

	for ( int ni = 0 ; ni < cArr.GetCount() ; ni++)
	{
		CString strModel = cArr[ni].MODEL_NM;
		m_List_Model.AddString(strModel) ;
	}

	ShowWindow(SW_SHOW) ;
	

}
void CDlgModelParam::PostNcDestroy()
{
	delete this ;
	CDialogEx::PostNcDestroy();
}


void CDlgModelParam::OnLbnSelchangeList2()
{
	CString strModel ;
	
	m_List_Model.GetText(m_List_Model.GetCurSel(), strModel) ;
	//m_List_Model.GetItemData() ;
	CTbl_Model	cData ;
	ma->m_Database.FindModelParam(&cData, strModel) ;

	m_strMODEL_NM = cData.MODEL_NM ;
	m_strA_HP_CNT = cData.A_HP_CNT ;
	m_strA_HP_THE = cData.A_HP_THE ;
	m_strA_BE_CNT = cData.A_BE_CNT ;
	m_strM_HP_CNT = cData.M_HP_CNT ;
	m_strM_HP_THE = cData.M_HP_THE ;
	m_strM_CL_CNT = cData.M_CL_CNT ;
	m_strM_CL_THE = cData.M_CL_THE ;
	m_strM_OFF_XL = cData.M_OFF_XL ;
	m_strM_OFF_YL = cData.M_OFF_YL ;
	m_strM_OFF_XR = cData.M_OFF_XR ;
	m_strM_OFF_YR = cData.M_OFF_YR ;

	m_strM_BE_CNT = cData.M_BE_CNT ;
	m_strM_EXPOSU = cData.M_EXPOSU ;
	m_strA_EXPOSU = cData.A_EXPOSU ;

	m_strA_X_MARJIN = cData.A_XMARJI ;
	m_strA_Y_MARJIN = cData.A_YMARJI ;




	m_CB_A_ALGORI.SetCurSel(atoi(cData.A_ALGORI)) ;
	m_CB_M_ALGORI.SetCurSel(atoi(cData.M_ALGORI)) ;
	m_CB_C_ALGORI.SetCurSel(atoi(cData.C_ALGORI)) ;

	m_nHDL_POS = atoi(cData.E_HDLPOS) ;

	UpdateData(FALSE) ;
}


void CDlgModelParam::OnBnClickedBtAdd()
{
	UpdateData(TRUE) ;

	if ( IDYES== AfxMessageBox(_T("추가 하시겠습니까?"), MB_YESNO|MB_ICONQUESTION) )
	{
		CStringArray arrName, arrVal;
		arrName.Add("MODEL_NM"); arrVal.Add(m_strMODEL_NM);
		arrName.Add("A_HP_CNT"); arrVal.Add(m_strA_HP_CNT);
		arrName.Add("A_HP_THE"); arrVal.Add(m_strA_HP_THE);
		arrName.Add("A_BE_CNT"); arrVal.Add(m_strA_BE_CNT);
		arrName.Add("M_HP_CNT"); arrVal.Add(m_strM_HP_CNT);
		arrName.Add("M_HP_THE"); arrVal.Add(m_strM_HP_THE);
		arrName.Add("M_CL_CNT"); arrVal.Add(m_strM_CL_CNT);
		arrName.Add("M_CL_THE"); arrVal.Add(m_strM_CL_THE);
		arrName.Add("M_OFF_XL"); arrVal.Add(m_strM_OFF_XL);
		arrName.Add("M_OFF_YL"); arrVal.Add(m_strM_OFF_YL);
		arrName.Add("M_OFF_XR"); arrVal.Add(m_strM_OFF_XR);
		arrName.Add("M_OFF_YR"); arrVal.Add(m_strM_OFF_YR);

		arrName.Add("M_BE_CNT"); arrVal.Add(m_strM_BE_CNT);
		arrName.Add("M_EXPOSU"); arrVal.Add(m_strM_EXPOSU);
		arrName.Add("A_EXPOSU"); arrVal.Add(m_strA_EXPOSU);

		arrName.Add("A_XMARJI"); arrVal.Add(m_strA_X_MARJIN);
		arrName.Add("A_YMARJI"); arrVal.Add(m_strA_Y_MARJIN);

		



		CString strTemp;

		strTemp.Format("%d", m_CB_A_ALGORI.GetCurSel()) ;
		arrName.Add("A_ALGORI"); arrVal.Add(strTemp);
		strTemp.Format("%d", m_CB_M_ALGORI.GetCurSel()) ;
		arrName.Add("M_ALGORI"); arrVal.Add(strTemp);

		strTemp.Format("%d", m_CB_C_ALGORI.GetCurSel()) ;
		arrName.Add("C_ALGORI"); arrVal.Add(strTemp);


		CString strHDL ;
		strHDL.Format("%d", m_nHDL_POS) ;
		arrName.Add("E_HDLPOS"); arrVal.Add(strHDL);

		if ( ma->m_Database.SendSqpStringInsert("tbl_Spec", arrName, arrVal) )
		{
			AfxMessageBox("등록 완료") ;
		}
		ShowParam() ;
	}
	
}


void CDlgModelParam::OnBnClickedBtEdt()
{
	if ( IDYES== AfxMessageBox(_T("수정 하시겠습니까?"), MB_YESNO|MB_ICONQUESTION) )
	{
		ma->m_Database.DeleteDBItem("tbl_Spec", "Model_NM", m_strMODEL_NM) ;

		ma->SLEEPS(300) ;
		UpdateData(TRUE) ;
		CStringArray arrName, arrVal;


		arrName.Add("MODEL_NM"); arrVal.Add(m_strMODEL_NM);
		arrName.Add("A_HP_CNT"); arrVal.Add(m_strA_HP_CNT);
		arrName.Add("A_HP_THE"); arrVal.Add(m_strA_HP_THE);
		arrName.Add("A_BE_CNT"); arrVal.Add(m_strA_BE_CNT);
		arrName.Add("M_HP_CNT"); arrVal.Add(m_strM_HP_CNT);
		arrName.Add("M_HP_THE"); arrVal.Add(m_strM_HP_THE);
		arrName.Add("M_CL_CNT"); arrVal.Add(m_strM_CL_CNT);
		arrName.Add("M_CL_THE"); arrVal.Add(m_strM_CL_THE);
		arrName.Add("M_OFF_XL"); arrVal.Add(m_strM_OFF_XL);
		arrName.Add("M_OFF_YL"); arrVal.Add(m_strM_OFF_YL);
		arrName.Add("M_OFF_XR"); arrVal.Add(m_strM_OFF_XR);
		arrName.Add("M_OFF_YR"); arrVal.Add(m_strM_OFF_YR);


		arrName.Add("M_BE_CNT"); arrVal.Add(m_strM_BE_CNT);
		arrName.Add("M_EXPOSU"); arrVal.Add(m_strM_EXPOSU);
		arrName.Add("A_EXPOSU"); arrVal.Add(m_strA_EXPOSU);

		arrName.Add("A_XMARJI"); arrVal.Add(m_strA_X_MARJIN);
		arrName.Add("A_YMARJI"); arrVal.Add(m_strA_Y_MARJIN);

		CString strTemp;

		strTemp.Format("%d", m_CB_A_ALGORI.GetCurSel()) ;
		arrName.Add("A_ALGORI"); arrVal.Add(strTemp);
		strTemp.Format("%d", m_CB_M_ALGORI.GetCurSel()) ;
		arrName.Add("M_ALGORI"); arrVal.Add(strTemp);

		strTemp.Format("%d", m_CB_C_ALGORI.GetCurSel()) ;
		arrName.Add("C_ALGORI"); arrVal.Add(strTemp);

		CString strHDL ;
		strHDL.Format("%d", m_nHDL_POS) ;
		arrName.Add("E_HDLPOS"); arrVal.Add(strHDL);


		if ( ma->m_Database.SendSqpStringInsert("tbl_Spec", arrName, arrVal) )
		{
			AfxMessageBox("수정 완료") ;
		}
		
		ShowParam() ;
	}

	}

	


void CDlgModelParam::OnBnClickedBtDel()
{
	if ( IDYES== AfxMessageBox(_T("삭제 하시겠습니까?"), MB_YESNO|MB_ICONQUESTION) )
	{
		ma->m_Database.DeleteDBItem("tbl_Spec", "Model_NM", m_strMODEL_NM) ;

		AfxMessageBox("삭제 완료") ;
		ShowParam() ;
	}
}
