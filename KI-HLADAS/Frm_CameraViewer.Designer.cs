namespace KI_HLADAS
{
    partial class Frm_CameraViewer
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabAlign = new System.Windows.Forms.TabPage();
            this.tabMeasure = new System.Windows.Forms.TabPage();
            this.picCameraView = new System.Windows.Forms.PictureBox();
            this.panelControls = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblCameraLabel = new System.Windows.Forms.Label();
            this.cboCamera = new System.Windows.Forms.ComboBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnDisconnect = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnRefreshCameras = new System.Windows.Forms.Button();
            this.lblConnectionStatus = new System.Windows.Forms.Label();
            this.tabControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCameraView)).BeginInit();
            this.panelControls.SuspendLayout();
            this.SuspendLayout();
            //
            // tabControl
            //
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabControl.Size = new System.Drawing.Size(1750, 30);
            this.tabControl.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.tabControl.TabPages.Add(this.tabAlign);
            this.tabControl.TabPages.Add(this.tabMeasure);
            this.tabControl.Appearance = System.Windows.Forms.TabAppearance.Buttons;
            this.tabControl.ItemSize = new System.Drawing.Size(200, 28);
            this.tabControl.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndexChanged += new System.EventHandler(this.tabControl_SelectedIndexChanged);
            //
            // tabAlign
            //
            this.tabAlign.Text = "정대 카메라";
            this.tabAlign.Name = "tabAlign";
            //
            // tabMeasure
            //
            this.tabMeasure.Text = "측정 카메라";
            this.tabMeasure.Name = "tabMeasure";
            //
            // picCameraView
            //
            this.picCameraView.BackColor = System.Drawing.Color.Black;
            this.picCameraView.Location = new System.Drawing.Point(0, 30);
            this.picCameraView.Size = new System.Drawing.Size(1320, 880);
            this.picCameraView.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picCameraView.Name = "picCameraView";
            //
            // panelControls
            //
            this.panelControls.BackColor = System.Drawing.Color.FromArgb(35, 35, 38);
            this.panelControls.Location = new System.Drawing.Point(1320, 30);
            this.panelControls.Size = new System.Drawing.Size(430, 880);
            this.panelControls.Name = "panelControls";
            this.panelControls.Controls.Add(this.lblTitle);
            this.panelControls.Controls.Add(this.lblCameraLabel);
            this.panelControls.Controls.Add(this.cboCamera);
            this.panelControls.Controls.Add(this.btnRefreshCameras);
            this.panelControls.Controls.Add(this.btnConnect);
            this.panelControls.Controls.Add(this.btnDisconnect);
            this.panelControls.Controls.Add(this.btnStart);
            this.panelControls.Controls.Add(this.btnStop);
            this.panelControls.Controls.Add(this.lblConnectionStatus);
            //
            // lblTitle
            //
            this.lblTitle.Font = new System.Drawing.Font("맑은 고딕", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Size = new System.Drawing.Size(430, 50);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Text = "카메라 뷰어";
            this.lblTitle.Name = "lblTitle";
            //
            // lblCameraLabel
            //
            this.lblCameraLabel.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblCameraLabel.ForeColor = System.Drawing.Color.LightGray;
            this.lblCameraLabel.Location = new System.Drawing.Point(20, 70);
            this.lblCameraLabel.Size = new System.Drawing.Size(120, 25);
            this.lblCameraLabel.Text = "카메라 선택";
            this.lblCameraLabel.Name = "lblCameraLabel";
            //
            // cboCamera
            //
            this.cboCamera.Font = new System.Drawing.Font("맑은 고딕", 11F);
            this.cboCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCamera.Location = new System.Drawing.Point(20, 100);
            this.cboCamera.Size = new System.Drawing.Size(310, 30);
            this.cboCamera.Name = "cboCamera";
            //
            // btnRefreshCameras
            //
            this.btnRefreshCameras.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefreshCameras.ForeColor = System.Drawing.Color.White;
            this.btnRefreshCameras.BackColor = System.Drawing.Color.FromArgb(80, 80, 85);
            this.btnRefreshCameras.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshCameras.FlatAppearance.BorderSize = 0;
            this.btnRefreshCameras.Location = new System.Drawing.Point(340, 100);
            this.btnRefreshCameras.Size = new System.Drawing.Size(70, 30);
            this.btnRefreshCameras.Text = "새로고침";
            this.btnRefreshCameras.Name = "btnRefreshCameras";
            this.btnRefreshCameras.Click += new System.EventHandler(this.btnRefreshCameras_Click);
            //
            // btnConnect
            //
            this.btnConnect.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.btnConnect.ForeColor = System.Drawing.Color.White;
            this.btnConnect.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnect.FlatAppearance.BorderSize = 0;
            this.btnConnect.Location = new System.Drawing.Point(20, 160);
            this.btnConnect.Size = new System.Drawing.Size(190, 55);
            this.btnConnect.Text = "연결";
            this.btnConnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            //
            // btnDisconnect
            //
            this.btnDisconnect.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.btnDisconnect.ForeColor = System.Drawing.Color.White;
            this.btnDisconnect.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnDisconnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisconnect.FlatAppearance.BorderSize = 0;
            this.btnDisconnect.Location = new System.Drawing.Point(220, 160);
            this.btnDisconnect.Size = new System.Drawing.Size(190, 55);
            this.btnDisconnect.Text = "해제";
            this.btnDisconnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDisconnect.Enabled = false;
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
            //
            // btnStart
            //
            this.btnStart.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.Location = new System.Drawing.Point(20, 240);
            this.btnStart.Size = new System.Drawing.Size(190, 55);
            this.btnStart.Text = "START";
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.Enabled = false;
            this.btnStart.Name = "btnStart";
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            //
            // btnStop
            //
            this.btnStop.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.btnStop.ForeColor = System.Drawing.Color.White;
            this.btnStop.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStop.FlatAppearance.BorderSize = 0;
            this.btnStop.Location = new System.Drawing.Point(220, 240);
            this.btnStop.Size = new System.Drawing.Size(190, 55);
            this.btnStop.Text = "STOP";
            this.btnStop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStop.Enabled = false;
            this.btnStop.Name = "btnStop";
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            //
            // lblConnectionStatus
            //
            this.lblConnectionStatus.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblConnectionStatus.ForeColor = System.Drawing.Color.Gray;
            this.lblConnectionStatus.BackColor = System.Drawing.Color.FromArgb(25, 25, 28);
            this.lblConnectionStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblConnectionStatus.Location = new System.Drawing.Point(20, 320);
            this.lblConnectionStatus.Size = new System.Drawing.Size(390, 40);
            this.lblConnectionStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblConnectionStatus.Text = "연결 안됨";
            this.lblConnectionStatus.Name = "lblConnectionStatus";
            //
            // Frm_CameraViewer
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1750, 910);
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Controls.Add(this.panelControls);
            this.Controls.Add(this.picCameraView);
            this.Controls.Add(this.tabControl);
            this.Name = "Frm_CameraViewer";
            this.Text = "Camera Viewer";
            this.Load += new System.EventHandler(this.Frm_CameraViewer_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Frm_CameraViewer_FormClosing);
            this.tabControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCameraView)).EndInit();
            this.panelControls.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabAlign;
        private System.Windows.Forms.TabPage tabMeasure;
        private System.Windows.Forms.PictureBox picCameraView;
        private System.Windows.Forms.Panel panelControls;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCameraLabel;
        private System.Windows.Forms.ComboBox cboCamera;
        private System.Windows.Forms.Button btnRefreshCameras;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label lblConnectionStatus;
    }
}
