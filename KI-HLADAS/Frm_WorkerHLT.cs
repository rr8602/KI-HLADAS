using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KI_HLADAS
{
    public partial class Frm_WorkerHLT : Form
    {
        private CrossControl crossControl;
        private Frm_HLTResult _resultForm;
        private Timer _timer_aligncopy;
        GlobalClass _GV = GlobalClass.Instance;
        public Frm_WorkerHLT()
        {
            InitializeComponent();

            Broker.HLTBroker.Subscribe(Topics.HLT.Msg, UpdateMessage);
            Broker.HLTBroker.Subscribe(Topics.HLT.Result, OnResultMessage);
        }

        private void Frm_WorkerHLT_Load(object sender, EventArgs e)
        {
            Width = 1500;
            Height = 920;

            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mini Cross View";

            crossControl = new CrossControl();
            crossControl.SetCanvas((float)Width, (float)Height);
            crossControl.Dock = DockStyle.Fill;

            Controls.Add(crossControl);
        }

        private void UpdateMessage(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(UpdateMessage), data);
                return;
            }
            HLT_MSG msg = (HLT_MSG)data;

            if (msg.Command == "Position")
            {
                float xPos;
                float yPos;
                float.TryParse(msg.XPosCM, out xPos);
                float.TryParse(msg.YPosCM, out yPos);
                crossControl.SetCrossPosition(xPos, yPos);

                UpdatePassRange(msg.BeamType);
            }
        }

        private string _lastBeamType = "";
        private void UpdatePassRange(string beamType)
        {
            if (beamType == _lastBeamType) return;
            _lastBeamType = beamType;

            if (_GV.HLTController == null) return;
            var model = _GV.HLTController.CurrentModel;
            var side = _GV.HLTController.CurrentSide;

            if (beamType == "High")
            {
                if (side == HeadlampSide.Left)
                    crossControl.SetPassRange(model.STD_HIGH_LEFT_LAMP_LEFT_LIMIT, model.STD_HIGH_LEFT_LAMP_RIGHT_LIMIT, model.STD_HIGH_LEFT_LAMP_HIGH_LIMIT, model.STD_HIGH_LEFT_LAMP_LOW_LIMIT);
                else
                    crossControl.SetPassRange(model.STD_HIGH_RIGHT_LAMP_LEFT_LIMIT, model.STD_HIGH_RIGHT_LAMP_RIGHT_LIMIT, model.STD_HIGH_RIGHT_LAMP_HIGH_LIMIT, model.STD_HIGH_RIGHT_LAMP_LOW_LIMIT);
            }
            else
            {
                if (side == HeadlampSide.Left)
                    crossControl.SetPassRange(model.STD_LOW_LEFT_LAMP_LEFT_LIMIT, model.STD_LOW_LEFT_LAMP_RIGHT_LIMIT, model.STD_LOW_LEFT_LAMP_HIGH_LIMIT, model.STD_LOW_LEFT_LAMP_LOW_LIMIT);
                else
                    crossControl.SetPassRange(model.STD_LOW_RIGHT_LAMP_LEFT_LIMIT, model.STD_LOW_RIGHT_LAMP_RIGHT_LIMIT, model.STD_LOW_RIGHT_LAMP_HIGH_LIMIT, model.STD_LOW_RIGHT_LAMP_LOW_LIMIT);
            }
        }

        private void OnResultMessage(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnResultMessage), data);
                return;
            }

            var msg = data as HLT_RESULT_MSG;
            if (msg == null) return;

            if (msg.Show)
            {
                ShowResultForm(msg.HighResult, msg.LowResult);
            }
            else
            {
                HideResultForm();
            }
        }

        private void ShowResultForm(DB_RESULT? highResult, DB_RESULT? lowResult)
        {
            if (_resultForm == null)
            {
                _resultForm = new Frm_HLTResult();
                _resultForm.TopLevel = false;
                _resultForm.FormBorderStyle = FormBorderStyle.None;
                _resultForm.Dock = DockStyle.Fill;
                this.Controls.Add(_resultForm);
            }

            _resultForm.ShowReport(highResult, lowResult);
            _resultForm.BringToFront();
            _resultForm.Show();
        }

        private void HideResultForm()
        {
            if (_resultForm != null && _resultForm.Visible)
            {
                _resultForm.Hide();
            }
        }

        private void BTN_TEST_Click(object sender, EventArgs e)
        {
            crossControl.SetCrossPosition(400, 400);
        }

        private void BTN_ZERO_Click(object sender, EventArgs e)
        {
            crossControl.SetCrossPosition(0, 0);
        }

        private void Frm_WorkerHLT_FormClosing(object sender, FormClosingEventArgs e)
        {
            Broker.HLTBroker.Unsubscribe(Topics.HLT.Msg, UpdateMessage);
            Broker.HLTBroker.Unsubscribe(Topics.HLT.Result, OnResultMessage);
        }
    }
}
