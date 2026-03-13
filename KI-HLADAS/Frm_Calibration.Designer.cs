namespace KI_HLADAS
{
	partial class Frm_Calibration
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
			this.BTN_ADAS = new KI_HLADAS.CButton();
			this.BTN_HLT = new KI_HLADAS.CButton();
			this.SuspendLayout();
			// 
			// BTN_ADAS
			// 
			this.BTN_ADAS.BackColor = System.Drawing.Color.Transparent;
			this.BTN_ADAS.BorderColor = System.Drawing.Color.Gray;
			this.BTN_ADAS.BorderSize = ((uint)(1u));
			this.BTN_ADAS.BottomLineColor = System.Drawing.Color.DarkSlateGray;
			this.BTN_ADAS.BottomLineSize = ((uint)(2u));
			this.BTN_ADAS.DisabledBackColor = System.Drawing.Color.DarkGray;
			this.BTN_ADAS.DisabledForeColor = System.Drawing.Color.Black;
			this.BTN_ADAS.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
			this.BTN_ADAS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.BTN_ADAS.ForeColor = System.Drawing.Color.Black;
			this.BTN_ADAS.Location = new System.Drawing.Point(111, 12);
			this.BTN_ADAS.Name = "BTN_ADAS";
			this.BTN_ADAS.NormalBackColor = System.Drawing.Color.LightGray;
			this.BTN_ADAS.NormalForeColor = System.Drawing.Color.Black;
			this.BTN_ADAS.Size = new System.Drawing.Size(96, 26);
			this.BTN_ADAS.TabIndex = 5;
			this.BTN_ADAS.Text = "ADAS";
			this.BTN_ADAS.UseVisualStyleBackColor = false;
			this.BTN_ADAS.Click += new System.EventHandler(this.BTN_ADAS_Click);
			// 
			// BTN_HLT
			// 
			this.BTN_HLT.BackColor = System.Drawing.Color.Transparent;
			this.BTN_HLT.BorderColor = System.Drawing.Color.Gray;
			this.BTN_HLT.BorderSize = ((uint)(1u));
			this.BTN_HLT.BottomLineColor = System.Drawing.Color.DarkSlateGray;
			this.BTN_HLT.BottomLineSize = ((uint)(2u));
			this.BTN_HLT.DisabledBackColor = System.Drawing.Color.DarkGray;
			this.BTN_HLT.DisabledForeColor = System.Drawing.Color.Black;
			this.BTN_HLT.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
			this.BTN_HLT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.BTN_HLT.ForeColor = System.Drawing.Color.Black;
			this.BTN_HLT.Location = new System.Drawing.Point(12, 12);
			this.BTN_HLT.Name = "BTN_HLT";
			this.BTN_HLT.NormalBackColor = System.Drawing.Color.LightGray;
			this.BTN_HLT.NormalForeColor = System.Drawing.Color.Black;
			this.BTN_HLT.Size = new System.Drawing.Size(96, 26);
			this.BTN_HLT.TabIndex = 4;
			this.BTN_HLT.Text = "HLT";
			this.BTN_HLT.UseVisualStyleBackColor = false;
			this.BTN_HLT.Click += new System.EventHandler(this.BTN_HLT_Click);
			// 
			// Frm_Calibration
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1382, 854);
			this.Controls.Add(this.BTN_ADAS);
			this.Controls.Add(this.BTN_HLT);
			this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
			this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.Name = "Frm_Calibration";
			this.Text = "Frm_Calibration";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Frm_Calibration_FormClosing);
			this.Load += new System.EventHandler(this.Frm_Calibration_Load);
			this.ResumeLayout(false);

		}

		#endregion

		private CButton BTN_ADAS;
		private CButton BTN_HLT;
	}
}