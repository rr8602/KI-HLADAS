using System.Linq;
using KI_HLADAS.Models;

namespace KI_HLADAS.Services
{
    /// <summary>
    /// 측정값 판정 — 순수 로직, IO 없음
    /// </summary>
    public class MeasurementJudge
    {
        /// <summary>
        /// CD/UD/LR 개별 판정. spec의 리밋 값은 mm 단위(DB 저장값), 내부에서 /10.0 cm 변환.
        /// </summary>
        public (bool cd, bool ud, bool lr) Judge(
            int candela, double cmX, double cmY, JudgmentSpec spec)
        {
            bool cd = candela >= spec.CdLow && candela <= spec.CdHigh;
            bool lr = cmX >= spec.LeftLimit / 10.0 && cmX <= spec.RightLimit / 10.0;
            bool ud = cmY <= spec.HighLimit / 10.0 && cmY >= spec.LowLimit / 10.0;
            return (cd, ud, lr);
        }

        public bool IsAllPass(int candela, double cmX, double cmY, JudgmentSpec spec)
        {
            var (cd, ud, lr) = Judge(candela, cmX, cmY, spec);
            return cd && ud && lr;
        }

        public string ToPan(bool pass) => pass ? "OK" : "NG";

        public string CalcTotalPan(params string[] pans)
        {
            return pans.All(p => p == "OK") ? "OK" : "NG";
        }
    }
}
