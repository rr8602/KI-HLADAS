namespace KI_HLADAS
{
	partial class Frm_WorkerAdas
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
            this.cButton2 = new KI_HLADAS.CButton();
            this.cButton3 = new KI_HLADAS.CButton();
            this.cButton1 = new KI_HLADAS.CButton();
            this.SuspendLayout();
            // 
            // cButton2
            // 
            this.cButton2.BackColor = System.Drawing.Color.Black;
            this.cButton2.BorderColor = System.Drawing.Color.Gray;
            this.cButton2.BorderSize = ((uint)(1u));
            this.cButton2.BottomLineColor = System.Drawing.Color.DarkSlateGray;
            this.cButton2.BottomLineSize = ((uint)(0u));
            this.cButton2.DisabledBackColor = System.Drawing.Color.Black;
            this.cButton2.DisabledForeColor = System.Drawing.Color.Black;
            this.cButton2.Enabled = false;
            this.cButton2.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.cButton2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cButton2.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cButton2.ForeColor = System.Drawing.Color.White;
            this.cButton2.Location = new System.Drawing.Point(386, 12);
            this.cButton2.Name = "cButton2";
            this.cButton2.NormalBackColor = System.Drawing.Color.LightGray;
            this.cButton2.NormalForeColor = System.Drawing.Color.Black;
            this.cButton2.Size = new System.Drawing.Size(1129, 82);
            this.cButton2.TabIndex = 2;
            this.cButton2.Text = "PROCESS";
            this.cButton2.UseVisualStyleBackColor = false;
            // 
            // cButton3
            // 
            this.cButton3.BackColor = System.Drawing.Color.Black;
            this.cButton3.BorderColor = System.Drawing.Color.Gray;
            this.cButton3.BorderSize = ((uint)(1u));
            this.cButton3.BottomLineColor = System.Drawing.Color.DarkSlateGray;
            this.cButton3.BottomLineSize = ((uint)(0u));
            this.cButton3.DisabledBackColor = System.Drawing.Color.Black;
            this.cButton3.DisabledForeColor = System.Drawing.Color.Black;
            this.cButton3.Enabled = false;
            this.cButton3.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.cButton3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cButton3.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cButton3.ForeColor = System.Drawing.Color.White;
            this.cButton3.Location = new System.Drawing.Point(1521, 12);
            this.cButton3.Name = "cButton3";
            this.cButton3.NormalBackColor = System.Drawing.Color.LightGray;
            this.cButton3.NormalForeColor = System.Drawing.Color.Black;
            this.cButton3.Size = new System.Drawing.Size(367, 82);
            this.cButton3.TabIndex = 3;
            this.cButton3.Text = "MODEL";
            this.cButton3.UseVisualStyleBackColor = false;
            // 
            // cButton1
            // 
            this.cButton1.BackColor = System.Drawing.Color.Black;
            this.cButton1.BorderColor = System.Drawing.Color.Gray;
            this.cButton1.BorderSize = ((uint)(1u));
            this.cButton1.BottomLineColor = System.Drawing.Color.DarkSlateGray;
            this.cButton1.BottomLineSize = ((uint)(0u));
            this.cButton1.DisabledBackColor = System.Drawing.Color.Black;
            this.cButton1.DisabledForeColor = System.Drawing.Color.Black;
            this.cButton1.Enabled = false;
            this.cButton1.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.cButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cButton1.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cButton1.ForeColor = System.Drawing.Color.White;
            this.cButton1.Location = new System.Drawing.Point(13, 12);
            this.cButton1.Name = "cButton1";
            this.cButton1.NormalBackColor = System.Drawing.Color.LightGray;
            this.cButton1.NormalForeColor = System.Drawing.Color.Black;
            this.cButton1.Size = new System.Drawing.Size(367, 82);
            this.cButton1.TabIndex = 4;
            this.cButton1.Text = "MODEL";
            this.cButton1.UseVisualStyleBackColor = false;
            // 
            // Frm_WorkerAdas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkGray;
            this.ClientSize = new System.Drawing.Size(1906, 958);
            this.Controls.Add(this.cButton2);
            this.Controls.Add(this.cButton3);
            this.Controls.Add(this.cButton1);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Frm_WorkerAdas";
            this.Text = "Frm_WorkerAdas";
            this.Load += new System.EventHandler(this.Frm_WorkerAdas_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Frm_WorkerAdas_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Frm_WorkerAdas_MouseMove);
            this.ResumeLayout(false);

		}

        #endregion

        private CButton cButton2;
        private CButton cButton3;
        private CButton cButton1;
    }
}