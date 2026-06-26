using System;
using HLT.Framework.Core;

namespace HLT.Framework.Helpers
{
    /// <summary>cm ↔ 도분(DMS) 단위 변환 유틸</summary>
    public static class DisplayUnitConverter
    {
        private const double DEGTOCM = 17.4;
        private const double DEGREE_P = 3.4482;

        /// <summary>cm 값을 지정 단위(cm 또는 도분)로 포맷팅</summary>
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

        /// <summary>cm → 도(degree) 변환</summary>
        public static double CmToDegree(double cm)
        {
            return (cm * DEGREE_P) / 60.0;
        }

        /// <summary>도(degree) → cm 변환</summary>
        public static double DegreeToCm(double degree)
        {
            return degree * DEGTOCM;
        }

        /// <summary>도분(X.YY 형식) → cm 변환</summary>
        public static double DegreeMinToCm(double degMin)
        {
            int mok = (int)degMin;
            double namo = degMin - mok;
            double hap = mok + (namo * 100) / 60.0;
            return hap * DEGTOCM;
        }

        /// <summary>소수 도 → 정수 도/분 분리</summary>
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
