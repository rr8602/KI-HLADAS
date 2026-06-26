using System;
using OpenCvSharp;
using HLT.Framework.Core;
using HLT.Framework.Models;

namespace HLT.Framework.ImageProcessing
{
    /// <summary>분석 결과를 기준값과 비교하여 합격/불합격 판정</summary>
    public class JudgmentEngine : IJudgmentEngine
    {
        private CalibrationData _calibration;
        private StandardData _standard;

        public int OffsetX { get; set; }
        public int OffsetY { get; set; }

        #region IJudgmentEngine

        /// <summary>캘리브레이션 데이터 설정 (픽셀↔각도/광도 변환에 사용)</summary>
        public void SetCalibration(CalibrationData calibration)
        {
            _calibration = calibration;
        }

        /// <summary>합격 기준값 설정 (수평/수직 편차, 광도 한계)</summary>
        public void SetStandard(StandardData standard)
        {
            _standard = standard;
        }

        /// <summary>BeamType에 따라 상향/하향등 판정 분기</summary>
        public JudgmentResult Judge(AnalysisResult analysis, BeamType beamType, LampPosition position)
        {
            HeadlampSide side = (position == LampPosition.Left) ? HeadlampSide.Left : HeadlampSide.Right;

            if (beamType == BeamType.HighBeam)
                return JudgeHighBeam(analysis, side);
            else
                return JudgeLowBeam(analysis, side);
        }

        #endregion

        /// <summary>상향등 판정 — HotPoint 기반 수평/수직 편차 + 광도 검사</summary>
        public JudgmentResult JudgeHighBeam(AnalysisResult analysis, HeadlampSide side)
        {
            var result = new JudgmentResult();
            result.Side = side;
            result.BeamType = BeamType.HighBeam;
            result.HotPoint = analysis.HotPoint;
            result.HotPointValue = analysis.HotPointValue;

            double angleX, angleY;
            _calibration.PixelToAngleHigh(analysis.HotPoint.X - OffsetX, analysis.HotPoint.Y - OffsetY, out angleX, out angleY);
            result.HorizontalDeviation = angleX * 60;
            result.VerticalDeviation = angleY * 60;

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

            if (result.HorizontalDeviation >= -limitLeft && result.HorizontalDeviation <= limitRight)
                result.HorizontalStatus = JudgmentStatus.Pass;
            else
                result.HorizontalStatus = JudgmentStatus.Fail;

            if (result.VerticalDeviation >= -limitUp && result.VerticalDeviation <= limitDown)
                result.VerticalStatus = JudgmentStatus.Pass;
            else
                result.VerticalStatus = JudgmentStatus.Fail;

            result.Candela = _calibration.PixelToCandelaHigh(analysis.HotPointValue);

            int candelaLimit = _standard.HighCD4DS;
            if (result.Candela >= candelaLimit)
                result.CandelaStatus = JudgmentStatus.Pass;
            else
                result.CandelaStatus = JudgmentStatus.Fail;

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

        /// <summary>하향등 판정 — 교차점 또는 HotPoint 기반 수평/수직 편차 + 광도 검사</summary>
        public JudgmentResult JudgeLowBeam(AnalysisResult analysis, HeadlampSide side)
        {
            var result = new JudgmentResult();
            result.Side = side;
            result.BeamType = BeamType.LowBeam;
            result.HotPoint = analysis.HotPoint;
            result.HotPointValue = analysis.HotPointValue;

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

            double angleX, angleY;
            _calibration.PixelToAngleLow((int)measurePoint.X - OffsetX, (int)measurePoint.Y - OffsetY, out angleX, out angleY);
            result.HorizontalDeviation = angleX * 60;
            result.VerticalDeviation = angleY * 60;

            if (result.HorizontalDeviation >= _standard.LowHorizontalMin &&
                result.HorizontalDeviation <= _standard.LowHorizontalMax)
                result.HorizontalStatus = JudgmentStatus.Pass;
            else
                result.HorizontalStatus = JudgmentStatus.Fail;

            if (result.VerticalDeviation >= _standard.LowCutoffMin &&
                result.VerticalDeviation <= _standard.LowCutoffMax)
                result.VerticalStatus = JudgmentStatus.Pass;
            else
                result.VerticalStatus = JudgmentStatus.Fail;

            result.Candela = _calibration.PixelToCandelaLow(analysis.HotPointValue);

            if (result.Candela >= _standard.LowCDMin && result.Candela <= _standard.LowCDMax)
                result.CandelaStatus = JudgmentStatus.Pass;
            else
                result.CandelaStatus = JudgmentStatus.Fail;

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

        /// <summary>합격 기준 범위를 픽셀 단위 반경으로 변환 (UI 원형 표시용)</summary>
        public void GetToleranceRadius(BeamType beamType, HeadlampSide side,
            out int radiusX, out int radiusY)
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
