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
            this.BTN_DATE = new KI_HLADAS.CButton();
            this.lblCount = new System.Windows.Forms.Label();
            this.BTN_RESULT_SAVE = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listView1
            // 
            this.listView1.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(27, 66);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(938, 571);
            this.listView1.TabIndex = 0;
            this.listView1.UseCompatibleStateImageBehavior = false;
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
            this.BTN_DATE.ForeColor = System.Drawing.Color.Black;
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
            // lblCount
            // 
            this.lblCount.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCount.Location = new System.Drawing.Point(704, 13);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(270, 40);
            this.lblCount.TabIndex = 190;
            this.lblCount.Text = "Result : 0";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // BTN_RESULT_SAVE
            // 
            this.BTN_RESULT_SAVE.Location = new System.Drawing.Point(27, 643);
            this.BTN_RESULT_SAVE.Name = "BTN_RESULT_SAVE";
            this.BTN_RESULT_SAVE.Size = new System.Drawing.Size(126, 39);
            this.BTN_RESULT_SAVE.TabIndex = 191;
            this.BTN_RESULT_SAVE.Text = "Result Save Test";
            this.BTN_RESULT_SAVE.UseVisualStyleBackColor = true;
            this.BTN_RESULT_SAVE.Click += new System.EventHandler(this.BTN_RESULT_SAVE_Click);
            // 
            // Frm_TestMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1406, 1124);
            this.Controls.Add(this.BTN_RESULT_SAVE);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.BTN_DATE);
            this.Controls.Add(this.listView1);
            this.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Frm_TestMain";
            this.Text = "Frm_TestMain";
            this.Load += new System.EventHandler(this.Frm_TestMain_Load);
            this.ResumeLayout(false);

		}

        #endregion

        private System.Windows.Forms.ListView listView1;
        private CButton BTN_DATE;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button BTN_RESULT_SAVE;
    }
}