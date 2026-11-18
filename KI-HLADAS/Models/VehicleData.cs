namespace KI_HLADAS.Models
{
    public class VehicleData
    {
        public int ModelId { get; set; }
        public string LeftWheel { get; set; } = "";
        public string RightWheel { get; set; } = "";
        public string DistHead { get; set; } = "";
        public string Lateral { get; set; } = "";
        public string CountryCode { get; set; } = "";
    }
}
