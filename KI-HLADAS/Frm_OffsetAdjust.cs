using System;
using System.Drawing;
using System.Windows.Forms;
using KI_HLADAS.HLT;
using KI_HLADAS.HLT.Models;

namespace KI_HLADAS
{
    public partial class Frm_OffsetAdjust : Form
    {
        GlobalClass _GV = GlobalClass.Instance;

        private HLTController _hltController;
        private int _originalCutoffType;
        private bool _hasModel;
        private bool _saved;

        private volatile float _measureX, _measureY;
        private volatile bool _hasMeasure;
        private volatile float _hotV;
        private volatile bool _hasHot;

        public Frm_OffsetAdjust()
        {
            InitializeComponent();

            _hltController = GlobalClass.Instance.HLTController;
            if (_hltController != null)
                _hasModel = !string.IsNullOrEmpty(_GV.HLTController._currentModel.MODEL_NAME);

            if (_hasModel)
            {
                _originalCutoffType = _GV.HLTController._currentModel.ADM_CUTOFF_TYPE;
                _GV._originalOffsetLX = _GV.HLTController._currentModel.ADM_OFFSET_LX;
                _GV._originalOffsetLY = _GV.HLTController._currentModel.ADM_OFFSET_LY;
                _GV._originalOffsetRX = _GV.HLTController._currentModel.ADM_OFFSET_RX;
                _GV._originalOffsetRY = _GV.HLTController._currentModel.ADM_OFFSET_RY;
                _GV.HLTController._currentModel.ADM_CUTOFF_TYPE = 1; // Edge
            }

            UpdateOffsetDisplay();

            Broker.HLTBroker.Subscribe(Topics.HLT.Msg, OnHLTMessage);

            refreshTimer.Tick += RefreshTimer_Tick;
            refreshTimer.Start();
        }

        private void btnXMinus_Click(object sender, EventArgs e) { AdjustOffset(-1, 0); }
        private void btnXPlus_Click(object sender, EventArgs e) { AdjustOffset(1, 0); }
        private void btnYMinus_Click(object sender, EventArgs e) { AdjustOffset(0, -1); }
        private void btnYPlus_Click(object sender, EventArgs e) { AdjustOffset(0, 1); }
        private void btnClose_Click(object sender, EventArgs e) { this.Close(); }

        private void TxtOffset_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter || !_hasModel) return;
            e.SuppressKeyPress = true;

            int valX, valY;
            if (int.TryParse(txtOffsetX.Text.Trim(), out valX) && int.TryParse(txtOffsetY.Text.Trim(), out valY))
            {
                _GV.HLTController._currentModel.ADM_OFFSET_LX = valX;
                _GV.HLTController._currentModel.ADM_OFFSET_LY = valY;
                _GV.HLTController._currentModel.ADM_OFFSET_RX = valX;
                _GV.HLTController._currentModel.ADM_OFFSET_RY = valY;
                UpdateOffsetDisplay();
            }
        }

        private void AdjustOffset(int dx, int dy)
        {
            if (!_hasModel) return;
            _GV.HLTController._currentModel.ADM_OFFSET_LX += dx;
            _GV.HLTController._currentModel.ADM_OFFSET_LY += dy;
            _GV.HLTController._currentModel.ADM_OFFSET_RX += dx;
            _GV.HLTController._currentModel.ADM_OFFSET_RY += dy;
            UpdateOffsetDisplay();
        }

        private void UpdateOffsetDisplay()
        {
            if (!_hasModel) { txtOffsetX.Text = "--"; txtOffsetY.Text = "--"; return; }
            txtOffsetX.Text = _GV.HLTController._currentModel.ADM_OFFSET_LX.ToString();
            txtOffsetY.Text = _GV.HLTController._currentModel.ADM_OFFSET_LY.ToString();
        }

        private void OnHLTMessage(object data)
        {
            if (!(data is HLT_MSG)) return;
            HLT_MSG msg = (HLT_MSG)data;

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
            if (_hltController == null) return 640;
            var cal = _hltController.Calibration;
            return cal != null ? cal.LowZeroX : 640;
        }

        private float GetCenterY()
        {
            if (_hltController == null) return 480;
            var cal = _hltController.Calibration;
            return cal != null ? cal.LowZeroY : 480;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (_hltController == null || !_hasModel)
            {
                MessageBox.Show("모델 정보가 없습니다.", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _GV.HLTController._currentModel.ADM_CUTOFF_TYPE = 1; // Edge

            try
            {
                _GV.DBController.UpdateModelOffset(
                    _GV.HLTController._currentModel.MODEL_NAME,
                    _GV.HLTController._currentModel.ADM_OFFSET_LX,
                    _GV.HLTController._currentModel.ADM_OFFSET_LY,
                    _GV.HLTController._currentModel.ADM_OFFSET_RX,
                    _GV.HLTController._currentModel.ADM_OFFSET_RY,
                    _GV.HLTController._currentModel.ADM_CUTOFF_TYPE);
                _saved = true;

                _GV._originalOffsetLX = _GV.HLTController._currentModel.ADM_OFFSET_LX;
                _GV._originalOffsetLY = _GV.HLTController._currentModel.ADM_OFFSET_LY;
                _GV._originalOffsetRX = _GV.HLTController._currentModel.ADM_OFFSET_RX;
                _GV._originalOffsetRY = _GV.HLTController._currentModel.ADM_OFFSET_RY;
                MessageBox.Show(
                    string.Format("저장 완료\n\nOffset X: {0}\nOffset Y: {1}\n알고리즘: None",
                        _GV.HLTController._currentModel.ADM_OFFSET_LX, _GV.HLTController._currentModel.ADM_OFFSET_LY),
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
                _GV.HLTController._currentModel.ADM_CUTOFF_TYPE = _originalCutoffType;
                _GV.HLTController._currentModel.ADM_OFFSET_LX = _GV._originalOffsetLX;
                _GV.HLTController._currentModel.ADM_OFFSET_LY = _GV._originalOffsetLY;
                _GV.HLTController._currentModel.ADM_OFFSET_RX = _GV._originalOffsetRX;
                _GV.HLTController._currentModel.ADM_OFFSET_RY = _GV._originalOffsetRY;
            }

            base.OnFormClosing(e);
        }
    }
}
