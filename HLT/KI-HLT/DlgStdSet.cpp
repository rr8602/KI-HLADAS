#include "stdafx.h"
#include "KI-HLT.h"
#include "DlgStdSet.h"
#include "afxdialogex.h"

IMPLEMENT_DYNAMIC(CDlgStdSet, CDialogEx)
CDlgStdSet::CDlgStdSet(CWnd* pParent /*=NULL*/)
: CDialogEx(CDlgStdSet::IDD, pParent)
{
}
CDlgStdSet::~CDlgStdSet()
{
}

void CDlgStdSet::DoDataExchange(CDataExchange* pDX)
{
	CDialogEx::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_ED_H_CD_1DS, m_ED_H_CD_1DS);
	DDX_Control(pDX, IDC_ED_H_CD_2DS, m_ED_H_CD_2DS);
	DDX_Control(pDX, IDC_ED_H_CD_4DS, m_ED_H_CD_4DS);

	DDX_Control(pDX, IDC_ED_H_AN_L_U, m_ED_H_AN_L_U);
	DDX_Control(pDX, IDC_ED_H_AN_L_D, m_ED_H_AN_L_D);
	DDX_Control(pDX, IDC_ED_H_AN_L_L, m_ED_H_AN_L_L);
	DDX_Control(pDX, IDC_ED_H_AN_L_R, m_ED_H_AN_L_R);

	DDX_Control(pDX, IDC_ED_H_AN_R_U, m_ED_H_AN_R_U);
	DDX_Control(pDX, IDC_ED_H_AN_R_D, m_ED_H_AN_R_D);
	DDX_Control(pDX, IDC_ED_H_AN_R_L, m_ED_H_AN_R_L);
	DDX_Control(pDX, IDC_ED_H_AN_R_R, m_ED_H_AN_R_R);

	DDX_Control(pDX, IDC_ED_L_CD_MAX, m_ED_L_CD_MAX);
	DDX_Control(pDX, IDC_ED_L_CD_MIN, m_ED_L_CD_MIN);

	DDX_Control(pDX, IDC_ED_L_AN_L_U, m_ED_L_AN_L_U);
	DDX_Control(pDX, IDC_ED_L_AN_L_D, m_ED_L_AN_L_D);

	DDX_Control(pDX, IDC_ED_L_AN_H_U, m_ED_L_AN_H_U);
	DDX_Control(pDX, IDC_ED_L_AN_H_D, m_ED_L_AN_H_D);

	DDX_Control(pDX, IDC_ED_S_AN_L_U, m_ED_S_AN_L_U);
	DDX_Control(pDX, IDC_ED_S_AN_L_D, m_ED_S_AN_L_D);
	DDX_Control(pDX, IDC_ED_S_AN_L_L, m_ED_S_AN_L_L);
	DDX_Control(pDX, IDC_ED_S_AN_L_R, m_ED_S_AN_L_R);

	DDX_Control(pDX, IDC_ED_S_AN_R_U, m_ED_S_AN_R_U);
	DDX_Control(pDX, IDC_ED_S_AN_R_D, m_ED_S_AN_R_D);
	DDX_Control(pDX, IDC_ED_S_AN_R_L, m_ED_S_AN_R_L);
	DDX_Control(pDX, IDC_ED_S_AN_R_R, m_ED_S_AN_R_R);
	//////////////////////////////////////////////////////////////////////////
	DDX_Text(pDX, IDC_ED_H_CD_1DS,	  H_CD_1DS);
	DDX_Text(pDX, IDC_ED_H_CD_2DS,	  H_CD_2DS);
	DDX_Text(pDX, IDC_ED_H_CD_4DS,	  H_CD_4DS);

	DDX_Text(pDX, IDC_ED_H_AN_L_U,	  H_AN_L_U);
	DDX_Text(pDX, IDC_ED_H_AN_L_D,	  H_AN_L_D);
	DDX_Text(pDX, IDC_ED_H_AN_L_L,	  H_AN_L_L);
	DDX_Text(pDX, IDC_ED_H_AN_L_R,	  H_AN_L_R);

	DDX_Text(pDX, IDC_ED_H_AN_R_U,	  H_AN_R_U);
	DDX_Text(pDX, IDC_ED_H_AN_R_D,	  H_AN_R_D);
	DDX_Text(pDX, IDC_ED_H_AN_R_L,	  H_AN_R_L);
	DDX_Text(pDX, IDC_ED_H_AN_R_R,	  H_AN_R_R);

	DDX_Text(pDX, IDC_ED_L_CD_MAX,	  L_CD_MAX);
	DDX_Text(pDX, IDC_ED_L_CD_MIN,	  L_CD_MIN);

	DDX_Text(pDX, IDC_ED_L_AN_L_U,	  L_AN_L_U);
	DDX_Text(pDX, IDC_ED_L_AN_L_D,	  L_AN_L_D);

	DDX_Text(pDX, IDC_ED_L_AN_H_U,	  L_AN_H_U);
	DDX_Text(pDX, IDC_ED_L_AN_H_D,	  L_AN_H_D);

	DDX_Text(pDX, IDC_ED_S_AN_L_U,	  S_AN_L_U);
	DDX_Text(pDX, IDC_ED_S_AN_L_D,	  S_AN_L_D);
	DDX_Text(pDX, IDC_ED_S_AN_L_L,	  S_AN_L_L);
	DDX_Text(pDX, IDC_ED_S_AN_L_R,	  S_AN_L_R);

	DDX_Text(pDX, IDC_ED_S_AN_R_U,	  S_AN_R_U);
	DDX_Text(pDX, IDC_ED_S_AN_R_D,	  S_AN_R_D);
	DDX_Text(pDX, IDC_ED_S_AN_R_L,	  S_AN_R_L);
	DDX_Text(pDX, IDC_ED_S_AN_R_R,	  S_AN_R_R);
	//////////////////////////////////////////////////////////////////////////
	DDX_Control(pDX, IDC_LIST_MODEL,  m_ListModel);
	DDX_Control(pDX, IDC_ST_TITLE0,   m_ST_TITLE[0]);
	DDX_Control(pDX, IDC_ST_TITLE1,   m_ST_TITLE[1]);

	DDX_Control(pDX, IDC_ST_0,		  m_ST_TEMP[0]);
	DDX_Control(pDX, IDC_ST_1,		  m_ST_TEMP[1]);
	DDX_Control(pDX, IDC_ST_2,		  m_ST_TEMP[2]);
	DDX_Control(pDX, IDC_ST_3,		  m_ST_TEMP[3]);
	DDX_Control(pDX, IDC_ST_4,		  m_ST_TEMP[4]);
	DDX_Control(pDX, IDC_ST_5,		  m_ST_TEMP[5]);
	DDX_Control(pDX, IDC_ST_6,		  m_ST_TEMP[6]);
	DDX_Control(pDX, IDC_ST_7,		  m_ST_TEMP[7]);
	DDX_Control(pDX, IDC_ST_8,		  m_ST_TEMP[8]);
	DDX_Control(pDX, IDC_ST_9,		  m_ST_TEMP[9]);
	DDX_Control(pDX, IDC_ST_10,		  m_ST_TEMP[10]);
	DDX_Control(pDX, IDC_ST_11,		  m_ST_TEMP[11]);
	DDX_Control(pDX, IDC_ST_12,		  m_ST_TEMP[12]);
	DDX_Control(pDX, IDC_ST_13,		  m_ST_TEMP[13]);
	DDX_Control(pDX, IDC_ST_14,		  m_ST_TEMP[14]);
	DDX_Control(pDX, IDC_ST_15,		  m_ST_TEMP[15]);
	DDX_Control(pDX, IDC_ST_16,		  m_ST_TEMP[16]);
	DDX_Control(pDX, IDC_ST_17,		  m_ST_TEMP[17]);
	DDX_Control(pDX, IDC_ST_18,		  m_ST_TEMP[18]);
	DDX_Control(pDX, IDC_ST_19,		  m_ST_TEMP[19]);
	DDX_Control(pDX, IDC_ST_20,		  m_ST_TEMP[20]);
	DDX_Control(pDX, IDC_ST_21,		  m_ST_TEMP[21]);
	


	DDX_Control(pDX, IDC_ED_MODEL_NM, m_ED_Model_NM);
	DDX_Control(pDX, IDC_BT_ADD,	  m_BT_ADD);
	DDX_Control(pDX, IDC_BT_EDT,	  m_BT_EDT);
	DDX_Control(pDX, IDC_BT_DEL,	  m_BT_DEL);
	DDX_Control(pDX, IDC_BT_CANC,	  m_BT_CANC);
	DDX_Text(pDX, IDC_ED_MODEL_NM,	  Model_NM);
	DDX_Control(pDX, IDC_ST_NAME, m_ST_NAME);
}

BOOL CDlgStdSet::OnInitDialog()
{
	CDialogEx::OnInitDialog();

	
	m_br[0].CreateSolidBrush(RGB(85, 198, 214));	//TITLE //청색
	m_br[1].CreateSolidBrush(RGB(223, 223, 223));	    //서브메뉴//회색
	m_br[2].CreateSolidBrush(RGB(255, 255, 255));	    //서브메뉴//흰색

	m_font.CreateFont(  35, 
		20, 
		0, 
		0, 
		1, 
		0,
		0, 
		0, 
		0, 
		OUT_DEFAULT_PRECIS, 
		0,
		DEFAULT_QUALITY,
		DEFAULT_PITCH | FF_DONTCARE,
		_T("견고딕") );
	
	m_font1.CreateFont(  20, 
		10, 
		0, 
		0, 
		1, 
		0,
		0, 
		0, 
		0, 
		OUT_DEFAULT_PRECIS, 
		0,
		DEFAULT_QUALITY,
		DEFAULT_PITCH | FF_DONTCARE,
		_T("견고딕") );

	HFONT hNewFont;     

	hNewFont=CreateFont( 40,0,0,0,0,0,0,0,HANGEUL_CHARSET,3,2,1,    
		VARIABLE_PITCH | FF_MODERN,"견고딕"); 
	m_ListModel.SendMessage( WM_SETFONT, (WPARAM)hNewFont, (LPARAM)TRUE);

	CRect rect;
	m_ListModel.GetClientRect(rect);
	m_ListModel.InsertColumn(0, _T(""), LVCFMT_LEFT, 0);
	m_ListModel.InsertColumn(1, _T("모델명"), LVCFMT_CENTER, rect.Width());

	m_ListModel.SetExtendedStyle( LVS_EX_GRIDLINES | LVS_EX_FULLROWSELECT );
	UpdateListData() ;

	m_BT_ADD.SetFont(&m_font1) ;
	m_BT_EDT.SetFont(&m_font1) ;
	m_BT_DEL.SetFont(&m_font1) ;

	GetClientRect(&m_RectWnd) ;
	
	if (ma->m_stConfig.strModelNM == "운행차")
		m_bShow = FALSE ;
	else
		m_bShow = TRUE ;


	UpdateUI(ma->m_stConfig.strModelNM) ;
	EnableSudong() ;

	
	return TRUE ;
}
BEGIN_MESSAGE_MAP(CDlgStdSet, CDialogEx)
	
	ON_BN_CLICKED(IDC_BT_CANC, &CDlgStdSet::OnBnClickedBtCanc)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LIST_MODEL, &CDlgStdSet::OnLvnItemchangedListModel)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_ADD, &CDlgStdSet::OnBnClickedBtAdd)
	ON_BN_CLICKED(IDC_BT_EDT, &CDlgStdSet::OnBnClickedBtEdt)
	ON_BN_CLICKED(IDC_BT_DEL, &CDlgStdSet::OnBnClickedBtDel)
	ON_STN_DBLCLK(IDC_ST_TITLE1, &CDlgStdSet::OnStnDblclickStTitle1)
	ON_BN_CLICKED(IDC_BT_CANC2, &CDlgStdSet::OnBnClickedBtCanc2)
END_MESSAGE_MAP()


void CDlgStdSet::UpdateListData()
{
	m_ListModel.DeleteAllItems();
	CArray<Ctbl_StdDAta, Ctbl_StdDAta&> DataArr;
	ma->m_Database.FindStdArra(&DataArr) ;
	int nRow =0 ;
	CString szText ;
	for ( int ni = 0 ; ni < DataArr.GetCount(); ni++)
	{
		Ctbl_StdDAta cData;
		cData = DataArr.GetAt(ni);
		nRow++;
		szText.Format(_T("%d"), nRow + 1);
		m_ListModel.InsertItem(ni, szText);
		m_ListModel.SetItem(ni, 1, LVIF_TEXT, cData.MODEL_NM, 0,0,0,0);
	}
}


void CDlgStdSet::EnableSudong()
{
		
	m_ED_H_CD_1DS.EnableWindow(m_bShow) ;
	m_ED_H_CD_2DS.EnableWindow(m_bShow) ;
	m_ED_H_CD_4DS.EnableWindow(m_bShow) ;

	m_ED_H_AN_L_U.EnableWindow(m_bShow) ;
	m_ED_H_AN_L_D.EnableWindow(m_bShow) ;
	m_ED_H_AN_L_L.EnableWindow(m_bShow) ;
	m_ED_H_AN_L_R.EnableWindow(m_bShow) ;
								   
	m_ED_H_AN_R_U.EnableWindow(m_bShow) ;
	m_ED_H_AN_R_D.EnableWindow(m_bShow) ;
	m_ED_H_AN_R_L.EnableWindow(m_bShow) ;
	m_ED_H_AN_R_R.EnableWindow(m_bShow) ;
								   
	m_ED_L_CD_MAX.EnableWindow(m_bShow) ;
	m_ED_L_CD_MIN.EnableWindow(m_bShow) ;
								   
	m_ED_L_AN_L_U.EnableWindow(m_bShow) ;
	m_ED_L_AN_L_D.EnableWindow(m_bShow) ;
								   
	m_ED_L_AN_H_U.EnableWindow(m_bShow) ;
	m_ED_L_AN_H_D.EnableWindow(m_bShow) ;


		
	m_ED_S_AN_L_U.ShowWindow(m_bShow) ;
	m_ED_S_AN_L_D.ShowWindow(m_bShow) ;
	m_ED_S_AN_L_L.ShowWindow(m_bShow) ;
	m_ED_S_AN_L_R.ShowWindow(m_bShow) ;
			 					 
	m_ED_S_AN_R_U.ShowWindow(m_bShow) ;
	m_ED_S_AN_R_D.ShowWindow(m_bShow) ;
	m_ED_S_AN_R_L.ShowWindow(m_bShow) ;
	m_ED_S_AN_R_R.ShowWindow(m_bShow) ;

	m_ST_NAME.ShowWindow(m_bShow) ;
	m_BT_ADD.ShowWindow(m_bShow) ;
	m_BT_EDT.ShowWindow(m_bShow) ;
	m_BT_DEL.ShowWindow(m_bShow) ;

	m_ListModel.ShowWindow(m_bShow) ;
	m_ED_Model_NM.ShowWindow(m_bShow) ;

	int nWidth  ;
	
	if ( !m_bShow )
		nWidth = m_RectWnd.Width() - 240  ;
	else
		nWidth = m_RectWnd.Width()  ;

	this->MoveWindow(m_RectWnd.left, m_RectWnd.top, nWidth, m_RectWnd.Height()) ;

	
	for ( int ni= 12 ; ni <= 21 ; ni++)
	{
		m_ST_TEMP[ni].ShowWindow(m_bShow) ;
	}

	this->CenterWindow(GetParent()) ;
}
void CDlgStdSet::ClearStdData()
{
	m_tblStdData.H_CD_1DS	= "" ;
	m_tblStdData.H_CD_2DS	= "" ;
	m_tblStdData.H_CD_4DS	= "" ;
	m_tblStdData.H_AN_L_U	= "" ;
	m_tblStdData.H_AN_L_D	= "" ;
	m_tblStdData.H_AN_L_L	= "" ;
	m_tblStdData.H_AN_L_R	= "" ;
	m_tblStdData.H_AN_R_U	= "" ;
	m_tblStdData.H_AN_R_D	= "" ;
	m_tblStdData.H_AN_R_L	= "" ;
	m_tblStdData.H_AN_R_R	= "" ;
	m_tblStdData.L_CD_MAX	= "" ;
	m_tblStdData.L_CD_MIN	= "" ;
	m_tblStdData.L_AN_L_U	= "" ;
	m_tblStdData.L_AN_L_D	= "" ;
	m_tblStdData.L_AN_H_U	= "" ;
	m_tblStdData.L_AN_H_D	= "" ;
	
	m_tblStdData.S_AN_L_U	= "" ;
	m_tblStdData.S_AN_L_D	= "" ;
	m_tblStdData.S_AN_L_L	= "" ;
	m_tblStdData.S_AN_L_R	= "" ;
	m_tblStdData.S_AN_R_U	= "" ;
	m_tblStdData.S_AN_R_D	= "" ;
	m_tblStdData.S_AN_R_L	= "" ;
	m_tblStdData.S_AN_R_R	= "" ;
}

void CDlgStdSet::UpdateUI(CString strModel)
{
	ClearStdData() ;
	ma->m_Database.FindSTDData(&m_tblStdData, strModel) ;
	H_CD_1DS      =  m_tblStdData.H_CD_1DS   ;
	H_CD_2DS	  =  m_tblStdData.H_CD_2DS   ;
	H_CD_4DS	  =  m_tblStdData.H_CD_4DS   ;

	H_AN_L_U	  =  m_tblStdData.H_AN_L_U   ;
	H_AN_L_D	  =  m_tblStdData.H_AN_L_D   ;
	H_AN_L_L	  =  m_tblStdData.H_AN_L_L   ;
	H_AN_L_R	  =  m_tblStdData.H_AN_L_R   ;

	H_AN_R_U	   = m_tblStdData.H_AN_R_U   ;
	H_AN_R_D	   = m_tblStdData.H_AN_R_D   ;
	H_AN_R_L	   = m_tblStdData.H_AN_R_L   ;
	H_AN_R_R	   = m_tblStdData.H_AN_R_R   ;

	L_CD_MAX	   = m_tblStdData.L_CD_MAX   ;
	L_CD_MIN	   = m_tblStdData.L_CD_MIN   ;

	L_AN_L_U	   = m_tblStdData.L_AN_L_U   ;
	L_AN_L_D	   = m_tblStdData.L_AN_L_D   ;

	L_AN_H_U	   = m_tblStdData.L_AN_H_U   ;
	L_AN_H_D	   = m_tblStdData.L_AN_H_D   ;

	S_AN_L_U	  =  m_tblStdData.S_AN_L_U   ;
	S_AN_L_D	  =  m_tblStdData.S_AN_L_D   ;
	S_AN_L_L	  =  m_tblStdData.S_AN_L_L   ;
	S_AN_L_R	  =  m_tblStdData.S_AN_L_R   ;

	S_AN_R_U	   = m_tblStdData.S_AN_R_U   ;
	S_AN_R_D	   = m_tblStdData.S_AN_R_D   ;
	S_AN_R_L	   = m_tblStdData.S_AN_R_L   ;
	S_AN_R_R	   = m_tblStdData.S_AN_R_R   ;

	UpdateData(FALSE) ;
	return ;
}
void CDlgStdSet::OnLvnItemchangedListModel(NMHDR *pNMHDR, LRESULT *pResult)
{
	LPNMLISTVIEW pNMLV = reinterpret_cast<LPNMLISTVIEW>(pNMHDR);
	int nSel ;
	nSel = m_ListModel.GetNextItem( -1, LVNI_SELECTED );
	if ( nSel == -1) return ;
	Model_NM = m_ListModel.GetItemText( nSel, 1 );
	UpdateUI(Model_NM) ;
	*pResult = 0;
}

HBRUSH CDlgStdSet::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor)
{
	HBRUSH hbr = CDialogEx::OnCtlColor(pDC, pWnd, nCtlColor);
	if ( pWnd == &m_ST_TITLE[0] || pWnd == &m_ST_TITLE[1])
	{
		pDC->SetBkMode(TRANSPARENT);      // 배경투명;
		return m_br[0];
	}
	
	for ( int ni = 0 ; ni < 21 ; ni++)
	{
		if ( pWnd == &m_ST_TEMP[ni] )
		{
			pDC->SetBkMode(TRANSPARENT);      // 배경투명;
			return m_br[1];
		}
	}
	return hbr;
}


void CDlgStdSet::OnBnClickedBtAdd()
{
	UpdateData(TRUE) ;
	if ( IDYES== AfxMessageBox(_T("추가 하시겠습니까?"), MB_YESNO|MB_ICONQUESTION) )
	{
		CStringArray arrName, arrVal;

		arrName.Add("Model_NM"); arrVal.Add(Model_NM);
		arrName.Add("H_CD_1DS"); arrVal.Add(H_CD_1DS);
		arrName.Add("H_CD_2DS"); arrVal.Add(H_CD_2DS);
		arrName.Add("H_CD_4DS"); arrVal.Add(H_CD_4DS);

		arrName.Add("H_AN_L_U"); arrVal.Add(H_AN_L_U);
		arrName.Add("H_AN_L_D"); arrVal.Add(H_AN_L_D);
		arrName.Add("H_AN_L_L"); arrVal.Add(H_AN_L_L);
		arrName.Add("H_AN_L_R"); arrVal.Add(H_AN_L_R);

		arrName.Add("H_AN_R_U"); arrVal.Add(H_AN_R_U);
		arrName.Add("H_AN_R_D"); arrVal.Add(H_AN_R_D);
		arrName.Add("H_AN_R_L"); arrVal.Add(H_AN_R_L);
		arrName.Add("H_AN_R_R"); arrVal.Add(H_AN_R_R);

		arrName.Add("L_CD_MAX"); arrVal.Add(L_CD_MAX);
		arrName.Add("L_CD_MIN"); arrVal.Add(L_CD_MIN);

		arrName.Add("L_AN_L_U"); arrVal.Add(L_AN_L_U);
		arrName.Add("L_AN_L_D"); arrVal.Add(L_AN_L_D);

		arrName.Add("L_AN_H_U"); arrVal.Add(L_AN_H_U);
		arrName.Add("L_AN_H_D"); arrVal.Add(L_AN_H_D);

		arrName.Add("S_AN_L_U"); arrVal.Add(S_AN_L_U);
		arrName.Add("S_AN_L_D"); arrVal.Add(S_AN_L_D);
		arrName.Add("S_AN_L_L"); arrVal.Add(S_AN_L_L);
		arrName.Add("S_AN_L_R"); arrVal.Add(S_AN_L_R);
					 
		arrName.Add("S_AN_R_U"); arrVal.Add(S_AN_R_U);
		arrName.Add("S_AN_R_D"); arrVal.Add(S_AN_R_D);
		arrName.Add("S_AN_R_L"); arrVal.Add(S_AN_R_L);
		arrName.Add("S_AN_R_R"); arrVal.Add(S_AN_R_R);

		//ma->m_Database.DeleteDBItem("tbl_StdData", "JSNO", pData->strJSNO) ;
		ma->m_Database.SendSqpStringInsert("tbl_StdData", arrName, arrVal) ;
		UpdateListData() ;
	}
}
void CDlgStdSet::OnBnClickedBtEdt()
{
	UpdateData(TRUE) ;
	if ( IDYES== AfxMessageBox(_T("수정 하시겠습니까?"), MB_YESNO|MB_ICONQUESTION) )
	{
		CStringArray arrName, arrVal;

		arrName.Add("Model_NM"); arrVal.Add(Model_NM);
		arrName.Add("H_CD_1DS"); arrVal.Add(H_CD_1DS);
		arrName.Add("H_CD_2DS"); arrVal.Add(H_CD_2DS);
		arrName.Add("H_CD_4DS"); arrVal.Add(H_CD_4DS);

		arrName.Add("H_AN_L_U"); arrVal.Add(H_AN_L_U);
		arrName.Add("H_AN_L_D"); arrVal.Add(H_AN_L_D);
		arrName.Add("H_AN_L_L"); arrVal.Add(H_AN_L_L);
		arrName.Add("H_AN_L_R"); arrVal.Add(H_AN_L_R);

		arrName.Add("H_AN_R_U"); arrVal.Add(H_AN_R_U);
		arrName.Add("H_AN_R_D"); arrVal.Add(H_AN_R_D);
		arrName.Add("H_AN_R_L"); arrVal.Add(H_AN_R_L);
		arrName.Add("H_AN_R_R"); arrVal.Add(H_AN_R_R);

		arrName.Add("L_CD_MAX"); arrVal.Add(L_CD_MAX);
		arrName.Add("L_CD_MIN"); arrVal.Add(L_CD_MIN);

		arrName.Add("L_AN_L_U"); arrVal.Add(L_AN_L_U);
		arrName.Add("L_AN_L_D"); arrVal.Add(L_AN_L_D);

		arrName.Add("L_AN_H_U"); arrVal.Add(L_AN_H_U);
		arrName.Add("L_AN_H_D"); arrVal.Add(L_AN_H_D);

		arrName.Add("S_AN_L_U"); arrVal.Add(S_AN_L_U);
		arrName.Add("S_AN_L_D"); arrVal.Add(S_AN_L_D);
		arrName.Add("S_AN_L_L"); arrVal.Add(S_AN_L_L);
		arrName.Add("S_AN_L_R"); arrVal.Add(S_AN_L_R);
					 
		arrName.Add("S_AN_R_U"); arrVal.Add(S_AN_R_U);
		arrName.Add("S_AN_R_D"); arrVal.Add(S_AN_R_D);
		arrName.Add("S_AN_R_L"); arrVal.Add(S_AN_R_L);
		arrName.Add("S_AN_R_R"); arrVal.Add(S_AN_R_R);


		ma->m_Database.DeleteDBItem("tbl_StdData", "Model_NM", Model_NM) ;
		ma->m_Database.SendSqpStringInsert("tbl_StdData", arrName, arrVal) ;
		UpdateListData() ;
	}
}
void CDlgStdSet::OnBnClickedBtDel()
{
	if ( IDYES== AfxMessageBox(_T("삭제 하시겠습니까?"), MB_YESNO|MB_ICONQUESTION) )
	{
		ma->m_Database.DeleteDBItem("tbl_StdData", "Model_NM", Model_NM) ;
		UpdateListData() ;
	}
	
}

void CDlgStdSet::OnStnDblclickStTitle1()
{
	m_bShow = !m_bShow  ;
	EnableSudong() ;
}


void CDlgStdSet::OnBnClickedBtCanc2()
{
	EndDialog(0) ;
}


void CDlgStdSet::OnBnClickedBtCanc()
{
	ma->m_stConfig.strModelNM = m_tblStdData.MODEL_NM ;
	ma->WriteInIValue("CONFIG", "Model_NM", ma->m_stConfig.strModelNM) ;
	EndDialog(0) ;


}
