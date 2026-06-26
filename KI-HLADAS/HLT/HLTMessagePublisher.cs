using KI_HLADAS.HLT.ImageProcessing;
using KI_HLADAS.HLT.Models;

using System;

namespace KI_HLADAS.HLT
{
    /// <summary>
    /// HLTController 분석 결과 → Broker HLT_MSG 변환/발행 전담
    /// HLTController는 Broker에 의존하지 않고, Form은 UI에 집중
    /// </summary>
    public class HLTMessagePublisher
    {
        private readonly HLTController _controller;
        GlobalClass _GV = GlobalClass.Instance;
        private double _CenterPTX = 0;
        private double _CenterPTY = 0;

        public HLTMessagePublisher(HLTController controller)
        {
            _controller = controller;
            _controller.MeasureAnalysisCompleted += OnAnalysisComplete;
            _controller.AlignAnalysisCompletedEx += OnMeasureCameraAlignResult;
        }

        private void OnMeasureCameraAlignResult(AlignmentResult result)
        {
            if (_GV._testThread != null && _GV._testThread.IsMeasuring)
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
        /// 분석 완료 → HLT_MSG 구성 + PixelToCm 보간 + Broker 발행 + 오프셋 추가
        /// </summary>
        private void OnAnalysisComplete(AnalysisResult analysis)
        {
            try
            {
                _GV = GlobalClass.Instance;
                
                bool isHigh = _controller.CurrentBeamType == BeamType.HighBeam;

                // MeasurementPoint에 오프셋이 이미 포함됨 (CalculateAlgoNone에서 적용)
                int px = (int)analysis.MeasurementPoint.X;
                int py = (int)analysis.MeasurementPoint.Y;

                // 픽셀 → cm 구간 선형 보간
                double cmX = 0, cmY = 0;
                var cal = _controller.Calibration;

                if (cal != null)
                {
                    cal.PixelToCm(px, py, isHigh, out cmX, out cmY);
                }

                int nCandel = 0;
                
                // 현재 테스트 항목이 하향등 에서 좌 or 우 확인
                nCandel=  cal.PixelToCandela(analysis.HotPointValue, isHigh);

                HLT_MSG msg = new HLT_MSG();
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

                msg.PointBeforeOffsetX = string.Format("{0}", px);
                msg.PointBeforeOffsetY = string.Format("{0}", py);

                if (analysis.CrossPoints != null && analysis.CrossPoints.Count > 0)
                {
                    msg.CrossPtX = cmX.ToString("F1");
                    msg.CrossPtY = cmY.ToString("F1");
                }

                Broker.HLTBroker.Publish(Topics.HLT.Msg, msg);
            }
            catch { }
        }
    }
}
