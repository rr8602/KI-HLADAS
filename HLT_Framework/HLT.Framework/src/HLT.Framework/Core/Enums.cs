namespace HLT.Framework.Core
{
    /// <summary>상향등/하향등 구분</summary>
    public enum BeamType
    {
        LowBeam = 0,
        HighBeam = 1
    }

    /// <summary>좌/우 램프 위치</summary>
    public enum LampPosition
    {
        Left = 0,
        Right = 1
    }

    /// <summary>좌/우 헤드램프 방향</summary>
    public enum HeadlampSide
    {
        Left = 0,
        Right = 1
    }

    /// <summary>좌핸들/우핸들 차량 구분</summary>
    public enum HandlePosition
    {
        Left = 0,
        Right = 1
    }

    /// <summary>검사 순서 — 상향등/하향등 우선</summary>
    public enum BeamPriority
    {
        HighFirst = 0,
        LowFirst = 1
    }

    /// <summary>검사 순서 — 좌/우 우선</summary>
    public enum SidePriority
    {
        LeftFirst = 0,
        RightFirst = 1
    }

    /// <summary>커트라인 검출 알고리즘</summary>
    public enum CutoffAlgorithm
    {
        None = 0,
        /// <summary>에지 기반 검출</summary>
        Edge = 1,
        /// <summary>안개등 방식 검출</summary>
        Fog = 2,
        /// <summary>Edge + Fog 결합</summary>
        Combined = 3
    }

    /// <summary>검사 대상 빔 종류</summary>
    public enum MeasureType
    {
        OnlyHigh = 0,
        OnlyLow = 1,
        HighAndLow = 2
    }

    /// <summary>정렬 방향</summary>
    public enum AlignMethod
    {
        /// <summary>수평 정렬만</summary>
        Hori = 0,
        /// <summary>수직 정렬만</summary>
        Veti = 1,
        /// <summary>수평+수직 모두</summary>
        All = 2
    }

    /// <summary>이미지 필터 커널 타입</summary>
    public enum KernelType
    {
        AVR3X3 = 0,
        AVR5X5,
        AVR7X7,
        AVR9X9,
        GAU3X3,
        GAU5X5,
        NONE
    }

    /// <summary>판정 상태</summary>
    public enum JudgmentStatus
    {
        NotTested = 0,
        Pass = 1,
        Fail = 2,
        Warning = 3
    }

    /// <summary>검사 진행 상태</summary>
    public enum InspectionState
    {
        Idle,
        Aligning,
        AlignmentComplete,
        Measuring,
        MeasurementComplete
    }

    /// <summary>결과 표시 단위</summary>
    public enum DisplayUnit
    {
        /// <summary>도/분 단위</summary>
        DegreeMinute = 0,
        /// <summary>cm 단위</summary>
        Centimeter = 1
    }

    /// <summary>검사 단계 (N00~N04)</summary>
    public enum InspectionPhase
    {
        N00 = 0,
        N01 = 1,
        N02 = 2,
        N03 = 3,
        N04 = 4
    }

    /// <summary>화면 상태</summary>
    public enum ViewState
    {
        Main,
        Align,
        Measure,
        Result
    }
}
