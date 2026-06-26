using HLT.Framework.Core;

namespace HLT.Framework.Models
{
    /// <summary>차종별 분석 파라미터</summary>
    public class ModelParameter
    {
        public string ModelName { get; set; }

        /// <summary>HotPoint 평균 필터 적용 횟수</summary>
        public int HotPointFilterCount { get; set; }
        /// <summary>HotPoint 검출 임계값</summary>
        public int HotPointThreshold { get; set; }
        /// <summary>HotPoint 검출 커널 타입</summary>
        public KernelType HotPointAlgorithm { get; set; }

        /// <summary>CutoffLine 평균 필터 적용 횟수</summary>
        public int CutoffLineFilterCount { get; set; }
        /// <summary>CutoffLine 검출 임계값</summary>
        public int CutoffLineThreshold { get; set; }
        /// <summary>CutoffLine 검출 커널 타입</summary>
        public KernelType CutoffLineAlgorithm { get; set; }
        /// <summary>CutoffLine 검출 알고리즘 종류</summary>
        public CutoffAlgorithm CutoffAlgorithmType { get; set; }

        /// <summary>이전 측정값 사용 여부 (안정화용)</summary>
        public bool UsePreviousValue { get; set; }
        /// <summary>이전 측정값 최대 보관 수</summary>
        public int PreviousValueMaxCount { get; set; }

        /// <summary>좌측 램프 X 오프셋 (픽셀)</summary>
        public int OffsetLeftX { get; set; }
        /// <summary>좌측 램프 Y 오프셋 (픽셀)</summary>
        public int OffsetLeftY { get; set; }
        /// <summary>우측 램프 X 오프셋 (픽셀)</summary>
        public int OffsetRightX { get; set; }
        /// <summary>우측 램프 Y 오프셋 (픽셀)</summary>
        public int OffsetRightY { get; set; }

        /// <summary>카메라 노출 시간 (ms)</summary>
        public double ExposureTime { get; set; }
        /// <summary>좌핸들/우핸들 차량 구분</summary>
        public HandlePosition HandlePosition { get; set; }

        /// <summary>RANSAC 반복 횟수</summary>
        public int RansacTryCount { get; set; }
        /// <summary>RANSAC 허용 오차 (픽셀)</summary>
        public double RansacTolerance { get; set; }

        /// <summary>ROI 영역 X 시작</summary>
        public int RoiX { get; set; }
        /// <summary>ROI 영역 Y 시작</summary>
        public int RoiY { get; set; }
        /// <summary>ROI 영역 너비</summary>
        public int RoiWidth { get; set; }
        /// <summary>ROI 영역 높이</summary>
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

        /// <summary>기본값 파라미터 생성</summary>
        public static ModelParameter CreateDefault()
        {
            return new ModelParameter();
        }

        /// <summary>깊은 복사</summary>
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
