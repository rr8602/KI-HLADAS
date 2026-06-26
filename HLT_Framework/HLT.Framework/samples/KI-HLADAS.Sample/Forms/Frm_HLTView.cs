using System;
using System.Drawing;
using System.Windows.Forms;
using HLT.Framework.Controller;
using HLT.Framework.Core;
using HLT.Framework.Models;
using HLT.Framework.UI;

namespace KI_HLADAS.Sample.Forms
{
    public partial class Frm_HLTView : Form
    {
        private readonly HLTController _controller;
        private ViewState _viewState = ViewState.Main;

        private CrossControl crossControl;

        public Frm_HLTView(HLTController controller)
        {
            InitializeComponent();
            _controller = controller;

            crossControl = new CrossControl();
            crossControl.BackColor = Color.Transparent;
            crossControl.Dock = DockStyle.Fill;
            crossControl.Visible = false;
            panelCamera.Controls.Add(crossControl);
            crossControl.BringToFront();

            SubscribeBroker();
            WireControllerEvents();
        }

        private void SubscribeBroker()
        {
            Broker.HLTBroker.Subscribe(Topics.HLT.Msg, OnHLTMessage);
            Broker.testBroker.Subscribe(Topics.Test.ProcessMsg, OnProcessMessage);
            Broker.testBroker.Subscribe(Topics.Test.StartHLT, OnStartHLT);
        }

        private void WireControllerEvents()
        {
            _controller.InspectionStateChanged += (state) =>
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => UpdatePhaseLabel(state)));
                    return;
                }
                UpdatePhaseLabel(state);
            };

            _controller.AlignAnalysisCompleted += (result) =>
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => OnAlignResult(result)));
                    return;
                }
                OnAlignResult(result);
            };

            _controller.MeasureAnalysisCompleted += (result) =>
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => OnMeasureResult(result)));
                    return;
                }
                OnMeasureResult(result);
            };

            _controller.MeasureCameraFrameReceived += (data, w, h, mono) =>
            {
                // TODO: 실제 카메라 연결 시 picCamera에 이미지 표시
            };
        }

        private void OnHLTMessage(object data)
        {
            string msg = data as string;
            if (msg == null) return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => AppendLog(msg)));
                return;
            }
            AppendLog(msg);
        }

        private void OnProcessMessage(object data)
        {
            string msg = data as string;
            if (msg == null) return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() =>
                {
                    lblStepInfo.Text = msg;
                }));
                return;
            }
            lblStepInfo.Text = msg;
        }

        private void OnStartHLT(object data)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => SwitchToAlignMode()));
                return;
            }
            SwitchToAlignMode();
        }

        private void OnAlignResult(AlignmentResult result)
        {
            if (result == null) return;

            string info = string.Format("정대 - 램프: {0}, 유효: {1}",
                result.LampCount, result.IsValid);
            AppendLog(info);
        }

        private void OnMeasureResult(AnalysisResult result)
        {
            if (result == null || !result.IsValid) return;

            crossControl.SetCrossPosition(
                result.MeasurementPoint.X,
                result.MeasurementPoint.Y);
            crossControl.Visible = true;

            string info = string.Format("측정 - HP:({0},{1}) CD:{2} MP:({3:F1},{4:F1})",
                result.HotPoint.X, result.HotPoint.Y,
                result.HotPointValue,
                result.MeasurementPoint.X, result.MeasurementPoint.Y);
            AppendLog(info);
        }

        private void UpdatePhaseLabel(InspectionState state)
        {
            switch (state)
            {
                case InspectionState.Idle:
                    lblPhase.Text = "IDLE";
                    lblPhase.ForeColor = Color.Gray;
                    break;
                case InspectionState.Aligning:
                    lblPhase.Text = "ALIGN";
                    lblPhase.ForeColor = Color.Yellow;
                    break;
                case InspectionState.AlignmentComplete:
                    lblPhase.Text = "ALIGN OK";
                    lblPhase.ForeColor = Color.LightGreen;
                    break;
                case InspectionState.Measuring:
                    lblPhase.Text = "MEASURE";
                    lblPhase.ForeColor = Color.Cyan;
                    break;
                case InspectionState.MeasurementComplete:
                    lblPhase.Text = "MEASURE OK";
                    lblPhase.ForeColor = Color.LightGreen;
                    break;
            }
        }

        private void SwitchToAlignMode()
        {
            _viewState = ViewState.Align;
            crossControl.Visible = false;
            picCamera.Visible = true;
            AppendLog("정대 모드 전환");
        }

        private void SwitchToMeasureMode()
        {
            _viewState = ViewState.Measure;
            crossControl.Visible = true;
            picCamera.Visible = true;
            AppendLog("측정 모드 전환");
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_viewState == ViewState.Align)
            {
                SwitchToMeasureMode();
            }
            else if (_viewState == ViewState.Measure)
            {
                _controller.StopMeasurement();
                _viewState = ViewState.Main;
                crossControl.Visible = false;
                AppendLog("측정 완료 → 다음");
            }
        }

        private void btnStopView_Click(object sender, EventArgs e)
        {
            _controller.StopAlignment();
            _controller.StopMeasurement();
            _viewState = ViewState.Main;
            crossControl.Visible = false;
            AppendLog("정지");
        }

        private void btnBackToAlign_Click(object sender, EventArgs e)
        {
            _controller.StopMeasurement();
            SwitchToAlignMode();
        }

        private void AppendLog(string msg)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(AppendLog), msg);
                return;
            }

            string line = string.Format("[{0:HH:mm:ss}] {1}\r\n", DateTime.Now, msg);
            txtLog.AppendText(line);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            Broker.HLTBroker.Unsubscribe(Topics.HLT.Msg, OnHLTMessage);
            Broker.testBroker.Unsubscribe(Topics.Test.ProcessMsg, OnProcessMessage);
            Broker.testBroker.Unsubscribe(Topics.Test.StartHLT, OnStartHLT);
            base.OnFormClosing(e);
        }
    }
}
