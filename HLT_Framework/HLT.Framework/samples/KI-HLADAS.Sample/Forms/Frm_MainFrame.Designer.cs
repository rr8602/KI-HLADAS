namespace KI_HLADAS.Sample.Forms
{
    partial class Frm_MainFrame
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
            this.panelMenu = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnTest = new System.Windows.Forms.Button();
            this.btnHLT = new System.Windows.Forms.Button();
            this.btnConfig = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.panelContent = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.panelMenu.SuspendLayout();
            this.SuspendLayout();

            // panelMenu
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(25, 25, 35);
            this.panelMenu.Controls.Add(this.lblTitle);
            this.panelMenu.Controls.Add(this.btnTest);
            this.panelMenu.Controls.Add(this.btnHLT);
            this.panelMenu.Controls.Add(this.btnConfig);
            this.panelMenu.Controls.Add(this.lblStatus);
            this.panelMenu.Controls.Add(this.btnExit);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Size = new System.Drawing.Size(200, 1041);

            // lblTitle
            this.lblTitle.Font = new System.Drawing.Font("맑은 고딕", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(10, 15);
            this.lblTitle.Size = new System.Drawing.Size(180, 40);
            this.lblTitle.Text = "HLT Sample";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // btnTest
            this.btnTest.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnTest.FlatAppearance.BorderSize = 0;
            this.btnTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTest.Font = new System.Drawing.Font("맑은 고딕", 13F, System.Drawing.FontStyle.Bold);
            this.btnTest.ForeColor = System.Drawing.Color.White;
            this.btnTest.Location = new System.Drawing.Point(10, 80);
            this.btnTest.Size = new System.Drawing.Size(180, 55);
            this.btnTest.Text = "테스트";
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);

            // btnHLT
            this.btnHLT.BackColor = System.Drawing.Color.FromArgb(60, 60, 70);
            this.btnHLT.FlatAppearance.BorderSize = 0;
            this.btnHLT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHLT.Font = new System.Drawing.Font("맑은 고딕", 13F, System.Drawing.FontStyle.Bold);
            this.btnHLT.ForeColor = System.Drawing.Color.White;
            this.btnHLT.Location = new System.Drawing.Point(10, 145);
            this.btnHLT.Size = new System.Drawing.Size(180, 55);
            this.btnHLT.Text = "HLT";
            this.btnHLT.Click += new System.EventHandler(this.btnHLT_Click);

            // btnConfig
            this.btnConfig.BackColor = System.Drawing.Color.FromArgb(60, 60, 70);
            this.btnConfig.FlatAppearance.BorderSize = 0;
            this.btnConfig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfig.Font = new System.Drawing.Font("맑은 고딕", 13F, System.Drawing.FontStyle.Bold);
            this.btnConfig.ForeColor = System.Drawing.Color.White;
            this.btnConfig.Location = new System.Drawing.Point(10, 210);
            this.btnConfig.Size = new System.Drawing.Size(180, 55);
            this.btnConfig.Text = "설정";
            this.btnConfig.Click += new System.EventHandler(this.btnConfig_Click);

            // lblStatus
            this.lblStatus.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.Gray;
            this.lblStatus.Location = new System.Drawing.Point(10, 900);
            this.lblStatus.Size = new System.Drawing.Size(180, 60);
            this.lblStatus.Text = "대기 중";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStatus.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;

            // btnExit
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(180, 40, 40);
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("맑은 고딕", 13F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(10, 970);
            this.btnExit.Size = new System.Drawing.Size(180, 55);
            this.btnExit.Text = "종료";
            this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            // panelContent
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(200, 0);

            // Frm_MainFrame
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.ClientSize = new System.Drawing.Size(1920, 1041);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelMenu);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "KI-HLADAS Sample - HLT.Framework Template";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panelMenu.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.Button btnHLT;
        private System.Windows.Forms.Button btnConfig;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Label lblStatus;
    }
}
