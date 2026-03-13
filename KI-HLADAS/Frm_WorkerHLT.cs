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
        public Frm_WorkerHLT()
		{
			InitializeComponent();
            
            Broker.HLTBroker.Subscribe(Topics.HLT.Msg, UpdateMessage);
        }

        private void Frm_WorkerHLT_Load(object sender, EventArgs e)
        {
            Width = 1400;
            Height = 920;

            //Width = 1200;
            //Height = 860;

            //FormBorderStyle = FormBorderStyle.FixedSingle;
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
                int xPos;
                int yPos;
                int.TryParse(msg.XPos, out xPos);
                int.TryParse(msg.YPos, out yPos);
                crossControl.SetCrossPosition(xPos, yPos);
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
        }
    }
}
