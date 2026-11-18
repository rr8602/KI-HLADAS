
// KI-HLTView.cpp : CKIHLTView 클래스의 구현
//

#include "stdafx.h"
// SHARED_HANDLERS는 미리 보기, 축소판 그림 및 검색 필터 처리기를 구현하는 ATL 프로젝트에서 정의할 수 있으며
// 해당 프로젝트와 문서 코드를 공유하도록 해 줍니다.
#ifndef SHARED_HANDLERS
#include "KI-HLT.h"
#endif

#include "KI-HLTDoc.h"
#include "KI-HLTView.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif

#include "DlgSimulator.h"
#include "DlgInCam.h"
// CKIHLTView

IMPLEMENT_DYNCREATE(CKIHLTView, CFormView)

BEGIN_MESSAGE_MAP(CKIHLTView, CViewMng)
END_MESSAGE_MAP()

// CKIHLTView 생성/소멸

CKIHLTView::CKIHLTView()
	: CViewMng(CKIHLTView::IDD)
{
	// TODO: 여기에 생성 코드를 추가합니다.

}

CKIHLTView::~CKIHLTView()
{
}

void CKIHLTView::DoDataExchange(CDataExchange* pDX)
{
	CViewMng::DoDataExchange(pDX);
}

BOOL CKIHLTView::PreCreateWindow(CREATESTRUCT& cs)
{
	// TODO: CREATESTRUCT cs를 수정하여 여기에서
	//  Window 클래스 또는 스타일을 수정합니다.

	return CViewMng::PreCreateWindow(cs);
}

void CKIHLTView::OnInitialUpdate()
{
	CViewMng::OnInitialUpdate();
	ma = (CMainFrame*)AfxGetMainWnd();
	GetParentFrame()->RecalcLayout();
	ResizeParentToFit();



	
	//pMain->MoveWindow(0,0,1280,800); 
	//ma->MoveWindow(0,0,1280,800); 

	//ma->ShowSelectedView(VIEW_RESULT)  ;
	ma->ShowSelectedView(VIEW_INIT)  ;

	CRect rt ;
	ma->GetClientRect(rt) ;
	ma->CenterWindow();


	if ( !ma->m_pDlgSimul )
	{
		ma->m_pDlgSimul =  new CDlgSimulator;
		ma->m_pDlgSimul->Create( IDD_SIMUL, this );
		ma->m_pDlgSimul->ShowWindow( SW_HIDE );
	}

	if ( !ma->m_pDlgInCam )
	{
		ma->m_pDlgInCam =  new CDlgInCam;
		ma->m_pDlgInCam->Create( IDD_CAM_IN, this );
		ma->m_pDlgInCam->ShowWindow( SW_HIDE );
	}

	if ( !ma->m_pDlgBoard )
	{
		ma->m_pDlgBoard =  new CDlgBoardComm;
		ma->m_pDlgBoard->Create( IDD_BOARD_TEST, this );
		ma->m_pDlgBoard->ShowWindow( SW_HIDE );
	}

	if ( !ma->m_pDlgParam )
	{
		ma->m_pDlgParam =  new CDlgParamSet;
		ma->m_pDlgParam->Create( IDD_DLG_PARAM, this );
		ma->m_pDlgParam->ShowWindow( SW_HIDE );
	}

	if ( !ma->m_pDlgAlign )
	{
		ma->m_pDlgAlign =  new CDlgParamAlign;
		ma->m_pDlgAlign->Create( IDD_DLG_PARAM_ALIGN, this );
		ma->m_pDlgAlign->ShowWindow( SW_HIDE );
	}

	if ( !ma->m_pDlgModel )
	{
		ma->m_pDlgModel =  new CDlgModelParam;
		ma->m_pDlgModel->Create( IDD_PARAM_MODEL, this );
		ma->m_pDlgModel->ShowWindow( SW_HIDE );
	}

		SetWindowTextA("KI-HLT") ;
	ma->SetWindowTextA("KI-HLT") ;


}


// CKIHLTView 진단

#ifdef _DEBUG
void CKIHLTView::AssertValid() const
{
	CViewMng::AssertValid();
}

void CKIHLTView::Dump(CDumpContext& dc) const
{
	CViewMng::Dump(dc);
}

CKIHLTDoc* CKIHLTView::GetDocument() const // 디버그되지 않은 버전은 인라인으로 지정됩니다.
{
	ASSERT(m_pDocument->IsKindOf(RUNTIME_CLASS(CKIHLTDoc)));
	return (CKIHLTDoc*)m_pDocument;
}
#endif //_DEBUG


// CKIHLTView 메시지 처리기
