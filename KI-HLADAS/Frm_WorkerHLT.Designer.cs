namespace KI_HLADAS
{
	partial class Frm_WorkerHLT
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
            this.BTN_TEST = new System.Windows.Forms.Button();
            this.BTN_ZERO = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // BTN_TEST
            // 
            this.BTN_TEST.Location = new System.Drawing.Point(26, 153);
            this.BTN_TEST.Name = "BTN_TEST";
            this.BTN_TEST.Size = new System.Drawing.Size(76, 30);
            this.BTN_TEST.TabIndex = 0;
            this.BTN_TEST.Text = "TEST";
            this.BTN_TEST.UseVisualStyleBackColor = true;
            this.BTN_TEST.Click += new System.EventHandler(this.BTN_TEST_Click);
            // 
            // BTN_ZERO
            // 
            this.BTN_ZERO.Location = new System.Drawing.Point(26, 189);
            this.BTN_ZERO.Name = "BTN_ZERO";
            this.BTN_ZERO.Size = new System.Drawing.Size(76, 30);
            this.BTN_ZERO.TabIndex = 1;
            this.BTN_ZERO.Text = "ZERO";
            this.BTN_ZERO.UseVisualStyleBackColor = true;
            this.BTN_ZERO.Click += new System.EventHandler(this.BTN_ZERO_Click);
            // 
            // Frm_WorkerHLT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Ivory;
            this.ClientSize = new System.Drawing.Size(1327, 910);
            this.Controls.Add(this.BTN_ZERO);
            this.Controls.Add(this.BTN_TEST);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Frm_WorkerHLT";
            this.Text = "Frm_WorkerHLT";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Frm_WorkerHLT_FormClosing);
            this.Load += new System.EventHandler(this.Frm_WorkerHLT_Load);
            this.ResumeLayout(false);

		}

        #endregion

        private System.Windows.Forms.Button BTN_TEST;
        private System.Windows.Forms.Button BTN_ZERO;
    }
}