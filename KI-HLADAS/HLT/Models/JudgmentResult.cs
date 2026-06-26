using System;
using System.Collections.Generic;
using OpenCvSharp;
using KI_HLADAS.HLT.ImageProcessing;

namespace KI_HLADAS.HLT.Models
{
    /// <summary>
    /// 판정 결과
    /// </summary>
    public enum JudgmentStatus
    {
        NotTested = 0,
        Pass,       // 합격 (OK)
        Fail,       // 불합격 (NG)
        Warning     // 경고 (범위 근접)
    }

    /// <summary>
    /// 헤드램프 위치
    /// </summary>
    public enum HeadlampSide
    {
        Left = 0,
        Right = 1
    }

    /// <summary>
    /// 판정 결과 상세
    /// </summary>
    public class JudgmentResult
    {
        public JudgmentStatus Status { get; set; }
        public HeadlampSide Side { get; set; }
        public BeamType BeamType { get; set; }

        #region 측정값 (픽셀)

        public OpenCvSharp.Point HotPoint { get; set; }
        public int HotPointValue { get; set; }
        public Point2f CrossPoint { get; set; }
        public bool HasCrossPoint { get; set; }

        #endregion

        #region 측정값 (각도, 분 단위)

        public double HorizontalDeviation { get; set; }
        public double VerticalDeviation { get; set; }
        public int Candela { get; set; }

        #endregion

        #region 개별 항목 판정

        public JudgmentStatus HorizontalStatus { get; set; }
        public JudgmentStatus VerticalStatus { get; set; }
        public JudgmentStatus CandelaStatus { get; set; }

        #endregion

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
                case JudgmentStatus.Pass:
                    result = "OK";
                    break;
                case JudgmentStatus.Fail:
                    result = "NG";
                    break;
                case JudgmentStatus.Warning:
                    result = "WARNING";
                    break;
                default:
                    result = "NOT TESTED";
                    break;
            }

            return string.Format("[{0} {1}] {2} - H:{3:F1}' V:{4:F1}' CD:{5}",
                Side, BeamType, result, HorizontalDeviation, VerticalDeviation, Candela);
        }
    }

    /// <summary>
    /// 판정 로직
    /// </summary>
    public class JudgmentEngine
    {
        private readonly CalibrationData _calibration;
        private readonly StandardData _standard;

        public int OffsetX { get; set; }
        public int OffsetY { get; set; }

        public JudgmentEngine(CalibrationData calibration, StandardData standard)
        {
            _calibration = calibration;
            _standard = standard;
        }

        /// <summary>
        /// High Beam 판정
        /// </summary>
        public JudgmentResult JudgeHighBeam(AnalysisResult analysis, HeadlampSide side)
        {
            var result = new JudgmentResult();
            result.Side = side;
            result.BeamType = BeamType.HighBeam;
            result.HotPoint = analysis.HotPoint;
            result.HotPointValue = analysis.HotPointValue;

            // 픽셀을 각도로 변환 (오프셋 적용)
            double angleX, angleY;
            _calibration.PixelToAngleHigh(analysis.HotPoint.X - OffsetX, analysis.HotPoint.Y - OffsetY, out angleX, out angleY);
            result.HorizontalDeviation = angleX * 60; // 도 → 분
            result.VerticalDeviation = angleY * 60;

            // 판정 기준 선택 (좌/우)
            int limitUp, limitDown, limitLeft, limitRight;
            if (side == HeadlampSide.Left)
            {
                limitUp = _standard.HighLeftUp;
                limitDown = _standard.HighLeftDown;
                limitLeft = _standard.HighLeftLeft;
                limitRight = _standard.HighLeftRight;
            }
            else
            {
                limitUp = _standard.HighRightUp;
                limitDown = _standard.HighRightDown;
                limitLeft = _standard.HighRightLeft;
                limitRight = _standard.HighRightRight;
            }

            // 수평 판정
            if (result.HorizontalDeviation >= -limitLeft && result.HorizontalDeviation <= limitRight)
            {
                result.HorizontalStatus = JudgmentStatus.Pass;
            }
            else
            {
                result.HorizontalStatus = JudgmentStatus.Fail;
            }

            // 수직 판정
            if (result.VerticalDeviation >= -limitUp && result.VerticalDeviation <= limitDown)
            {
                result.VerticalStatus = JudgmentStatus.Pass;
            }
            else
            {
                result.VerticalStatus = JudgmentStatus.Fail;
            }

            // 광도 측정 및 판정
            result.Candela = _calibration.PixelToCandelaHigh(analysis.HotPointValue);

            int candelaLimit = _standard.HighCD4DS;
            if (result.Candela >= candelaLimit)
            {
                result.CandelaStatus = JudgmentStatus.Pass;
            }
            else
            {
                result.CandelaStatus = JudgmentStatus.Fail;
            }

            // 전체 판정
            if (result.HorizontalStatus == JudgmentStatus.Pass &&
                result.VerticalStatus == JudgmentStatus.Pass &&
                result.CandelaStatus == JudgmentStatus.Pass)
            {
                result.Status = JudgmentStatus.Pass;
                result.Message = "합격";
            }
            else
            {
                result.Status = JudgmentStatus.Fail;
                result.Message = "불합격 - ";
                if (result.HorizontalStatus == JudgmentStatus.Fail)
                    result.Message += "수평 범위 초과 ";
                if (result.VerticalStatus == JudgmentStatus.Fail)
                    result.Message += "수직 범위 초과 ";
                if (result.CandelaStatus == JudgmentStatus.Fail)
                    result.Message += "광도 미달 ";
            }

            return result;
        }

        /// <summary>
        /// Low Beam 판정
        /// </summary>
        public JudgmentResult JudgeLowBeam(AnalysisResult analysis, HeadlampSide side)
        {
            var result = new JudgmentResult();
            result.Side = side;
            result.BeamType = BeamType.LowBeam;
            result.HotPoint = analysis.HotPoint;
            result.HotPointValue = analysis.HotPointValue;

            // Cross Point가 있으면 Cross Point 기준, 없으면 Hot Point 기준
            Point2f measurePoint;
            if (analysis.CrossPoints.Count > 0)
            {
                result.CrossPoint = analysis.CrossPoints[0];
                result.HasCrossPoint = true;
                measurePoint = analysis.CrossPoints[0];
            }
            else
            {
                measurePoint = new Point2f(analysis.HotPoint.X, analysis.HotPoint.Y);
            }

            // 픽셀을 각도로 변환 (오프셋 적용)
            double angleX, angleY;
            _calibration.PixelToAngleLow((int)measurePoint.X - OffsetX, (int)measurePoint.Y - OffsetY, out angleX, out angleY);
            result.HorizontalDeviation = angleX * 60;
            result.VerticalDeviation = angleY * 60;

            // 수평 판정
            if (result.HorizontalDeviation >= _standard.LowHorizontalMin &&
                result.HorizontalDeviation <= _standard.LowHorizontalMax)
            {
                result.HorizontalStatus = JudgmentStatus.Pass;
            }
            else
            {
                result.HorizontalStatus = JudgmentStatus.Fail;
            }

            // 수직(Cutoff) 판정
            if (result.VerticalDeviation >= _standard.LowCutoffMin &&
                result.VerticalDeviation <= _standard.LowCutoffMax)
            {
                result.VerticalStatus = JudgmentStatus.Pass;
            }
            else
            {
                result.VerticalStatus = JudgmentStatus.Fail;
            }

            // 광도 측정 및 판정
            result.Candela = _calibration.PixelToCandelaLow(analysis.HotPointValue);

            if (result.Candela >= _standard.LowCDMin && result.Candela <= _standard.LowCDMax)
            {
                result.CandelaStatus = JudgmentStatus.Pass;
            }
            else
            {
                result.CandelaStatus = JudgmentStatus.Fail;
            }

            // 전체 판정
            if (result.HorizontalStatus == JudgmentStatus.Pass &&
                result.VerticalStatus == JudgmentStatus.Pass &&
                result.CandelaStatus == JudgmentStatus.Pass)
            {
                result.Status = JudgmentStatus.Pass;
                result.Message = "합격";
            }
            else
            {
                result.Status = JudgmentStatus.Fail;
                result.Message = "불합격 - ";
                if (result.HorizontalStatus == JudgmentStatus.Fail)
                    result.Message += "수평 범위 초과 ";
                if (result.VerticalStatus == JudgmentStatus.Fail)
                    result.Message += "Cutoff 범위 초과 ";
                if (result.CandelaStatus == JudgmentStatus.Fail)
                    result.Message += "광도 범위 초과 ";
            }

            return result;
        }

        /// <summary>
        /// 허용 범위 원 반지름 계산 (픽셀)
        /// </summary>
        public void GetToleranceRadius(BeamType beamType, HeadlampSide side, out int radiusX, out int radiusY)
        {
            double pixelsPerDegree;
            int limitHorizontal, limitVertical;

            if (beamType == BeamType.HighBeam)
            {
                pixelsPerDegree = _calibration.GetPixelsPerDegreeHighLeft();

                if (side == HeadlampSide.Left)
                {
                    limitHorizontal = Math.Max(_standard.HighLeftLeft, _standard.HighLeftRight);
                    limitVertical = Math.Max(_standard.HighLeftUp, _standard.HighLeftDown);
                }
                else
                {
                    limitHorizontal = Math.Max(_standard.HighRightLeft, _standard.HighRightRight);
                    limitVertical = Math.Max(_standard.HighRightUp, _standard.HighRightDown);
                }
            }
            else
            {
                pixelsPerDegree = _calibration.GetPixelsPerDegreeLowLeft();
                limitHorizontal = Math.Max(Math.Abs(_standard.LowHorizontalMin), _standard.LowHorizontalMax);
                limitVertical = Math.Max(Math.Abs(_standard.LowCutoffMin), _standard.LowCutoffMax);
            }

            radiusX = (int)(limitHorizontal / 60.0 * pixelsPerDegree);
            radiusY = (int)(limitVertical / 60.0 * pixelsPerDegree);
        }
    }
}
