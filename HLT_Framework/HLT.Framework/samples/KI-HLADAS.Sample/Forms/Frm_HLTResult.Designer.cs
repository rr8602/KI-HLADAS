namespace KI_HLADAS.Sample.Forms
{
    partial class Frm_HLTResult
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTotalResult = new System.Windows.Forms.Label();
            this.grpHigh = new System.Windows.Forms.GroupBox();
            this.lblHighTotal = new System.Windows.Forms.Label();
            this.lblHighLCD = new System.Windows.Forms.Label();
            this.lblHighLUD = new System.Windows.Forms.Label();
            this.lblHighLLR = new System.Windows.Forms.Label();
            this.lblHighRCD = new System.Windows.Forms.Label();
            this.lblHighRUD = new System.Windows.Forms.Label();
            this.lblHighRLR = new System.Windows.Forms.Label();
            this.grpLow = new System.Windows.Forms.GroupBox();
            this.lblLowTotal = new System.Windows.Forms.Label();
            this.lblLowLCD = new System.Windows.Forms.Label();
            this.lblLowLUD = new System.Windows.Forms.Label();
            this.lblLowLLR = new System.Windows.Forms.Label();
            this.lblLowRCD = new System.Windows.Forms.Label();
            this.lblLowRUD = new System.Windows.Forms.Label();
            this.lblLowRLR = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            this.grpHigh.SuspendLayout();
            this.grpLow.SuspendLayout();
            this.SuspendLayout();

            // panelTop
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.lblTotalResult);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Size = new System.Drawing.Size(600, 50);

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTitle.Text = "검사 결과";

            // lblTotalResult
            this.lblTotalResult.AutoSize = true;
            this.lblTotalResult.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold);
            this.lblTotalResult.ForeColor = System.Drawing.Color.LightGreen;
            this.lblTotalResult.Location = new System.Drawing.Point(450, 8);
            this.lblTotalResult.Text = "";

            // grpHigh
            this.grpHigh.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.grpHigh.ForeColor = System.Drawing.Color.White;
            this.grpHigh.Location = new System.Drawing.Point(12, 60);
            this.grpHigh.Size = new System.Drawing.Size(576, 160);
            this.grpHigh.Text = "상향등 (HIGH)";
            this.grpHigh.Controls.Add(this.lblHighTotal);
            this.grpHigh.Controls.Add(this.lblHighLCD);
            this.grpHigh.Controls.Add(this.lblHighLUD);
            this.grpHigh.Controls.Add(this.lblHighLLR);
            this.grpHigh.Controls.Add(this.lblHighRCD);
            this.grpHigh.Controls.Add(this.lblHighRUD);
            this.grpHigh.Controls.Add(this.lblHighRLR);

            // HIGH labels
            this.lblHighTotal.Location = new System.Drawing.Point(10, 25);
            this.lblHighTotal.Size = new System.Drawing.Size(550, 25);
            this.lblHighTotal.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblHighLCD.Location = new System.Drawing.Point(120, 55);
            this.lblHighLCD.Size = new System.Drawing.Size(200, 22);
            this.lblHighLCD.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblHighLUD.Location = new System.Drawing.Point(120, 85);
            this.lblHighLUD.Size = new System.Drawing.Size(200, 22);
            this.lblHighLUD.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblHighLLR.Location = new System.Drawing.Point(120, 120);
            this.lblHighLLR.Size = new System.Drawing.Size(200, 22);
            this.lblHighLLR.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblHighRCD.Location = new System.Drawing.Point(360, 55);
            this.lblHighRCD.Size = new System.Drawing.Size(200, 22);
            this.lblHighRCD.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblHighRUD.Location = new System.Drawing.Point(360, 85);
            this.lblHighRUD.Size = new System.Drawing.Size(200, 22);
            this.lblHighRUD.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblHighRLR.Location = new System.Drawing.Point(360, 120);
            this.lblHighRLR.Size = new System.Drawing.Size(200, 22);
            this.lblHighRLR.Font = new System.Drawing.Font("맑은 고딕", 9F);

            // grpLow
            this.grpLow.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.grpLow.ForeColor = System.Drawing.Color.White;
            this.grpLow.Location = new System.Drawing.Point(12, 230);
            this.grpLow.Size = new System.Drawing.Size(576, 160);
            this.grpLow.Text = "하향등 (LOW)";
            this.grpLow.Controls.Add(this.lblLowTotal);
            this.grpLow.Controls.Add(this.lblLowLCD);
            this.grpLow.Controls.Add(this.lblLowLUD);
            this.grpLow.Controls.Add(this.lblLowLLR);
            this.grpLow.Controls.Add(this.lblLowRCD);
            this.grpLow.Controls.Add(this.lblLowRUD);
            this.grpLow.Controls.Add(this.lblLowRLR);

            // LOW labels
            this.lblLowTotal.Location = new System.Drawing.Point(10, 25);
            this.lblLowTotal.Size = new System.Drawing.Size(550, 25);
            this.lblLowTotal.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblLowLCD.Location = new System.Drawing.Point(120, 55);
            this.lblLowLCD.Size = new System.Drawing.Size(200, 22);
            this.lblLowLCD.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblLowLUD.Location = new System.Drawing.Point(120, 85);
            this.lblLowLUD.Size = new System.Drawing.Size(200, 22);
            this.lblLowLUD.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblLowLLR.Location = new System.Drawing.Point(120, 120);
            this.lblLowLLR.Size = new System.Drawing.Size(200, 22);
            this.lblLowLLR.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblLowRCD.Location = new System.Drawing.Point(360, 55);
            this.lblLowRCD.Size = new System.Drawing.Size(200, 22);
            this.lblLowRCD.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblLowRUD.Location = new System.Drawing.Point(360, 85);
            this.lblLowRUD.Size = new System.Drawing.Size(200, 22);
            this.lblLowRUD.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblLowRLR.Location = new System.Drawing.Point(360, 120);
            this.lblLowRLR.Size = new System.Drawing.Size(200, 22);
            this.lblLowRLR.Font = new System.Drawing.Font("맑은 고딕", 9F);

            // btnClose
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("맑은 고딕", 11F);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(240, 400);
            this.btnClose.Size = new System.Drawing.Size(120, 40);
            this.btnClose.Text = "닫기";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // Frm_HLTResult
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.ClientSize = new System.Drawing.Size(600, 460);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.grpHigh);
            this.Controls.Add(this.grpLow);
            this.Controls.Add(this.btnClose);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "검사 결과";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.grpHigh.ResumeLayout(false);
            this.grpLow.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTotalResult;
        private System.Windows.Forms.GroupBox grpHigh;
        private System.Windows.Forms.Label lblHighTotal;
        private System.Windows.Forms.Label lblHighLCD;
        private System.Windows.Forms.Label lblHighLUD;
        private System.Windows.Forms.Label lblHighLLR;
        private System.Windows.Forms.Label lblHighRCD;
        private System.Windows.Forms.Label lblHighRUD;
        private System.Windows.Forms.Label lblHighRLR;
        private System.Windows.Forms.GroupBox grpLow;
        private System.Windows.Forms.Label lblLowTotal;
        private System.Windows.Forms.Label lblLowLCD;
        private System.Windows.Forms.Label lblLowLUD;
        private System.Windows.Forms.Label lblLowLLR;
        private System.Windows.Forms.Label lblLowRCD;
        private System.Windows.Forms.Label lblLowRUD;
        private System.Windows.Forms.Label lblLowRLR;
        private System.Windows.Forms.Button btnClose;
    }
}
