namespace KI_HLADAS
{
	partial class Frm_Notice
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
            this.btnTop = new KI_HLADAS.CButton();
            this.btnBody = new KI_HLADAS.CButton();
            this.btnBottom = new KI_HLADAS.CButton();
            this.SuspendLayout();
            // 
            // btnTop
            // 
            this.btnTop.BackColor = System.Drawing.Color.Transparent;
            this.btnTop.BorderColor = System.Drawing.Color.Gray;
            this.btnTop.BorderSize = ((uint)(1u));
            this.btnTop.BottomLineColor = System.Drawing.Color.DarkSlateGray;
            this.btnTop.BottomLineSize = ((uint)(0u));
            this.btnTop.DisabledBackColor = System.Drawing.Color.DarkGray;
            this.btnTop.DisabledForeColor = System.Drawing.Color.Black;
            this.btnTop.Enabled = false;
            this.btnTop.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnTop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTop.ForeColor = System.Drawing.Color.Black;
            this.btnTop.Location = new System.Drawing.Point(12, 12);
            this.btnTop.Name = "btnTop";
            this.btnTop.NormalBackColor = System.Drawing.Color.LightGray;
            this.btnTop.NormalForeColor = System.Drawing.Color.Black;
            this.btnTop.Size = new System.Drawing.Size(1671, 146);
            this.btnTop.TabIndex = 0;
            this.btnTop.Text = "TOP";
            this.btnTop.UseVisualStyleBackColor = false;
            // 
            // btnBody
            // 
            this.btnBody.BackColor = System.Drawing.Color.Transparent;
            this.btnBody.BorderColor = System.Drawing.Color.Gray;
            this.btnBody.BorderSize = ((uint)(1u));
            this.btnBody.BottomLineColor = System.Drawing.Color.DarkSlateGray;
            this.btnBody.BottomLineSize = ((uint)(0u));
            this.btnBody.DisabledBackColor = System.Drawing.Color.DarkGray;
            this.btnBody.DisabledForeColor = System.Drawing.Color.Black;
            this.btnBody.Enabled = false;
            this.btnBody.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnBody.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBody.ForeColor = System.Drawing.Color.Black;
            this.btnBody.Location = new System.Drawing.Point(12, 164);
            this.btnBody.Name = "btnBody";
            this.btnBody.NormalBackColor = System.Drawing.Color.LightGray;
            this.btnBody.NormalForeColor = System.Drawing.Color.Black;
            this.btnBody.Size = new System.Drawing.Size(1671, 482);
            this.btnBody.TabIndex = 1;
            this.btnBody.Text = "BODY";
            this.btnBody.UseVisualStyleBackColor = false;
            // 
            // btnBottom
            // 
            this.btnBottom.BackColor = System.Drawing.Color.Transparent;
            this.btnBottom.BorderColor = System.Drawing.Color.Gray;
            this.btnBottom.BorderSize = ((uint)(1u));
            this.btnBottom.BottomLineColor = System.Drawing.Color.DarkSlateGray;
            this.btnBottom.BottomLineSize = ((uint)(0u));
            this.btnBottom.DisabledBackColor = System.Drawing.Color.DarkGray;
            this.btnBottom.DisabledForeColor = System.Drawing.Color.Black;
            this.btnBottom.Enabled = false;
            this.btnBottom.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnBottom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBottom.ForeColor = System.Drawing.Color.Black;
            this.btnBottom.Location = new System.Drawing.Point(13, 653);
            this.btnBottom.Name = "btnBottom";
            this.btnBottom.NormalBackColor = System.Drawing.Color.LightGray;
            this.btnBottom.NormalForeColor = System.Drawing.Color.Black;
            this.btnBottom.Size = new System.Drawing.Size(1670, 195);
            this.btnBottom.TabIndex = 2;
            this.btnBottom.Text = "BOTTOM";
            this.btnBottom.UseVisualStyleBackColor = false;
            // 
            // Frm_Notice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1695, 991);
            this.Controls.Add(this.btnBottom);
            this.Controls.Add(this.btnBody);
            this.Controls.Add(this.btnTop);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Frm_Notice";
            this.Text = "Frm_Notice";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Frm_Notice_FormClosing);
            this.Load += new System.EventHandler(this.Frm_Notice_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Frm_Notice_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Frm_Notice_MouseMove);
            this.ResumeLayout(false);

		}

        #endregion

        private CButton btnTop;
        private CButton btnBody;
        private CButton btnBottom;
    }
}