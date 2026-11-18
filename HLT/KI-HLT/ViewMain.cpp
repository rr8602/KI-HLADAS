// ViewMain.cpp : 구현 파일입니다.
//

#include "stdafx.h"
#include "KI-HLT.h"
#include "ViewMain.h"

#define		TIMER_STATUS 1 
// CViewMain

IMPLEMENT_DYNCREATE(CViewMain, CFormView)

CViewMain::CViewMain()
	: CViewMng(CViewMain::IDD)
	, m_nDS(0)
	, m_nHorL_Beam(0) 
	, m_strDateDisplay(_T(""))
{
	m_nHorL_BeamFilter = 0  ;
	m_nOrinCD = 0  ;
	
}

CViewMain::~CViewMain()
{
}

void CViewMain::DoDataExchange(CDataExchange* pDX)
{
	CViewMng::DoDataExchange(pDX);


	DDX_Control(pDX, IDC_LIST_RECV, m_ListCar);
	//DDX_Control(pDX, IDC_ST_DATE, m_ST_DATE);


	DDX_Text(pDX, IDC_ST_DATE, m_strDateDisplay);

	DDX_Control(pDX, IDC_CHK_FILTER, m_CHK_FILTER);
	DDX_Control(pDX, IDC_BT_TERMINATE, m_BT_End);
	DDX_Control(pDX, IDC_BT_DEL, m_BT_DEL);
	DDX_Control(pDX, IDC_BT_RESEND, m_BT_RESEND);
	DDX_Control(pDX, IDC_BT_REPORT, m_BT_REPORT);
	DDX_Control(pDX, IDC_RD_KIND_H, m_RD_KIMD_H);
	DDX_Control(pDX, IDC_RD_KIND_L, m_RD_KIMD_L);
	DDX_Control(pDX, IDC_RD_DS2, m_RD_DS2);
	DDX_Control(pDX, IDC_RD_DS4, m_RD_DS4);
	DDX_Control(pDX, IDC_BT_DATAFIND, m_BT_DataFind);
	DDX_Control(pDX, IDC_BT_CONFIG, m_BT_Config);
	DDX_Control(pDX, IDC_BT_RUN, m_BT_RUN);
	DDX_Radio(pDX, IDC_RD_DS2, m_nDS) ;
	DDX_Radio(pDX, IDC_RD_KIND_H, m_nHorL_Beam) ;


	DDX_Control(pDX, IDC_ST_STATE_CAM_IN, m_ST_STATE_CAM_IN);
	DDX_Control(pDX, IDC_ST_STATE_CAM_OUT, m_ST_STATE_CAM_OUT);
	DDX_Control(pDX, IDC_ST_STATE_SVR, m_ST_STATE_SVR);
	DDX_Control(pDX, IDC_ST_STATE_CTR, m_ST_STATE_CTR);
	DDX_Control(pDX, IDC_BT_REMOTE, m_BT_REMOTE);
	DDX_Control(pDX, IDC_BT_TESTCAR, m_BT_TESTCAR);
	DDX_Control(pDX, IDC_CHK_BIKE, m_CHK_BIKE);

	DDX_Control(pDX, IDC_ST_ALIGN, m_ST_ALIGN);
	DDX_Control(pDX, IDC_ST_MEASURE, m_ST_MEASURE);
	DDX_Control(pDX, IDC_ED_OUT, m_ED_OUT);
	DDX_Control(pDX, IDC_ED_IN, m_ED_IN);
	DDX_Control(pDX, IDC_ED_BOARD, m_ED_BOARD);
	DDX_Control(pDX, IDC_ST_MODEL, m_ST_MODEL);
	DDX_Control(pDX, IDC_CHK_F_LINE, m_CHK_F_LINE);
	DDX_Control(pDX, IDC_CHK_S_LINE, m_CHK_S_LINE);
	DDX_Control(pDX, IDC_CBO_MODEL, m_CBO_MODEL);
}

BEGIN_MESSAGE_MAP(CViewMain, CViewMng)
	ON_BN_CLICKED(IDC_BT_RUN, &CViewMain::OnBnClickedBtStart)
	ON_BN_CLICKED(IDC_BT_CONFIG, &CViewMain::OnBnClickedBtConfig)
	ON_WM_PAINT()
	ON_BN_CLICKED(IDC_BT_REPORT, &CViewMain::OnBnClickedBtReport)
	ON_BN_CLICKED(IDC_BT_TERMINATE, &CViewMain::OnBnClickedBtTerminate)
	ON_BN_CLICKED(IDC_BT_DATAFIND, &CViewMain::OnBnClickedBtDatafind)
	ON_BN_CLICKED(IDC_CHK_FILTER, &CViewMain::OnBnClickedChkFilter)
	ON_WM_CTLCOLOR()
	ON_BN_CLICKED(IDC_BT_DEL, &CViewMain::OnBnClickedBtDel)
	ON_NOTIFY(LVN_ITEMCHANGED, IDC_LIST_RECV, &CViewMain::OnLvnItemchangedListRecv)
	ON_BN_CLICKED(IDC_BT_RESEND, &CViewMain::OnBnClickedBtResend)
	ON_BN_CLICKED(IDC_RD_DS2, &CViewMain::OnBnClickedRdDs2)
	ON_BN_CLICKED(IDC_RD_DS4, &CViewMain::OnBnClickedRdDs4)
	
	ON_BN_CLICKED(IDC_BT_REMOTE, &CViewMain::OnBnClickedBtRemote)
	ON_BN_CLICKED(IDC_RD_KIND_H, &CViewMain::OnBnClickedRdKindH)
	ON_BN_CLICKED(IDC_RD_KIND_L, &CViewMain::OnBnClickedRdKindL)
	ON_BN_CLICKED(IDC_BT_TESTCAR, &CViewMain::OnBnClickedBtTestcar)
	ON_WM_TIMER()
	ON_BN_CLICKED(IDC_CHK_BIKE, &CViewMain::OnBnClickedChkBike)
	ON_BN_CLICKED(IDC_BT_RUN4, &CViewMain::OnBnClickedBtRun4)
	ON_BN_CLICKED(IDC_BT_RUN2, &CViewMain::OnBnClickedBtRun2)
	ON_BN_CLICKED(IDC_BT_RUN5, &CViewMain::OnBnClickedBtRun5)
	ON_BN_CLICKED(IDC_BUTTON3, &CViewMain::OnBnClickedButton3)
	ON_STN_DBLCLK(IDC_ST_TEMP1, &CViewMain::OnStnDblclickStTemp1)
	ON_BN_CLICKED(IDC_BT_RUN3, &CViewMain::OnBnClickedBtRun3)
	ON_BN_CLICKED(IDC_BT_SAVE_OUT, &CViewMain::OnBnClickedBtSaveOut)
	ON_BN_CLICKED(IDC_BT_SAVE_IN, &CViewMain::OnBnClickedBtSaveIn)
	ON_BN_CLICKED(IDC_BT_LOAD_A, &CViewMain::OnBnClickedBtLoadA)
	ON_BN_CLICKED(IDC_BT_LOAD_M, &CViewMain::OnBnClickedBtLoadM)
	ON_BN_CLICKED(IDC_BT_CALC, &CViewMain::OnBnClickedBtCalc)
	ON_BN_CLICKED(IDC_BT_LASER_OFF, &CViewMain::OnBnClickedBtLaserOff)
	ON_BN_CLICKED(IDC_BT_LASER_ON, &CViewMain::OnBnClickedBtLaserOn)
	ON_BN_CLICKED(IDC_CHK_F_LINE, &CViewMain::OnBnClickedChkFLine)
	ON_BN_CLICKED(IDC_BT_CALC2, &CViewMain::OnBnClickedBtCalc2)
	ON_BN_CLICKED(IDC_BT_GRID_ON, &CViewMain::OnBnClickedBtGridOn)
	ON_BN_CLICKED(IDC_BT_GRID_OFF, &CViewMain::OnBnClickedBtGridOff)
	ON_BN_CLICKED(IDC_BT_TARGET_ON, &CViewMain::OnBnClickedBtTargetOn)
	ON_BN_CLICKED(IDC_BT_TARGET_OFF, &CViewMain::OnBnClickedBtTargetOff)
	ON_BN_CLICKED(IDC_BT_DATA_ON, &CViewMain::OnBnClickedBtDataOn)
	ON_BN_CLICKED(IDC_BT_DATA_OFF, &CViewMain::OnBnClickedBtDataOff)
	ON_BN_CLICKED(IDC_BT_GRID_ON2, &CViewMain::OnBnClickedBtGridOn2)
	ON_BN_CLICKED(IDC_BT_GRID_OFF2, &CViewMain::OnBnClickedBtGridOff2)
	ON_BN_CLICKED(IDC_BT_TARGET_ON2, &CViewMain::OnBnClickedBtTargetOn2)
	ON_BN_CLICKED(IDC_BT_TARGET_OFF2, &CViewMain::OnBnClickedBtTargetOff2)
	ON_BN_CLICKED(IDC_BT_DATA_ON2, &CViewMain::OnBnClickedBtDataOn2)
	ON_BN_CLICKED(IDC_BT_DATA_OFF2, &CViewMain::OnBnClickedBtDataOff2)
	ON_STN_DBLCLK(IDC_ST_MODEL, &CViewMain::OnStnDblclickStModel)
	ON_CBN_SELCHANGE(IDC_CBO_MODEL, &CViewMain::OnCbnSelchangeCboModel)
END_MESSAGE_MAP()



void CViewMain::EnableControls(BOOL bEnable)
{
	GetDlgItem(IDC_BT_RUN3)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_BT_TERMINATE)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_BT_CALC)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_BT_LASER_ON)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_BT_LASER_OFF)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_BT_RUN2)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_BT_RUN5)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_RD_KIND_H)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_RD_KIND_L)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_BT_RUN)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_BT_RUN4)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_BT_SAVE_IN)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_BT_SAVE_OUT)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_BT_GRID_ON)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_BT_GRID_OFF)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_BT_TARGET_ON)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_BT_TARGET_OFF)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_BT_DATA_ON)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_BT_DATA_OFF)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_BT_GRID_ON2)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_BT_GRID_OFF2)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_BT_TARGET_ON2)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_BT_TARGET_OFF2)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_BT_DATA_ON2)->EnableWindow(bEnable) ;
	GetDlgItem(IDC_BT_DATA_OFF2)->EnableWindow(bEnable) ;

}
void CViewMain::OnBnClickedBtConfig()
{
	
	ma->ShowSelectedView(VIEW_CONFIG) ;
}



void CViewMain::OnPaint()
{
	CViewMng::OnPaint() ;
	CPaintDC dc(this); // device context for painting
	// TODO: 여기에 메시지 처리기 코드를 추가합니다.
	// 그리기 메시지에 대해서는 CViewMng::OnPaint()을(를) 호출하지 마십시오.
}


void CViewMain::OnInitialUpdate()
{
	CViewMng::OnInitialUpdate();
	
// 	
	

	SetTimer(TIMER_STATUS, 1000, NULL)  ;

	m_ED_BOARD.SetWindowTextA(ma->m_stConfig.strBoardPort) ;
	m_ED_IN.SetWindowTextA(ma->m_stConfig.strIn_CamID) ;
	m_ED_OUT.SetWindowTextA(ma->m_stConfig.strOutCamID) ;
	m_CHK_BIKE.SetCheck(atoi(ma->m_stConfig.strSaveImage));

	m_bEnableWindow = FALSE ;
	EnableControls(m_bEnableWindow) ;
}

void CViewMain::UpdateListData()
{
	m_ListCar.DeleteAllItems();

	CArray<Ctbl_CarInfo, Ctbl_CarInfo&> DataArr;
	CString strFilter;
	strFilter.Format("%d",m_nHorL_BeamFilter);
	ma->m_Database.FindCarInfo(&DataArr, m_strDateDisplay, 0, strFilter);
	CString szText;
	int nRow = 0;					///< 레코드 개수

	for ( int ni = 0 ; ni < DataArr.GetCount(); ni++)
	{
		Ctbl_CarInfo cData;
		cData = DataArr.GetAt(ni);
		nRow++;
		szText.Format(_T("%d"), nRow + 1);
		m_ListCar.InsertItem(ni, szText);
		m_ListCar.SetItem(ni, 1, LVIF_TEXT, cData.strJSNO, 0,0,0,0);
		m_ListCar.SetItem(ni, 2, LVIF_TEXT, cData.strC_NO, 0,0,0,0);
	}


	for ( int ni = nRow  ; ni < 8  ; ni++ )
	{
		szText.Format("-------------") ;
		m_ListCar.InsertItem(nRow, szText);
		m_ListCar.SetItem(nRow, 1, LVIF_TEXT, szText, 0,0,0,0);
		m_ListCar.SetItem(nRow, 2, LVIF_TEXT, szText, 0,0,0,0);

	}
	m_ListCar.SetItemState( -1, 0, LVIS_SELECTED|LVIS_FOCUSED );
	m_ListCar.SetItemState(0, LVIS_FOCUSED | LVIS_SELECTED, LVIS_FOCUSED | LVIS_SELECTED);
	m_ListCar.EnsureVisible(0, FALSE); 
	m_ListCar.SetFocus();

	m_ListCar.Invalidate(TRUE) ;

}

void CViewMain::ListView_SetSelect(HWND hWnd, int itemPos, BOOL bEnsureVisible)
{
	LVITEM lvi;
	lvi.stateMask = LVIS_SELECTED|LVIS_FOCUSED;
	lvi.state = LVIS_SELECTED|LVIS_FOCUSED;
	::SendMessage(hWnd, LVM_SETITEMSTATE, itemPos, (LPARAM)&lvi);

	if(bEnsureVisible)
	{
		BOOL bPartialOK = TRUE;
		::SendMessage(hWnd, LVM_ENSUREVISIBLE, (LPARAM)itemPos,MAKELPARAM(bPartialOK, 0));
	}
}



void CViewMain::OnBnClickedBtTerminate()
{
	
	if ( IDYES== AfxMessageBox(_T("Do you want to terminate?"), MB_YESNO|MB_ICONSTOP) )
	{
// 		ma->m_IDSCam.StopVideo() ;
// 		ma->m_CamOut.m_bFinish = TRUE ; 
// 		ma->m_Cam_In.m_bFinish = TRUE ; 
// 		ma->SLEEPS(500) ;
// 
// 		ExitWindowsEx(EWX_LOGOFF | EWX_POWEROFF | EWX_SHUTDOWN, 0);
// 		ExitWindowsEx(EWX_FORCE, 0);


		ma->m_IDSCam.StopVideo() ;
		ma->m_CamOut.m_bFinish = TRUE ; 
		ma->m_Cam_In.m_bFinish = TRUE ; 
		ma->SLEEPS(500) ;
		AfxGetMainWnd()->PostMessage(WM_COMMAND,ID_APP_EXIT);

	}
	else
	{
		
	}
}

void CViewMain::OnBnClickedBtDatafind()
{
	ma->ShowSelectedView(VIEW_FIND) ;
}

void CViewMain::OnBnClickedChkFilter()
{
	if ( m_CHK_FILTER.GetCheck() )
		m_CHK_FILTER.SetBitmap(m_bitmap_Find_ON) ;
	else
		m_CHK_FILTER.SetBitmap(m_bitmap_Find_OFF) ;

	m_nHorL_BeamFilter = m_CHK_FILTER.GetCheck() ;
	UpdateListData();

}

HBRUSH CViewMain::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor)
{
	HBRUSH hbr = CViewMng::OnCtlColor(pDC, pWnd, nCtlColor);

	if( pWnd->GetDlgCtrlID() == IDC_ST_DATE)  // GROUP BOX 색상변화는 개별 처리한다.;
	{

		pDC->SetTextColor(RGB(0, 0, 0));
		pDC->SetBkMode(TRANSPARENT);
		return (HBRUSH)GetStockObject(NULL_BRUSH);;

	}
	return hbr;
}

void CViewMain::OnBnClickedBtDel()
{
	
	if ( ma->m_selectCarName == "") return ;

	CString strMsg;
	strMsg.Format("%s 차량을 \r\n삭제 하시겠습니까?", ma->m_selectCarName) ;

	if ( IDYES== AfxMessageBox(strMsg, MB_YESNO|MB_ICONSTOP) )
	{
		ma->m_Database.DeleteDBItem("tbl_CarInfo", "C_NO", ma->m_selectCarName);
		UpdateListData();
	}
}

void CViewMain::OnLvnItemchangedListRecv(NMHDR *pNMHDR, LRESULT *pResult)
{
	LPNMLISTVIEW pNMLV = reinterpret_cast<LPNMLISTVIEW>(pNMHDR);
	m_nSelectList = m_ListCar.GetNextItem( -1, LVNI_SELECTED );

	if ( m_nSelectList == -1) return ;

	CString strJSNO ;
	strJSNO = m_ListCar.GetItemText( m_nSelectList, 1 );
	ma->m_selectCarName = m_ListCar.GetItemText( m_nSelectList, 2 );

	ma->m_Database.FindCarInfo(&ma->m_tbl_CarInfo, strJSNO) ;

	ma->m_Database.FindHLTDataFromJSNO(&ma->m_tbl_ResultH, strJSNO, 0) ;
	ma->m_Database.FindHLTDataFromJSNO(&ma->m_tbl_ResultL, strJSNO, 1) ;


	//pGlobal->g_selectCarName.Replace(" ", "") ;
	*pResult = 0;
}
void CViewMain::OnBnClickedBtReport()
{
	ma->ShowSelectedView(VIEW_RESULT) ;
}

void CViewMain::OnBnClickedBtResend()
{
	
	if ( ma->m_selectCarName == "-------------" || ma->m_selectCarName == "" ) 
	{
		AfxMessageBox("차량을 선택하세요");
		return ;
	}

	
	Ctbl_Result cResult;
	ma->m_Database.FindHLTData(&cResult, ma->m_selectCarName, 0);

	if ( ma->m_bKimcServer )
	{
		ma->SendResDataKimc(&cResult) ;
		return ;
	}
	ma->SendResData(cResult.strJSNO, cResult.strC_NO, 
		cResult.strL_UD, cResult.strL_LR, cResult.strL_CD,
		cResult.strR_UD, cResult.strR_LR, cResult.strR_CD,
		cResult.strKIND) ;

	UpdateListData() ;

}

void CViewMain::SelectListData(int nIndex)
{



	// 먼저 현재 선택상태를 해제합니다
	m_ListCar.SetItemState( -1, 0, LVIS_SELECTED|LVIS_FOCUSED );
	// 원하는 아이템을 선택합니다
	m_ListCar.SetItemState(nIndex, LVIS_FOCUSED | LVIS_SELECTED, LVIS_FOCUSED | LVIS_SELECTED);
	// 선택된 아이템을 표시합니다
	m_ListCar.EnsureVisible(nIndex, false);
	// 리스트 컨트롤에 포커스를 맞춥니다
	m_ListCar.SetFocus(); 


	return ;
}


void CViewMain::Refresh2RDDS(int nDS)
{
	if (nDS == 0)
		OnBnClickedRdDs2() ;
	else
		OnBnClickedRdDs4() ;
}
void CViewMain::OnBnClickedRdDs2()
{
	if ( m_CHK_BIKE.GetCheck() )
	{
		m_RD_DS2.SetBitmap(m_bitmap_DS2_ON) ;
		m_RD_DS4.SetBitmap(m_bitmap_DS1_OFF) ;
	}
	else
	{
		m_RD_DS2.SetBitmap(m_bitmap_DS2_ON) ;
		m_RD_DS4.SetBitmap(m_bitmap_DS4_OFF) ;
	}

	int nIndex = 0 ;
	nIndex = m_ListCar.GetNextItem( -1, LVNI_SELECTED );

	SelectListData(nIndex) ;

	

}
void CViewMain::OnBnClickedRdDs4()
{
	if ( m_CHK_BIKE.GetCheck() )
	{
		m_RD_DS2.SetBitmap(m_bitmap_DS2_OFF) ;
		m_RD_DS4.SetBitmap(m_bitmap_DS1_ON) ;
	}
	else
	{
		m_RD_DS2.SetBitmap(m_bitmap_DS2_OFF) ;
		m_RD_DS4.SetBitmap(m_bitmap_DS4_ON) ;
	}

	int nIndex = 0 ;
	nIndex = m_ListCar.GetNextItem( -1, LVNI_SELECTED );

	SelectListData(nIndex) ;

	
	
}
void CViewMain::OnBnClickedRdKindH()
{
	ma->m_nHorL_Beam = N00 ;
}
void CViewMain::OnBnClickedRdKindL()
{
	ma->m_nHorL_Beam = N01 ;
}
void CViewMain::OnBnClickedBtRemote()
{
	ShellExecute(NULL, "open", "iexplore.exe", "939.co.kr/kimc", "", SW_SHOW); 
	//ShellExecute(NULL, "open", "iexplore.exe", "https://weather.naver.com/rgn/townWetr.nhn?naverRgnCd=09140104", "", SW_MAXIMIZE); 
	//ma->m_ImageProcess.SetWindowMat("iexplore.exe", NULL) ;
	
}

void CViewMain::RefreshModel() 
{
	m_CBO_MODEL.ResetContent() ;

	
	CArray<CTbl_Model, CTbl_Model&> cArr ;
	ma->m_Database.FindModelParam(&cArr) ;

	
	for ( int ni = 0 ; ni < cArr.GetCount() ; ni++)
	{
		CString strModel = cArr[ni].MODEL_NM;
		m_CBO_MODEL.InsertString(ni, strModel) ;

	}

}
void CViewMain::InitUI() 
{
	ma->m_nStep = N00 ;

	
	//ma->m_SerialBoard.SendBoardData(LASER_VETY, FALSE) ;
	//ma->m_SerialBoard.SendBoardData(LASER_HORI, FALSE) ;
	ma->LASER_OnOff(FALSE) ;
	//UpdateListData() ;


	ma->m_CamOut.SetDrawWnd(NULL) ;
	ma->m_Cam_In.SetDrawWnd_InCam() ;
	//ma->m_CamOut.SetDrawWnd1() ;

	//ma->m_CamOut.m_bReadCam = FALSE ;

	//ma->m_Cam_In.SetDrawWnd(&m_ST_OUT) ;
	//ma->m_Cam_In.m_bReadCam = FALSE ;


	ma->m_CamOut.HideWnd() ;
	ma->m_Cam_In.HideWnd() ;
	SetWindowTextA("KI-HLT") ;
	ma->SetWindowTextA("KI-HLT") ;


	RefreshModel() ;
}

void CViewMain::OnBnClickedBtTestcar()
{

	ma->m_Database.DeleteDBItem("tbl_HLTHigh", "C_NO", "0328118511");
	ma->m_Database.DeleteDBItem("tbl_HLT_Low", "C_NO", "0328118511");
	ma->m_Database.DeleteDBItem("tbl_CarInfo", "C_NO", "0328118511");

	CTime time = CTime::GetCurrentTime() ;
	CString strDate ;
	strDate.Format("%04d-%02d-%02d", time.GetYear(), time.GetMonth(), time.GetDay()) ;

	CStringArray arrName, arrVal;
	arrName.Add("JSNO"); arrVal.Add("D1234");
	arrName.Add("C_NO"); arrVal.Add("0328118511");
	arrName.Add("STEP"); arrVal.Add("0");
	arrName.Add("TEST_DATE"); arrVal.Add(strDate);
	arrName.Add("PANJ"); arrVal.Add("F");

	if ( ma->m_Database.SendSqpStringInsert("tbl_CarInfo", arrName, arrVal) )
	{
		AfxMessageBox("등록 되었습니다.") ;
		UpdateListData() ;
	}

}


void CViewMain::OnTimer(UINT_PTR nIDEvent)
{
	
	if (nIDEvent == TIMER_STATUS)
	{
		if (ma->m_CamOut.IsOpen())	m_ST_STATE_CAM_OUT.SetBkColor(GREEN) ;
		else						m_ST_STATE_CAM_OUT.SetBkColor(RED) ;


		if (ma->m_Cam_In.IsOpen())	m_ST_STATE_CAM_IN.SetBkColor(GREEN) ;
		else						m_ST_STATE_CAM_IN.SetBkColor(RED) ;


// 		if ( ma->m_TcpClient.IsConnect())
// 			m_ST_STATE_SVR.SetBkColor(GREEN) ;
// 		else
// 		{
// 			ma->ConnectSocketServer() ;
// 			m_ST_STATE_SVR.SetBkColor(RED) ;
// 		}

		if ( ma->m_TcpServer.m_client_index > 0 ) m_ST_STATE_SVR.SetBkColor(GREEN) ;
		else									   m_ST_STATE_SVR.SetBkColor(RED) ;



		if ( ma->m_stConfig.strBoardPort != "0" )
		{
			if ( ma->m_SerialBoardNew.m_bPortInit ) m_ST_STATE_CTR.SetBkColor(GREEN) ;
			else								 m_ST_STATE_CTR.SetBkColor(RED) ;

		}
			

	}


	CViewMng::OnTimer(nIDEvent);
}


void CViewMain::OnBnClickedChkBike()
{
	UpdateData(TRUE) ;
	
	ma->m_stConfig.strSaveImage.Format("%d", m_CHK_BIKE.GetCheck()) ;

	ma->WriteIniFile() ;
	

}


void CViewMain::ListUP()
{
	int nIndex = 0 ;
	nIndex = m_ListCar.GetNextItem( -1, LVNI_SELECTED );
	if ( nIndex != 0 ) 
		nIndex-- ;
	SelectListData(nIndex) ;
}
void CViewMain::ListDN()
{
	int nIndex = 0 ;
	nIndex = m_ListCar.GetNextItem( -1, LVNI_SELECTED );
	nIndex++ ;
	SelectListData(nIndex) ;
}

void CViewMain::OnBnClickedBtStart()
{

	ma->m_CamOut.ShowWnd() ;
	
}



void CViewMain::OnBnClickedBtRun4()
{
	ma->m_CamOut.HideWnd() ;


}
void CViewMain::SetCenterPosition(Point2f p0)
{
	if ( p0.x == 0 && p0.y == 0 ) 
	{
		if(ma->m_CamOut.m_hlFC) 
			ma->m_CamOut.m_hlFC->SetAvgPosParm(ma->m_stParamAlign.nFC_Count, ma->m_stParamAlign.nFC_Th) ;
		//return ;
	}
	CString strSend ;
	CString UD_M,UorD ,LR_M ,LorR ;	
	CString strData ;
	int nUD, nLR ;
	CString strBUHOX, strBUHOY ;
	int nWidth = ma->m_IDSCam_OUT.m_imageSize.s32Width ;
	int nHeight = ma->m_IDSCam_OUT.m_imageSize.s32Height ;


	double dbDiff = fabs( ma->m_oldPos.x - p0.x) ;

	if ( ma->m_oldPos.x != 999 && dbDiff > 200 ) 
	{
		if(ma->m_CamOut.m_hlFC) 
			ma->m_CamOut.m_hlFC->SetAvgPosParm(ma->m_stParamAlign.nFC_Count, ma->m_stParamAlign.nFC_Th) ;
		
		//return ;
	}
	ma->m_oldPos = p0 ;
	/*
	if ( p0.x <= ma->m_nH_Ang_Val_L[0] )
	{
		m_strBUHOX = "L" ;
		m_dResCMX = ma->dCalcDataL(p0.x) ;
	}
	else if ( p0.x > ma->m_nH_Ang_Val_L[0] )
	{
		m_strBUHOX = "R" ;
		m_dResCMX = ma->dCalcDataR(p0.x) ;
	}

	if ( p0.y <= ma->m_nH_Ang_Val_U[0] )
	{
		m_strBUHOY = "U" ;
		m_dResCMY = ma->dCalcDataU(p0.y) ;
	}
	else if ( p0.y > ma->m_nH_Ang_Val_U[0] )
	{
		m_strBUHOY = "D" ;
		m_dResCMY = ma->dCalcDataD(p0.y) ;
	}


	

	nUD = (int)(m_dResCMY  );
	nLR = (int)(m_dResCMX  );

	UD_M.Format("%d", nUD) ;
	LR_M.Format("%d", nLR) ;

	if ( m_strBUHOX == "L") LR_M = "-" + LR_M;
	if ( m_strBUHOY == "D") UD_M = "-" + UD_M;

	

	UorD.Format("%s%.1f", m_strBUHOX, fabs(m_dResCMX)) ;
	LorR.Format("%s%.1f", m_strBUHOY, fabs(m_dResCMY)) ;
	

	m_strX.Format("%s%.1f", m_strBUHOX, fabs(m_dResCMX)) ;
	m_strY.Format("%s%.1f", m_strBUHOY, fabs(m_dResCMY)) ;

	*/
	nUD = (int)((nHeight/2) - p0.y );
	nLR = (int)(p0.x - (nWidth/2)) ;
	//nUD = 10 ;
	//nLR = 10 ;
	//if ( nUD == 0 && nLR == 0) 
		//return; 

	

	if ( nUD < 0 ) strBUHOY = "D" ;
	else		   strBUHOY = "U" ;

	if ( nLR < 0 ) strBUHOX = "L" ;
	else		   strBUHOX = "R" ;

	int nUDRes, nLRREs ;


	nUDRes = (int)(nUD/2) ;
	nLRREs = (int)(nLR/2) ;


	if ( nUDRes > 70 ) 
		nUDRes = 30 ;
	else if ( nUDRes < -70) 
		nUDRes = -30 ;

	if ( nLRREs > 70 ) 
		nLRREs = 30 ;
	else if ( nLRREs < -70) 
		nLRREs = -30 ;

	UD_M.Format("%d", nUDRes) ;
	LR_M.Format("%d", nLRREs) ;



	if ( nUD > 140 ) 
		nUD = 10 ;
	else if ( nUD < -140) 
		nUD = -140 ;

	if ( nLR > 140 ) 
		nLR = 140 ;
	else if ( nLR < -140) 
		nLR = -140 ;

	UorD.Format("%s%.1f", strBUHOY, (double)((double)nUD)) ;
	LorR.Format("%s%.1f", strBUHOX, (double)((double)nLR)) ;

	
	UorD.Replace("-","");
	LorR.Replace("-","");

	if ( abs(nLR) > 500 ) 
		TRACE("") ;

	//TRACE(LR_M + "\r\n") ;
	strSend.Format("<Align/Data/050000/050000/%s/%s/%s/%s/OK>", UD_M, UorD, LR_M, LorR) ;
	ma->m_TcpServer.SendToClient(strSend) ;
	ma->SLEEPS(200);

	strData.Format("(%d,%d) ", int(p0.x) , int(p0.y) ) ;
	m_ST_ALIGN.SetWindowTextA(strData + strSend) ;


}


void CViewMain::DisplayMeasureData(Point pt , int nValue) 
{
	m_nOrinCD = nValue ;
	m_ptHotPoing = pt ;
	m_nResCD = ma->GetCalcLux(nValue) ;
	m_strCD.Format("%06d", m_nResCD)  ;
	if ( pt.x <= ma->m_nH_Ang_Val_L[0] )
	{
		m_strBUHOX = "L" ;
		m_dResCMX = ma->dCalcDataL(pt.x) ;
	}
	else if ( pt.x > ma->m_nH_Ang_Val_L[0] )
	{
		m_strBUHOX = "R" ;
		m_dResCMX = ma->dCalcDataR(pt.x) ;
	}

	if ( pt.y <= ma->m_nH_Ang_Val_U[0] )
	{
		m_strBUHOY = "U" ;
		m_dResCMY = ma->dCalcDataU(pt.y) ;
	}
	else if ( pt.y > ma->m_nH_Ang_Val_U[0] )
	{
		m_strBUHOY = "D" ;
		m_dResCMY = ma->dCalcDataD(pt.y) ;
	}
	if ( m_dResCMX > 60 || m_dResCMX < -60)
		m_dResCMX = 61.4 ;
	if ( m_dResCMY > 60 || m_dResCMY < -60)
		m_dResCMY = 61.4 ;


	m_strX.Format("%s%.1f", m_strBUHOX, fabs(m_dResCMX)) ;
	m_strY.Format("%s%.1f", m_strBUHOY, fabs(m_dResCMY)) ;

	CString strSend ;

	//[13:17:28] [ HLT  Gets ] <Test/2Lamp/High/Left/074800/OK/U8.5/OK/L19.7/NG/NG/OK/126>
	                                //01/02/03/04/05/06/07/08/09/10/11/

	//[10:29:47] [ HLT  Gets ] <Cal/Data/006482/001100/00007/D0.06/00040/R0.40/OK/101>
	//ma->m_bCalcMode = TRUE ;
	if ( ma->m_bCalcMode )
	{
		CString strCalX, strCalY ;

		int nDegX, nMinX ;
		double dDegX = (((m_dResCMX ) * DEGREE_P) / 60) ;
		ma->DegreeToDegMin(dDegX, nDegX, nMinX) ;
		strCalX.Format("%s%d.%02d",m_strBUHOX,  abs(nDegX), abs(nMinX)) ;

		//////////////////////////////////////////////////////////////////////////
		//상하
		//////////////////////////////////////////////////////////////////////////

		int nDegY, nMinY ;
		double dDegY = (((m_dResCMY ) * DEGREE_P) / 60) ;
		ma->DegreeToDegMin(dDegY, nDegY, nMinY) ;
		strCalY.Format("%s%d.%02d",m_strBUHOY,  abs(nDegY), abs(nMinY)) ;
		//<Test/2Lamp/Low /Right/008900/NG/D9.2 /NG/R1.2 /NG/NG/000.0/000.0/D17.6/R39.9/OK>
		//<Test/2Lamp/High/Right/089300/OK/D17.2/OK/L34.5/NG/NG/OK>
		strSend.Format("<%s/%s/%s/%s/%s/%s/%s/%s/%s/%s>", 
			"Cal",
			"Data",
			"000000", //광도AD
			m_strCD,  //광도
			"000000", //상하AD
			strCalY,   //상하
			"000000", //좌우AD
			strCalX,   //좌우
			"OK",
			"101"
			) ;

		//ma->m_TcpServer.SendToClient(strSend) ;
		
	}
	else
	{
		strSend.Format("<%s/%s/%s/%s/%s/%s/%s/%s/%s/%s/%s/%s/125>", 
		ma->m_strHeader, //0
		ma->m_strDS,     //1
		ma->m_strHorL,   //2
		ma->m_strLorR,   //3
		m_strCD,         //4
		"OK",			 //5
		m_strY,			 //6
		"OK",			 //7
		m_strX,			 //8
		"OK",			 //9
		"OK",			 //10
		"OK",			 //11
		"126") ;		 //12	
	}

	ma->SLEEPS(200) ;
	ma->m_TcpServer.SendToClient(strSend) ;
	CString strData ;
	strData.Format("(%d,%d) ", pt.x , pt.y ) ;
	m_ST_MEASURE.SetWindowTextA(strData + strSend) ;
	if ( ma->m_strHeader == "Result") 	
		ma->m_Cam_In.HideWnd() ;
}

void CViewMain::DisplayMeasureDataLow(Point pt , int nValue) 
{
	return ;
	m_nOrinCD = nValue ;
	m_ptHotPoing = pt ;
	m_nResCD = ma->GetCalcLuxLow(nValue) ;
	m_strCD.Format("%06d", m_nResCD)  ;
	if ( pt.x <= ma->m_nL_Ang_Val_L[0] )
	{
		m_strBUHOX = "L" ;
		m_dResCMX = ma->dCalcDataL(pt.x) ;
	}
	else if ( pt.x > ma->m_nL_Ang_Val_L[0] )
	{
		m_strBUHOX = "R" ;
		m_dResCMX = ma->dCalcDataR(pt.x) ;
	}

	if ( pt.y <= ma->m_nL_Ang_Val_U[0] )
	{
		m_strBUHOY = "U" ;
		m_dResCMY = ma->dCalcDataU(pt.y) ;
	}
	else if ( pt.y > ma->m_nL_Ang_Val_U[0] )
	{
		m_strBUHOY = "D" ;
		m_dResCMY = ma->dCalcDataD(pt.y) ;
	}

	if ( m_dResCMX > 60 )
		m_dResCMX = 61.4 ;
	if ( m_dResCMY > 60 )
		m_dResCMY = 61.4 ;
	m_strX.Format("%s%.1f", m_strBUHOX, fabs(m_dResCMX)) ;
	m_strY.Format("%s%.1f", m_strBUHOY, fabs(m_dResCMY)) ;

	CString strSend ;

	//[13:17:28] [ HLT  Gets ] <Test/2Lamp/High/Left/074800/OK/U8.5/OK/L19.7/NG/NG/OK/126>
	//01/02/03/04/05/06/07/08/09/10/11/

	//[10:29:47] [ HLT  Gets ] <Cal/Data/006482/001100/00007/D0.06/00040/R0.40/OK/101>
	//ma->m_bCalcMode = TRUE ;
	if ( ma->m_bCalcMode )
	{
		CString strCalX, strCalY ;

		int nDegX, nMinX ;
		double dDegX = (((m_dResCMX ) * DEGREE_P) / 60) ;
		ma->DegreeToDegMin(dDegX, nDegX, nMinX) ;
		strCalX.Format("%s%d.%02d",m_strBUHOX,  abs(nDegX), abs(nMinX)) ;

		//////////////////////////////////////////////////////////////////////////
		//상하
		//////////////////////////////////////////////////////////////////////////

		int nDegY, nMinY ;
		double dDegY = (((m_dResCMY ) * DEGREE_P) / 60) ;
		ma->DegreeToDegMin(dDegY, nDegY, nMinY) ;
		strCalY.Format("%s%d.%02d",m_strBUHOY,  abs(nDegY), abs(nMinY)) ;
		//<Test/2Lamp/Low /Right/008900/NG/D9.2 /NG/R1.2 /NG/NG/000.0/000.0/D17.6/R39.9/OK>
		//<Test/2Lamp/High/Right/089300/OK/D17.2/OK/L34.5/NG/NG/OK>
		strSend.Format("<%s/%s/%s/%s/%s/%s/%s/%s/%s/%s>", 
			"Cal",
			"Data",
			"000000", //광도AD
			m_strCD,  //광도
			"000000", //상하AD
			strCalY,   //상하
			"000000", //좌우AD
			strCalX,   //좌우
			"OK",
			"101"
			) ;

		ma->m_TcpServer.SendToClient(strSend) ;

	}
	else
	{
		strSend.Format("<%s/%s/%s/%s/%s/%s/%s/%s/%s/%s/%s/%s/125>", 
			ma->m_strHeader, //0
			ma->m_strDS,     //1
			ma->m_strHorL,   //2
			ma->m_strLorR,   //3
			m_strCD,         //4
			"OK",			 //5
			m_strY,			 //6
			"OK",			 //7
			m_strX,			 //8
			"OK",			 //9
			"OK",			 //10
			"OK",			 //11
			"126") ;		 //12	
	}

	ma->SLEEPS(100) ;
	ma->m_TcpServer.SendToClient(strSend) ;
	CString strData ;
	strData.Format("(%d,%d) ", pt.x , pt.y ) ;
	m_ST_MEASURE.SetWindowTextA(strData + strSend) ;
	if ( ma->m_strHeader == "Result") 	
		ma->m_Cam_In.HideWnd() ;
}

void CViewMain::SetMeasureData(Point2f p0)
{

}
void CViewMain::OnBnClickedBtRun2()
{
	//ma->m_Cam_In.ShowWndInCam() ;
	ma->m_Cam_In.ShowWnd();

}
void CViewMain::OnBnClickedBtRun5()
{
	ma->m_Cam_In.HideWnd();
}
void CViewMain::OnBnClickedButton3()
{
}
void CViewMain::OnStnDblclickStTemp1()
{
	ma->m_pDlgBoard->ShowWindow(SW_SHOW) ;
}
void CViewMain::OnBnClickedBtRun3()
{
	CString strB, strI, strO ;

	m_ED_BOARD.GetWindowTextA(ma->m_stConfig.strBoardPort) ;
	m_ED_IN.GetWindowTextA(ma->m_stConfig.strIn_CamID) ;
	m_ED_OUT.GetWindowTextA(ma->m_stConfig.strOutCamID) ;
	ma->WriteInIValue("CONFIG", "BOARD_PORT", ma->m_stConfig.strBoardPort) ;
	ma->WriteInIValue("CONFIG", "INCAM_ID", ma->m_stConfig.strIn_CamID) ;
	ma->WriteInIValue("CONFIG", "OUTCAMID", ma->m_stConfig.strOutCamID) ;
}

void CViewMain::OnBnClickedBtSaveOut()
{
	ma->m_CamOut.MyWindowToTop() ;
	CTime cCurrentTime = CTime::GetCurrentTime();

	CString strToday;
	strToday.Format("d:\\IN%02d-%02d-%02d.bmp",cCurrentTime.GetHour(), cCurrentTime.GetMinute(), cCurrentTime.GetSecond());
	imwrite((LPCTSTR)strToday, ma->m_Cam_In.m_src) ;
}


void CViewMain::OnBnClickedBtSaveIn()
{
	ma->m_Cam_In.MyWindowToTop() ;
	CTime cCurrentTime = CTime::GetCurrentTime();

	CString strToday;
	strToday.Format("d:\\OUT%02d-%02d-%02d.bmp",cCurrentTime.GetHour(), cCurrentTime.GetMinute(), cCurrentTime.GetSecond());
	imwrite((LPCTSTR)strToday, ma->m_CamOut.m_src) ;
}



void CViewMain::OnBnClickedBtCalc()
{
	ma->ShowSelectedView(VIEW_CALC_HIGH) ;
}

void CViewMain::OnBnClickedBtLaserOff()
{
	ma->LASER_OnOff(FALSE) ;
}
void CViewMain::OnBnClickedBtLaserOn()
{
	//ma->m_Cam_In.MoveWindowOut(28,150, 630, 480);
	//ma->m_IDSCam.Laser() ;

	ma->LASER_OnOff(TRUE) ;
}
void CViewMain::RefreshModel(CString strModel)
{
	m_ST_MODEL.SetWindowText(strModel) ;

	for ( int ni = 0 ; ni < m_CBO_MODEL.GetCount() ; ni++)
	{
		CString strCbo ;
		m_CBO_MODEL.GetLBText(ni, strCbo) ;
		if ( strModel == strCbo )
		{
			m_CBO_MODEL.SetCurSel(ni) ;
		}
	}
}
void CViewMain::OnBnClickedChkFLine()
{
	ma->LoadParamFromModel("GOOD") ;

}
void CViewMain::OnBnClickedBtCalc2()
{
	ma->ShowSelectedView(VIEW_CALC_LOW) ;
}

void CViewMain::OnBnClickedBtGridOn()
{
	ma->m_bLineIN = TRUE ;

}


void CViewMain::OnBnClickedBtGridOff()
{
	ma->m_bLineIN = FALSE ;

}


void CViewMain::OnBnClickedBtTargetOn()
{
	ma->m_bTargetIn = TRUE ;

}


void CViewMain::OnBnClickedBtTargetOff()
{
	ma->m_bTargetIn = FALSE ;

}


void CViewMain::OnBnClickedBtGridOn2()
{
	ma->m_bLineOut = TRUE ;
}


void CViewMain::OnBnClickedBtGridOff2()
{
	ma->m_bLineOut = FALSE ;

}


void CViewMain::OnBnClickedBtTargetOn2()
{
	ma->m_bTargetOut = TRUE ;
}


void CViewMain::OnBnClickedBtTargetOff2()
{
	ma->m_bTargetOut = FALSE ;
}


void CViewMain::OnBnClickedBtDataOn()
{
	ma->m_bIn_DataShow = TRUE ;
}


void CViewMain::OnBnClickedBtDataOff()
{
	ma->m_bIn_DataShow = FALSE ;
}


void CViewMain::OnBnClickedBtDataOn2()
{
	ma->m_bOutDataShow = TRUE ;
}


void CViewMain::OnBnClickedBtDataOff2()
{
	ma->m_bOutDataShow = FALSE ;
}

void CViewMain::OnStnDblclickStModel()
{
	m_bEnableWindow = !m_bEnableWindow ;
	EnableControls(m_bEnableWindow) ;

}


void CViewMain::OnCbnSelchangeCboModel()
{
	CString strModel ;
	m_CBO_MODEL.GetLBText(m_CBO_MODEL.GetCurSel(), strModel) ;

	ma->LoadParamFromModel(strModel) ;

	m_ST_MODEL.SetWindowTextA(strModel) ;
}


void CViewMain::OnBnClickedBtLoadM()
{

	static TCHAR BASED_CODE szFilter[] = _T("이미지 파일(*.BMP, *.GIF, *.JPG) | *.BMP;*.GIF;*.JPG;*.bmp;*.jpg;*.gif |모든파일(*.*)|*.*||");
	CFileDialog dlg(TRUE, _T("*.bmp"), _T("image"), OFN_HIDEREADONLY, szFilter);
	
	if(IDOK != dlg.DoModal())	return ;
	

	CString pathName = dlg.GetPathName();
	Mat src = imread((LPCTSTR)pathName, IMREAD_GRAYSCALE) ;	

		
	Size2i imgsize = Size2i(src.cols, src.rows) ;

	m_hlPA = new CHeadlampPA(imgsize) ;
	m_hlFC = new CHeadlampFC(imgsize) ;

		
	//src = src +100 ;


	m_hlFC->SetImage(src) ;
	Mat img_Binary = m_hlFC->MakeHistogramAndBinary() ;
	m_hlPA->SetImage(img_Binary) ;

	m_hlPA->SetAvgHotPosParm(ma->m_stParam.nHot_Count, ma->m_stParam.nHot_Th) ;
	m_hlPA->SetAvgCrossPointParm(ma->m_stParam.nCut_Count , ma->m_stParam.nCut_Th ) ;
	m_hlFC->SetAvgPosParm(ma->m_stParam.nHot_Count , ma->m_stParam.nHot_Th ) ;

	int nValue = m_hlPA->SearchHotPos(AVR5X5);

	Point2i p0 ;
	Point2f pf0, pf1, pf2, pf3, pf4, pf5, pf6;
	Point2f pfr, pfr1, pfr2, pfr3, pfr4;


	//imshow("aaa", img_Binary) ;

	p0 = m_hlPA->GetAvgHotPos() ;
	int num = m_hlFC->SearchLampCenter() ;

	Point2f pfT ;
	pfT = m_hlFC->GetLampCenterSizeOrder(0) ;

	if (ma->m_stParam.nHotAlgorizm == 0)
		p0 = pfT ;

	ma->m_stParam.rtROI.x = 100;
	ma->m_stParam.rtROI.y = p0.y - 200 ;
	ma->m_stParam.rtROI.width = src.cols-400;
	ma->m_stParam.rtROI.height =	200 ;

	int	nRes ;
	nRes = m_hlPA->SearchCutoffLines(AVR5X5) ;

	ma->m_stParam.nCutAlgorizm = CUT_ALGO_EDGE ;

	
	if ( ma->m_stParam.nCutAlgorizm == CUT_ALGO_EDGE )
	{
		m_hlPA->SetImage(img_Binary) ;

		pf0 = m_hlPA->GetAvgCrossPoint() ;



	}
	else if ( ma->m_stParam.nCutAlgorizm == CUT_ALGO__FOG )
	{


		Point2f pfz = m_hlPA->GetAvgCrossPoint() ;
		pf1.x = pf3.x = pf6.x = src.cols - 1.0;

		pf0.y = m_hlPA->Get1stLineY(pf0.x);
		pf1.y = m_hlPA->Get1stLineY(pf1.x);

		//pfr.y =  ;
		float xA, yA, xB, yB, xC, yC; 
		xA = pf0.x ;
		yA = pf0.y ;

		xB = pf1.x ;
		yB = pf1.y ;

		xC = p0.x ;
		yC = p0.y ;

		pfr.x = p0.x ;
		pfr.y =  (((xB- xC) * (yA - yB )) / (xB - xA)) + yB ;

		if ( nRes != 0 ) pfr.y = pfz.y;

		pf0.x = pfr.x ;
		pf0.y = pfr.y ;
	}


	Mat dstColor = Mat(src.rows, src.cols, CV_8UC3) ;		
	cvtColor(img_Binary, dstColor, COLOR_GRAY2BGR) ;

	ma->m_bCalcMode = FALSE;
	if ( ma->m_bCalcMode )
		ma->m_ImageProcess.DrawCenter1(dstColor, Scalar(255), 3) ;
	else
		ma->m_ImageProcess.DrawCenter(dstColor, Scalar(255), 3) ;
	
	



	
	ma->m_ImageProcess.DrawHotZone(dstColor, p0) ;
	ma->m_ImageProcess.DrawCutOff(dstColor, pf0) ;

	imshow("InTest", dstColor) ;

}



void CViewMain::OnBnClickedBtLoadA()
{
	static TCHAR BASED_CODE szFilter[] = _T("이미지 파일(*.BMP, *.GIF, *.JPG) | *.BMP;*.GIF;*.JPG;*.bmp;*.jpg;*.gif |모든파일(*.*)|*.*||");
	CFileDialog dlg(TRUE, _T("*.bmp"), _T("image"), OFN_HIDEREADONLY, szFilter);
	if(IDOK == dlg.DoModal())
	{
		CString pathName = dlg.GetPathName();
		Mat src = imread((LPCTSTR)pathName, IMREAD_GRAYSCALE) ;	

		Size2i imgsize = Size2i(src.cols, src.rows) ;

		m_hlFC = new CHeadlampFC(imgsize) ;
		m_hlFC->SetImage(src) ;


		Point2f pf0, pf1, pf2, pf3, pf4 ;
		int num = m_hlFC->SearchLampCenter();
		//num =.1 ;
		if ( num <= 0 ) 
		{
			pf0.x = 0 ; 
			pf0.y = 0 ;

		}
		else
		{


			switch( FC_BOUNDARY )
			{
			case FC_UP:
				pf0 = m_hlFC->GetLampCenterTop(true) ;
				break;
			case FC_DN:
				pf0 = m_hlFC->GetLampCenterBottom(true) ;
				break;
			case FC_LE:
				pf0 = m_hlFC->GetLampCenterLeft(true) ;
				break;
			case FC_RI:
				pf0 = m_hlFC->GetLampCenterRight(true) ;
				break;
			case FC_BIG:
				pf0 = m_hlFC->GetLampCenterSizeOrder(0) ;
				break;
			case FC_SMALL:
				pf0 = m_hlFC->GetLampCenterSizeOrder(num-1) ;
				break;
			case FC_BOUNDARY:
				pf0 = m_hlFC->GetBoundaryCenter(true) ;
				break;
			case FC_CENTROID:
				pf0 = m_hlFC->GetLampCentroid(true) ;
				break;
			}
		}



		//if ( pf0.x == 0 || pf0.y == 0 ) continue ;

		Mat dstColor = Mat(src.rows, src.cols, CV_8UC3) ;		
		cvtColor(src, dstColor, COLOR_GRAY2BGR) ;

		if ( ma->m_bLineOut )
			ma->m_ImageProcess.DrawCenterImage(dstColor, Scalar(255), 2) ;


		if ( TRUE )
		{
			pf1 = (pf0 - Point2f(30, 0));
			pf2 = (pf0 + Point2f(30, 0));
			pf3 = (pf0 - Point2f(0, 30));
			pf4 = (pf0 + Point2f(0, 30));
			line(dstColor, pf1, pf2, Scalar(255, 255, 255), 4);
			line(dstColor, pf3, pf4, Scalar(255, 255, 255), 4);
			line(dstColor, pf1, pf2, Scalar(0, 255, 0), 2);
			line(dstColor, pf3, pf4, Scalar(0, 255, 0), 2);

		}

		if (TRUE )
		{
			int nXDiff = pf0.x - src.cols/2 ;
			int nYDiff = pf0.y - src.rows/2;
			ma->m_ImageProcess.ShowDiffText(dstColor, nXDiff, nYDiff) ;
		}
		CViewMain *pView = (CViewMain *)ma->m_pFormView[VIEW_MAIN] ;


		imshow("LOADA", dstColor) ;


	}

}