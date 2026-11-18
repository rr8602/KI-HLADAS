namespace KI_HLADAS.Models
{
    public class AlgorithmParam
    {
        public int ModelId { get; set; }
        public int CutoffType { get; set; } = 1;
        // Exposure
        public double Exposure { get; set; } = 0.5;
        public double HighExposure { get; set; }
        public double AlignExposureHigh { get; set; }
        public double AlignExposureLow { get; set; }
        // Offset (beam x side)
        public int OffsetHighLX { get; set; }
        public int OffsetHighRX { get; set; }
        public int OffsetHighLY { get; set; }
        public int OffsetHighRY { get; set; }
        public int OffsetLowLX { get; set; }
        public int OffsetLowRX { get; set; }
        public int OffsetLowLY { get; set; }
        public int OffsetLowRY { get; set; }
        // Align margin
        public int AlignMarginHighX { get; set; }
        public int AlignMarginHighY { get; set; }
        public int AlignMarginLowX { get; set; }
        public int AlignMarginLowY { get; set; }
        public int AlignMode { get; set; }
        // Lock filter (per beam)
        public int HighLockConfirmFrames { get; set; } = 5;
        public int HighLockThreshold { get; set; } = 30;
        public int LowLockConfirmFrames { get; set; } = 5;
        public int LowLockThreshold { get; set; } = 30;
        public int HpMargin { get; set; }
        // Hot Point / Cutoff Line 필터 (HeadlampAnalyzer)
        public int HpFilterCnt { get; set; }
        public int HpThreshold { get; set; }
        public int ClFilterCnt { get; set; }
        public int ClThreshold { get; set; }
    }
}
