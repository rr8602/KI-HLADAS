# HLT Framework 설계 문서

## 1. 개요

KI-HLADAS에서 검증된 헤드라이트 검사 로직을 **독립 DLL(HLT.Framework.dll)**로 추출한다.
새 사업장 프로젝트에서 이 DLL을 참조하고, 시퀀스/기준치만 코드로 구성하면 바로 사용할 수 있다.

> **원칙: KI-HLADAS 프로젝트는 수정하지 않는다.**
> 프레임워크는 별도 솔루션으로 생성하며, 현재 코드를 "복사 → 추상화"하는 방식으로 진행한다.

> **현재 KI-HLADAS 상태 반영 (2026-03-27 업데이트):**
> - DB: MDB/OleDb → **SQLite (P/Invoke, _SQLiteController 기반)**
> - HLTInspectionManager 삭제됨 → **TestThread가 자동검사 워크플로우 담당**
> - HLTConfig(INI) 삭제됨 → **APP_SETTING DB 테이블 (Frm_ConfigSetting + Frm_ConfigModel에서 관리)**
> - 프레임워크에서는 InspectionRunner로 새로 설계 (TestThread의 시퀀스 로직을 추상화)

---

## 2. 프로젝트 구조

```
HLT.Framework/                          ← 새 솔루션 (별도 폴더)
├── HLT.Framework.sln
├── src/
│   └── HLT.Framework/                  ← 클래스 라이브러리 (.NET Framework 4.7.2, x86)
│       ├── HLT.Framework.csproj
│       │
│       ├── Core/                        ← 핵심 인터페이스
│       │   ├── ICamera.cs
│       │   ├── IAligner.cs
│       │   ├── IAnalyzer.cs
│       │   ├── IJudgmentEngine.cs
│       │   ├── IDataStore.cs
│       │   └── IResultPublisher.cs
│       │
│       ├── ImageProcessing/             ← 영상 처리 (KI-HLADAS에서 복사 + 인터페이스 구현)
│       │   ├── HeadlampAligner.cs
│       │   ├── HeadlampAnalyzer.cs
│       │   └── JudgmentEngine.cs
│       │
│       ├── Camera/                      ← 카메라 드라이버
│       │   └── IDSCamera.cs
│       │
│       ├── Sequence/                    ← 시퀀스 빌더 (신규)
│       │   ├── InspectionSequence.cs
│       │   ├── InspectionStep.cs
│       │   ├── SequenceBuilder.cs
│       │   └── StepContext.cs
│       │
│       ├── Models/                      ← 데이터 모델
│       │   ├── ModelParameter.cs
│       │   ├── StandardData.cs
│       │   ├── CalibrationData.cs
│       │   ├── AnalysisResult.cs
│       │   ├── AlignmentResult.cs
│       │   ├── JudgmentResult.cs
│       │   └── HLTInspectionResult.cs
│       │
│       ├── Data/                        ← 데이터 저장 (SQLite 기본)
│       │   └── HLTDatabase.cs
│       │
│       ├── Communication/               ← 서버 통신
│       │   └── HLTDataClient.cs
│       │
│       ├── Helpers/                     ← 유틸리티
│       │   ├── BitmapMatConverter.cs
│       │   ├── DisplayUnitConverter.cs
│       │   └── HLTDataManager.cs
│       │
│       └── Controller/                  ← 통합 컨트롤러
│           ├── HLTController.cs
│           └── InspectionRunner.cs
│
└── samples/
    └── SampleInspection/               ← 사용 예제 콘솔앱
        └── Program.cs
```

---

## 3. 핵심 인터페이스

### 3.1 ICamera — 카메라 추상화

```csharp
namespace HLT.Framework.Core
{
    public interface ICamera : IDisposable
    {
        bool Open(int cameraIndex);
        void Close();
        bool IsConnected { get; }
        bool StartAcquisition();
        bool StopAcquisition();

        // 카메라 파라미터
        int Gain { get; set; }
        int BlackLevel { get; set; }
        double Exposure { get; set; }
        int Gamma { get; set; }

        // 프레임 콜백 (rawData, width, height, isColor)
        event Action<byte[], int, int, bool> OnFrameReceived;
    }
}
```

**효과**: IDS가 아닌 다른 카메라(Basler, FLIR 등)로 교체할 때 이 인터페이스만 구현하면 된다.

### 3.2 IAligner — 정대 추상화

```csharp
namespace HLT.Framework.Core
{
    public interface IAligner
    {
        void SetImage(Bitmap image);
        AlignmentResult Align();
        void Reset();
    }
}
```

### 3.3 IAnalyzer —  측정 추상화

```csharp
namespace HLT.Framework.Core
{
    public interface IAnalyzer
    {
        void SetImage(Bitmap image);
        void SetModelParameter(ModelParameter param);
        AnalysisResult AnalyzeLowBeam(LampPosition position, CutoffAlgorithm? algorithm = null);
        AnalysisResult AnalyzeHighBeam(LampPosition position);
        void Reset();
    }
}
```

### 3.4 IJudgmentEngine — 판정 추상화

```csharp
namespace HLT.Framework.Core
{
    public interface IJudgmentEngine
    {
        void SetCalibration(CalibrationData calibration);
        void SetStandard(StandardData standard);
        JudgmentResult Judge(AnalysisResult analysis, BeamType beamType, LampPosition position);
    }
}
```

### 3.5 IDataStore — 데이터 저장 추상화

```csharp
namespace HLT.Framework.Core
{
    public interface IDataStore
    {
        void SaveResult(HLTInspectionResult result, BeamType beamType);
        HLTInspectionResult LoadResult(string jsno, BeamType beamType);
        List<string> GetModelList();
        ModelParameter LoadModelParameter(string modelName);
        StandardData LoadStandardData(string modelName);
        void SaveModelParameter(ModelParameter param);
        void SaveStandardData(StandardData std);
    }
}
```

**효과**: 기본 구현은 SQLite(P/Invoke). SQL Server 등 다른 DB로 교체 시 이 인터페이스만 구현하면 된다.

### 3.6 IResultPublisher — 결과 전송 추상화

```csharp
namespace HLT.Framework.Core
{
    public interface IResultPublisher
    {
        bool Connect(string ip, int port);
        void Disconnect();
        bool SendResult(HLTInspectionResult result, BeamType beamType);
    }
}
```

---

## 4. 시퀀스 빌더 (핵심 신규 기능)

### 4.1 개념

각 사업장의 검사 흐름을 C# 코드로 정의한다.

```
┌────────────────────────────────────────────┐
│  SequenceBuilder                           │
│                                            │
│  .AddStep("정대", StepType.Align)          │
│  .AddStep("하향등 측정", StepType.Measure,  │
│           beam: BeamType.LowBeam)          │
│  .AddStep("상향등 측정", StepType.Measure,  │
│           beam: BeamType.HighBeam)          │
│  .SetSideOrder(Side.Left, Side.Right)      │
│  .Build()                                  │
│                                            │
│  → InspectionSequence 객체 생성             │
└────────────────────────────────────────────┘
```

### 4.2 StepType 열거형

```csharp
namespace HLT.Framework.Sequence
{
    public enum StepType
    {
        Align,          // 정대
        Measure,        // 측정 (분석 + 판정)
        Move,           // PLC 이동
        Wait,           // 대기 (타임아웃 포함)
        Custom          // 사용자 정의 동작
    }
}
```

### 4.3 InspectionStep 클래스

```csharp
namespace HLT.Framework.Sequence
{
    public class InspectionStep
    {
        public string Name { get; set; }
        public StepType Type { get; set; }
        public BeamType? Beam { get; set; }
        public LampPosition? Lamp { get; set; }

        // 조건부 실행
        public Func<StepContext, bool> Condition { get; set; }

        // 커스텀 액션 (StepType.Custom일 때)
        public Action<StepContext> CustomAction { get; set; }

        // 타임아웃 (초)
        public int TimeoutSeconds { get; set; } = 60;

        // 다음 단계 진행 조건
        public Func<StepContext, bool> PassCondition { get; set; }
    }
}
```

### 4.4 StepContext — 단계 실행 컨텍스트

```csharp
namespace HLT.Framework.Sequence
{
    public class StepContext
    {
        // 현재 상태
        public int CurrentStepIndex { get; set; }
        public LampPosition CurrentLamp { get; set; }
        public BeamType CurrentBeam { get; set; }
        public int CurrentSideIndex { get; set; }    // 0=첫번째 측, 1=두번째 측

        // 최근 결과
        public AlignmentResult LastAlignment { get; set; }
        public AnalysisResult LastAnalysis { get; set; }
        public JudgmentResult LastJudgment { get; set; }

        // 누적 결과
        public HLTInspectionResult ResultHigh { get; set; }
        public HLTInspectionResult ResultLow { get; set; }

        // 차량 정보
        public string JSNO { get; set; }
        public string VIN { get; set; }
        public string ModelName { get; set; }

        // 설정
        public ModelParameter ModelParameter { get; set; }
        public StandardData Standard { get; set; }
        public CalibrationData Calibration { get; set; }

        // 사용자 정의 데이터
        public Dictionary<string, object> UserData { get; set; }
    }
}
```

### 4.5 SequenceBuilder — 빌더 패턴

```csharp
namespace HLT.Framework.Sequence
{
    public class SequenceBuilder
    {
        private List<InspectionStep> _steps = new List<InspectionStep>();
        private LampPosition[] _sideOrder = { LampPosition.Left, LampPosition.Right };
        private string _name = "HLT Inspection";

        public SequenceBuilder SetName(string name)
        {
            _name = name;
            return this;
        }

        // 측 순서 설정 (좌→우 또는 우→좌)
        public SequenceBuilder SetSideOrder(params LampPosition[] order)
        {
            _sideOrder = order;
            return this;
        }

        // 기본 단계 추가
        public SequenceBuilder AddAlign(string name = "정대", int timeoutSec = 60)
        {
            _steps.Add(new InspectionStep
            {
                Name = name,
                Type = StepType.Align,
                TimeoutSeconds = timeoutSec,
                PassCondition = ctx => ctx.LastAlignment != null && ctx.LastAlignment.IsValid
            });
            return this;
        }

        public SequenceBuilder AddMeasure(string name, BeamType beam, int timeoutSec = 60)
        {
            _steps.Add(new InspectionStep
            {
                Name = name,
                Type = StepType.Measure,
                Beam = beam,
                TimeoutSeconds = timeoutSec
            });
            return this;
        }

        // 조건부 단계 추가
        public SequenceBuilder AddMeasureIf(string name, BeamType beam,
            Func<StepContext, bool> condition)
        {
            _steps.Add(new InspectionStep
            {
                Name = name,
                Type = StepType.Measure,
                Beam = beam,
                Condition = condition
            });
            return this;
        }

        // 커스텀 단계 (PLC 통신, 특수 로직 등)
        public SequenceBuilder AddCustom(string name, Action<StepContext> action)
        {
            _steps.Add(new InspectionStep
            {
                Name = name,
                Type = StepType.Custom,
                CustomAction = action
            });
            return this;
        }

        // 빌드
        public InspectionSequence Build()
        {
            return new InspectionSequence(_name, _steps, _sideOrder);
        }
    }
}
```

### 4.6 InspectionSequence — 실행 엔진

```csharp
namespace HLT.Framework.Sequence
{
    public class InspectionSequence
    {
        public string Name { get; }
        public IReadOnlyList<InspectionStep> Steps { get; }
        public LampPosition[] SideOrder { get; }

        // 전체 실행 항목 (Steps × Sides 조합)
        public IReadOnlyList<ExecutionItem> ExecutionPlan { get; }

        public InspectionSequence(string name, List<InspectionStep> steps,
            LampPosition[] sideOrder)
        {
            Name = name;
            Steps = steps.AsReadOnly();
            SideOrder = sideOrder;
            ExecutionPlan = BuildExecutionPlan(steps, sideOrder);
        }

        private List<ExecutionItem> BuildExecutionPlan(
            List<InspectionStep> steps, LampPosition[] sides)
        {
            // 각 측(Side)마다 Steps를 반복
            // 예: sides=[Left,Right], steps=[Align,LowMeasure,HighMeasure]
            // → Left-Align, Left-LowMeasure, Left-HighMeasure,
            //   Right-Align, Right-LowMeasure, Right-HighMeasure
            var plan = new List<ExecutionItem>();
            for (int s = 0; s < sides.Length; s++)
            {
                for (int i = 0; i < steps.Count; i++)
                {
                    plan.Add(new ExecutionItem
                    {
                        Step = steps[i],
                        Lamp = sides[s],
                        SideIndex = s,
                        DisplayName = string.Format("{0} ({1})",
                            steps[i].Name,
                            sides[s] == LampPosition.Left ? "좌" : "우")
                    });
                }
            }
            return plan.AsReadOnly();
        }
    }

    public class ExecutionItem
    {
        public InspectionStep Step { get; set; }
        public LampPosition Lamp { get; set; }
        public int SideIndex { get; set; }
        public string DisplayName { get; set; }
    }
}
```

---

## 5. 사업장별 사용 예시

### 5.1 A사업장: 표준 4항목 검사 (현재 KI-HLADAS와 동일)

> **참고**: KI-HLADAS에서는 TestThread(자동검사)와 Frm_HLTView(수동검사)가
> 각각 BuildSequence()로 시퀀스를 빌드. 설정은 APP_SETTING DB 테이블에서 읽음.
> 프레임워크에서는 이 시퀀스 빌드를 SequenceBuilder로 추상화.

```
시퀀스: 정대 → 하향등 → 상향등  (좌측 먼저, 그 다음 우측)
총 6단계: 좌정대 → 좌하향 → 좌상향 → 우정대 → 우하향 → 우상향
```

```csharp
using HLT.Framework;
using HLT.Framework.Core;
using HLT.Framework.Sequence;
using HLT.Framework.Models;

// 1. 시퀀스 정의
var sequence = new SequenceBuilder()
    .SetName("A사업장 - 4항목 전체 검사")
    .SetSideOrder(LampPosition.Left, LampPosition.Right)
    .AddAlign("정대")
    .AddMeasure("하향등 측정", BeamType.LowBeam)
    .AddMeasure("상향등 측정", BeamType.HighBeam)
    .Build();

// 2. 컨트롤러 생성 (DLL 제공 기본 구현체 사용)
var database = new HLTDatabase("Data/hlt.db");  // SQLite
var controller = new HLTController();
controller.Initialize(database);

// 3. 검사 러너에 시퀀스 주입
var runner = new InspectionRunner(controller, database);
runner.SetSequence(sequence);

// 4. 이벤트 연결
runner.OnStepChanged += (item, ctx) =>
{
    Console.WriteLine("[{0}/{1}] {2}",
        ctx.CurrentStepIndex + 1,
        sequence.ExecutionPlan.Count,
        item.DisplayName);
};

runner.OnInspectionComplete += (high, low) =>
{
    Console.WriteLine("검사 완료: HIGH={0}, LOW={1}",
        high.TOTALPAN, low.TOTALPAN);
};

// 5. 검사 시작
runner.StartInspection("JS001", "VIN123", "모델A");
```

**실행 결과:**
```
[1/6] 정대 (좌)
[2/6] 하향등 측정 (좌)
[3/6] 상향등 측정 (좌)
[4/6] 정대 (우)
[5/6] 하향등 측정 (우)
[6/6] 상향등 측정 (우)
검사 완료: HIGH=합격, LOW=합격
```

---

### 5.2 B사업장: 상향등만 검사

```csharp
var sequence = new SequenceBuilder()
    .SetName("B사업장 - 상향등만")
    .SetSideOrder(LampPosition.Left, LampPosition.Right)
    .AddAlign("정대")
    .AddMeasure("상향등 측정", BeamType.HighBeam)
    .Build();

// → 실행: 좌정대 → 좌상향 → 우정대 → 우상향 (총 4단계)
```

---

### 5.3 C사업장: 우측부터 + 조건부 하향등

```csharp
var sequence = new SequenceBuilder()
    .SetName("C사업장 - 우측 우선, 조건부 하향등")
    .SetSideOrder(LampPosition.Right, LampPosition.Left)  // 우측 먼저
    .AddAlign("정대", timeoutSec: 30)
    .AddMeasure("상향등 측정", BeamType.HighBeam)
    .AddMeasureIf("하향등 측정", BeamType.LowBeam,
        condition: ctx => ctx.ModelParameter.CutoffAlgorithmType != CutoffAlgorithm.None)
    .Build();

// → 모델에 따라 하향등 측정을 건너뛸 수 있음
```

---

### 5.4 D사업장: PLC 이동 포함 + 커스텀 로직

```csharp
var sequence = new SequenceBuilder()
    .SetName("D사업장 - PLC 연동")
    .SetSideOrder(LampPosition.Left, LampPosition.Right)
    .AddCustom("차량 진입 대기", ctx =>
    {
        // PLC에 이동 명령 전송
        MyPlcDriver.SendCommand("MOVE_TO_ALIGN");
        MyPlcDriver.WaitForComplete(timeout: 30);
    })
    .AddAlign("정대")
    .AddCustom("측정 위치 이동", ctx =>
    {
        MyPlcDriver.SendCommand("MOVE_TO_MEASURE");
        MyPlcDriver.WaitForComplete(timeout: 15);
    })
    .AddMeasure("하향등", BeamType.LowBeam)
    .AddMeasure("상향등", BeamType.HighBeam)
    .Build();
```

---

## 6. 기본 구현체 vs 교체 가능한 부분

| 구분 | DLL 기본 제공 | 교체 가능 (인터페이스) |
|------|:---:|:---:|
| HeadlampAligner | ✅ | ✅ IAligner |
| HeadlampAnalyzer | ✅ | ✅ IAnalyzer |
| JudgmentEngine | ✅ | ✅ IJudgmentEngine |
| IDSCamera | ✅ | ✅ ICamera |
| HLTDatabase (SQLite) | ✅ | ✅ IDataStore |
| HLTDataClient (TCP) | ✅ | ✅ IResultPublisher |
| 시퀀스 빌더 | ✅ 신규 | - |
| 모델/결과 클래스 | ✅ | - |
| BitmapMatConverter | ✅ | - |
| DisplayUnitConverter | ✅ | - |

**교체 예시 — Basler 카메라 사용:**
```csharp
// ICamera 인터페이스만 구현
public class BaslerCamera : ICamera
{
    public bool Open(int cameraIndex) { /* Pylon SDK */ }
    public bool StartAcquisition() { /* Pylon grab */ }
    // ...
}

// 컨트롤러에 주입
var controller = new HLTController();
controller.SetAlignmentCamera(new BaslerCamera());
controller.SetMeasurementCamera(new BaslerCamera());
```

**교체 예시 — SQL Server DB 사용:**
```csharp
public class SqlServerDataStore : IDataStore
{
    public void SaveResult(HLTInspectionResult result, BeamType beamType)
    {
        // SQL Server 저장 로직
    }
    // ...
}

var runner = new InspectionRunner(controller, new SqlServerDataStore());
```

---

## 7. DLL 외부 의존성

```
HLT.Framework.dll 의존성
├── .NET Framework 4.7.2
├── OpenCvSharp (NuGet)          ← 영상 처리 (Aligner, Analyzer)
├── System.Drawing               ← Bitmap 처리
├── sqlite3.dll (P/Invoke)       ← SQLite 기본 구현체
└── uEye SDK (ueye_api.dll)      ← IDS 카메라 기본 구현체 (선택)
```

> **참고**: uEye SDK는 IDS 카메라를 안 쓰는 사업장에서는 불필요.
> IDSCamera를 별도 DLL(HLT.Framework.Camera.IDS.dll)로 분리하는 것도 고려 가능.

---

## 8. 네임스페이스 구조

```
HLT.Framework
├── HLT.Framework.Core              ← 인터페이스 (ICamera, IAligner, ...)
├── HLT.Framework.Models            ← 데이터 모델
├── HLT.Framework.Sequence          ← 시퀀스 빌더/실행
├── HLT.Framework.ImageProcessing   ← 기본 구현체 (Aligner, Analyzer, Judgment)
├── HLT.Framework.Camera            ← 카메라 구현체
├── HLT.Framework.Data              ← DB 구현체 (SQLite 기본)
├── HLT.Framework.Communication     ← 서버 통신 구현체
└── HLT.Framework.Helpers           ← 유틸리티
```

---

## 9. 새 프로젝트 시작 체크리스트

새 사업장 프로젝트를 만들 때 해야 할 일:

```
 1. WinForms 프로젝트 생성 (.NET Framework 4.7.2, x86)
 2. HLT.Framework.dll + sqlite3.dll 참조/배치
 3. DB 초기화 (모델/기준치 등록)
 4. 시퀀스 정의 (SequenceBuilder)
 5. UI 작성 (카메라 뷰, 결과 화면, 설정 화면 등)
 6. 이벤트 연결 (OnStepChanged, OnAnalysisComplete 등)
 7. [필요시] 커스텀 카메라/DB/통신 구현체 작성
```

**최소 코드량**: 시퀀스 정의 약 10줄 + UI + 이벤트 연결
**핵심 로직(영상분석/판정)은 DLL이 전부 처리**

---

## 10. 작업 일정 예상

| 단계 | 내용 | 예상 시간 |
|------|------|:---------:|
| 1 | 프로젝트 생성 + 인터페이스 정의 | 30분 |
| 2 | KI-HLADAS에서 코어 클래스 복사 + namespace 변경 | 1시간 |
| 3 | 기존 클래스에 인터페이스 구현 적용 | 1시간 |
| 4 | SequenceBuilder + InspectionSequence 신규 구현 | 2시간 |
| 5 | HLTController/InspectionRunner 구현 (DI 적용) | 2시간 |
| 6 | 빌드 확인 + 샘플 프로젝트 | 1시간 |
| **합계** | | **약 7~8시간** |

---

## 11. 향후 확장

다른 검사 공정(ADAS, ABS 등)도 같은 패턴으로 프레임워크를 만들 수 있다.

```
공통 패턴:
├── Core/          인터페이스 (ICamera, ISensor, IAnalyzer, IDataStore)
├── Sequence/      시퀀스 빌더 (StepType은 공정별로 다름)
├── Models/        데이터 모델
└── Controller/    실행 엔진

ADAS.Framework.dll  → ADAS 검사 전용
ABS.Framework.dll   → ABS 검사 전용
HLT.Framework.dll   → 헤드라이트 검사 전용
```

각 프레임워크 DLL은 독립적이므로 한 프로젝트에서 여러 DLL을 동시에 참조해서 복합 검사 시스템도 구성 가능하다.
