using System;

namespace KI_HLADAS.HLT
{
    /// <summary>
    /// 편향 각도 표시 단위 변환
    /// 내부 단위: cm → DisplayType에 따라 도분 또는 cm으로 변환
    /// 1도 = 17.4cm, DEGREE_P = 60 / 17.4 = 3.4482
    /// </summary>
    public enum DisplayUnit
    {
        DegreeMinute = 0,  // 도분 (예: 좌 1°30')
        Centimeter = 1     // cm (예: 좌 30.7cm)
    }

    public static class DisplayUnitConverter
    {
        private const double DEGTOCM = 17.4;
        private const double DEGREE_P = 3.4482;

        /// <summary>
        /// cm 값을 현재 DisplayUnit에 맞게 문자열로 변환
        /// </summary>
        public static string FormatValue(double cmValue, string sign, DisplayUnit unit)
        {
            if (unit == DisplayUnit.Centimeter)
            {
                return string.Format("{0}{1:F1}cm", sign, Math.Abs(cmValue));
            }
            else
            {
                int deg, min;
                double degValue = (Math.Abs(cmValue) * DEGREE_P) / 60.0;
                DegreeToDegMin(degValue, out deg, out min);
                return string.Format("{0}{1}°{2:D2}'", sign, deg, min);
            }
        }

        /// <summary>
        /// cm → 도 변환
        /// </summary>
        public static double CmToDegree(double cm)
        {
            return (cm * DEGREE_P) / 60.0;
        }

        /// <summary>
        /// 도 → cm 변환
        /// </summary>
        public static double DegreeToCm(double degree)
        {
            return degree * DEGTOCM;
        }

        /// <summary>
        /// 도분(DegMin, 예: 1.30 = 1도 30분) → cm 변환
        /// </summary>
        public static double DegreeMinToCm(double degMin)
        {
            int mok = (int)degMin;
            double namo = degMin - mok;
            double hap = mok + (namo * 100) / 60.0;
            return hap * DEGTOCM;
        }

        /// <summary>
        /// 소수점 도(예: 1.5도) → 도/분 분리 (1도 30분)
        /// </summary>
        public static void DegreeToDegMin(double degree, out int deg, out int min)
        {
            deg = (int)degree;
            double namo = degree - deg;
            int m = (int)(namo * 60.0 + 0.5);
            if (m >= 60)
            {
                deg++;
                m = 0;
            }
            min = m;
        }
    }
}
