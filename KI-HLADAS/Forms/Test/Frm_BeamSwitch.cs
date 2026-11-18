using System;
using System.Drawing;
using System.Windows.Forms;

namespace KI_HLADAS
{
    public partial class Frm_BeamSwitch : Form
    {
        public Frm_BeamSwitch(string beamName)
        {
            InitializeComponent();
            ApplyBeamName(beamName);
        }

        private void ApplyBeamName(string beamName)
        {
            lblTitle.Text = beamName + " 전환";
            lblMessage.Text = beamName + "을 켠 후 확인을 눌러주세요.";
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var pen = new Pen(Color.FromArgb(200, 200, 200), 1))
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        }
    }
}
