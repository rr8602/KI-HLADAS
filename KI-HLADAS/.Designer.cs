namespace KI_HLADAS
{
    partial class Frm_HLTViewAlign
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblPhaseIndicator = new System.Windows.Forms.Label();
            this.panelControls = new System.Windows.Forms.Panel();
            this.panelAlignControls = new System.Windows.Forms.Panel();
            this.panelResultControls = new System.Windows.Forms.Panel();
            this.btnMainFromResult = new System.Windows.Forms.Button();
            this.lblAlignCoord = new System.Windows.Forms.Label();
            this.picMainView = new KI_HLADAS.HLT.DoubleBufferedPictureBox();
            this.panelControls.SuspendLayout();
            this.panelResultControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMainView)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPhaseIndicator
            // 
            this.lblPhaseIndicator.BackColor = System.Drawing.Color.Transparent;
            this.lblPhaseIndicator.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblPhaseIndicator.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblPhaseIndicator.Location = new System.Drawing.Point(20, 760);
            this.lblPhaseIndicator.Name = "lblPhaseIndicator";
            this.lblPhaseIndicator.Size = new System.Drawing.Size(400, 40);
            this.lblPhaseIndicator.TabIndex = 1;
            this.lblPhaseIndicator.Text = "[ 정대 모드 ]";
            this.lblPhaseIndicator.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelControls
            // 
            this.panelControls.Controls.Add(this.panelAlignControls);
            this.panelControls.Controls.Add(this.panelResultControls);
            this.panelControls.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelControls.Location = new System.Drawing.Point(1320, 0);
            this.panelControls.Name = "panelControls";
            this.panelControls.Size = new System.Drawing.Size(430, 910);
            this.panelControls.TabIndex = 2;
            // 
            // panelAlignControls
            // 
            this.panelAlignControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAlignControls.Location = new System.Drawing.Point(0, 0);
            this.panelAlignControls.Name = "panelAlignControls";
            this.panelAlignControls.Size = new System.Drawing.Size(430, 910);
            this.panelAlignControls.TabIndex = 0;
            // 
            // panelResultControls
            // 
            this.panelResultControls.Controls.Add(this.btnMainFromResult);
            this.panelResultControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelResultControls.Location = new System.Drawing.Point(0, 0);
            this.panelResultControls.Name = "panelResultControls";
            this.panelResultControls.Size = new System.Drawing.Size(430, 910);
            this.panelResultControls.TabIndex = 2;
            // 
            // btnMainFromResult
            // 
            this.btnMainFromResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnMainFromResult.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMainFromResult.FlatAppearance.BorderSize = 0;
            this.btnMainFromResult.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMainFromResult.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.btnMainFromResult.ForeColor = System.Drawing.Color.White;
            this.btnMainFromResult.Location = new System.Drawing.Point(15, 30);
            this.btnMainFromResult.Name = "btnMainFromResult";
            this.btnMainFromResult.Size = new System.Drawing.Size(400, 55);
            this.btnMainFromResult.TabIndex = 0;
            this.btnMainFromResult.Text = "MAIN";
            this.btnMainFromResult.UseVisualStyleBackColor = false;
            this.btnMainFromResult.Click += new System.EventHandler(this.btnMainFromResult_Click);
            // 
            // lblAlignCoord
            // 
            this.lblAlignCoord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblAlignCoord.Font = new System.Drawing.Font("맑은 고딕", 36F, System.Drawing.FontStyle.Bold);
            this.lblAlignCoord.ForeColor = System.Drawing.Color.Yellow;
            this.lblAlignCoord.Location = new System.Drawing.Point(10, 10);
            this.lblAlignCoord.Name = "lblAlignCoord";
            this.lblAlignCoord.Size = new System.Drawing.Size(500, 60);
            this.lblAlignCoord.TabIndex = 100;
            this.lblAlignCoord.Visible = false;
            // 
            // picMainView
            // 
            this.picMainView.BackColor = System.Drawing.Color.Black;
            this.picMainView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picMainView.Location = new System.Drawing.Point(0, 0);
            this.picMainView.Name = "picMainView";
            this.picMainView.Size = new System.Drawing.Size(1320, 910);
            this.picMainView.TabIndex = 0;
            this.picMainView.TabStop = false;
            // 
            // Frm_HLTViewAlign
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1750, 910);
            this.Controls.Add(this.picMainView);
            this.Controls.Add(this.lblPhaseIndicator);
            this.Controls.Add(this.panelControls);
            this.Controls.Add(this.lblAlignCoord);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Frm_HLTViewAlign";
            this.Text = "HLT Alignment View";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Frm_HLTViewAlign_FormClosing);
            this.Load += new System.EventHandler(this.Frm_HLTViewAlign_Load);
            this.panelControls.ResumeLayout(false);
            this.panelResultControls.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picMainView)).EndInit();
            this.ResumeLayout(false);

        }

        private KI_HLADAS.HLT.DoubleBufferedPictureBox picMainView;
        private System.Windows.Forms.Label lblPhaseIndicator;
        private System.Windows.Forms.Panel panelControls;
        private System.Windows.Forms.Panel panelAlignControls;
        private System.Windows.Forms.Panel panelResultControls;
        private System.Windows.Forms.Button btnMainFromResult;
        private System.Windows.Forms.Label lblAlignCoord;
    }
}
