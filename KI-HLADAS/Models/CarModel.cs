namespace KI_HLADAS.Models
{
    public class CarModel
    {
        public int ModelId { get; set; }
        public string ModelName { get; set; } = "";
        public int HandlePos { get; set; }
        public int AlignMethod { get; set; }
        public int MeasureType { get; set; } = 2;
        public string TestSequence { get; set; } = "";
        public string CreateDate { get; set; } = "";
    }
}
