namespace KI_HLADAS
{
    partial class Frm_OffsetAdjust
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtOffsetX;
        private System.Windows.Forms.TextBox txtOffsetY;
        private System.Windows.Forms.Label lblCrossValue;
        private System.Windows.Forms.Label lblGuide;
        private System.Windows.Forms.Label sep1;
        private System.Windows.Forms.Label lblOffsetX;
        private System.Windows.Forms.Label lblOffsetY;
        private System.Windows.Forms.Label sep2;
        private System.Windows.Forms.Label lblCrossLabel;
        private System.Windows.Forms.Button btnXMinus;
        private System.Windows.Forms.Button btnXPlus;
        private System.Windows.Forms.Button btnYMinus;
        private System.Windows.Forms.Button btnYPlus;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Timer refreshTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtOffsetX = new System.Windows.Forms.TextBox();
            this.txtOffsetY = new System.Windows.Forms.TextBox();
            this.lblCrossValue = new System.Windows.Forms.Label();
            this.lblGuide = new System.Windows.Forms.Label();
            this.sep1 = new System.Windows.Forms.Label();
            this.lblOffsetX = new System.Windows.Forms.Label();
            this.lblOffsetY = new System.Windows.Forms.Label();
            this.sep2 = new System.Windows.Forms.Label();
            this.lblCrossLabel = new System.Windows.Forms.Label();
            this.btnXMinus = new System.Windows.Forms.Button();
            this.btnXPlus = new System.Windows.Forms.Button();
            this.btnYMinus = new System.Windows.Forms.Button();
            this.btnYPlus = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.refreshTimer = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // txtOffsetX
            // 
            this.txtOffsetX.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtOffsetX.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.txtOffsetX.ForeColor = System.Drawing.Color.Cyan;
            this.txtOffsetX.Location = new System.Drawing.Point(210, 97);
            this.txtOffsetX.Name = "txtOffsetX";
            this.txtOffsetX.Size = new System.Drawing.Size(80, 32);
            this.txtOffsetX.TabIndex = 4;
            this.txtOffsetX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtOffsetX.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtOffset_KeyDown);
            // 
            // txtOffsetY
            // 
            this.txtOffsetY.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtOffsetY.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.txtOffsetY.ForeColor = System.Drawing.Color.Cyan;
            this.txtOffsetY.Location = new System.Drawing.Point(210, 152);
            this.txtOffsetY.Name = "txtOffsetY";
            this.txtOffsetY.Size = new System.Drawing.Size(80, 32);
            this.txtOffsetY.TabIndex = 8;
            this.txtOffsetY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtOffsetY.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtOffset_KeyDown);
            // 
            // lblCrossValue
            // 
            this.lblCrossValue.Font = new System.Drawing.Font("맑은 고딕", 20F, System.Drawing.FontStyle.Bold);
            this.lblCrossValue.ForeColor = System.Drawing.Color.Gray;
            this.lblCrossValue.Location = new System.Drawing.Point(20, 250);
            this.lblCrossValue.Name = "lblCrossValue";
            this.lblCrossValue.Size = new System.Drawing.Size(400, 36);
            this.lblCrossValue.TabIndex = 12;
            this.lblCrossValue.Text = "X: --,  Y: --";
            // 
            // lblGuide
            // 
            this.lblGuide.Font = new System.Drawing.Font("맑은 고딕", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblGuide.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.lblGuide.Location = new System.Drawing.Point(20, 15);
            this.lblGuide.Name = "lblGuide";
            this.lblGuide.Size = new System.Drawing.Size(410, 55);
            this.lblGuide.TabIndex = 0;
            this.lblGuide.Text = "① ±1 버튼으로 크로스라인 좌표를 (0, 0)에 맞추기\r\n② [저장] 클릭";
            // 
            // sep1
            // 
            this.sep1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.sep1.Location = new System.Drawing.Point(20, 80);
            this.sep1.Name = "sep1";
            this.sep1.Size = new System.Drawing.Size(400, 2);
            this.sep1.TabIndex = 1;
            // 
            // lblOffsetX
            // 
            this.lblOffsetX.AutoSize = true;
            this.lblOffsetX.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblOffsetX.ForeColor = System.Drawing.Color.White;
            this.lblOffsetX.Location = new System.Drawing.Point(20, 100);
            this.lblOffsetX.Name = "lblOffsetX";
            this.lblOffsetX.Size = new System.Drawing.Size(76, 21);
            this.lblOffsetX.TabIndex = 2;
            this.lblOffsetX.Text = "Offset X:";
            // 
            // lblOffsetY
            // 
            this.lblOffsetY.AutoSize = true;
            this.lblOffsetY.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblOffsetY.ForeColor = System.Drawing.Color.White;
            this.lblOffsetY.Location = new System.Drawing.Point(20, 155);
            this.lblOffsetY.Name = "lblOffsetY";
            this.lblOffsetY.Size = new System.Drawing.Size(76, 21);
            this.lblOffsetY.TabIndex = 6;
            this.lblOffsetY.Text = "Offset Y:";
            // 
            // sep2
            // 
            this.sep2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.sep2.Location = new System.Drawing.Point(20, 210);
            this.sep2.Name = "sep2";
            this.sep2.Size = new System.Drawing.Size(400, 2);
            this.sep2.TabIndex = 10;
            // 
            // lblCrossLabel
            // 
            this.lblCrossLabel.AutoSize = true;
            this.lblCrossLabel.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblCrossLabel.ForeColor = System.Drawing.Color.LightGray;
            this.lblCrossLabel.Location = new System.Drawing.Point(20, 222);
            this.lblCrossLabel.Name = "lblCrossLabel";
            this.lblCrossLabel.Size = new System.Drawing.Size(132, 21);
            this.lblCrossLabel.TabIndex = 11;
            this.lblCrossLabel.Text = "크로스라인 좌표:";
            // 
            // btnXMinus
            // 
            this.btnXMinus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(85)))));
            this.btnXMinus.FlatAppearance.BorderSize = 0;
            this.btnXMinus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXMinus.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.btnXMinus.ForeColor = System.Drawing.Color.White;
            this.btnXMinus.Location = new System.Drawing.Point(140, 95);
            this.btnXMinus.Name = "btnXMinus";
            this.btnXMinus.Size = new System.Drawing.Size(60, 40);
            this.btnXMinus.TabIndex = 3;
            this.btnXMinus.Text = "-1";
            this.btnXMinus.UseVisualStyleBackColor = false;
            this.btnXMinus.Click += new System.EventHandler(this.btnXMinus_Click);
            // 
            // btnXPlus
            // 
            this.btnXPlus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(85)))));
            this.btnXPlus.FlatAppearance.BorderSize = 0;
            this.btnXPlus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXPlus.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.btnXPlus.ForeColor = System.Drawing.Color.White;
            this.btnXPlus.Location = new System.Drawing.Point(300, 95);
            this.btnXPlus.Name = "btnXPlus";
            this.btnXPlus.Size = new System.Drawing.Size(60, 40);
            this.btnXPlus.TabIndex = 5;
            this.btnXPlus.Text = "+1";
            this.btnXPlus.UseVisualStyleBackColor = false;
            this.btnXPlus.Click += new System.EventHandler(this.btnXPlus_Click);
            // 
            // btnYMinus
            // 
            this.btnYMinus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(85)))));
            this.btnYMinus.FlatAppearance.BorderSize = 0;
            this.btnYMinus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYMinus.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.btnYMinus.ForeColor = System.Drawing.Color.White;
            this.btnYMinus.Location = new System.Drawing.Point(140, 150);
            this.btnYMinus.Name = "btnYMinus";
            this.btnYMinus.Size = new System.Drawing.Size(60, 40);
            this.btnYMinus.TabIndex = 7;
            this.btnYMinus.Text = "-1";
            this.btnYMinus.UseVisualStyleBackColor = false;
            this.btnYMinus.Click += new System.EventHandler(this.btnYMinus_Click);
            // 
            // btnYPlus
            // 
            this.btnYPlus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(85)))));
            this.btnYPlus.FlatAppearance.BorderSize = 0;
            this.btnYPlus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYPlus.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.btnYPlus.ForeColor = System.Drawing.Color.White;
            this.btnYPlus.Location = new System.Drawing.Point(300, 150);
            this.btnYPlus.Name = "btnYPlus";
            this.btnYPlus.Size = new System.Drawing.Size(60, 40);
            this.btnYPlus.TabIndex = 9;
            this.btnYPlus.Text = "+1";
            this.btnYPlus.UseVisualStyleBackColor = false;
            this.btnYPlus.Click += new System.EventHandler(this.btnYPlus_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(90, 300);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(130, 46);
            this.btnSave.TabIndex = 13;
            this.btnSave.Text = "저장";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(240, 300);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(130, 46);
            this.btnClose.TabIndex = 14;
            this.btnClose.Text = "닫기";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // refreshTimer
            // 
            this.refreshTimer.Interval = 200;
            // 
            // Frm_OffsetAdjust
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.ClientSize = new System.Drawing.Size(444, 361);
            this.Controls.Add(this.lblGuide);
            this.Controls.Add(this.sep1);
            this.Controls.Add(this.lblOffsetX);
            this.Controls.Add(this.btnXMinus);
            this.Controls.Add(this.txtOffsetX);
            this.Controls.Add(this.btnXPlus);
            this.Controls.Add(this.lblOffsetY);
            this.Controls.Add(this.btnYMinus);
            this.Controls.Add(this.txtOffsetY);
            this.Controls.Add(this.btnYPlus);
            this.Controls.Add(this.sep2);
            this.Controls.Add(this.lblCrossLabel);
            this.Controls.Add(this.lblCrossValue);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Frm_OffsetAdjust";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "오프셋 수동 조정";
            this.TopMost = true;
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
