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
            this.tableLayout = new System.Windows.Forms.TableLayoutPanel();
            this.btnTop = new KI_HLADAS.CButton();
            this.btnBody = new KI_HLADAS.CButton();
            this.panelBottom = new System.Windows.Forms.TableLayoutPanel();
            this.btnHLTHome = new KI_HLADAS.CButton();
            this.btnADASHome = new KI_HLADAS.CButton();
            this.tableLayout.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            //
            // tableLayout
            //
            this.tableLayout.ColumnCount = 1;
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayout.RowCount = 3;
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayout.Padding = new System.Windows.Forms.Padding(8);
            this.tableLayout.Location = new System.Drawing.Point(0, 0);
            this.tableLayout.Name = "tableLayout";
            this.tableLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.tableLayout.Controls.Add(this.btnTop, 0, 0);
            this.tableLayout.Controls.Add(this.btnBody, 0, 1);
            this.tableLayout.Controls.Add(this.panelBottom, 0, 2);
            //
            // btnTop — 비상정지 상태
            //
            this.btnTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnTop.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(212)))), ((int)(((byte)(218)))));
            this.btnTop.BorderSize = ((uint)(1u));
            this.btnTop.BottomLineColor = System.Drawing.Color.Transparent;
            this.btnTop.BottomLineSize = ((uint)(0u));
            this.btnTop.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnTop.DisabledForeColor = System.Drawing.Color.White;
            this.btnTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTop.Enabled = false;
            this.btnTop.FlatAppearance.BorderSize = 0;
            this.btnTop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTop.Font = new System.Drawing.Font("맑은 고딕", 36F, System.Drawing.FontStyle.Bold);
            this.btnTop.ForeColor = System.Drawing.Color.White;
            this.btnTop.Margin = new System.Windows.Forms.Padding(4);
            this.btnTop.Name = "btnTop";
            this.btnTop.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnTop.NormalForeColor = System.Drawing.Color.White;
            this.btnTop.TabIndex = 0;
            this.btnTop.Text = "비상정지: 정상";
            this.btnTop.UseVisualStyleBackColor = false;
            //
            // btnBody — 프로세스 메시지
            //
            this.btnBody.BackColor = System.Drawing.Color.White;
            this.btnBody.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(212)))), ((int)(((byte)(218)))));
            this.btnBody.BorderSize = ((uint)(1u));
            this.btnBody.BottomLineColor = System.Drawing.Color.Transparent;
            this.btnBody.BottomLineSize = ((uint)(0u));
            this.btnBody.DisabledBackColor = System.Drawing.Color.White;
            this.btnBody.DisabledForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btnBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBody.Enabled = false;
            this.btnBody.FlatAppearance.BorderSize = 0;
            this.btnBody.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBody.Font = new System.Drawing.Font("맑은 고딕", 28F, System.Drawing.FontStyle.Bold);
            this.btnBody.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btnBody.Margin = new System.Windows.Forms.Padding(4);
            this.btnBody.Name = "btnBody";
            this.btnBody.NormalBackColor = System.Drawing.Color.White;
            this.btnBody.NormalForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btnBody.TabIndex = 1;
            this.btnBody.Text = "대기";
            this.btnBody.UseVisualStyleBackColor = false;
            //
            // panelBottom — 하단 4칸 (좌측 2칸 사용, 우측 2칸 차후 대비)
            //
            this.panelBottom.ColumnCount = 4;
            this.panelBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.panelBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.panelBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.panelBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.panelBottom.RowCount = 1;
            this.panelBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBottom.Margin = new System.Windows.Forms.Padding(0);
            this.panelBottom.Padding = new System.Windows.Forms.Padding(0);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.panelBottom.Controls.Add(this.btnHLTHome, 0, 0);
            this.panelBottom.Controls.Add(this.btnADASHome, 1, 0);
            //
            // btnHLTHome
            //
            this.btnHLTHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnHLTHome.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(212)))), ((int)(((byte)(218)))));
            this.btnHLTHome.BorderSize = ((uint)(1u));
            this.btnHLTHome.BottomLineColor = System.Drawing.Color.Transparent;
            this.btnHLTHome.BottomLineSize = ((uint)(0u));
            this.btnHLTHome.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnHLTHome.DisabledForeColor = System.Drawing.Color.White;
            this.btnHLTHome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnHLTHome.Enabled = false;
            this.btnHLTHome.FlatAppearance.BorderSize = 0;
            this.btnHLTHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHLTHome.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.btnHLTHome.ForeColor = System.Drawing.Color.White;
            this.btnHLTHome.Margin = new System.Windows.Forms.Padding(4);
            this.btnHLTHome.Name = "btnHLTHome";
            this.btnHLTHome.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnHLTHome.NormalForeColor = System.Drawing.Color.White;
            this.btnHLTHome.TabIndex = 2;
            this.btnHLTHome.Text = "HLT 홈포지션";
            this.btnHLTHome.UseVisualStyleBackColor = false;
            //
            // btnADASHome
            //
            this.btnADASHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnADASHome.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(212)))), ((int)(((byte)(218)))));
            this.btnADASHome.BorderSize = ((uint)(1u));
            this.btnADASHome.BottomLineColor = System.Drawing.Color.Transparent;
            this.btnADASHome.BottomLineSize = ((uint)(0u));
            this.btnADASHome.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnADASHome.DisabledForeColor = System.Drawing.Color.White;
            this.btnADASHome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnADASHome.Enabled = false;
            this.btnADASHome.FlatAppearance.BorderSize = 0;
            this.btnADASHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnADASHome.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.btnADASHome.ForeColor = System.Drawing.Color.White;
            this.btnADASHome.Margin = new System.Windows.Forms.Padding(4);
            this.btnADASHome.Name = "btnADASHome";
            this.btnADASHome.NormalBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnADASHome.NormalForeColor = System.Drawing.Color.White;
            this.btnADASHome.TabIndex = 3;
            this.btnADASHome.Text = "ADAS 홈포지션";
            this.btnADASHome.UseVisualStyleBackColor = false;
            //
            // Frm_Notice
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1920, 1040);
            this.Controls.Add(this.tableLayout);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Frm_Notice";
            this.Text = "Frm_Notice";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Frm_Notice_FormClosing);
            this.Load += new System.EventHandler(this.Frm_Notice_Load);
            this.panelBottom.ResumeLayout(false);
            this.tableLayout.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayout;
        private System.Windows.Forms.TableLayoutPanel panelBottom;
        private CButton btnTop;
        private CButton btnBody;
        private CButton btnHLTHome;
        private CButton btnADASHome;
    }
}
