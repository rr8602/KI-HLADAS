namespace KI_HLADAS.Models
{
    public class HltResult
    {
        public string TestNo { get; set; } = "";
        public string Vin { get; set; } = "";
        public string Model { get; set; } = "";
        public string StartDateTime { get; set; } = "";
        public string FinishDateTime { get; set; } = "";
        // High beam - before aiming
        public string HighLCdBefore { get; set; } = "";
        public string HighLUdBefore { get; set; } = "";
        public string HighLLrBefore { get; set; } = "";
        public string HighRCdBefore { get; set; } = "";
        public string HighRUdBefore { get; set; } = "";
        public string HighRLrBefore { get; set; } = "";
        // High beam - after aiming + judgment
        public string HighLCd { get; set; } = "";
        public string HighLUd { get; set; } = "";
        public string HighLLr { get; set; } = "";
        public string HighRCd { get; set; } = "";
        public string HighRUd { get; set; } = "";
        public string HighRLr { get; set; } = "";
        public string HighLCdPan { get; set; } = "";
        public string HighLUdPan { get; set; } = "";
        public string HighLLrPan { get; set; } = "";
        public string HighRCdPan { get; set; } = "";
        public string HighRUdPan { get; set; } = "";
        public string HighRLrPan { get; set; } = "";
        // Low beam - before aiming
        public string LowLCdBefore { get; set; } = "";
        public string LowLUdBefore { get; set; } = "";
        public string LowLLrBefore { get; set; } = "";
        public string LowRCdBefore { get; set; } = "";
        public string LowRUdBefore { get; set; } = "";
        public string LowRLrBefore { get; set; } = "";
        // Low beam - after aiming + judgment
        public string LowLCd { get; set; } = "";
        public string LowLUd { get; set; } = "";
        public string LowLLr { get; set; } = "";
        public string LowRCd { get; set; } = "";
        public string LowRUd { get; set; } = "";
        public string LowRLr { get; set; } = "";
        public string LowLCdPan { get; set; } = "";
        public string LowLUdPan { get; set; } = "";
        public string LowLLrPan { get; set; } = "";
        public string LowRCdPan { get; set; } = "";
        public string LowRUdPan { get; set; } = "";
        public string LowRLrPan { get; set; } = "";
        // Summary
        public string HighTotalPan { get; set; } = "";
        public string LowTotalPan { get; set; } = "";
        public string TotalPan { get; set; } = "";
        public string HeightL { get; set; } = "";
        public string HeightR { get; set; } = "";
        public string Send { get; set; } = "";
        public string TestDate { get; set; } = "";

        /// <summary>에이밍 전 측정값 저장</summary>
        public void SetBeforeAiming(HLTTestStep step, string cd, string ud, string lr)
        {
            switch (step)
            {
                case HLTTestStep.HighLeft:  HighLCdBefore = cd; HighLUdBefore = ud; HighLLrBefore = lr; break;
                case HLTTestStep.HighRight: HighRCdBefore = cd; HighRUdBefore = ud; HighRLrBefore = lr; break;
                case HLTTestStep.LowLeft:   LowLCdBefore = cd;  LowLUdBefore = ud;  LowLLrBefore = lr; break;
                case HLTTestStep.LowRight:  LowRCdBefore = cd;  LowRUdBefore = ud;  LowRLrBefore = lr; break;
            }
        }

        /// <summary>에이밍 후 측정값 + 판정 저장. High/Low 측정 여부 반환.</summary>
        public bool SetMeasurement(HLTTestStep step,
            string cd, string ud, string lr,
            string cdPan, string udPan, string lrPan)
        {
            bool isHigh = false;
            switch (step)
            {
                case HLTTestStep.HighLeft:
                    HighLCd = cd; HighLUd = ud; HighLLr = lr;
                    HighLCdPan = cdPan; HighLUdPan = udPan; HighLLrPan = lrPan;
                    isHigh = true; break;
                case HLTTestStep.HighRight:
                    HighRCd = cd; HighRUd = ud; HighRLr = lr;
                    HighRCdPan = cdPan; HighRUdPan = udPan; HighRLrPan = lrPan;
                    isHigh = true; break;
                case HLTTestStep.LowLeft:
                    LowLCd = cd; LowLUd = ud; LowLLr = lr;
                    LowLCdPan = cdPan; LowLUdPan = udPan; LowLLrPan = lrPan;
                    break;
                case HLTTestStep.LowRight:
                    LowRCd = cd; LowRUd = ud; LowRLr = lr;
                    LowRCdPan = cdPan; LowRUdPan = udPan; LowRLrPan = lrPan;
                    break;
            }
            return isHigh;
        }

        /// <summary>빔별 PAN 6개 항목이 모두 OK이면 OK, 하나라도 NG면 NG</summary>
        public void CalcHighTotalPan()
        {
            HighTotalPan = AllOk(HighLCdPan, HighLUdPan, HighLLrPan,
                                  HighRCdPan, HighRUdPan, HighRLrPan)
                ? "OK" : "NG";
        }

        public void CalcLowTotalPan()
        {
            LowTotalPan = AllOk(LowLCdPan, LowLUdPan, LowLLrPan,
                                 LowRCdPan, LowRUdPan, LowRLrPan)
                ? "OK" : "NG";
        }

        public void CalcTotalPan()
        {
            CalcHighTotalPan();
            CalcLowTotalPan();
            TotalPan = (HighTotalPan == "OK" && LowTotalPan == "OK") ? "OK" : "NG";
        }

        private static bool AllOk(params string[] pans)
        {
            foreach (var p in pans)
                if (p != "OK") return false;
            return true;
        }
    }
}
