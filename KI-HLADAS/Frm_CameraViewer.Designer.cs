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
            this.lblConnectionStatus = new System.Windows.Forms.Label();
            this.btnOffsetAdjust = new System.Windows.Forms.Button();
            this.btnLaserOff = new System.Windows.Forms.Button();
            this.btnLaserOn = new System.Windows.Forms.Button();
            this.tabControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCameraView)).BeginInit();
            this.panelControls.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Appearance = System.Windows.Forms.TabAppearance.Buttons;
            this.tabControl.Controls.Add(this.tabAlign);
            this.tabControl.Controls.Add(this.tabMeasure);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabControl.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.tabControl.ItemSize = new System.Drawing.Size(200, 28);
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1750, 24);
            this.tabControl.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControl.TabIndex = 2;
            this.tabControl.SelectedIndexChanged += new System.EventHandler(this.tabControl_SelectedIndexChanged);
            // 
            // tabAlign
            // 
            this.tabAlign.Location = new System.Drawing.Point(4, 32);
            this.tabAlign.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabAlign.Name = "tabAlign";
            this.tabAlign.Size = new System.Drawing.Size(1742, 0);
            this.tabAlign.TabIndex = 0;
            this.tabAlign.Text = "정대 카메라";
            // 
            // tabMeasure
            // 
            this.tabMeasure.Location = new System.Drawing.Point(4, 32);
            this.tabMeasure.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabMeasure.Name = "tabMeasure";
            this.tabMeasure.Size = new System.Drawing.Size(1742, 0);
            this.tabMeasure.TabIndex = 1;
            this.tabMeasure.Text = "측정 카메라";
            // 
            // picCameraView
            // 
            this.picCameraView.BackColor = System.Drawing.Color.Black;
            this.picCameraView.Location = new System.Drawing.Point(0, 24);
            this.picCameraView.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picCameraView.Name = "picCameraView";
            this.picCameraView.Size = new System.Drawing.Size(1320, 704);
            this.picCameraView.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picCameraView.TabIndex = 1;
            this.picCameraView.TabStop = false;
            // 
            // panelControls
            // 
            this.panelControls.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(38)))));
            this.panelControls.Controls.Add(this.lblTitle);
            this.panelControls.Controls.Add(this.lblConnectionStatus);
            this.panelControls.Controls.Add(this.btnOffsetAdjust);
            this.panelControls.Controls.Add(this.btnLaserOn);
            this.panelControls.Controls.Add(this.btnLaserOff);
            this.panelControls.Location = new System.Drawing.Point(1320, 24);
            this.panelControls.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelControls.Name = "panelControls";
            this.panelControls.Size = new System.Drawing.Size(430, 704);
            this.panelControls.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.lblTitle.Font = new System.Drawing.Font("맑은 고딕", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(430, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "카메라 뷰어";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblConnectionStatus
            // 
            this.lblConnectionStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblConnectionStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblConnectionStatus.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblConnectionStatus.ForeColor = System.Drawing.Color.Gray;
            this.lblConnectionStatus.Location = new System.Drawing.Point(17, 57);
            this.lblConnectionStatus.Name = "lblConnectionStatus";
            this.lblConnectionStatus.Size = new System.Drawing.Size(390, 32);
            this.lblConnectionStatus.TabIndex = 7;
            this.lblConnectionStatus.Text = "연결 안됨";
            this.lblConnectionStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnOffsetAdjust
            // 
            this.btnOffsetAdjust.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(85)))));
            this.btnOffsetAdjust.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOffsetAdjust.FlatAppearance.BorderSize = 0;
            this.btnOffsetAdjust.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOffsetAdjust.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.btnOffsetAdjust.ForeColor = System.Drawing.Color.White;
            this.btnOffsetAdjust.Location = new System.Drawing.Point(17, 102);
            this.btnOffsetAdjust.Name = "btnOffsetAdjust";
            this.btnOffsetAdjust.Size = new System.Drawing.Size(390, 40);
            this.btnOffsetAdjust.TabIndex = 8;
            this.btnOffsetAdjust.Text = "오프셋 조정";
            this.btnOffsetAdjust.UseVisualStyleBackColor = false;
            this.btnOffsetAdjust.Click += new System.EventHandler(this.btnOffsetAdjust_Click);
            // 
            // btnLaserOff
            // 
            this.btnLaserOff.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(85)))));
            this.btnLaserOff.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLaserOff.FlatAppearance.BorderSize = 0;
            this.btnLaserOff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLaserOff.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.btnLaserOff.ForeColor = System.Drawing.Color.White;
            this.btnLaserOff.Location = new System.Drawing.Point(217, 102);
            this.btnLaserOff.Name = "btnLaserOff";
            this.btnLaserOff.Size = new System.Drawing.Size(190, 40);
            this.btnLaserOff.TabIndex = 10;
            this.btnLaserOff.Text = "Laser OFF";
            this.btnLaserOff.UseVisualStyleBackColor = false;
            this.btnLaserOff.Click += new System.EventHandler(this.btnLaserOff_Click);
            // 
            // btnLaserOn
            // 
            this.btnLaserOn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(60)))));
            this.btnLaserOn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLaserOn.FlatAppearance.BorderSize = 0;
            this.btnLaserOn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLaserOn.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.btnLaserOn.ForeColor = System.Drawing.Color.White;
            this.btnLaserOn.Location = new System.Drawing.Point(17, 102);
            this.btnLaserOn.Name = "btnLaserOn";
            this.btnLaserOn.Size = new System.Drawing.Size(190, 40);
            this.btnLaserOn.TabIndex = 9;
            this.btnLaserOn.Text = "Laser ON";
            this.btnLaserOn.UseVisualStyleBackColor = false;
            this.btnLaserOn.Click += new System.EventHandler(this.btnLaserOn_Click);
            // 
            // Frm_CameraViewer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(1750, 728);
            this.Controls.Add(this.panelControls);
            this.Controls.Add(this.picCameraView);
            this.Controls.Add(this.tabControl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Frm_CameraViewer";
            this.Text = "Camera Viewer";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Frm_CameraViewer_FormClosing);
            this.Load += new System.EventHandler(this.Frm_CameraViewer_Load);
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
        private System.Windows.Forms.Label lblConnectionStatus;
        private System.Windows.Forms.Button btnOffsetAdjust;
        private System.Windows.Forms.Button btnLaserOn;
        private System.Windows.Forms.Button btnLaserOff;
    }
}
