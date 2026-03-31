namespace KI_HLADAS
{
	partial class Frm_TestMain
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            this.listView1 = new System.Windows.Forms.ListView();
            this.lblCount = new System.Windows.Forms.Label();
            this.BTN_RESULT_SAVE = new System.Windows.Forms.Button();
            this.panelHLT = new System.Windows.Forms.Panel();
            this.lblHLTTitle = new System.Windows.Forms.Label();
            this.lblVIN = new System.Windows.Forms.Label();
            this.txtVIN = new System.Windows.Forms.TextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.lblStatusTitle = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.BTN_DATE = new KI_HLADAS.CButton();
            this.panelHLT.SuspendLayout();
            this.SuspendLayout();
            // 
            // listView1
            // 
            this.listView1.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(27, 66);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(938, 779);
            this.listView1.TabIndex = 0;
            this.listView1.UseCompatibleStateImageBehavior = false;
            // 
            // lblCount
            // 
            this.lblCount.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCount.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.lblCount.Location = new System.Drawing.Point(704, 13);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(270, 40);
            this.lblCount.TabIndex = 190;
            this.lblCount.Text = "Result : 0";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // BTN_RESULT_SAVE
            // 
            this.BTN_RESULT_SAVE.Location = new System.Drawing.Point(27, 859);
            this.BTN_RESULT_SAVE.Name = "BTN_RESULT_SAVE";
            this.BTN_RESULT_SAVE.Size = new System.Drawing.Size(126, 39);
            this.BTN_RESULT_SAVE.TabIndex = 191;
            this.BTN_RESULT_SAVE.Text = "Result Save Test";
            this.BTN_RESULT_SAVE.UseVisualStyleBackColor = true;
            this.BTN_RESULT_SAVE.Click += new System.EventHandler(this.BTN_RESULT_SAVE_Click);
            // 
            // panelHLT
            // 
            this.panelHLT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(38)))));
            this.panelHLT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelHLT.Controls.Add(this.lblHLTTitle);
            this.panelHLT.Controls.Add(this.lblVIN);
            this.panelHLT.Controls.Add(this.txtVIN);
            this.panelHLT.Controls.Add(this.btnStart);
            this.panelHLT.Controls.Add(this.btnStop);
            this.panelHLT.Controls.Add(this.lblStatusTitle);
            this.panelHLT.Controls.Add(this.lblStatus);
            this.panelHLT.Location = new System.Drawing.Point(1000, 30);
            this.panelHLT.Name = "panelHLT";
            this.panelHLT.Size = new System.Drawing.Size(700, 868);
            this.panelHLT.TabIndex = 200;
            // 
            // lblHLTTitle
            // 
            this.lblHLTTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.lblHLTTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHLTTitle.Font = new System.Drawing.Font("맑은 고딕", 20F, System.Drawing.FontStyle.Bold);
            this.lblHLTTitle.ForeColor = System.Drawing.Color.White;
            this.lblHLTTitle.Location = new System.Drawing.Point(0, 0);
            this.lblHLTTitle.Name = "lblHLTTitle";
            this.lblHLTTitle.Size = new System.Drawing.Size(698, 60);
            this.lblHLTTitle.TabIndex = 0;
            this.lblHLTTitle.Text = "HLT 검사";
            this.lblHLTTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblVIN
            // 
            this.lblVIN.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblVIN.ForeColor = System.Drawing.Color.LightGray;
            this.lblVIN.Location = new System.Drawing.Point(42, 77);
            this.lblVIN.Name = "lblVIN";
            this.lblVIN.Size = new System.Drawing.Size(120, 35);
            this.lblVIN.TabIndex = 1;
            this.lblVIN.Text = "VIN";
            this.lblVIN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtVIN
            // 
            this.txtVIN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(55)))));
            this.txtVIN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVIN.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold);
            this.txtVIN.ForeColor = System.Drawing.Color.White;
            this.txtVIN.Location = new System.Drawing.Point(42, 130);
            this.txtVIN.MaxLength = 30;
            this.txtVIN.Name = "txtVIN";
            this.txtVIN.Size = new System.Drawing.Size(620, 39);
            this.txtVIN.TabIndex = 201;
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("맑은 고딕", 22F, System.Drawing.FontStyle.Bold);
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Location = new System.Drawing.Point(42, 187);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(620, 100);
            this.btnStart.TabIndex = 202;
            this.btnStart.Text = "▶  START";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnStop
            // 
            this.btnStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnStop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStop.Enabled = false;
            this.btnStop.FlatAppearance.BorderSize = 0;
            this.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStop.Font = new System.Drawing.Font("맑은 고딕", 22F, System.Drawing.FontStyle.Bold);
            this.btnStop.ForeColor = System.Drawing.Color.White;
            this.btnStop.Location = new System.Drawing.Point(42, 305);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(620, 100);
            this.btnStop.TabIndex = 203;
            this.btnStop.Text = "■  STOP";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // lblStatusTitle
            // 
            this.lblStatusTitle.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblStatusTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblStatusTitle.Location = new System.Drawing.Point(42, 423);
            this.lblStatusTitle.Name = "lblStatusTitle";
            this.lblStatusTitle.Size = new System.Drawing.Size(120, 30);
            this.lblStatusTitle.TabIndex = 204;
            this.lblStatusTitle.Text = "상태";
            this.lblStatusTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStatus.Font = new System.Drawing.Font("맑은 고딕", 16F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(83)))));
            this.lblStatus.Location = new System.Drawing.Point(42, 471);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(620, 60);
            this.lblStatus.TabIndex = 205;
            this.lblStatus.Text = "대기";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // BTN_DATE
            // 
            this.BTN_DATE.BackColor = System.Drawing.Color.Transparent;
            this.BTN_DATE.BorderColor = System.Drawing.Color.Gray;
            this.BTN_DATE.BorderSize = ((uint)(1u));
            this.BTN_DATE.BottomLineColor = System.Drawing.Color.DarkSlateGray;
            this.BTN_DATE.BottomLineSize = ((uint)(0u));
            this.BTN_DATE.DisabledBackColor = System.Drawing.Color.DarkGray;
            this.BTN_DATE.DisabledForeColor = System.Drawing.Color.Black;
            this.BTN_DATE.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.BTN_DATE.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_DATE.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_DATE.ForeColor = System.Drawing.Color.White;
            this.BTN_DATE.Location = new System.Drawing.Point(27, 13);
            this.BTN_DATE.Name = "BTN_DATE";
            this.BTN_DATE.NormalBackColor = System.Drawing.Color.LightGray;
            this.BTN_DATE.NormalForeColor = System.Drawing.Color.Black;
            this.BTN_DATE.Size = new System.Drawing.Size(154, 36);
            this.BTN_DATE.TabIndex = 1;
            this.BTN_DATE.Text = "-";
            this.BTN_DATE.UseVisualStyleBackColor = false;
            this.BTN_DATE.Click += new System.EventHandler(this.BTN_DATE_Click);
            // 
            // Frm_TestMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.ClientSize = new System.Drawing.Size(1750, 910);
            this.Controls.Add(this.panelHLT);
            this.Controls.Add(this.BTN_RESULT_SAVE);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.BTN_DATE);
            this.Controls.Add(this.listView1);
            this.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Frm_TestMain";
            this.Text = "Frm_TestMain";
            this.Load += new System.EventHandler(this.Frm_TestMain_Load);
            this.panelHLT.ResumeLayout(false);
            this.panelHLT.PerformLayout();
            this.ResumeLayout(false);

		}

        #endregion

        private System.Windows.Forms.ListView listView1;
        private CButton BTN_DATE;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button BTN_RESULT_SAVE;
        private System.Windows.Forms.Panel panelHLT;
        private System.Windows.Forms.Label lblHLTTitle;
        private System.Windows.Forms.Label lblVIN;
        private System.Windows.Forms.TextBox txtVIN;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label lblStatusTitle;
        private System.Windows.Forms.Label lblStatus;
    }
}
