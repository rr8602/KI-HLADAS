namespace KI_HLADAS
{
    partial class Frm_CalibrationHLT
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            this.components = new System.ComponentModel.Container();

            this.picCameraView = new KI_HLADAS.HLT.DoubleBufferedPictureBox();
            this.panelInfo = new System.Windows.Forms.Panel();
            this.lblHotPoint = new System.Windows.Forms.Label();
            this.lblPixelValue = new System.Windows.Forms.Label();
            this.lblCandelaValue = new System.Windows.Forms.Label();

            this.panelRight = new System.Windows.Forms.Panel();
            this.panelRightBottom = new System.Windows.Forms.Panel();
            this.tabCalibration = new System.Windows.Forms.TabControl();
            this.tabHigh = new System.Windows.Forms.TabPage();
            this.tabLow = new System.Windows.Forms.TabPage();

            this.grpHighCD = new System.Windows.Forms.GroupBox();
            this.btnHighCDZero = new System.Windows.Forms.Button();
            this.grpHighAngle = new System.Windows.Forms.GroupBox();
            this.btnHighAngleZero = new System.Windows.Forms.Button();
            this.btnHighAngleL1 = new System.Windows.Forms.Button();
            this.btnHighAngleL2 = new System.Windows.Forms.Button();
            this.btnHighAngleR1 = new System.Windows.Forms.Button();
            this.btnHighAngleR2 = new System.Windows.Forms.Button();
            this.btnHighAngleU1 = new System.Windows.Forms.Button();
            this.btnHighAngleU2 = new System.Windows.Forms.Button();
            this.btnHighAngleD1 = new System.Windows.Forms.Button();
            this.btnHighAngleD2 = new System.Windows.Forms.Button();

            this.grpLowCD = new System.Windows.Forms.GroupBox();
            this.btnLowCDZero = new System.Windows.Forms.Button();
            this.grpLowAngle = new System.Windows.Forms.GroupBox();
            this.btnLowAngleZero = new System.Windows.Forms.Button();
            this.btnLowAngleL1 = new System.Windows.Forms.Button();
            this.btnLowAngleL2 = new System.Windows.Forms.Button();
            this.btnLowAngleR1 = new System.Windows.Forms.Button();
            this.btnLowAngleR2 = new System.Windows.Forms.Button();
            this.btnLowAngleU1 = new System.Windows.Forms.Button();
            this.btnLowAngleU2 = new System.Windows.Forms.Button();
            this.btnLowAngleD1 = new System.Windows.Forms.Button();
            this.btnLowAngleD2 = new System.Windows.Forms.Button();

            this.btnSave = new System.Windows.Forms.Button();
            this.btnInitialize = new System.Windows.Forms.Button();

            this.btnHighCD = new System.Windows.Forms.Button[10];
            this.btnLowCD = new System.Windows.Forms.Button[10];
            this.btnHighCD[0] = new System.Windows.Forms.Button();
            this.btnHighCD[1] = new System.Windows.Forms.Button();
            this.btnHighCD[2] = new System.Windows.Forms.Button();
            this.btnHighCD[3] = new System.Windows.Forms.Button();
            this.btnHighCD[4] = new System.Windows.Forms.Button();
            this.btnHighCD[5] = new System.Windows.Forms.Button();
            this.btnHighCD[6] = new System.Windows.Forms.Button();
            this.btnHighCD[7] = new System.Windows.Forms.Button();
            this.btnHighCD[8] = new System.Windows.Forms.Button();
            this.btnHighCD[9] = new System.Windows.Forms.Button();
            this.btnLowCD[0] = new System.Windows.Forms.Button();
            this.btnLowCD[1] = new System.Windows.Forms.Button();
            this.btnLowCD[2] = new System.Windows.Forms.Button();
            this.btnLowCD[3] = new System.Windows.Forms.Button();
            this.btnLowCD[4] = new System.Windows.Forms.Button();
            this.btnLowCD[5] = new System.Windows.Forms.Button();
            this.btnLowCD[6] = new System.Windows.Forms.Button();
            this.btnLowCD[7] = new System.Windows.Forms.Button();
            this.btnLowCD[8] = new System.Windows.Forms.Button();
            this.btnLowCD[9] = new System.Windows.Forms.Button();

            this.timerUpdate = new System.Windows.Forms.Timer(this.components);

            ((System.ComponentModel.ISupportInitialize)(this.picCameraView)).BeginInit();
            this.panelInfo.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.panelRightBottom.SuspendLayout();
            this.tabCalibration.SuspendLayout();
            this.tabHigh.SuspendLayout();
            this.tabLow.SuspendLayout();
            this.grpHighCD.SuspendLayout();
            this.grpHighAngle.SuspendLayout();
            this.grpLowCD.SuspendLayout();
            this.grpLowAngle.SuspendLayout();
            this.SuspendLayout();

            // panelRight
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelRight.Width = 450;
            this.panelRight.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.panelRight.Padding = new System.Windows.Forms.Padding(5);
            this.panelRight.Controls.Add(this.tabCalibration);
            this.panelRight.Controls.Add(this.panelRightBottom);
            this.panelRight.Name = "panelRight";

            // panelRightBottom
            this.panelRightBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelRightBottom.Height = 56;
            this.panelRightBottom.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.panelRightBottom.Padding = new System.Windows.Forms.Padding(5, 8, 5, 5);
            this.panelRightBottom.Controls.Add(this.btnSave);
            this.panelRightBottom.Controls.Add(this.btnInitialize);
            this.panelRightBottom.Name = "panelRightBottom";

            // panelInfo
            this.panelInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelInfo.Height = 55;
            this.panelInfo.BackColor = System.Drawing.Color.FromArgb(35, 35, 38);
            this.panelInfo.Controls.Add(this.lblHotPoint);
            this.panelInfo.Controls.Add(this.lblPixelValue);
            this.panelInfo.Controls.Add(this.lblCandelaValue);
            this.panelInfo.Name = "panelInfo";

            // picCameraView (Dock=Fill, SizeMode=Zoom)
            this.picCameraView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picCameraView.BackColor = System.Drawing.Color.Black;
            this.picCameraView.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCameraView.Name = "picCameraView";
            this.picCameraView.TabStop = false;

            // lblHotPoint
            this.lblHotPoint.Location = new System.Drawing.Point(10, 5);
            this.lblHotPoint.Size = new System.Drawing.Size(250, 22);
            this.lblHotPoint.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblHotPoint.ForeColor = System.Drawing.Color.Cyan;
            this.lblHotPoint.Text = "Hot Point: (-, -)";
            this.lblHotPoint.Name = "lblHotPoint";

            // lblPixelValue
            this.lblPixelValue.Location = new System.Drawing.Point(10, 30);
            this.lblPixelValue.Size = new System.Drawing.Size(250, 22);
            this.lblPixelValue.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblPixelValue.ForeColor = System.Drawing.Color.Yellow;
            this.lblPixelValue.Text = "Pixel Value: -";
            this.lblPixelValue.Name = "lblPixelValue";

            // lblCandelaValue
            this.lblCandelaValue.Location = new System.Drawing.Point(280, 5);
            this.lblCandelaValue.Size = new System.Drawing.Size(280, 22);
            this.lblCandelaValue.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblCandelaValue.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblCandelaValue.Text = "Candela: - cd";
            this.lblCandelaValue.Name = "lblCandelaValue";

            // tabCalibration
            this.tabCalibration.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabCalibration.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.tabCalibration.TabPages.Add(this.tabHigh);
            this.tabCalibration.TabPages.Add(this.tabLow);
            this.tabCalibration.Name = "tabCalibration";

            // tabHigh
            this.tabHigh.Text = "상향등 (High)";
            this.tabHigh.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.tabHigh.Padding = new System.Windows.Forms.Padding(3);
            this.tabHigh.AutoScroll = true;
            this.tabHigh.Controls.Add(this.grpHighCD);
            this.tabHigh.Controls.Add(this.grpHighAngle);

            // tabLow
            this.tabLow.Text = "하향등 (Low)";
            this.tabLow.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.tabLow.Padding = new System.Windows.Forms.Padding(3);
            this.tabLow.AutoScroll = true;
            this.tabLow.Controls.Add(this.grpLowCD);
            this.tabLow.Controls.Add(this.grpLowAngle);

            // grpHighCD
            this.grpHighCD.Text = "광도 교정 (CD)";
            this.grpHighCD.Location = new System.Drawing.Point(6, 6);
            this.grpHighCD.Size = new System.Drawing.Size(410, 280);
            this.grpHighCD.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grpHighCD.ForeColor = System.Drawing.Color.White;
            this.grpHighCD.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.grpHighCD.Name = "grpHighCD";

            // grpHighAngle
            this.grpHighAngle.Text = "각도 교정 (Angle)";
            this.grpHighAngle.Location = new System.Drawing.Point(6, 292);
            this.grpHighAngle.Size = new System.Drawing.Size(410, 340);
            this.grpHighAngle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grpHighAngle.ForeColor = System.Drawing.Color.White;
            this.grpHighAngle.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.grpHighAngle.Name = "grpHighAngle";

            // grpLowCD
            this.grpLowCD.Text = "광도 교정 (CD)";
            this.grpLowCD.Location = new System.Drawing.Point(6, 6);
            this.grpLowCD.Size = new System.Drawing.Size(410, 280);
            this.grpLowCD.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grpLowCD.ForeColor = System.Drawing.Color.White;
            this.grpLowCD.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.grpLowCD.Name = "grpLowCD";

            // grpLowAngle
            this.grpLowAngle.Text = "각도 교정 (Angle)";
            this.grpLowAngle.Location = new System.Drawing.Point(6, 292);
            this.grpLowAngle.Size = new System.Drawing.Size(410, 340);
            this.grpLowAngle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grpLowAngle.ForeColor = System.Drawing.Color.White;
            this.grpLowAngle.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.grpLowAngle.Name = "grpLowAngle";

            // btnSave
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnSave.Size = new System.Drawing.Size(215, 42);
            this.btnSave.Text = "저장 (Save)";
            this.btnSave.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Name = "btnSave";

            // btnInitialize
            this.btnInitialize.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnInitialize.Size = new System.Drawing.Size(215, 42);
            this.btnInitialize.Text = "초기화 (Init)";
            this.btnInitialize.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.btnInitialize.ForeColor = System.Drawing.Color.White;
            this.btnInitialize.BackColor = System.Drawing.Color.FromArgb(80, 80, 85);
            this.btnInitialize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInitialize.FlatAppearance.BorderSize = 0;
            this.btnInitialize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInitialize.Name = "btnInitialize";

            // timerUpdate
            this.timerUpdate.Interval = 300;

            // Frm_CalibrationHLT
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1710, 850);
            this.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.ForeColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Controls.Add(this.picCameraView);
            this.Controls.Add(this.panelInfo);
            this.Controls.Add(this.panelRight);
            this.Name = "Frm_CalibrationHLT";
            this.Text = "Frm_CalibrationHLT";
            this.Load += new System.EventHandler(this.Frm_CalibrationHLT_Load);

            ((System.ComponentModel.ISupportInitialize)(this.picCameraView)).EndInit();
            this.panelInfo.ResumeLayout(false);
            this.panelRightBottom.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            this.tabCalibration.ResumeLayout(false);
            this.tabHigh.ResumeLayout(false);
            this.tabLow.ResumeLayout(false);
            this.grpHighCD.ResumeLayout(false);
            this.grpHighAngle.ResumeLayout(false);
            this.grpLowCD.ResumeLayout(false);
            this.grpLowAngle.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private KI_HLADAS.HLT.DoubleBufferedPictureBox picCameraView;
        private System.Windows.Forms.Panel panelInfo;
        private System.Windows.Forms.Label lblHotPoint;
        private System.Windows.Forms.Label lblPixelValue;
        private System.Windows.Forms.Label lblCandelaValue;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Panel panelRightBottom;
        private System.Windows.Forms.TabControl tabCalibration;
        private System.Windows.Forms.TabPage tabHigh;
        private System.Windows.Forms.TabPage tabLow;
        private System.Windows.Forms.GroupBox grpHighCD;
        private System.Windows.Forms.Button btnHighCDZero;
        private System.Windows.Forms.Button[] btnHighCD;
        private System.Windows.Forms.GroupBox grpHighAngle;
        private System.Windows.Forms.Button btnHighAngleZero;
        private System.Windows.Forms.Button btnHighAngleL1;
        private System.Windows.Forms.Button btnHighAngleL2;
        private System.Windows.Forms.Button btnHighAngleR1;
        private System.Windows.Forms.Button btnHighAngleR2;
        private System.Windows.Forms.Button btnHighAngleU1;
        private System.Windows.Forms.Button btnHighAngleU2;
        private System.Windows.Forms.Button btnHighAngleD1;
        private System.Windows.Forms.Button btnHighAngleD2;
        private System.Windows.Forms.GroupBox grpLowCD;
        private System.Windows.Forms.Button btnLowCDZero;
        private System.Windows.Forms.Button[] btnLowCD;
        private System.Windows.Forms.GroupBox grpLowAngle;
        private System.Windows.Forms.Button btnLowAngleZero;
        private System.Windows.Forms.Button btnLowAngleL1;
        private System.Windows.Forms.Button btnLowAngleL2;
        private System.Windows.Forms.Button btnLowAngleR1;
        private System.Windows.Forms.Button btnLowAngleR2;
        private System.Windows.Forms.Button btnLowAngleU1;
        private System.Windows.Forms.Button btnLowAngleU2;
        private System.Windows.Forms.Button btnLowAngleD1;
        private System.Windows.Forms.Button btnLowAngleD2;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnInitialize;
        private System.Windows.Forms.Timer timerUpdate;
    }
}
