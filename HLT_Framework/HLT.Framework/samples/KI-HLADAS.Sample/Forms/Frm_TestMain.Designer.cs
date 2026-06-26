namespace KI_HLADAS.Sample.Forms
{
    partial class Frm_TestMain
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
            this.lblStatus = new System.Windows.Forms.Label();
            this.panelInput = new System.Windows.Forms.Panel();
            this.lblVIN = new System.Windows.Forms.Label();
            this.txtVIN = new System.Windows.Forms.TextBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.cboModel = new System.Windows.Forms.ComboBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.grpResult = new System.Windows.Forms.GroupBox();
            this.lblHighLeftTitle = new System.Windows.Forms.Label();
            this.lblHighLeftCD = new System.Windows.Forms.Label();
            this.lblHighLeftUD = new System.Windows.Forms.Label();
            this.lblHighLeftLR = new System.Windows.Forms.Label();
            this.lblHighRightTitle = new System.Windows.Forms.Label();
            this.lblHighRightCD = new System.Windows.Forms.Label();
            this.lblHighRightUD = new System.Windows.Forms.Label();
            this.lblHighRightLR = new System.Windows.Forms.Label();
            this.lblLowLeftTitle = new System.Windows.Forms.Label();
            this.lblLowLeftCD = new System.Windows.Forms.Label();
            this.lblLowLeftUD = new System.Windows.Forms.Label();
            this.lblLowLeftLR = new System.Windows.Forms.Label();
            this.lblLowRightTitle = new System.Windows.Forms.Label();
            this.lblLowRightCD = new System.Windows.Forms.Label();
            this.lblLowRightUD = new System.Windows.Forms.Label();
            this.lblLowRightLR = new System.Windows.Forms.Label();
            this.lblTotalResult = new System.Windows.Forms.Label();
            this.lvHistory = new System.Windows.Forms.ListView();
            this.colTime = new System.Windows.Forms.ColumnHeader();
            this.colVIN = new System.Windows.Forms.ColumnHeader();
            this.colModelHist = new System.Windows.Forms.ColumnHeader();
            this.colResult = new System.Windows.Forms.ColumnHeader();
            this.panelTop.SuspendLayout();
            this.panelInput.SuspendLayout();
            this.grpResult.SuspendLayout();
            this.SuspendLayout();

            // panelTop
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(35, 35, 45);
            this.panelTop.Controls.Add(this.lblPageTitle);
            this.panelTop.Controls.Add(this.lblStatus);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Size = new System.Drawing.Size(1720, 50);

            // lblPageTitle
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("맑은 고딕", 16F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.White;
            this.lblPageTitle.Location = new System.Drawing.Point(15, 10);
            this.lblPageTitle.Text = "검사 시작";

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.LightGreen;
            this.lblStatus.Location = new System.Drawing.Point(200, 12);
            this.lblStatus.Text = "대기";

            // panelInput
            this.panelInput.BackColor = System.Drawing.Color.FromArgb(40, 40, 50);
            this.panelInput.Controls.Add(this.lblVIN);
            this.panelInput.Controls.Add(this.txtVIN);
            this.panelInput.Controls.Add(this.lblModel);
            this.panelInput.Controls.Add(this.cboModel);
            this.panelInput.Controls.Add(this.btnStart);
            this.panelInput.Controls.Add(this.btnStop);
            this.panelInput.Location = new System.Drawing.Point(15, 60);
            this.panelInput.Size = new System.Drawing.Size(900, 130);
            this.panelInput.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;

            // lblVIN
            this.lblVIN.AutoSize = true;
            this.lblVIN.Font = new System.Drawing.Font("맑은 고딕", 12F);
            this.lblVIN.ForeColor = System.Drawing.Color.White;
            this.lblVIN.Location = new System.Drawing.Point(15, 18);
            this.lblVIN.Text = "VIN";

            // txtVIN
            this.txtVIN.BackColor = System.Drawing.Color.FromArgb(25, 25, 35);
            this.txtVIN.Font = new System.Drawing.Font("맑은 고딕", 16F, System.Drawing.FontStyle.Bold);
            this.txtVIN.ForeColor = System.Drawing.Color.White;
            this.txtVIN.Location = new System.Drawing.Point(60, 12);
            this.txtVIN.Size = new System.Drawing.Size(400, 36);
            this.txtVIN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // lblModel
            this.lblModel.AutoSize = true;
            this.lblModel.Font = new System.Drawing.Font("맑은 고딕", 12F);
            this.lblModel.ForeColor = System.Drawing.Color.White;
            this.lblModel.Location = new System.Drawing.Point(15, 70);
            this.lblModel.Text = "모델";

            // cboModel
            this.cboModel.BackColor = System.Drawing.Color.FromArgb(25, 25, 35);
            this.cboModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboModel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboModel.Font = new System.Drawing.Font("맑은 고딕", 13F);
            this.cboModel.ForeColor = System.Drawing.Color.White;
            this.cboModel.Location = new System.Drawing.Point(60, 65);
            this.cboModel.Size = new System.Drawing.Size(300, 32);

            // btnStart
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(0, 140, 0);
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold);
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Location = new System.Drawing.Point(560, 10);
            this.btnStart.Size = new System.Drawing.Size(160, 110);
            this.btnStart.Text = "시작";
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);

            // btnStop
            this.btnStop.BackColor = System.Drawing.Color.FromArgb(180, 0, 0);
            this.btnStop.Enabled = false;
            this.btnStop.FlatAppearance.BorderSize = 0;
            this.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStop.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold);
            this.btnStop.ForeColor = System.Drawing.Color.White;
            this.btnStop.Location = new System.Drawing.Point(730, 10);
            this.btnStop.Size = new System.Drawing.Size(160, 110);
            this.btnStop.Text = "중지";
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);

            // grpResult
            this.grpResult.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.grpResult.ForeColor = System.Drawing.Color.White;
            this.grpResult.Location = new System.Drawing.Point(15, 200);
            this.grpResult.Size = new System.Drawing.Size(900, 300);
            this.grpResult.Text = "검사 결과";
            this.grpResult.Controls.Add(this.lblTotalResult);
            this.grpResult.Controls.Add(this.lblHighLeftTitle);
            this.grpResult.Controls.Add(this.lblHighLeftCD);
            this.grpResult.Controls.Add(this.lblHighLeftUD);
            this.grpResult.Controls.Add(this.lblHighLeftLR);
            this.grpResult.Controls.Add(this.lblHighRightTitle);
            this.grpResult.Controls.Add(this.lblHighRightCD);
            this.grpResult.Controls.Add(this.lblHighRightUD);
            this.grpResult.Controls.Add(this.lblHighRightLR);
            this.grpResult.Controls.Add(this.lblLowLeftTitle);
            this.grpResult.Controls.Add(this.lblLowLeftCD);
            this.grpResult.Controls.Add(this.lblLowLeftUD);
            this.grpResult.Controls.Add(this.lblLowLeftLR);
            this.grpResult.Controls.Add(this.lblLowRightTitle);
            this.grpResult.Controls.Add(this.lblLowRightCD);
            this.grpResult.Controls.Add(this.lblLowRightUD);
            this.grpResult.Controls.Add(this.lblLowRightLR);

            // lblTotalResult
            this.lblTotalResult.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblTotalResult.ForeColor = System.Drawing.Color.Gray;
            this.lblTotalResult.Location = new System.Drawing.Point(700, 25);
            this.lblTotalResult.Size = new System.Drawing.Size(180, 50);
            this.lblTotalResult.Text = "---";
            this.lblTotalResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 상향좌
            this.lblHighLeftTitle.Location = new System.Drawing.Point(20, 35);
            this.lblHighLeftTitle.Size = new System.Drawing.Size(200, 25);
            this.lblHighLeftTitle.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lblHighLeftTitle.Text = "상향좌 (HIGH-L)";
            this.lblHighLeftCD.Location = new System.Drawing.Point(20, 70);
            this.lblHighLeftCD.Size = new System.Drawing.Size(200, 22);
            this.lblHighLeftCD.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblHighLeftCD.Text = "CD: ---";
            this.lblHighLeftUD.Location = new System.Drawing.Point(20, 100);
            this.lblHighLeftUD.Size = new System.Drawing.Size(200, 22);
            this.lblHighLeftUD.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblHighLeftUD.Text = "UD: ---";
            this.lblHighLeftLR.Location = new System.Drawing.Point(20, 130);
            this.lblHighLeftLR.Size = new System.Drawing.Size(200, 22);
            this.lblHighLeftLR.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblHighLeftLR.Text = "LR: ---";

            // 상향우
            this.lblHighRightTitle.Location = new System.Drawing.Point(240, 35);
            this.lblHighRightTitle.Size = new System.Drawing.Size(200, 25);
            this.lblHighRightTitle.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lblHighRightTitle.Text = "상향우 (HIGH-R)";
            this.lblHighRightCD.Location = new System.Drawing.Point(240, 70);
            this.lblHighRightCD.Size = new System.Drawing.Size(200, 22);
            this.lblHighRightCD.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblHighRightCD.Text = "CD: ---";
            this.lblHighRightUD.Location = new System.Drawing.Point(240, 100);
            this.lblHighRightUD.Size = new System.Drawing.Size(200, 22);
            this.lblHighRightUD.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblHighRightUD.Text = "UD: ---";
            this.lblHighRightLR.Location = new System.Drawing.Point(240, 130);
            this.lblHighRightLR.Size = new System.Drawing.Size(200, 22);
            this.lblHighRightLR.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblHighRightLR.Text = "LR: ---";

            // 하향좌
            this.lblLowLeftTitle.Location = new System.Drawing.Point(20, 170);
            this.lblLowLeftTitle.Size = new System.Drawing.Size(200, 25);
            this.lblLowLeftTitle.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lblLowLeftTitle.Text = "하향좌 (LOW-L)";
            this.lblLowLeftCD.Location = new System.Drawing.Point(20, 200);
            this.lblLowLeftCD.Size = new System.Drawing.Size(200, 22);
            this.lblLowLeftCD.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblLowLeftCD.Text = "CD: ---";
            this.lblLowLeftUD.Location = new System.Drawing.Point(20, 230);
            this.lblLowLeftUD.Size = new System.Drawing.Size(200, 22);
            this.lblLowLeftUD.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblLowLeftUD.Text = "UD: ---";
            this.lblLowLeftLR.Location = new System.Drawing.Point(20, 260);
            this.lblLowLeftLR.Size = new System.Drawing.Size(200, 22);
            this.lblLowLeftLR.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblLowLeftLR.Text = "LR: ---";

            // 하향우
            this.lblLowRightTitle.Location = new System.Drawing.Point(240, 170);
            this.lblLowRightTitle.Size = new System.Drawing.Size(200, 25);
            this.lblLowRightTitle.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lblLowRightTitle.Text = "하향우 (LOW-R)";
            this.lblLowRightCD.Location = new System.Drawing.Point(240, 200);
            this.lblLowRightCD.Size = new System.Drawing.Size(200, 22);
            this.lblLowRightCD.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblLowRightCD.Text = "CD: ---";
            this.lblLowRightUD.Location = new System.Drawing.Point(240, 230);
            this.lblLowRightUD.Size = new System.Drawing.Size(200, 22);
            this.lblLowRightUD.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblLowRightUD.Text = "UD: ---";
            this.lblLowRightLR.Location = new System.Drawing.Point(240, 260);
            this.lblLowRightLR.Size = new System.Drawing.Size(200, 22);
            this.lblLowRightLR.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblLowRightLR.Text = "LR: ---";

            // lvHistory
            this.lvHistory.BackColor = System.Drawing.Color.FromArgb(25, 25, 35);
            this.lvHistory.ForeColor = System.Drawing.Color.White;
            this.lvHistory.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lvHistory.FullRowSelect = true;
            this.lvHistory.GridLines = true;
            this.lvHistory.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvHistory.Location = new System.Drawing.Point(15, 510);
            this.lvHistory.Size = new System.Drawing.Size(900, 300);
            this.lvHistory.View = System.Windows.Forms.View.Details;
            this.lvHistory.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.colTime, this.colVIN, this.colModelHist, this.colResult});
            this.lvHistory.Anchor = System.Windows.Forms.AnchorStyles.Top
                | System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Left;

            // Column headers
            this.colTime.Text = "시간";
            this.colTime.Width = 160;
            this.colVIN.Text = "VIN";
            this.colVIN.Width = 300;
            this.colModelHist.Text = "모델";
            this.colModelHist.Width = 200;
            this.colResult.Text = "결과";
            this.colResult.Width = 200;

            // Frm_TestMain
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.ClientSize = new System.Drawing.Size(1720, 1041);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelInput);
            this.Controls.Add(this.grpResult);
            this.Controls.Add(this.lvHistory);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelInput.ResumeLayout(false);
            this.panelInput.PerformLayout();
            this.grpResult.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel panelInput;
        private System.Windows.Forms.Label lblVIN;
        private System.Windows.Forms.TextBox txtVIN;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.ComboBox cboModel;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.GroupBox grpResult;
        private System.Windows.Forms.Label lblHighLeftTitle;
        private System.Windows.Forms.Label lblHighLeftCD;
        private System.Windows.Forms.Label lblHighLeftUD;
        private System.Windows.Forms.Label lblHighLeftLR;
        private System.Windows.Forms.Label lblHighRightTitle;
        private System.Windows.Forms.Label lblHighRightCD;
        private System.Windows.Forms.Label lblHighRightUD;
        private System.Windows.Forms.Label lblHighRightLR;
        private System.Windows.Forms.Label lblLowLeftTitle;
        private System.Windows.Forms.Label lblLowLeftCD;
        private System.Windows.Forms.Label lblLowLeftUD;
        private System.Windows.Forms.Label lblLowLeftLR;
        private System.Windows.Forms.Label lblLowRightTitle;
        private System.Windows.Forms.Label lblLowRightCD;
        private System.Windows.Forms.Label lblLowRightUD;
        private System.Windows.Forms.Label lblLowRightLR;
        private System.Windows.Forms.Label lblTotalResult;
        private System.Windows.Forms.ListView lvHistory;
        private System.Windows.Forms.ColumnHeader colTime;
        private System.Windows.Forms.ColumnHeader colVIN;
        private System.Windows.Forms.ColumnHeader colModelHist;
        private System.Windows.Forms.ColumnHeader colResult;
    }
}
