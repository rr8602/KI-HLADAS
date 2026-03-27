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

        public Frm_WorkerHLT()
		{
			InitializeComponent();

            Broker.HLTBroker.Subscribe(Topics.HLT.Msg, UpdateMessage);
            Broker.HLTBroker.Subscribe(Topics.HLT.Result, OnResultMessage);
        }

        private void Frm_WorkerHLT_Load(object sender, EventArgs e)
        {
            Width = 1400;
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

            if(msg.Command == "Position")
            {
                float xPos;
                float yPos;
                float.TryParse(msg.XPos, out xPos);
                float.TryParse(msg.YPos, out yPos);
                crossControl.SetCrossPosition(xPos, yPos);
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

        private void ShowResultForm(HLT.Models.HLTInspectionResult highResult, HLT.Models.HLTInspectionResult lowResult)
        {
            if (_resultForm == null)
            {
                _resultForm = new Frm_HLTResult();
                _resultForm.TopLevel = false;
                _resultForm.FormBorderStyle = FormBorderStyle.None;
                _resultForm.Dock = DockStyle.Fill;
                _resultForm.HideMainButton();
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
            crossControl.SetCrossPosition(400,400);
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
