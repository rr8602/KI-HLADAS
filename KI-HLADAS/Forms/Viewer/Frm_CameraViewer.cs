using KI_HLADAS.HLT;
using KI_HLADAS.HLT.Camera;
using KI_HLADAS.HLT.Helpers;
using KI_HLADAS.HLT.ImageProcessing;
using KI_HLADAS.Messaging;
using KI_HLADAS.PLC;
using Microsoft.Extensions.DependencyInjection;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace KI_HLADAS
{
    public partial class Frm_CameraViewer : Form
    {
        private readonly PLCRead _plcRead;
        private readonly PLCWrite _plcWrite;
        private readonly HLTController _hlt;
        private HLTController _hltController;
        private bool _isAlignTab = true;
        private AlignmentResult _lastAlignment;
        private readonly object _measureLock = new object();

        private System.Drawing.Point _currentHotPoint;
        private System.Drawing.Point _currentMeasurePoint;

        // 측정 모드 실시간 좌표 (HLT Position 메시지)
        private volatile float _measureX;
        private volatile float _measureY;
        private volatile bool _hasMeasurePos;
        private int _currentPixelValue;
        private bool _hasAnalysisData = false;

        public Frm_CameraViewer()
            : this(Program.Services.GetService<PLCRead>(),
                   Program.Services.GetService<PLCWrite>(),
                   Program.Services.GetService<HLTController>()) { }

        public Frm_CameraViewer(PLCRead plcRead, PLCWrite plcWrite, HLTController hlt)
        {
            InitializeComponent();
            _plcRead = plcRead;
            _plcWrite = plcWrite;
            _hlt = hlt;
        }

        private void Frm_CameraViewer_Load(object sender, EventArgs e)
        {
            _hlt.ViewerActive = true;
            _isAlignTab = (tabControl.SelectedIndex == 0);
            if (_plcRead != null && _isAlignTab)
                _plcWrite.SetLaserOn(true);

            _hltController = _hlt;

            if (_hltController != null)
            {
                _hltController.AlignCameraFrameReceived += OnAlignmentRawFrame;
                _hltController.MeasureCameraFrameReceived += OnMeasurementRawFrame;
                _hltController.AlignAnalysisCompleted += OnAlignmentComplete;
                _hltController.CameraConnectionChanged += OnCameraConnectionChanged;
                Broker.HLTBroker.Subscribe(Topics.HLT.Msg, OnHLTPositionMessage);
            }

            typeof(PictureBox).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, picCameraView, new object[] { true });

            UpdateButtonStates();
        }

        private void Frm_CameraViewer_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_plcRead != null)
                _plcWrite.SetLaserOn(false);

            Broker.HLTBroker.Unsubscribe(Topics.HLT.Msg, OnHLTPositionMessage);

            if (_hltController != null)
            {
                _hltController.AlignCameraFrameReceived -= OnAlignmentRawFrame;
                _hltController.MeasureCameraFrameReceived -= OnMeasurementRawFrame;
                _hltController.AlignAnalysisCompleted -= OnAlignmentComplete;
                _hltController.CameraConnectionChanged -= OnCameraConnectionChanged;
            }
        }

        #region 탭 전환

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            _isAlignTab = (tabControl.SelectedIndex == 0);
            _lastAlignment = null;
            _hasMeasurePos = false;

            if (_plcRead != null)
                _plcWrite.SetLaserOn(_isAlignTab);

            Bitmap old = picCameraView.Image as Bitmap;
            picCameraView.Image = null;
            if (old != null) old.Dispose();

            _hasAnalysisData = false;
            UpdateButtonStates();
        }

        #endregion

        private void btnLaserOn_Click(object sender, EventArgs e)
        {
            if (_plcRead != null)
                _plcWrite.SetLaserOn(true);
        }

        private void btnLaserOff_Click(object sender, EventArgs e)
        {
            if (_plcRead != null)
                _plcWrite.SetLaserOn(false);
        }

        private Frm_OffsetAdjust _offsetDlg;

        private void btnOffsetAdjust_Click(object sender, EventArgs e)
        {
            if (_offsetDlg != null && !_offsetDlg.IsDisposed)
            {
                _offsetDlg.BringToFront();
                return;
            }
            _offsetDlg = new Frm_OffsetAdjust();
            _offsetDlg.Show();
        }

        #region 연결/해제/시작/정지 버튼

        private void OnCameraConnectionChanged()
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(UpdateButtonStates));
                return;
            }
            UpdateButtonStates();
        }

        private void OnHLTPositionMessage(object data)
        {
            HltStatusMessage msg = (HltStatusMessage)data;
            double dCMX = 0, dCMY = 0;

            // cm 값 저장 후 현재 단위로 표시 (CrossControl 포함)
            double.TryParse(msg.HAngle, out dCMX);
            double.TryParse(msg.VAngle, out dCMY);

            int nHotX = 0, nHotY = 0;
            int.TryParse(msg.PointBeforeOffsetX, out nHotX);
            int.TryParse(msg.PointBeforeOffsetY, out nHotY);

            _currentHotPoint = new System.Drawing.Point(nHotX, nHotY);

            int CrossX = 0, CrossY = 0;
            int.TryParse(msg.PointAfterOffsetX, out CrossX);
            int.TryParse(msg.PointAfterOffsetY, out CrossY);

            _currentMeasurePoint = new System.Drawing.Point(CrossX, CrossY);
            int.TryParse(msg.HotValue, out _currentPixelValue);
            _hasAnalysisData = true;
        }

        private void UpdateButtonStates()
        {
            if (_hltController == null) return;

            bool connected, running;
            if (_isAlignTab)
            {
                connected = _hltController.IsAlignmentCameraConnected;
                running = _hltController.IsAlignmentRunning;
            }
            else
            {
                connected = _hltController.IsMeasurementCameraConnected;
                running = _hltController.IsMeasurementRunning;
            }

            btnOffsetAdjust.Visible = !_isAlignTab;
            btnLaserOn.Visible = _isAlignTab;
            btnLaserOff.Visible = _isAlignTab;

            if (running)
            {
                lblConnectionStatus.Text = "영상 수신 중";
                lblConnectionStatus.ForeColor = Color.FromArgb(0, 200, 83);
            }
            else if (connected)
            {
                lblConnectionStatus.Text = "연결됨 (대기)";
                lblConnectionStatus.ForeColor = Color.FromArgb(0, 122, 204);
            }
            else
            {
                lblConnectionStatus.Text = "연결 안됨";
                lblConnectionStatus.ForeColor = Color.Gray;
            }
        }

        #endregion

        #region 프레임 수신 + 십자선 오버레이

        private void OnAlignmentComplete(AlignmentResult result)
        {
            _lastAlignment = result;
        }

        private void OnAlignmentRawFrame(byte[] data, int w, int h, bool isMono)
        {
            if (!_isAlignTab) return;
            ProcessAndDisplay(data, w, h, isMono);
        }

        private void OnMeasurementRawFrame(byte[] data, int w, int h, bool isMono)
        {
            if (_isAlignTab) return;
            ProcessAndDisplay(data, w, h, isMono);
        }

        private void ProcessAndDisplay(byte[] data, int w, int h, bool isMono)
        {
            if (!ControlHelper.IsReallyVisible(this)) return;
            if (picCameraView == null || picCameraView.IsDisposed) return;

            try
            {
                Bitmap bmp = CameraDisplayHelper.ConvertRawToBitmap(data, w, h, isMono);

                System.Drawing.Point hp, mp;
                bool hasData;
                lock (_measureLock)
                {
                    hp = _currentHotPoint;
                    mp = _currentMeasurePoint;
                    hasData = _hasAnalysisData
                        && _hlt != null
                        && (_hlt.IsMeasurementRunning || _hlt.IsAlignmentRunning);
                }

                bool isHighBeam = _isAlignTab
                    || (_hlt != null && _hlt.CurrentBeamType == BeamType.HighBeam);
                CameraDisplayHelper.DrawOverlay(bmp, isHighBeam, hp, mp, hasData);

                picCameraView.BeginInvoke(new Action(() =>
                {
                    CameraDisplayHelper.SwapImage(picCameraView, bmp);
                }));
            }
            catch { }
        }

        #endregion
    }
}
