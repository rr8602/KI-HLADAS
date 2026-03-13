namespace KI_HLADAS
{
	partial class Frm_PLC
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
			this.BTN_PLC_OUT = new KI_HLADAS.CButton();
			this.BTN_PLC_IN = new KI_HLADAS.CButton();
			this.SuspendLayout();
			// 
			// BTN_PLC_OUT
			// 
			this.BTN_PLC_OUT.BackColor = System.Drawing.Color.Transparent;
			this.BTN_PLC_OUT.BorderColor = System.Drawing.Color.Gray;
			this.BTN_PLC_OUT.BorderSize = ((uint)(1u));
			this.BTN_PLC_OUT.BottomLineColor = System.Drawing.Color.DarkSlateGray;
			this.BTN_PLC_OUT.BottomLineSize = ((uint)(2u));
			this.BTN_PLC_OUT.DisabledBackColor = System.Drawing.Color.DarkGray;
			this.BTN_PLC_OUT.DisabledForeColor = System.Drawing.Color.Black;
			this.BTN_PLC_OUT.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
			this.BTN_PLC_OUT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.BTN_PLC_OUT.ForeColor = System.Drawing.Color.Black;
			this.BTN_PLC_OUT.Location = new System.Drawing.Point(111, 12);
			this.BTN_PLC_OUT.Name = "BTN_PLC_OUT";
			this.BTN_PLC_OUT.NormalBackColor = System.Drawing.Color.LightGray;
			this.BTN_PLC_OUT.NormalForeColor = System.Drawing.Color.Black;
			this.BTN_PLC_OUT.Size = new System.Drawing.Size(96, 26);
			this.BTN_PLC_OUT.TabIndex = 3;
			this.BTN_PLC_OUT.Text = "PLC OUT";
			this.BTN_PLC_OUT.UseVisualStyleBackColor = false;
			this.BTN_PLC_OUT.Click += new System.EventHandler(this.BTN_PLC_OUT_Click);
			// 
			// BTN_PLC_IN
			// 
			this.BTN_PLC_IN.BackColor = System.Drawing.Color.Transparent;
			this.BTN_PLC_IN.BorderColor = System.Drawing.Color.Gray;
			this.BTN_PLC_IN.BorderSize = ((uint)(1u));
			this.BTN_PLC_IN.BottomLineColor = System.Drawing.Color.DarkSlateGray;
			this.BTN_PLC_IN.BottomLineSize = ((uint)(2u));
			this.BTN_PLC_IN.DisabledBackColor = System.Drawing.Color.DarkGray;
			this.BTN_PLC_IN.DisabledForeColor = System.Drawing.Color.Black;
			this.BTN_PLC_IN.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
			this.BTN_PLC_IN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.BTN_PLC_IN.ForeColor = System.Drawing.Color.Black;
			this.BTN_PLC_IN.Location = new System.Drawing.Point(12, 12);
			this.BTN_PLC_IN.Name = "BTN_PLC_IN";
			this.BTN_PLC_IN.NormalBackColor = System.Drawing.Color.LightGray;
			this.BTN_PLC_IN.NormalForeColor = System.Drawing.Color.Black;
			this.BTN_PLC_IN.Size = new System.Drawing.Size(96, 26);
			this.BTN_PLC_IN.TabIndex = 2;
			this.BTN_PLC_IN.Text = "PLC IN";
			this.BTN_PLC_IN.UseVisualStyleBackColor = false;
			this.BTN_PLC_IN.Click += new System.EventHandler(this.BTN_PLC_IN_Click);
			// 
			// Frm_PLC
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1613, 875);
			this.Controls.Add(this.BTN_PLC_OUT);
			this.Controls.Add(this.BTN_PLC_IN);
			this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
			this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.Name = "Frm_PLC";
			this.Text = "Frm_PLC";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Frm_PLC_FormClosing);
			this.Load += new System.EventHandler(this.Frm_PLC_Load);
			this.ResumeLayout(false);

		}

		#endregion

		private CButton BTN_PLC_OUT;
		private CButton BTN_PLC_IN;
	}
}