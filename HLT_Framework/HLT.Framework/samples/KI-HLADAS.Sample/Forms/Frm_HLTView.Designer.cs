namespace KI_HLADAS.Sample.Forms
{
    partial class Frm_HLTView
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblStepInfo = new System.Windows.Forms.Label();
            this.lblPhase = new System.Windows.Forms.Label();
            this.panelCamera = new System.Windows.Forms.Panel();
            this.picCamera = new System.Windows.Forms.PictureBox();
            this.panelControls = new System.Windows.Forms.Panel();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnStopView = new System.Windows.Forms.Button();
            this.btnBackToAlign = new System.Windows.Forms.Button();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.panelTop.SuspendLayout();
            this.panelCamera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCamera)).BeginInit();
            this.panelControls.SuspendLayout();
            this.SuspendLayout();

            // panelTop
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(35, 35, 45);
            this.panelTop.Controls.Add(this.lblPageTitle);
            this.panelTop.Controls.Add(this.lblStepInfo);
            this.panelTop.Controls.Add(this.lblPhase);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Size = new System.Drawing.Size(1720, 50);

            // lblPageTitle
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("맑은 고딕", 16F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.White;
            this.lblPageTitle.Location = new System.Drawing.Point(15, 10);
            this.lblPageTitle.Text = "HLT View";

            // lblStepInfo
            this.lblStepInfo.AutoSize = true;
            this.lblStepInfo.Font = new System.Drawing.Font("맑은 고딕", 12F);
            this.lblStepInfo.ForeColor = System.Drawing.Color.Yellow;
            this.lblStepInfo.Location = new System.Drawing.Point(200, 15);
            this.lblStepInfo.Text = "";

            // lblPhase
            this.lblPhase.AutoSize = true;
            this.lblPhase.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblPhase.ForeColor = System.Drawing.Color.Cyan;
            this.lblPhase.Location = new System.Drawing.Point(600, 15);
            this.lblPhase.Text = "IDLE";

            // panelCamera
            this.panelCamera.Controls.Add(this.picCamera);
            this.panelCamera.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCamera.Location = new System.Drawing.Point(0, 50);

            // picCamera
            this.picCamera.BackColor = System.Drawing.Color.Black;
            this.picCamera.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picCamera.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            // panelControls
            this.panelControls.BackColor = System.Drawing.Color.FromArgb(40, 40, 50);
            this.panelControls.Controls.Add(this.btnNext);
            this.panelControls.Controls.Add(this.btnStopView);
            this.panelControls.Controls.Add(this.btnBackToAlign);
            this.panelControls.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelControls.Size = new System.Drawing.Size(1720, 60);

            // btnNext
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(15, 10);
            this.btnNext.Size = new System.Drawing.Size(150, 40);
            this.btnNext.Text = "다음";
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);

            // btnStopView
            this.btnStopView.BackColor = System.Drawing.Color.FromArgb(180, 0, 0);
            this.btnStopView.FlatAppearance.BorderSize = 0;
            this.btnStopView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStopView.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnStopView.ForeColor = System.Drawing.Color.White;
            this.btnStopView.Location = new System.Drawing.Point(175, 10);
            this.btnStopView.Size = new System.Drawing.Size(150, 40);
            this.btnStopView.Text = "정지";
            this.btnStopView.Click += new System.EventHandler(this.btnStopView_Click);

            // btnBackToAlign
            this.btnBackToAlign.BackColor = System.Drawing.Color.FromArgb(100, 100, 0);
            this.btnBackToAlign.FlatAppearance.BorderSize = 0;
            this.btnBackToAlign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackToAlign.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnBackToAlign.ForeColor = System.Drawing.Color.White;
            this.btnBackToAlign.Location = new System.Drawing.Point(335, 10);
            this.btnBackToAlign.Size = new System.Drawing.Size(170, 40);
            this.btnBackToAlign.Text = "정대로 돌아가기";
            this.btnBackToAlign.Click += new System.EventHandler(this.btnBackToAlign_Click);

            // txtLog
            this.txtLog.BackColor = System.Drawing.Color.FromArgb(20, 20, 25);
            this.txtLog.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtLog.ForeColor = System.Drawing.Color.LightGray;
            this.txtLog.Multiline = true;
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(1720, 120);

            // Frm_HLTView
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.ClientSize = new System.Drawing.Size(1720, 1041);
            this.Controls.Add(this.panelCamera);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.panelControls);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelCamera.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCamera)).EndInit();
            this.panelControls.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblStepInfo;
        private System.Windows.Forms.Label lblPhase;
        private System.Windows.Forms.Panel panelCamera;
        private System.Windows.Forms.PictureBox picCamera;
        private System.Windows.Forms.Panel panelControls;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnStopView;
        private System.Windows.Forms.Button btnBackToAlign;
        private System.Windows.Forms.TextBox txtLog;
    }
}
