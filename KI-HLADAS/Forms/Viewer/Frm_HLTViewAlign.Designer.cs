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
            this.picMainView = new KI_HLADAS.Controls.DoubleBufferedPictureBox();
            this.lblAlignCoord = new System.Windows.Forms.Label();
            this.panelControls = new System.Windows.Forms.Panel();
            this.panelAlignControls = new System.Windows.Forms.Panel();
            this.btnAlignNext = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.panelResultControls = new System.Windows.Forms.Panel();
            this.btnMainFromResult = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picMainView)).BeginInit();
            this.panelControls.SuspendLayout();
            this.panelAlignControls.SuspendLayout();
            this.panelResultControls.SuspendLayout();
            this.SuspendLayout();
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
            // lblAlignCoord
            //
            this.lblAlignCoord.BackColor = System.Drawing.Color.Transparent;
            this.lblAlignCoord.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblAlignCoord.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblAlignCoord.Location = new System.Drawing.Point(20, 760);
            this.lblAlignCoord.Name = "lblAlignCoord";
            this.lblAlignCoord.Size = new System.Drawing.Size(400, 40);
            this.lblAlignCoord.TabIndex = 1;
            this.lblAlignCoord.Text = "";
            this.lblAlignCoord.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAlignCoord.Visible = false;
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
            this.panelAlignControls.AutoScroll = true;
            this.panelAlignControls.Controls.Add(this.btnAlignNext);
            this.panelAlignControls.Controls.Add(this.btnStop);
            this.panelAlignControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAlignControls.Location = new System.Drawing.Point(0, 0);
            this.panelAlignControls.Name = "panelAlignControls";
            this.panelAlignControls.Size = new System.Drawing.Size(430, 910);
            this.panelAlignControls.TabIndex = 1;
            //
            // btnAlignNext
            //
            this.btnAlignNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(50)))));
            this.btnAlignNext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAlignNext.FlatAppearance.BorderSize = 0;
            this.btnAlignNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlignNext.Font = new System.Drawing.Font("맑은 고딕", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAlignNext.ForeColor = System.Drawing.Color.White;
            this.btnAlignNext.Location = new System.Drawing.Point(15, 0);
            this.btnAlignNext.Name = "btnAlignNext";
            this.btnAlignNext.Size = new System.Drawing.Size(390, 110);
            this.btnAlignNext.TabIndex = 14;
            this.btnAlignNext.Text = "다음 ▶";
            this.btnAlignNext.UseVisualStyleBackColor = false;
            this.btnAlignNext.Click += new System.EventHandler(this.btnAlignNext_Click);
            //
            // btnStop
            //
            this.btnStop.BackColor = System.Drawing.Color.Red;
            this.btnStop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStop.FlatAppearance.BorderSize = 0;
            this.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStop.Font = new System.Drawing.Font("맑은 고딕", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnStop.ForeColor = System.Drawing.Color.White;
            this.btnStop.Location = new System.Drawing.Point(15, 116);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(390, 110);
            this.btnStop.TabIndex = 15;
            this.btnStop.Text = "정지";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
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
            // Frm_HLTViewAlign
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1750, 910);
            this.Controls.Add(this.picMainView);
            this.Controls.Add(this.lblAlignCoord);
            this.Controls.Add(this.panelControls);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Frm_HLTViewAlign";
            this.Text = "HLT Alignment View";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Frm_HLTViewAlign_FormClosing);
            this.Load += new System.EventHandler(this.Frm_HLTViewAlign_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picMainView)).EndInit();
            this.panelControls.ResumeLayout(false);
            this.panelAlignControls.ResumeLayout(false);
            this.panelResultControls.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private KI_HLADAS.Controls.DoubleBufferedPictureBox picMainView;
        private System.Windows.Forms.Label lblAlignCoord;
        private System.Windows.Forms.Panel panelControls;
        private System.Windows.Forms.Panel panelAlignControls;
        private System.Windows.Forms.Panel panelResultControls;
        private System.Windows.Forms.Button btnMainFromResult;
        private System.Windows.Forms.Button btnAlignNext;
        private System.Windows.Forms.Button btnStop;
    }
}
