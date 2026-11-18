using System.Collections.Generic;

namespace KI_HLADAS.Models
{
    /// <summary>
    /// 차량 모델 Aggregate — 5개 테이블(CarModel, Servo, Judgment, Algorithm, Vehicle)을 하나로 묶음
    /// ST_MODEL 대체용
    /// </summary>
    public class ModelData
    {
        public CarModel Meta { get; set; } = new CarModel();
        public ServoPosition Servo { get; set; } = new ServoPosition();
        public AlgorithmParam Algorithm { get; set; } = new AlgorithmParam();
        public VehicleData Vehicle { get; set; } = new VehicleData();

        // 판정 기준: [HL, HR, LL, LR] 순서
        private readonly JudgmentSpec[] _judgments = new JudgmentSpec[4]
        {
            new JudgmentSpec { BeamType = "HIGH", LampSide = "LEFT" },
            new JudgmentSpec { BeamType = "HIGH", LampSide = "RIGHT" },
            new JudgmentSpec { BeamType = "LOW", LampSide = "LEFT" },
            new JudgmentSpec { BeamType = "LOW", LampSide = "RIGHT" }
        };

        public bool HasModel => !string.IsNullOrEmpty(Meta.ModelName);

        public JudgmentSpec GetJudgment(bool isHigh, bool isLeft)
        {
            return _judgments[JudgmentIndex(isHigh, isLeft)];
        }

        public void SetJudgment(bool isHigh, bool isLeft, JudgmentSpec spec)
        {
            _judgments[JudgmentIndex(isHigh, isLeft)] = spec;
        }

        public JudgmentSpec[] AllJudgments => _judgments;

        /// <summary>
        /// DB에서 로드한 JudgmentSpec 리스트를 내부 배열에 매핑
        /// </summary>
        public void ApplyJudgments(List<JudgmentSpec> specs)
        {
            foreach (var spec in specs)
            {
                bool isHigh = spec.BeamType == "HIGH";
                bool isLeft = spec.LampSide == "LEFT";
                _judgments[JudgmentIndex(isHigh, isLeft)] = spec;
            }
        }

        private static int JudgmentIndex(bool isHigh, bool isLeft)
        {
            if (isHigh) return isLeft ? 0 : 1;
            return isLeft ? 2 : 3;
        }
    }
}
