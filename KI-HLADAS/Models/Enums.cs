namespace KI_HLADAS
{
    public enum BeamType
    {
        LowBeam = 0,
        HighBeam = 1
    }

    public enum LampSide
    {
        Left = 0,
        Right = 1
    }

    public enum CutoffAlgorithm
    {
        /// Hot Point + 고정 오프셋 방식
        None = 0,

        /// Cutoff Line 엣지 검출 → 교점 계산
        Edge = 1,

        /// 안개등용 - 1st Line에서 Hot Point X좌표의 Y값 계산
        Fog = 2,

        /// 복합 방식 - 자동 오프셋 계산 + Fog 방식
        Combined = 3
    }

    public enum InspectionState
    {
        Idle,
        Aligning,
        AlignmentComplete,
        Measuring,
        MeasurementComplete
    }
}
