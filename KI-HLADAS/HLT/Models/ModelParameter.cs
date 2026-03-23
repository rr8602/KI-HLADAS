using System;

namespace KI_HLADAS.HLT.Models
{
    /// <summary>
    /// Hot Point 알고리즘 타입
    /// </summary>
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

    /// <summary>
    /// 핸들 위치
    /// </summary>
    public enum HandlePosition
    {
        Left = 0,   // 좌핸들
        Right = 1   // 우핸들
    }

    /// <summary>
    /// 측정 램프 위치 (좌/우)
    /// </summary>
    public enum LampPosition
    {
        Left = 0,   // 좌측 램프
        Right = 1   // 우측 램프
    }

    /// <summary>
    /// 하향등 Cutoff 알고리즘 타입
    /// </summary>
    public enum CutoffAlgorithm
    {
        /// <summary>
        /// Hot Point + 고정 오프셋 방식
        /// </summary>
        None = 0,

        /// <summary>
        /// Cutoff Line 엣지 검출 → 교점 계산
        /// </summary>
        Edge = 1,

        /// <summary>
        /// 안개등용 - 1st Line에서 Hot Point X좌표의 Y값 계산
        /// </summary>
        Fog = 2,

        /// <summary>
        /// 복합 방식 - 자동 오프셋 계산 + Fog 방식
        /// </summary>
        Combined = 3
    }

    /// <summary>
    /// 차종별 모델 파라미터
    /// </summary>
    public class ModelParameter
    {
        /// <summary>
        /// 모델명 (차종)
        /// </summary>
        public string ModelName { get; set; }

        // Hot Point 필터링 파라미터
        public int HotPointFilterCount { get; set; }
        public int HotPointThreshold { get; set; }
        public KernelType HotPointAlgorithm { get; set; }

        // Cutoff Line 필터링 파라미터
        public int CutoffLineFilterCount { get; set; }
        public int CutoffLineThreshold { get; set; }
        public KernelType CutoffLineAlgorithm { get; set; }
        public CutoffAlgorithm CutoffAlgorithmType { get; set; }

        public bool UsePreviousValue { get; set; }
        public int PreviousValueMaxCount { get; set; }

        // 오프셋 (좌/우 헤드램프별)
        public int OffsetLeftX { get; set; }
        public int OffsetLeftY { get; set; }
        public int OffsetRightX { get; set; }
        public int OffsetRightY { get; set; }

        public double ExposureTime { get; set; }
        public HandlePosition HandlePosition { get; set; }

        // RANSAC 파라미터
        public int RansacTryCount { get; set; }
        public double RansacTolerance { get; set; }

        // ROI (Region of Interest)
        public int RoiX { get; set; }
        public int RoiY { get; set; }
        public int RoiWidth { get; set; }
        public int RoiHeight { get; set; }

        public ModelParameter()
        {
            ModelName = "DEFAULT";
            HotPointFilterCount = 50;
            HotPointThreshold = 30;
            HotPointAlgorithm = KernelType.AVR5X5;
            CutoffLineFilterCount = 50;
            CutoffLineThreshold = 30;
            CutoffLineAlgorithm = KernelType.AVR5X5;
            CutoffAlgorithmType = CutoffAlgorithm.Edge;
            UsePreviousValue = true;
            PreviousValueMaxCount = 10;
            ExposureTime = 0.5;
            HandlePosition = HandlePosition.Left;
            RansacTryCount = 200;
            RansacTolerance = 3.0;
        }

        /// <summary>
        /// 기본 파라미터 생성
        /// </summary>
        public static ModelParameter CreateDefault()
        {
            return new ModelParameter();
        }

        /// <summary>
        /// 파라미터 복사
        /// </summary>
        public ModelParameter Clone()
        {
            return new ModelParameter
            {
                ModelName = this.ModelName,
                HotPointFilterCount = this.HotPointFilterCount,
                HotPointThreshold = this.HotPointThreshold,
                HotPointAlgorithm = this.HotPointAlgorithm,
                CutoffLineFilterCount = this.CutoffLineFilterCount,
                CutoffLineThreshold = this.CutoffLineThreshold,
                CutoffLineAlgorithm = this.CutoffLineAlgorithm,
                CutoffAlgorithmType = this.CutoffAlgorithmType,
                UsePreviousValue = this.UsePreviousValue,
                PreviousValueMaxCount = this.PreviousValueMaxCount,
                OffsetLeftX = this.OffsetLeftX,
                OffsetLeftY = this.OffsetLeftY,
                OffsetRightX = this.OffsetRightX,
                OffsetRightY = this.OffsetRightY,
                ExposureTime = this.ExposureTime,
                HandlePosition = this.HandlePosition,
                RansacTryCount = this.RansacTryCount,
                RansacTolerance = this.RansacTolerance,
                RoiX = this.RoiX,
                RoiY = this.RoiY,
                RoiWidth = this.RoiWidth,
                RoiHeight = this.RoiHeight
            };
        }
    }
}
