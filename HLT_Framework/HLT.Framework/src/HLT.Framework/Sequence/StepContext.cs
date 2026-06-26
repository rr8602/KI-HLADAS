using System.Collections.Generic;
using HLT.Framework.Core;
using HLT.Framework.Models;

namespace HLT.Framework.Sequence
{
    /// <summary>시퀀스 실행 중 단계 간 공유되는 컨텍스트 (차량 정보, 분석 결과 등)</summary>
    public class StepContext
    {
        public int CurrentStepIndex { get; set; }
        public LampPosition CurrentLamp { get; set; }
        public BeamType CurrentBeam { get; set; }
        public int CurrentSideIndex { get; set; }

        public AlignmentResult LastAlignment { get; set; }
        public AnalysisResult LastAnalysis { get; set; }
        public JudgmentResult LastJudgment { get; set; }

        public HLTInspectionResult ResultHigh { get; set; }
        public HLTInspectionResult ResultLow { get; set; }

        public string JSNO { get; set; }
        public string VIN { get; set; }
        public string ModelName { get; set; }

        public ModelParameter ModelParameter { get; set; }
        public StandardData Standard { get; set; }
        public CalibrationData Calibration { get; set; }

        public Dictionary<string, object> UserData { get; set; } = new Dictionary<string, object>();
    }
}
