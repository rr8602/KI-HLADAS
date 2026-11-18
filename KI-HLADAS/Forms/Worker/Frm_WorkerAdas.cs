using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using KI_HLADAS.Messaging;

namespace KI_HLADAS
{

    public struct ADAS_CAMERA_MSG
    {
        public String Command;              // "Status"
        public String FoeX;                 //Yaw (FoeX): 좌우 방향 각도 (pixels)
        public String FoeY;                 //Horizon (FoeY): 수평선 위치 (pixels)
        public String RollAngle;            //Roll Angle: 회전 각도 (radians → degree 변환 필요)
        public String CameraHeight;         //Camera Height: 카메라 높이 (cm)
        public String Status;               //Status: 캘리브레이션 성공 여부 (0xAA = 성공)
    }
    public struct ADAS_RADAR_MSG
    {
        public String Command;              // "Status"
        public String Elevation;            //상하 각도 (degree)
        public String AzimuthNear;          //좌우 각도(degree)
        public String AzimuthFar;           //좌우 각도(degree)
        public String AlignCurrent;         // 각 모드별 정렬 값
        public String AlignEOL;             // 각 모드별 정렬 값
        public String AlignAutomatic;       // 각 모드별 정렬 값
        public String AlignService;         // 각 모드별 정렬 값
    }
    public partial class Frm_WorkerAdas : Form
    {
        private Point mousePoint;

        public Frm_WorkerAdas()
        {
            InitializeComponent();
            Broker.HLTBroker.Subscribe(Topics.ADAS.Camera, OnCameraMessage);
            Broker.HLTBroker.Subscribe(Topics.ADAS.Radar, OnRadarMessage);
        }
        protected override CreateParams CreateParams
        {
            get
            {
                const int WS_CAPTION = 0x00C00000;
                CreateParams cp = base.CreateParams;
                cp.Style &= ~WS_CAPTION;
                return cp;
            }
        }
        private void Frm_WorkerAdas_Load(object sender, EventArgs e)
        {
        }
        private void OnCameraMessage(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnCameraMessage), data);
                return;
            }
            ADAS_CAMERA_MSG msg = (ADAS_CAMERA_MSG)data;

            if (msg.Command == "Status")
            {
                lblFoeX.Text = msg.FoeX;
                lblFoeY.Text = msg.FoeY;
                lblRollAngle.Text = msg.RollAngle;
                lblCameraHeight.Text = msg.CameraHeight;
                lblStatus.Text = msg.Status;
            }
        }
        private void OnRadarMessage(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnRadarMessage), data);
                return;
            }
            ADAS_RADAR_MSG msg = (ADAS_RADAR_MSG)data;

            if (msg.Command == "Status")
            {
                lblElevation.Text = msg.Elevation;
                lblAzimuthNear.Text = msg.AzimuthNear;
                lblAzimuthFar.Text = msg.AzimuthFar;
                lblAlignCurrent.Text = msg.AlignCurrent;
                lblAlignEOL.Text = msg.AlignEOL;
                lblAlignAutomatic.Text = msg.AlignAutomatic;
                lblAlignService.Text = msg.AlignService;

            }
        }

        private void Frm_WorkerAdas_MouseMove(object sender, MouseEventArgs e)
        {
            if ((e.Button & MouseButtons.Left) == MouseButtons.Left)
            {
                Location = new Point(Left - (mousePoint.X - e.X), Top - (mousePoint.Y - e.Y));
            }

        }

        private void Frm_WorkerAdas_MouseDown(object sender, MouseEventArgs e)
        {
            mousePoint = new Point(e.X, e.Y);

        }

        private void Frm_WorkerAdas_FormClosing(object sender, FormClosingEventArgs e)
        {
            Broker.HLTBroker.Unsubscribe(Topics.ADAS.Camera, OnCameraMessage);
            Broker.HLTBroker.Unsubscribe(Topics.ADAS.Radar, OnRadarMessage);
        }
    }
}
