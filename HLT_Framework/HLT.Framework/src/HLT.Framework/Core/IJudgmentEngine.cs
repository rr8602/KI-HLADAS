using HLT.Framework.Models;

namespace HLT.Framework.Core
{
    /// <summary>분석 결과를 기준값과 비교하여 합격/불합격 판정</summary>
    public interface IJudgmentEngine
    {
        /// <summary>캘리브레이션 데이터 설정 (각도/광도 변환용)</summary>
        void SetCalibration(CalibrationData calibration);
        /// <summary>판정 기준값 설정</summary>
        void SetStandard(StandardData standard);
        /// <summary>분석 결과를 판정하여 결과 반환</summary>
        JudgmentResult Judge(AnalysisResult analysis, BeamType beamType, LampPosition position);
    }
}
