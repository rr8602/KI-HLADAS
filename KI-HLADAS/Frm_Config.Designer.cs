namespace KI_HLADAS
{
	partial class Frm_Config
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
			this.BTN_SETTING = new KI_HLADAS.CButton();
			this.BTN_MODEL = new KI_HLADAS.CButton();
			this.SuspendLayout();
			// 
			// BTN_SETTING
			// 
			this.BTN_SETTING.BackColor = System.Drawing.Color.Transparent;
			this.BTN_SETTING.BorderColor = System.Drawing.Color.Gray;
			this.BTN_SETTING.BorderSize = ((uint)(1u));
			this.BTN_SETTING.BottomLineColor = System.Drawing.Color.DarkSlateGray;
			this.BTN_SETTING.BottomLineSize = ((uint)(2u));
			this.BTN_SETTING.DisabledBackColor = System.Drawing.Color.DarkGray;
			this.BTN_SETTING.DisabledForeColor = System.Drawing.Color.Black;
			this.BTN_SETTING.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
			this.BTN_SETTING.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.BTN_SETTING.ForeColor = System.Drawing.Color.Black;
			this.BTN_SETTING.Location = new System.Drawing.Point(10, 12);
			this.BTN_SETTING.Name = "BTN_SETTING";
			this.BTN_SETTING.NormalBackColor = System.Drawing.Color.LightGray;
			this.BTN_SETTING.NormalForeColor = System.Drawing.Color.Black;
			this.BTN_SETTING.Size = new System.Drawing.Size(96, 26);
			this.BTN_SETTING.TabIndex = 0;
			this.BTN_SETTING.Text = "Setting";
			this.BTN_SETTING.UseVisualStyleBackColor = false;
			this.BTN_SETTING.Click += new System.EventHandler(this.BTN_SETTING_Click);
			// 
			// BTN_MODEL
			// 
			this.BTN_MODEL.BackColor = System.Drawing.Color.Transparent;
			this.BTN_MODEL.BorderColor = System.Drawing.Color.Gray;
			this.BTN_MODEL.BorderSize = ((uint)(1u));
			this.BTN_MODEL.BottomLineColor = System.Drawing.Color.DarkSlateGray;
			this.BTN_MODEL.BottomLineSize = ((uint)(2u));
			this.BTN_MODEL.DisabledBackColor = System.Drawing.Color.DarkGray;
			this.BTN_MODEL.DisabledForeColor = System.Drawing.Color.Black;
			this.BTN_MODEL.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
			this.BTN_MODEL.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.BTN_MODEL.ForeColor = System.Drawing.Color.Black;
			this.BTN_MODEL.Location = new System.Drawing.Point(109, 12);
			this.BTN_MODEL.Name = "BTN_MODEL";
			this.BTN_MODEL.NormalBackColor = System.Drawing.Color.LightGray;
			this.BTN_MODEL.NormalForeColor = System.Drawing.Color.Black;
			this.BTN_MODEL.Size = new System.Drawing.Size(96, 26);
			this.BTN_MODEL.TabIndex = 1;
			this.BTN_MODEL.Text = "Model";
			this.BTN_MODEL.UseVisualStyleBackColor = false;
			this.BTN_MODEL.Click += new System.EventHandler(this.BTN_MODEL_Click);
			// 
			// Frm_Config
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1260, 797);
			// BTN_HLT
			this.BTN_HLT = new KI_HLADAS.CButton();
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
			this.BTN_HLT.Location = new System.Drawing.Point(211, 12);
			this.BTN_HLT.Name = "BTN_HLT";
			this.BTN_HLT.NormalBackColor = System.Drawing.Color.LightGray;
			this.BTN_HLT.NormalForeColor = System.Drawing.Color.Black;
			this.BTN_HLT.Size = new System.Drawing.Size(96, 26);
			this.BTN_HLT.TabIndex = 2;
			this.BTN_HLT.Text = "HLT";
			this.BTN_HLT.UseVisualStyleBackColor = false;
			this.BTN_HLT.Click += new System.EventHandler(this.BTN_HLT_Click);

			this.Controls.Add(this.BTN_HLT);
			this.Controls.Add(this.BTN_MODEL);
			this.Controls.Add(this.BTN_SETTING);
			this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
			this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			this.Name = "Frm_Config";
			this.Text = "Frm_Config";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Frm_Config_FormClosing);
			this.Load += new System.EventHandler(this.Frm_Config_Load);
			this.ResumeLayout(false);

		}

		#endregion

		private CButton BTN_SETTING;
		private CButton BTN_MODEL;
		private CButton BTN_HLT;
	}
}