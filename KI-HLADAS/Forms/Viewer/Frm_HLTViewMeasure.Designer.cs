namespace KI_HLADAS
{
    partial class Frm_HLTViewMeasure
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
            this.panelMeasureControls = new System.Windows.Forms.Panel();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnBackToAlign = new System.Windows.Forms.Button();
            this.btnMeasureNext = new System.Windows.Forms.Button();
            this.panelResultControls = new System.Windows.Forms.Panel();
            this.btnMainFromResult = new System.Windows.Forms.Button();
            this.pic_copy = new System.Windows.Forms.PictureBox();
            this.picMainView = new KI_HLADAS.Controls.DoubleBufferedPictureBox();
            this.panelControls.SuspendLayout();
            this.panelMeasureControls.SuspendLayout();
            this.panelResultControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_copy)).BeginInit();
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
            this.lblPhaseIndicator.Text = "[ 측정 모드 ]";
            this.lblPhaseIndicator.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelControls
            // 
            this.panelControls.Controls.Add(this.panelMeasureControls);
            this.panelControls.Controls.Add(this.panelResultControls);
            this.panelControls.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelControls.Location = new System.Drawing.Point(1320, 0);
            this.panelControls.Name = "panelControls";
            this.panelControls.Size = new System.Drawing.Size(430, 910);
            this.panelControls.TabIndex = 2;
            // 
            // panelMeasureControls
            // 
            this.panelMeasureControls.AutoScroll = true;
            this.panelMeasureControls.Controls.Add(this.btnStop);
            this.panelMeasureControls.Controls.Add(this.btnBackToAlign);
            this.panelMeasureControls.Controls.Add(this.btnMeasureNext);
            this.panelMeasureControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMeasureControls.Location = new System.Drawing.Point(0, 0);
            this.panelMeasureControls.Name = "panelMeasureControls";
            this.panelMeasureControls.Size = new System.Drawing.Size(430, 910);
            this.panelMeasureControls.TabIndex = 1;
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
            // btnBackToAlign
            // 
            this.btnBackToAlign.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(85)))));
            this.btnBackToAlign.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnBackToAlign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackToAlign.Font = new System.Drawing.Font("Arial", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackToAlign.ForeColor = System.Drawing.Color.White;
            this.btnBackToAlign.Location = new System.Drawing.Point(15, 232);
            this.btnBackToAlign.Name = "btnBackToAlign";
            this.btnBackToAlign.Size = new System.Drawing.Size(390, 110);
            this.btnBackToAlign.TabIndex = 12;
            this.btnBackToAlign.Text = "← 정대로 돌아가기";
            this.btnBackToAlign.UseVisualStyleBackColor = false;
            this.btnBackToAlign.Click += new System.EventHandler(this.btnBackToAlign_Click);
            // 
            // btnMeasureNext
            // 
            this.btnMeasureNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(50)))));
            this.btnMeasureNext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMeasureNext.FlatAppearance.BorderSize = 0;
            this.btnMeasureNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMeasureNext.Font = new System.Drawing.Font("맑은 고딕", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnMeasureNext.ForeColor = System.Drawing.Color.White;
            this.btnMeasureNext.Location = new System.Drawing.Point(15, 0);
            this.btnMeasureNext.Name = "btnMeasureNext";
            this.btnMeasureNext.Size = new System.Drawing.Size(390, 110);
            this.btnMeasureNext.TabIndex = 14;
            this.btnMeasureNext.Text = "다음 ▶";
            this.btnMeasureNext.UseVisualStyleBackColor = false;
            this.btnMeasureNext.Click += new System.EventHandler(this.btnMeasureNext_Click);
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
            // pic_copy
            // 
            this.pic_copy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pic_copy.Location = new System.Drawing.Point(0, 0);
            this.pic_copy.Name = "pic_copy";
            this.pic_copy.Size = new System.Drawing.Size(1320, 910);
            this.pic_copy.TabIndex = 3;
            this.pic_copy.TabStop = false;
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
            // Frm_HLTViewMeasure
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1750, 910);
            this.Controls.Add(this.pic_copy);
            this.Controls.Add(this.picMainView);
            this.Controls.Add(this.lblPhaseIndicator);
            this.Controls.Add(this.panelControls);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Frm_HLTViewMeasure";
            this.Text = "HLT Measurement View";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Frm_HLTViewMeasure_FormClosing);
            this.Load += new System.EventHandler(this.Frm_HLTViewMeasure_Load);
            this.panelControls.ResumeLayout(false);
            this.panelMeasureControls.ResumeLayout(false);
            this.panelResultControls.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pic_copy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMainView)).EndInit();
            this.ResumeLayout(false);

        }

        private KI_HLADAS.Controls.DoubleBufferedPictureBox picMainView;
        private System.Windows.Forms.Label lblPhaseIndicator;
        private System.Windows.Forms.Panel panelControls;
        private System.Windows.Forms.Panel panelMeasureControls;
        private System.Windows.Forms.Panel panelResultControls;
        private System.Windows.Forms.Button btnMainFromResult;
        private System.Windows.Forms.Button btnBackToAlign;
        private System.Windows.Forms.Button btnMeasureNext;
        private System.Windows.Forms.PictureBox pic_copy;
        private System.Windows.Forms.Button btnStop;
    }
}
