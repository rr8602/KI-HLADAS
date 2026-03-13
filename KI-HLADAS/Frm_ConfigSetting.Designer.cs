namespace KI_HLADAS
{
	partial class Frm_ConfigSetting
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
            this.label1 = new System.Windows.Forms.Label();
            this.BTN_CAM_SAVE = new System.Windows.Forms.Button();
            this.editCam2IP = new System.Windows.Forms.TextBox();
            this.editCam1IP = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(147, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Setting Dlg";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // BTN_CAM_SAVE
            // 
            this.BTN_CAM_SAVE.Location = new System.Drawing.Point(234, 130);
            this.BTN_CAM_SAVE.Name = "BTN_CAM_SAVE";
            this.BTN_CAM_SAVE.Size = new System.Drawing.Size(67, 56);
            this.BTN_CAM_SAVE.TabIndex = 10;
            this.BTN_CAM_SAVE.Text = "저장";
            this.BTN_CAM_SAVE.UseVisualStyleBackColor = true;
            this.BTN_CAM_SAVE.Click += new System.EventHandler(this.BTN_CAM_SAVE_Click);
            // 
            // editCam2IP
            // 
            this.editCam2IP.Location = new System.Drawing.Point(117, 165);
            this.editCam2IP.Name = "editCam2IP";
            this.editCam2IP.Size = new System.Drawing.Size(111, 21);
            this.editCam2IP.TabIndex = 8;
            // 
            // editCam1IP
            // 
            this.editCam1IP.Location = new System.Drawing.Point(117, 130);
            this.editCam1IP.Name = "editCam1IP";
            this.editCam1IP.Size = new System.Drawing.Size(111, 21);
            this.editCam1IP.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Location = new System.Drawing.Point(12, 165);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 21);
            this.label3.TabIndex = 5;
            this.label3.Text = "CAM2 IP";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Location = new System.Drawing.Point(12, 130);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 21);
            this.label2.TabIndex = 6;
            this.label2.Text = "CAM1 IP";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Location = new System.Drawing.Point(12, 88);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(289, 26);
            this.label4.TabIndex = 7;
            this.label4.Text = "CAM 설정";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Frm_ConfigSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1005, 719);
            this.Controls.Add(this.BTN_CAM_SAVE);
            this.Controls.Add(this.editCam2IP);
            this.Controls.Add(this.editCam1IP);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Frm_ConfigSetting";
            this.Text = "Frm_ConfigSetting";
            this.Load += new System.EventHandler(this.Frm_ConfigSetting_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BTN_CAM_SAVE;
        private System.Windows.Forms.TextBox editCam2IP;
        private System.Windows.Forms.TextBox editCam1IP;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
    }
}