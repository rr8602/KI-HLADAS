using System;
using OpenCvSharp;
using HLT.Framework.Core;

namespace HLT.Framework.Models
{
    /// <summary>개별 빔 판정 결과</summary>
    public class JudgmentResult
    {
        /// <summary>종합 판정 (Pass/Fail)</summary>
        public JudgmentStatus Status { get; set; }
        public HeadlampSide Side { get; set; }
        public BeamType BeamType { get; set; }

        /// <summary>최대 밝기 좌표 (픽셀)</summary>
        public OpenCvSharp.Point HotPoint { get; set; }
        /// <summary>최대 밝기 값</summary>
        public int HotPointValue { get; set; }
        /// <summary>커트라인 교차점</summary>
        public Point2f CrossPoint { get; set; }
        /// <summary>교차점 유효 여부</summary>
        public bool HasCrossPoint { get; set; }

        /// <summary>수평 편차 (분 단위)</summary>
        public double HorizontalDeviation { get; set; }
        /// <summary>수직 편차 (분 단위)</summary>
        public double VerticalDeviation { get; set; }
        /// <summary>광도 (cd)</summary>
        public int Candela { get; set; }

        /// <summary>수평 판정</summary>
        public JudgmentStatus HorizontalStatus { get; set; }
        /// <summary>수직 판정</summary>
        public JudgmentStatus VerticalStatus { get; set; }
        /// <summary>광도 판정</summary>
        public JudgmentStatus CandelaStatus { get; set; }

        public string Message { get; set; }
        public DateTime JudgmentTime { get; set; }

        public JudgmentResult()
        {
            Status = JudgmentStatus.NotTested;
            HorizontalStatus = JudgmentStatus.NotTested;
            VerticalStatus = JudgmentStatus.NotTested;
            CandelaStatus = JudgmentStatus.NotTested;
            Message = string.Empty;
            JudgmentTime = DateTime.Now;
        }

        public override string ToString()
        {
            string result;
            switch (Status)
            {
                case JudgmentStatus.Pass: result = "OK"; break;
                case JudgmentStatus.Fail: result = "NG"; break;
                case JudgmentStatus.Warning: result = "WARNING"; break;
                default: result = "NOT TESTED"; break;
            }

            return string.Format("[{0} {1}] {2} - H:{3:F1}' V:{4:F1}' CD:{5}",
                Side, BeamType, result, HorizontalDeviation, VerticalDeviation, Candela);
        }
    }
}
