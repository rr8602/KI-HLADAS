namespace KI_HLADAS
{
	partial class Frm_Virtual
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
            this.BTN_WHEELBASE_OK = new KI_HLADAS.ToggleButton();
            this.BTN_HOME_POSITION = new KI_HLADAS.ToggleButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.editXPos = new System.Windows.Forms.TextBox();
            this.editYPos = new System.Windows.Forms.TextBox();
            this.BTN_SET_POSITION = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // BTN_WHEELBASE_OK
            // 
            this.BTN_WHEELBASE_OK.BackColor = System.Drawing.Color.LightGray;
            this.BTN_WHEELBASE_OK.BorderColor = System.Drawing.Color.Black;
            this.BTN_WHEELBASE_OK.BorderSize = ((uint)(1u));
            this.BTN_WHEELBASE_OK.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.BTN_WHEELBASE_OK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_WHEELBASE_OK.ForeColor = System.Drawing.Color.Black;
            this.BTN_WHEELBASE_OK.IsToggled = false;
            this.BTN_WHEELBASE_OK.Location = new System.Drawing.Point(185, 36);
            this.BTN_WHEELBASE_OK.Name = "BTN_WHEELBASE_OK";
            this.BTN_WHEELBASE_OK.NormalBackColor = System.Drawing.Color.LightGray;
            this.BTN_WHEELBASE_OK.NormalForeColor = System.Drawing.Color.Black;
            this.BTN_WHEELBASE_OK.Size = new System.Drawing.Size(137, 43);
            this.BTN_WHEELBASE_OK.TabIndex = 1;
            this.BTN_WHEELBASE_OK.Text = "Wheel Base OK";
            this.BTN_WHEELBASE_OK.ToggleBackColor = System.Drawing.Color.LightGreen;
            this.BTN_WHEELBASE_OK.ToggleForeColor = System.Drawing.Color.Black;
            this.BTN_WHEELBASE_OK.UseVisualStyleBackColor = false;
            this.BTN_WHEELBASE_OK.Click += new System.EventHandler(this.BTN_WHEELBASE_OK_Click);
            // 
            // BTN_HOME_POSITION
            // 
            this.BTN_HOME_POSITION.BackColor = System.Drawing.Color.LightGray;
            this.BTN_HOME_POSITION.BorderColor = System.Drawing.Color.Black;
            this.BTN_HOME_POSITION.BorderSize = ((uint)(1u));
            this.BTN_HOME_POSITION.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.BTN_HOME_POSITION.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_HOME_POSITION.ForeColor = System.Drawing.Color.Black;
            this.BTN_HOME_POSITION.IsToggled = false;
            this.BTN_HOME_POSITION.Location = new System.Drawing.Point(33, 36);
            this.BTN_HOME_POSITION.Name = "BTN_HOME_POSITION";
            this.BTN_HOME_POSITION.NormalBackColor = System.Drawing.Color.LightGray;
            this.BTN_HOME_POSITION.NormalForeColor = System.Drawing.Color.Black;
            this.BTN_HOME_POSITION.Size = new System.Drawing.Size(135, 43);
            this.BTN_HOME_POSITION.TabIndex = 0;
            this.BTN_HOME_POSITION.Text = "Home Position";
            this.BTN_HOME_POSITION.ToggleBackColor = System.Drawing.Color.LightGreen;
            this.BTN_HOME_POSITION.ToggleForeColor = System.Drawing.Color.Black;
            this.BTN_HOME_POSITION.UseVisualStyleBackColor = false;
            this.BTN_HOME_POSITION.Click += new System.EventHandler(this.BTN_HOME_POSITION_Click);
            // 
            // label1
            // 
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Location = new System.Drawing.Point(33, 438);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(289, 26);
            this.label1.TabIndex = 2;
            this.label1.Text = "HLT 좌표 설정";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Location = new System.Drawing.Point(33, 480);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(115, 21);
            this.label2.TabIndex = 2;
            this.label2.Text = "X 좌표 설정";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Location = new System.Drawing.Point(33, 515);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(115, 21);
            this.label3.TabIndex = 2;
            this.label3.Text = "Y 좌표 설정";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // editXPos
            // 
            this.editXPos.Location = new System.Drawing.Point(163, 480);
            this.editXPos.Name = "editXPos";
            this.editXPos.Size = new System.Drawing.Size(86, 21);
            this.editXPos.TabIndex = 3;
            // 
            // editYPos
            // 
            this.editYPos.Location = new System.Drawing.Point(163, 515);
            this.editYPos.Name = "editYPos";
            this.editYPos.Size = new System.Drawing.Size(86, 21);
            this.editYPos.TabIndex = 3;
            // 
            // BTN_SET_POSITION
            // 
            this.BTN_SET_POSITION.Location = new System.Drawing.Point(255, 480);
            this.BTN_SET_POSITION.Name = "BTN_SET_POSITION";
            this.BTN_SET_POSITION.Size = new System.Drawing.Size(67, 56);
            this.BTN_SET_POSITION.TabIndex = 4;
            this.BTN_SET_POSITION.Text = "좌표전송";
            this.BTN_SET_POSITION.UseVisualStyleBackColor = true;
            this.BTN_SET_POSITION.Click += new System.EventHandler(this.BTN_SET_POSITION_Click);
            // 
            // Frm_Virtual
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(970, 642);
            this.Controls.Add(this.BTN_SET_POSITION);
            this.Controls.Add(this.editYPos);
            this.Controls.Add(this.editXPos);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BTN_WHEELBASE_OK);
            this.Controls.Add(this.BTN_HOME_POSITION);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Frm_Virtual";
            this.Text = "Frm_Virtual";
            this.Load += new System.EventHandler(this.Frm_Virtual_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion

		private ToggleButton BTN_HOME_POSITION;
		private ToggleButton BTN_WHEELBASE_OK;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox editXPos;
        private System.Windows.Forms.TextBox editYPos;
        private System.Windows.Forms.Button BTN_SET_POSITION;
    }
}