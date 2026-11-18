namespace KI_HLADAS.Models
{
    public class ServoPosition
    {
        public int ModelId { get; set; }
        // HLT
        public int HighHorDist { get; set; }
        public int HighVerDist { get; set; }
        public int HighDepDist { get; set; }
        public int LowHorDist { get; set; }
        public int LowVerDist { get; set; }
        public int LowDepDist { get; set; }
        // ADAS
        public int AebsHorDist { get; set; }
        public int AebsVerDist { get; set; }
        public int AebsNearDist { get; set; }
        public int AebsFarDist { get; set; }
        public int LdwsHorDist { get; set; }
        public int LdwsDepDist { get; set; }
    }
}
