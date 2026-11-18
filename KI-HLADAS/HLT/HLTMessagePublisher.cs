using KI_HLADAS.HLT.ImageProcessing;
using KI_HLADAS.HLT.Models;
using KI_HLADAS.Messaging;

using System;

namespace KI_HLADAS.HLT
{
    /// <summary>
    /// HLTController 분석 결과 → Broker HltStatusMessage 변환/발행 전담
    /// HLTController는 Broker에 의존하지 않고, Form은 UI에 집중
    /// </summary>
    public class HLTMessagePublisher
    {
        private readonly HLTController _controller;
        private readonly FileLog _log;
        private readonly Func<bool> _isMeasuring;
        private double _CenterPTX = 0;
        private double _CenterPTY = 0;

        public HLTMessagePublisher(HLTController controller, FileLog log, Func<bool> isMeasuring)
        {
            _controller = controller;
            _log = log;
            _isMeasuring = isMeasuring;
            _controller.MeasureAnalysisCompleted += OnAnalysisComplete;
            _controller.AlignAnalysisCompletedEx += OnMeasureCameraAlignResult;
        }

        private void OnMeasureCameraAlignResult(AlignmentResult result)
        {
            if (_isMeasuring())
                return;

            _CenterPTX = result.Centroid.X;
            _CenterPTY = result.Centroid.Y;
        }

        public void Unsubscribe()
        {
            if (_controller != null)
            {
                _controller.MeasureAnalysisCompleted -= OnAnalysisComplete;
                _controller.AlignAnalysisCompletedEx -= OnMeasureCameraAlignResult;
            }
        }

        /// <summary>
        /// 분석 완료 → HltStatusMessage 구성 + PixelToCm 보간 + Broker 발행 + 오프셋 추가
        /// </summary>
        private void OnAnalysisComplete(AnalysisResult analysis)
        {
            try
            {
                if (!analysis.IsValid)
                {
                    HltStatusMessage inv = new HltStatusMessage();
                    inv.Command = "Position";
                    inv.IsValid = false;
                    Broker.HLTBroker.Publish(Topics.HLT.Msg, inv);
                    return;
                }

                bool isHigh = _controller.CurrentBeamType == BeamType.HighBeam;

                // MeasurementPoint(Offset 포함) — 컷오프 라인 위치용
                int px = (int)analysis.MeasurementPoint.X;
                int py = (int)analysis.MeasurementPoint.Y;

                // HotPoint(Offset 미적용) — 각도 표시용
                int hpX = (int)analysis.HotPoint.X;
                int hpY = (int)analysis.HotPoint.Y;

                // 각도: HotPoint 기준 (Offset 무관, 재시작해도 안정)
                double cmX = 0, cmY = 0;
                var cal = _controller.Calibration;

                if (cal != null)
                {
                    cal.PixelToCm(hpX, hpY, isHigh, out cmX, out cmY);
                }

                int nCandel = 0;
                if (cal != null)
                {
                    double curExp = _controller.LastMeasureExposure;
                    double baseExp = isHigh ? cal.HighBaseExposure : cal.LowBaseExposure;
                    nCandel = cal.PixelToCandela(analysis.HotPointValue, isHigh, curExp, baseExp);
                }

                WriteLog(string.Format("[MeasurePoint] px={0}, py={1}, HP={2}, isHigh={3}",
                    px, py, analysis.HotPointValue, isHigh));

                HltStatusMessage msg = new HltStatusMessage();
                msg.Command = "Position";
                msg.XPosCM = cmX.ToString();
                msg.YPosCM = cmY.ToString();
                msg.Status = "";
                msg.BeamType = isHigh ? "High" : "Low";
                msg.Candela = nCandel.ToString();
                msg.HAngle = string.Format("{0:F2}", cmX);
                msg.VAngle = string.Format("{0:F2}", cmY);
                msg.HotValue = analysis.HotPointValue.ToString();
                msg.PointAfterOffsetX = string.Format("{0}", px);
                msg.PointAfterOffsetY = string.Format("{0}", py);

                msg.PointBeforeOffsetX = string.Format("{0}", hpX);
                msg.PointBeforeOffsetY = string.Format("{0}", hpY);

                if (analysis.CrossPoints != null && analysis.CrossPoints.Count > 0)
                {
                    msg.CrossPtX = cmX.ToString("F1");
                    msg.CrossPtY = cmY.ToString("F1");
                }

                msg.IsValid = true;
                Broker.HLTBroker.Publish(Topics.HLT.Msg, msg);
            }
            catch { }
        }

        private void WriteLog(string msg)
        {
            _log.WriteLog(msg);
            GWA.STM(msg);
        }
    }
}
