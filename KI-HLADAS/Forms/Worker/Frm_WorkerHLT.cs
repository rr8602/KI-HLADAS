using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using KI_HLADAS.HLT;
using KI_HLADAS.Messaging;
using KI_HLADAS.Models;

namespace KI_HLADAS
{
    public partial class Frm_WorkerHLT : Form
    {
        private CrossControl crossControl;
        private Frm_HLTResult _resultForm;
        private Timer _timer_aligncopy;
        private readonly HLTController _hlt;
        public Frm_WorkerHLT()
            : this(Program.Services.GetService<HLTController>()) { }

        public Frm_WorkerHLT(HLTController hlt)
        {
            InitializeComponent();
            _hlt = hlt;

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
            HltStatusMessage msg = (HltStatusMessage)data;

            if (msg.Command == "Position")
            {
                if (!msg.IsValid)
                {
                    crossControl.IsActive = false;
                    crossControl.Invalidate();
                    return;
                }

                float xPos;
                float yPos;
                float.TryParse(msg.XPosCM, out xPos);
                float.TryParse(msg.YPosCM, out yPos);
                crossControl.IsActive = true;
                crossControl.SetCrossPosition(xPos, yPos);

                UpdatePassRange(msg.BeamType);
            }
        }

        private string _lastPassRangeKey = "";
        private void UpdatePassRange(string beamType)
        {
            if (_hlt == null) return;
            var model = _hlt.CurrentModel;
            var side = _hlt.CurrentSide;

            string key = beamType + "_" + side;
            if (key == _lastPassRangeKey) return;
            _lastPassRangeKey = key;
            crossControl.IsHighBeam = (beamType == "High");

            bool isHigh = (beamType == "High");
            bool isLeft = (side == LampSide.Left);
            var spec = model.GetJudgment(isHigh, isLeft);
            crossControl.SetPassRange(spec.LeftLimit, spec.RightLimit, spec.HighLimit, spec.LowLimit);
        }

        private void OnResultMessage(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnResultMessage), data);
                return;
            }

            var msg = data as HltResultMessage;
            if (msg == null) return;

            if (msg.Show)
            {
                ShowResultForm(msg.Result);
            }
            else
            {
                HideResultForm();
            }
        }

        private void ShowResultForm(HltResult result)
        {
            if (_resultForm == null)
            {
                _resultForm = new Frm_HLTResult();
                _resultForm.TopLevel = false;
                _resultForm.FormBorderStyle = FormBorderStyle.None;
                _resultForm.Dock = DockStyle.Fill;
                this.Controls.Add(_resultForm);
            }

            _resultForm.ShowReport(result);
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

        private void Frm_WorkerHLT_FormClosing(object sender, FormClosingEventArgs e)
        {
            Broker.HLTBroker.Unsubscribe(Topics.HLT.Msg, UpdateMessage);
            Broker.HLTBroker.Unsubscribe(Topics.HLT.Result, OnResultMessage);
        }
    }
}
