# KI-HLADAS 수정 내역

## 아키텍처
- 정대 카메라: SDK is_RenderBitmap(HWND 1개만), Frm_Worker는 OnAlignmentRawFrame → Bitmap 복사
- 측정 카메라: SDK PauseRender → C# Bitmap 오버레이 → ResumeRender
- 하드웨어 2x 서브샘플링 (2560×1920 → 1280×960), 10fps, DIB 모드
- 프레임 풀: byte[3][] 순환 (LOH GC 방지)
- DB: **SQLite** (`KI-HLT_ADAS.db`), `_SQLiteController` P/Invoke 기반
  - CAR_MODEL: 모델 파라미터 + 판정 기준 통합
  - APP_SETTING: 애플리케이션 설정 (이전 Config.ini → DB)
  - APP_RESULT: 검사 결과
  - IS_USE='Y'/'N' soft delete 패턴
- 서버: TCP 192.168.10.119:50001, WHO→CON→RST

---

## 📅 2026-03-26

### TestThread.cs
- 검사 상태 머신 전면 구현 (HLTController 연동)
- BuildSequence(): Config.ini에서 Priority/BeamPriority 읽어 4항목 시퀀스 동적 빌드
- `Do_HLT_Check_Next_Test()`: 다음 검사 항목이 있을 때 정대 카메라 미리 연결+시작 추가

### HLTController.cs
- OnAlignmentRawFrame, OnAlignmentStopped, OnCameraConnectionChanged 이벤트 추가
- 정대/측정 카메라 파라미터 Get/Set 메서드 추가

### HLTInspectionManager.cs
- 4항목 시퀀스 (N01~N04), SidePriority × BeamPriority 조합
- N04 완료 시 High+Low 양쪽 판정/DB저장/서버전송

### HLTInspectionResult.cs
- InspectionStep: N03, N04 추가
- BeamPriority enum 추가

### HLTConfig.cs
- [DEV_CAM] 섹션, BeamPriority 속성 추가
- `ItemCount` 속성 추가 (0=4항목, 1=2항목(좌/우)), ITEM_COUNT INI 키

### MsgBroker.cs / CommonStruct.cs
- Topics.HLT.Result 토픽, HLT_RESULT_MSG 클래스 추가

### Frm_Worker.cs
- 정대 카메라 오버레이 (OnAlignmentRawFrame → PictureBox), 자동 표시/숨김

### Frm_HLTView.cs
- SidePriority/BeamPriority 설정, CurrentItemName 표시
- ShowResultForm()/OnBackToMain: Broker로 결과 발행/숨김
- Camera 파라미터 UI 제거 → Frm_DevSettings로 일원화
- panelMeasureControls/panelResultControls Visible 제어를 런타임으로 이동
- `OnCameraConnectionChanged` 구독 → 카메라 버튼 상태 자동 동기화
- `btnBackToAlign_Click()`: 측정 카메라 해제 + 정대 카메라 자동 재연결
- `SwitchToAlignmentMode()`: btnAlignNext 기본 비활성화
- `UpdateAlignmentStatus()`: alignment.IsValid일 때만 btnAlignNext 활성화
- 측정 모드 btnMeasureNext는 항상 활성화 유지

### Frm_HLTView.Designer.cs
- Camera 파라미터 UI 제거 (lblParamTitle, 게인/흑색레벨 TrackBar, TextBox)
- btnMeasureNext/btnBackToAlign 위치 조정

### Frm_DevSettings.cs + Designer.cs (신규)
- 비밀번호 "1234", Ctrl+Shift+D, 모드리스, TopMost
- 카메라 파라미터 제어, OnCameraConnectionChanged 구독

### Frm_ConfigSetting.cs + Designer.cs
- 측정방향/순서 콤보박스, DB + Config.ini 저장

### Frm_ConfigHLT.Designer.cs
- InitializeUI() → InitializeComponent()로 병합
- 토스트 라벨, 확인 패널 UI 선언을 Designer.cs로 이동
- 폰트 18F, 컨트롤/그룹박스/버튼 크기 대폭 확대
- 모든 헬퍼 메서드/로컬 변수 제거 → 리터럴 값 직접 배치 (CodeDom 호환)
- tabConfig: 설정 항목 16개 추가, 검사항목수 ComboBox, 설명 라벨
- tabModelParam: Frm_ConfigModel 구조로 재구성 (차량정보/하향등 기준치/상향등 기준치)
  - grpCarInfo: 핸들위치/정대방법/측정유형 ComboBox + 수평거리/수직높이 TextBox
  - grpLowStd: 광도 2 + 좌 램프 4 + 우 램프 4 (총 10필드)
  - grpHighStd: 동일 구조 (총 10필드)
  - E_HDLPOS/A_ALGORI/C_ALGORI → ComboBox로 변경, 차량정보 그룹으로 이동
  - lstModelParams 265x590으로 확대, 버튼 상단 이동
- **tabStdData(판정기준) 탭 완전 삭제** → 2탭 구성 (기본설정 + 모델 파라미터)
- **카메라 파라미터 13개 행(A_HP_CNT~M_CL_THE) 완전 삭제** → 라벨+텍스트박스+선언 전부 제거
- 그룹박스/텍스트박스 크기 대폭 확대 (화면 꽉 채우기)

### Frm_ConfigHLT.cs
- InitToast/InitConfirmPanel 제거 → WireToastAndConfirmEvents()만 유지
- LoadConfigUI/btnSaveConfig: 전체 설정 항목 로드/저장 (검사항목수 포함)
- DisplayMdlStdData/CollectMdlStdData: 기준치 표시/수집 (H_CD_4DS 제거)
- DisplayModelParam/CollectModelParam: E_HDLPOS/A_ALGORI/C_ALGORI → ComboBox.Text 사용
- 모델 선택 시 ModelParam + StandardData 동시 로드/저장/삭제
- **판정기준(StdData) 탭 전체 삭제** → 모델 파라미터 탭에서 통합 관리
- **카메라 파라미터 13개 필드 제거** (A_HP_CNT~M_CL_THE) → DisplayModelParam/CollectModelParam 간소화
- LoadStdModelList() 호출 제거, 판정기준 region 전체 삭제

### Frm_HLTResult.Designer.cs
- 모든 라벨 SetBounds() 초기 위치/크기 추가
- 로컬 변수 제거 → 리터럴 값 직접 배치 (CodeDom 호환)

### Frm_HLTResult.cs
- HideMainButton() 추가
- 생성자/Resize에 DesignMode 체크 추가

### Frm_CalibrationHLT.Designer.cs
- SetupCalibrationUI() → InitializeComponent()로 병합
- 배열 필드 → 개별 필드(btnHighCD0~9, btnLowCD0~9)로 변경 (CodeDom 호환)

### Frm_CalibrationHLT.cs
- SetupCalibrationUI/헬퍼 메서드 제거
- 생성자에서 개별 필드로부터 배열 조립

### Frm_WorkerHLT.cs
- Topics.HLT.Result 구독 → 결과 화면 표시/숨김

### Frm_MainFrame.cs
- Ctrl+Shift+D → OpenDevSettings()

### Frm_ConfigHLT.Designer.cs (UI 대규모 개편)
- 모델 파라미터 탭: 하향등/상향등 기준치 내부에 서브 GroupBox 3개(광도, 좌 램프(mm), 우 램프(mm)) 추가
- 행 라벨 MAX/MIN/1DS/2DS → 상향등/하향등으로 통일
- 기본 설정 탭: 3개 그룹(서버 설정, 검사 설정, 카메라/보정)으로 분류
- TextBox 14F 38px, 화면 꽉 채움 레이아웃 적용

### Frm_ConfigHLT.Designer.cs (실제 폼 크기 대응)
- 실제 런타임 폼 크기 1710x845 (SubViewWidth-40 × SubViewHeight-65)에 맞춰 전체 재배치
- ClientSize 900→1710으로 변경, 컨텐츠가 화면 전체를 채우도록 수정
- 모델 파라미터 탭: grpCarInfo w=1510, grpLowStd/grpHighStd w=1510
  - 서브 그룹: 광도 w=360, 좌/우 램프 w=565 (기존 210/248/244에서 대폭 확대)
  - TextBox 일괄 w=195~230 (기존 58~118에서 통일/확대)
- 기본 설정 탭: 그룹 w=1686 (기존 878에서 확대)
- ComboBox BackColor/ForeColor 추가, 크기 일관성 확보
- 잘린 파일(1029줄 중단) 복구 → 완전한 파일로 재작성

### Frm_ConfigHLT.Designer.cs (DPI 스케일링 대응 + VS Designer 정리)
- 전체 높이 613px로 축소 (DPI 스케일링 시 잘림 방지)
- 폰트 12F(내용)/11F(차량정보 ComboBox)로 축소
- grpCarInfo h=90, grpLowStd/grpHighStd h=240, 간격 최소화
- _toastLabel, _confirmPanel: Controls.Add 제거 → VS Designer에서 숨김 (필드 internal)

### Frm_ConfigHLT.cs
- 생성자에 `this.Controls.Add(_toastLabel)`, `this.Controls.Add(_confirmPanel)` 추가
- VS Designer에서 숨기되 런타임 기능 유지

### 2026-03-26: ComboBox 항목 및 DB 경로
#### Frm_ConfigHLT.Designer.cs
- cboMdlAlignMethod 항목: "0","1" → "수직","수평","수직/수평"
- cboMdlMeasureType 항목: "0","1" → "상향등","하향등","상/하향등"
- txtDBPath 기본값: `..\\System\\Data.mdb` (실제 DB 경로와 일치 확인, 변경 불필요)

### 2026-03-26: HLTInspectionManager 삭제 + Frm_ConfigHLT 삭제

#### HLTInspectionManager.cs → .bak 처리 (삭제)
- TestThread가 자동 검사 시퀀스를 완전히 커버하므로 수동 UI 검사 매니저 불필요
- Frm_HLTView.cs: `_inspectionMgr` 필드 및 모든 참조 제거
  - `StartInspectionSequence()`: 빈 메서드로 (TestThread 관리)
  - `InspectionMgr_OnViewChanged()`: 제거
  - `AutoSetSide()`: `_hltController.CurrentSide` 직접 사용으로 변경
  - `ShowResultForm()`: `_inspectionMgr.ResultHigh/Low` 제거
  - `btnStartAlign_Click`: `_inspectionMgr.StartInspection` 호출 제거
  - `btnAlignNext_Click`: `SwitchToMeasurementMode()` 직접 호출
  - `btnMeasureNext_Click`: `_inspectionMgr.SetStandards/UpdateMeasurement/MeasureNext` 제거
  - `btnMainFromResult_Click`: `_inspectionMgr.BackToMain()` 제거
- KI-HLADAS.csproj: HLTInspectionManager.cs 항목 제거

#### Frm_ConfigHLT.cs + Designer.cs + .resx → .bak 처리 (삭제)
- `Frm_ConfigModel` + `Frm_ConfigSetting`으로 완전 대체
- Frm_Config.cs: `hltConfigDlg` 필드 및 모든 Show/Hide/Close/Dispose 코드 제거
  - `BTN_HLT_Click`: 빈 메서드로 (Designer에 버튼 남아있으므로 이벤트 핸들러 유지)
  - `CreateDlgs()`: hltConfigDlg 생성 코드 제거
  - `Frm_Config_FormClosing`: hltConfigDlg 정리 코드 제거
- KI-HLADAS.csproj: Frm_ConfigHLT 관련 Compile/EmbeddedResource 항목 제거

#### DBController vs HLTDatabase 역할 분석
- **겹치지 않음**: DBController=팀 범용 CRUD(DB_DATA/ST_MODEL), HLTDatabase=HLT 타입 매핑(ModelParamData/StandardData)
- HLTController.LoadModel()이 HLTDatabase.FindStdData() 사용하므로 HLTDatabase 유지 필요

## 📅 2026-03-27

### HLT.Framework DLL 구현 (Step 3~7)

#### Step 3: Sequence Builder 신규 구현
- `Sequence/InspectionStep.cs`: StepType enum + InspectionStep 클래스 (Name, Type, Beam, Condition, CustomAction 등)
- `Sequence/StepContext.cs`: 실행 컨텍스트 (현재 단계, 결과 누적, 차량 정보, 설정)
- `Sequence/SequenceBuilder.cs`: Fluent 빌더 (AddAlign/AddMeasure/AddMeasureIf/AddWait/AddMove/AddCustom)
- `Sequence/InspectionSequence.cs`: 실행 계획 (Steps × SideOrder → ExecutionPlan)

#### Step 4: ImageProcessing 복사 + 인터페이스 적용
- `ImageProcessing/HeadlampAligner.cs`: IAligner 구현, 형태학+연결 컴포넌트+이동 평균
- `ImageProcessing/HeadlampAnalyzer.cs`: IAnalyzer 구현, HotPoint/CutoffLine RANSAC/CrossPoint
- `ImageProcessing/JudgmentEngine.cs`: IJudgmentEngine 구현, High/Low beam 판정 로직
  - CalibrationData API: tuple → out 파라미터 수정

#### Step 5: Camera/Data/Communication/Helpers 복사
- `Camera/IDSCamera.cs`: ICamera 스텁 구현 (uEye SDK TODO)
- `Data/_SQLiteController.cs`: GWA.STM 제거, System.Windows.Forms 제거
- `Data/HLTDatabase.cs`: IDataStore 구현, CAR_MODEL + APP_RESULT
- `Communication/HLTDataClient.cs`: IResultPublisher 구현, TCP 패킷 프로토콜
- `Helpers/BitmapMatConverter.cs`, `DisplayUnitConverter.cs`, `HLTDataManager.cs`, `IniFileHelper.cs`

#### Step 6: Controller 구현
- `Controller/HLTController.cs`: DI 기반 중앙 컨트롤러 (ICamera/IAligner/IAnalyzer/IJudgmentEngine/IDataStore/IResultPublisher)
  - LoadModel, Align, Measure, Judge, SaveResult, PublishResult, ConnectServer
- `Controller/InspectionRunner.cs`: InspectionSequence 실행 엔진
  - RunAsync/RunSync, Cancel 지원
  - ExecuteAlign/ExecuteMeasure/ExecuteWait/ExecuteMove/ExecuteCustom
  - ApplyJudgmentToResult → HLTInspectionResult 자동 매핑
  - FinalizeResults → CalcTotalPan + DB저장 + 서버전송

#### Step 7: 빌드 검증 및 오류 수정
- `Core/Enums.cs`: InspectionStep enum → InspectionPhase로 이름 변경 (Sequence/InspectionStep 클래스와 충돌)
- `Core/IResultPublisher.cs`: IsConnected 프로퍼티 추가
- `Communication/HLTDataClient.cs`: L_CD_VAL/L_CD_RESULT → L_CD/L_CD_PAN 필드명 수정
- `HLT.Framework.csproj`: PackageReference → lib\OpenCvSharp.dll HintPath 직접 참조로 변경
- `ImageProcessing/HeadlampAligner.cs`, `HeadlampAnalyzer.cs`: OpenCvSharp.Extensions.BitmapConverter → BitmapMatConverter 변경

#### DLL 빌드 성공
- `HLT.Framework.dll` (112KB) 생성 확인
- 출력: `src\HLT.Framework\bin\Debug\HLT.Framework.dll`

#### Step 8: KI-HLADAS.Sample 검증 프로젝트
- `samples/KI-HLADAS.Sample/` WinForms 프로젝트 생성
- `Program.cs`: Frm_HLTView 시작점
- `TestThread.cs`: SequenceBuilder + InspectionRunner 기반 자동검사 (기존 상태머신 → 시퀀스 패턴)
- `Forms/Frm_HLTView.cs + Designer.cs`: 메인 UI (카메라 뷰, 검사 시작/중지, 로그)
- `Forms/Frm_HLTResult.cs + Designer.cs`: 결과 표시 (HIGH/LOW 좌우 광도/상하/좌우 판정)
- `Forms/Frm_ConfigSetting.cs + Designer.cs`: 설정 + 모델 파라미터 관리 (2탭)
- `KI-HLADAS.Sample.csproj`: HLT.Framework 프로젝트 참조, WinExe
- `HLT.Framework.sln`: Sample 프로젝트 추가

### framework.md 설계 문서 업데이트
- DB: MDB/OleDb → **SQLite (P/Invoke)** 기본 구현체로 변경
- `HLTInspectionManager` → **InspectionRunner** 로 이름 변경 (새로 설계)
- `HLTConfig(INI)` / `Config/` 폴더 **제거** → 설정은 DB(IDataStore)에서 관리
- `IniFileHelper.cs` Data/ 폴더에서 제거
- Section 6 테이블: MDB→SQLite, HLTConfig 행 삭제
- Section 7 의존성: System.Data.OleDb → sqlite3.dll (P/Invoke)
- Section 8 네임스페이스: HLT.Framework.Config 제거
- Section 5/6 예시 코드: HLTConfig/HLTInspectionManager → DB 기반 + InspectionRunner
- 개요에 현재 KI-HLADAS 상태 반영 노트 추가

### Frm_Config HLT 탭 제거
- BTN_HLT 버튼 및 이벤트 핸들러 완전 제거 (Designer.cs + .cs)
- 2탭 구성: Setting + Model만 유지

### Frm_ConfigSetting 저장 완료 토스트
- BTN_CAM_SAVE_Click에 토스트 라벨 추가 (녹색, 1.5초 자동 숨김)
- Task.Delay(1500).ContinueWith + BeginInvoke 패턴

### Frm_HLTView 시퀀스 관리
- BuildSequence()/ApplyCurrentStep()/AdvanceToNextStep() 추가
- UpdateStepInfo(): 현재 검사 단계 표시 (정대/측정, 빔타입, 좌/우)
- btnMeasureNext_Click → AdvanceToNextStep()로 변경
- 설정 텍스트("우->좌") vs 숫자("1") 비교 버그 수정

---

### 2026-03-26: MDB → SQLite 전환 + HLTConfig 제거

#### HLTDatabase.cs (전면 재작성)
- `_SQLiteController` 상속 (OleDb 완전 제거)
- CAR_MODEL 테이블: `FindModelParam()`, `FindStdData()`, `SaveModelAndStd()` 통합 저장
- APP_RESULT 테이블: `InsertResult()`, `FindResultByJSNO()`
- IS_USE soft delete 패턴, `EscapeSql()` 보안 처리

#### StandardData.cs
- Low Beam: `LowAngleLU/LD/HU/HD` 4필드 → `LowLeftUp/Down/Left/Right` + `LowRightUp/Down/Left/Right` 8필드로 변경
- 하위 호환: 기존 `LowAngleLU` 등은 alias 프로퍼티로 유지 (HLTDataManager INI 연동)
- Manual 필드: 하위 호환용 유지 (DB에는 없음)

#### Frm_ConfigHLT.cs
- `HLTConfig _config` 필드 완전 제거
- DB 경로: `../System/Data.mdb` → `KI-HLT_ADAS.db` (SQLite)
- 기본설정 탭: `APP_SETTING` 테이블에서 읽기 (DBController 사용)
- `DisplayMdlStdData()` / `CollectMdlStdData()`: 하향등 좌/우 램프 8필드 전체 매핑
- `DisplayModelParam()` / `CollectModelParam()`: 거리 필드 (수평거리/수직높이) 추가
- `btnMdlAdd/Edit`: `SaveModelAndStd()` 통합 저장으로 변경

#### Frm_HLTView.cs
- `HLTConfig _config` → `_settingDirection/_settingOrder/_settingDisplay` 변수로 대체
- 초기화 시 `APP_SETTING` 테이블에서 1회 로드
- DB 경로: `../System/Data.mdb` → `KI-HLT_ADAS.db`

#### TestThread.cs
- `BuildSequence()`: `HLTConfig` → `APP_SETTING` 테이블에서 MEASURE_DIRECTION/MEASURE_ORDER 읽기

#### Frm_DevSettings.cs
- `HLTConfig _config` → `IniFileHelper` 직접 사용 (DEV_CAM 섹션)
- 카메라 개발 파라미터는 DB에 없으므로 Config.ini 유지

## 2026-06-25

### Camera/IDSCamera.cs (스텁 → 완전 구현)
- KI-HLADAS IDSCamera 전체 구현을 HLT.Framework로 포팅
- ICamera 인터페이스 구현 (Open, Close, IsConnected, StartAcquisition, StopAcquisition, Gain/BlackLevel/Exposure/Gamma)
- ICamera 프로퍼티 setter → 실제 SDK 호출 매핑 (Gain→SetGain, BlackLevel→SetBlacklevelOffset, Exposure→SetExposureTime, Gamma→SetGamma)
- 전체 P/Invoke 선언 유지 (is_Blacklevel, is_SetAutoParameter, is_SetExposureTime, is_RenderBitmap 등)
- 정적 메서드 유지 (GetAvailableCameras, FindCameraIndexBySerialNumber, CreateBitmapFromRaw)
- 추가 공개 메서드 유지 (SetDarkMode, SetRenderTarget, PauseRender, ResumeRender, GetExposureRange, SetAutoExposureEnabled, SetAutoGainEnabled 등)
- 프레임 이벤트 핸들링 + 프레임 풀링(byte[3][]) 구현
- IsAcquiring, ImageWidth, ImageHeight, IsMonoMode 공개 프로퍼티 추가

### Core/IPLC.cs (신규)
- PLC 통신 추상화 인터페이스 생성
- 기본 읽기/쓰기 (ReadBit/ReadWord/ReadDoubleWord, WriteBit/WriteWord/WriteDoubleWord)
- 서보 상태 조회/이동 명령 (IsServoReady/InPosition/Error, MoveServo/MoveAllServo/StopAllServo)
- 시스템 상태 (IsAutoMode, IsEmergencyStop), ValueChanged 이벤트

### UI/MsgBroker.cs (포팅)
- KI_HLADAS.MsgBroker → HLT.Framework.UI.MsgBroker 포팅
- Topics 정적 클래스 (Test/HLT/ADAS/DS 전체 토픽 상수)
- Broker 정적 클래스 (HLTBroker/testBroker/noticeBroker/dsBroker + NoticeShow/NoticeHide)
- NOTICE_MSG → NoticeMessage 구조체 (프레임워크 자체 정의, 프로젝트별 CommonStruct 의존 제거)

### UI/CrossControl.cs (포팅)
- KI_HLADAS.CrossControl → HLT.Framework.UI.CrossControl 포팅
- 십자선 시각화 컨트롤 (DoubleBuffered, 줌/팬, 합격 범위 사각형)
- SetCrossPosition, SetPassRange, SetCanvas 공개 API 유지
- 방향 화살표, HUD, 축 눈금, DMS 각도/cm 단위 전환 기능 유지

### HLT.Framework.csproj
- System.Windows.Forms 참조 추가 (CrossControl 의존)
- Core\IPLC.cs, UI\MsgBroker.cs, UI\CrossControl.cs Compile 항목 추가

### KI-HLADAS.Sample 전면 재작성 (복사-사용 템플릿화)

기존 단일 폼(Frm_HLTView) 구조를 MainFrame + 자식 폼 패턴으로 재구성.

#### 아키텍처 변경
- `Program.cs`: Frm_HLTView → **Frm_MainFrame** 시작점 변경
- `Frm_MainFrame.cs + Designer.cs` (신규): 메인 프레임 컨테이너
  - 좌측 200px 메뉴 패널 (테스트/HLT/설정/종료 버튼)
  - 우측 Fill 콘텐츠 패널 (자식 폼 호스팅)
  - HLTController/HLTDatabase/HLTDataManager/TestThread 중앙 초기화
  - MsgBroker 구독 (ProcessMsg → 하단 상태 표시)
  - 자식 폼 전환 관리 (ShowChild 패턴)
- `Frm_TestMain.cs + Designer.cs` (신규): 검사 시작 화면
  - VIN 입력 (16F Bold), 모델 ComboBox, 시작/중지 버튼 (대형)
  - 4항목 결과 그룹 (상향좌/우, 하향좌/우 CD/UD/LR)
  - ListView 검사 이력 (시간/VIN/모델/결과)
  - TestThread 이벤트 연동 (OnStepStarted/OnCompleted/OnError)
- `Frm_HLTView.cs + Designer.cs` (전면 재작성): 카메라 뷰 화면
  - PictureBox + CrossControl 오버레이 (Dock.Fill)
  - 단계 정보/Phase 라벨, 다음/정지/정대복귀 버튼
  - MsgBroker 구독 (HLT.Msg, Test.ProcessMsg, Test.StartHLT)
  - HLTController 이벤트 연동 (AlignAnalysisCompleted, MeasureAnalysisCompleted)
  - ViewState 기반 모드 전환 (Align/Measure/Main)
- `Frm_Config.cs + Designer.cs` (신규): 설정 화면
  - 2탭: 모델 파라미터 + 캘리브레이션
  - 모델 탭: 측정유형/방향/빔순서/노출시간/핸들위치/컷오프 알고리즘
  - 캘리브레이션 탭: 각도 5버튼(ZERO/L/R/U/D) + CD 10버튼(CD0~CD9)
  - HLTDatabase + HLTDataManager 듀얼 데이터 소스
- `TestThread.cs` (개선): MeasureType 지원 추가
  - SetMeasureType(OnlyHigh/OnlyLow/HighAndLow)
  - BuildSequence()에서 MeasureType에 따라 시퀀스 구성 분기
  - Broker.testBroker 발행 (StartHLT, ProcessMsg) 추가

#### csproj 업데이트
- Frm_MainFrame, Frm_TestMain, Frm_Config Compile 항목 추가
- 기존 Frm_HLTResult, Frm_ConfigSetting 유지 (보조 폼)
