namespace KI_HLADAS.Models
{
    public class JudgmentSpec
    {
        public int ModelId { get; set; }
        public string BeamType { get; set; } = "";   // "HIGH" or "LOW"
        public string LampSide { get; set; } = "";   // "LEFT" or "RIGHT"
        public int CdHigh { get; set; }
        public int CdLow { get; set; }
        public int HighLimit { get; set; }
        public int LowLimit { get; set; }
        public int LeftLimit { get; set; }
        public int RightLimit { get; set; }
    }
}
