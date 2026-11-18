using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using KI_HLADAS.HLT;
using KI_HLADAS.HLT.ImageProcessing;
using KI_HLADAS.HLT.Models;
using KI_HLADAS.Messaging;

namespace KI_HLADAS
{
    public partial class Frm_OffsetAdjust : Form
    {
        private HLTController _hlt;
        private bool _hasModel;
        private bool _saved;
        private int _origX, _origY;

        private volatile float _measureX, _measureY;
        private volatile bool _hasMeasure;
        private volatile float _hotV;
        private volatile bool _hasHot;

        public Frm_OffsetAdjust()
            : this(Program.Services.GetService<HLTController>()) { }

        public Frm_OffsetAdjust(HLTController hlt)
        {
            InitializeComponent();

            _hlt = hlt;
            _hasModel = _hlt != null && _hlt.HasModel;

            if (_hasModel)
            {
                bool isHigh = _hlt.CurrentBeamType == BeamType.HighBeam;
                var (ox, oy) = _hlt.GetOffset(isHigh, true);
                _origX = ox;
                _origY = oy;
            }

            UpdateOffsetDisplay();

            Broker.HLTBroker.Subscribe(Topics.HLT.Msg, OnHLTMessage);

            refreshTimer.Tick += RefreshTimer_Tick;
            refreshTimer.Start();
        }

        private void btnXMinus_Click(object sender, EventArgs e) { DoAdjust(-1, 0); }
        private void btnXPlus_Click(object sender, EventArgs e) { DoAdjust(1, 0); }
        private void btnYMinus_Click(object sender, EventArgs e) { DoAdjust(0, -1); }
        private void btnYPlus_Click(object sender, EventArgs e) { DoAdjust(0, 1); }
        private void btnClose_Click(object sender, EventArgs e) { this.Close(); }

        private void TxtOffset_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter || !_hasModel) return;
            e.SuppressKeyPress = true;

            int valX, valY;
            if (int.TryParse(txtOffsetX.Text.Trim(), out valX) && int.TryParse(txtOffsetY.Text.Trim(), out valY))
            {
                bool isHigh = _hlt.CurrentBeamType == BeamType.HighBeam;
                _hlt.SetOffset(isHigh, valX, valY);
                UpdateOffsetDisplay();
            }
        }

        private void DoAdjust(int dx, int dy)
        {
            if (!_hasModel) return;
            bool isHigh = _hlt.CurrentBeamType == BeamType.HighBeam;
            _hlt.AdjustOffset(isHigh, dx, dy);
            UpdateOffsetDisplay();
        }

        private void UpdateOffsetDisplay()
        {
            if (!_hasModel) { txtOffsetX.Text = "--"; txtOffsetY.Text = "--"; return; }
            bool isHigh = _hlt.CurrentBeamType == BeamType.HighBeam;
            var (x, y) = _hlt.GetOffset(isHigh, true);
            txtOffsetX.Text = x.ToString();
            txtOffsetY.Text = y.ToString();
        }

        private void OnHLTMessage(object data)
        {
            if (!(data is HltStatusMessage)) return;
            HltStatusMessage msg = (HltStatusMessage)data;

            float x, y;
            if (float.TryParse(msg.XPosCM, out x) && float.TryParse(msg.YPosCM, out y))
            {
                _measureX = x;
                _measureY = y;
                _hasMeasure = true;
            }

            float hv;
            if (float.TryParse(msg.HotValue, out hv))
            {
                _hotV = hv;
                _hasHot = true;
            }
        }

        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            if (_hasMeasure)
            {
                float cx = _measureX - GetCenterX();
                float cy = GetCenterY() - _measureY;
                string hotStr = _hasHot
                    ? string.Format("HV({0:F0})", _hotV)
                    : "HV(--)";
                lblCrossValue.Text = string.Format("X:{0:F1} Y:{1:F1}  {2}", cx, cy, hotStr);
                lblCrossValue.ForeColor = (Math.Abs(cx) <= 3 && Math.Abs(cy) <= 3)
                    ? Color.LimeGreen : Color.OrangeRed;
            }
            else
            {
                lblCrossValue.Text = "X: --,  Y: --";
                lblCrossValue.ForeColor = Color.Gray;
            }
        }

        private float GetCenterX()
        {
            if (_hlt == null) return 640;
            var cal = _hlt.Calibration;
            return cal != null ? cal.LowZeroX : 640;
        }

        private float GetCenterY()
        {
            if (_hlt == null) return 480;
            var cal = _hlt.Calibration;
            return cal != null ? cal.LowZeroY : 480;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (_hlt == null || !_hasModel)
            {
                MessageBox.Show("모델 정보가 없습니다.", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                _hlt.SaveOffset();
                _saved = true;

                bool isHigh = _hlt.CurrentBeamType == BeamType.HighBeam;
                var (x, y) = _hlt.GetOffset(isHigh, true);
                _origX = x;
                _origY = y;
                string beamLabel = isHigh ? "상향등" : "하향등";
                MessageBox.Show(
                    string.Format("저장 완료 ({0})\n\nOffset X: {1}\nOffset Y: {2}", beamLabel, x, y),
                    "오프셋 저장", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("저장 실패: " + ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            Broker.HLTBroker.Unsubscribe(Topics.HLT.Msg, OnHLTMessage);
            if (refreshTimer != null) { refreshTimer.Stop(); refreshTimer.Dispose(); }

            if (!_saved && _hasModel)
            {
                bool isHigh = _hlt.CurrentBeamType == BeamType.HighBeam;
                _hlt.SetOffset(isHigh, _origX, _origY);
            }

            base.OnFormClosing(e);
        }
    }
}
