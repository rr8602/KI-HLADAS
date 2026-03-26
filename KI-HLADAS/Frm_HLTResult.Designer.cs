namespace KI_HLADAS
{
    partial class Frm_HLTResult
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblHighHeader = new System.Windows.Forms.Label();
            this.lblHighColItem = new System.Windows.Forms.Label();
            this.lblHighColLeft = new System.Windows.Forms.Label();
            this.lblHighColRight = new System.Windows.Forms.Label();
            this.lblHighItemCD = new System.Windows.Forms.Label();
            this.lblHighItemUD = new System.Windows.Forms.Label();
            this.lblHighItemLR = new System.Windows.Forms.Label();
            this.lblHighLCD = new System.Windows.Forms.Label();
            this.lblHighLUD = new System.Windows.Forms.Label();
            this.lblHighLLR = new System.Windows.Forms.Label();
            this.lblHighRCD = new System.Windows.Forms.Label();
            this.lblHighRUD = new System.Windows.Forms.Label();
            this.lblHighRLR = new System.Windows.Forms.Label();
            this.lblLowHeader = new System.Windows.Forms.Label();
            this.lblLowColItem = new System.Windows.Forms.Label();
            this.lblLowColLeft = new System.Windows.Forms.Label();
            this.lblLowColRight = new System.Windows.Forms.Label();
            this.lblLowItemCD = new System.Windows.Forms.Label();
            this.lblLowItemUD = new System.Windows.Forms.Label();
            this.lblLowItemLR = new System.Windows.Forms.Label();
            this.lblLowLCD = new System.Windows.Forms.Label();
            this.lblLowLUD = new System.Windows.Forms.Label();
            this.lblLowLLR = new System.Windows.Forms.Label();
            this.lblLowRCD = new System.Windows.Forms.Label();
            this.lblLowRUD = new System.Windows.Forms.Label();
            this.lblLowRLR = new System.Windows.Forms.Label();
            this.lblTotalResult = new System.Windows.Forms.Label();
            this.lstInfo = new System.Windows.Forms.ListBox();
            this.btnMain = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblHighHeader  (y=20)
            //
            this.lblHighHeader.SetBounds(20, 20, 960, 42);
            this.lblHighHeader.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblHighHeader.ForeColor = System.Drawing.Color.Yellow;
            this.lblHighHeader.BackColor = System.Drawing.Color.FromArgb(50, 50, 55);
            this.lblHighHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHighHeader.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblHighHeader.Text = "상향등 (HIGH)";
            this.lblHighHeader.Name = "lblHighHeader";
            //
            // lblHighColItem  (y=63)
            //
            this.lblHighColItem.SetBounds(20, 63, 130, 35);
            this.lblHighColItem.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblHighColItem.ForeColor = System.Drawing.Color.LightGray;
            this.lblHighColItem.BackColor = System.Drawing.Color.FromArgb(40, 40, 44);
            this.lblHighColItem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighColItem.Text = "항목";
            this.lblHighColItem.Name = "lblHighColItem";
            //
            // lblHighColLeft
            //
            this.lblHighColLeft.SetBounds(150, 63, 415, 35);
            this.lblHighColLeft.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblHighColLeft.ForeColor = System.Drawing.Color.White;
            this.lblHighColLeft.BackColor = System.Drawing.Color.FromArgb(40, 40, 44);
            this.lblHighColLeft.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighColLeft.Text = "◀ 좌측";
            this.lblHighColLeft.Name = "lblHighColLeft";
            //
            // lblHighColRight
            //
            this.lblHighColRight.SetBounds(565, 63, 415, 35);
            this.lblHighColRight.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblHighColRight.ForeColor = System.Drawing.Color.White;
            this.lblHighColRight.BackColor = System.Drawing.Color.FromArgb(40, 40, 44);
            this.lblHighColRight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighColRight.Text = "우측 ▶";
            this.lblHighColRight.Name = "lblHighColRight";
            //
            // lblHighItemCD  (y=99)
            //
            this.lblHighItemCD.SetBounds(20, 99, 130, 56);
            this.lblHighItemCD.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblHighItemCD.ForeColor = System.Drawing.Color.LightGray;
            this.lblHighItemCD.BackColor = System.Drawing.Color.FromArgb(30, 30, 33);
            this.lblHighItemCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighItemCD.Text = "광도 (CD)";
            this.lblHighItemCD.Name = "lblHighItemCD";
            //
            // lblHighLCD
            //
            this.lblHighLCD.SetBounds(150, 99, 415, 56);
            this.lblHighLCD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblHighLCD.ForeColor = System.Drawing.Color.White;
            this.lblHighLCD.BackColor = System.Drawing.Color.FromArgb(25, 25, 28);
            this.lblHighLCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighLCD.Text = "-";
            this.lblHighLCD.Name = "lblHighLCD";
            //
            // lblHighRCD
            //
            this.lblHighRCD.SetBounds(565, 99, 415, 56);
            this.lblHighRCD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblHighRCD.ForeColor = System.Drawing.Color.White;
            this.lblHighRCD.BackColor = System.Drawing.Color.FromArgb(25, 25, 28);
            this.lblHighRCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighRCD.Text = "-";
            this.lblHighRCD.Name = "lblHighRCD";
            //
            // lblHighItemUD  (y=156)
            //
            this.lblHighItemUD.SetBounds(20, 156, 130, 56);
            this.lblHighItemUD.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblHighItemUD.ForeColor = System.Drawing.Color.LightGray;
            this.lblHighItemUD.BackColor = System.Drawing.Color.FromArgb(30, 30, 33);
            this.lblHighItemUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighItemUD.Text = "상하 (UD)";
            this.lblHighItemUD.Name = "lblHighItemUD";
            //
            // lblHighLUD
            //
            this.lblHighLUD.SetBounds(150, 156, 415, 56);
            this.lblHighLUD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblHighLUD.ForeColor = System.Drawing.Color.White;
            this.lblHighLUD.BackColor = System.Drawing.Color.FromArgb(25, 25, 28);
            this.lblHighLUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighLUD.Text = "-";
            this.lblHighLUD.Name = "lblHighLUD";
            //
            // lblHighRUD
            //
            this.lblHighRUD.SetBounds(565, 156, 415, 56);
            this.lblHighRUD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblHighRUD.ForeColor = System.Drawing.Color.White;
            this.lblHighRUD.BackColor = System.Drawing.Color.FromArgb(25, 25, 28);
            this.lblHighRUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighRUD.Text = "-";
            this.lblHighRUD.Name = "lblHighRUD";
            //
            // lblHighItemLR  (y=213)
            //
            this.lblHighItemLR.SetBounds(20, 213, 130, 56);
            this.lblHighItemLR.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblHighItemLR.ForeColor = System.Drawing.Color.LightGray;
            this.lblHighItemLR.BackColor = System.Drawing.Color.FromArgb(30, 30, 33);
            this.lblHighItemLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighItemLR.Text = "좌우 (LR)";
            this.lblHighItemLR.Name = "lblHighItemLR";
            //
            // lblHighLLR
            //
            this.lblHighLLR.SetBounds(150, 213, 415, 56);
            this.lblHighLLR.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblHighLLR.ForeColor = System.Drawing.Color.White;
            this.lblHighLLR.BackColor = System.Drawing.Color.FromArgb(25, 25, 28);
            this.lblHighLLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighLLR.Text = "-";
            this.lblHighLLR.Name = "lblHighLLR";
            //
            // lblHighRLR
            //
            this.lblHighRLR.SetBounds(565, 213, 415, 56);
            this.lblHighRLR.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblHighRLR.ForeColor = System.Drawing.Color.White;
            this.lblHighRLR.BackColor = System.Drawing.Color.FromArgb(25, 25, 28);
            this.lblHighRLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighRLR.Text = "-";
            this.lblHighRLR.Name = "lblHighRLR";
            //
            // lblLowHeader  (y=279)
            //
            this.lblLowHeader.SetBounds(20, 279, 960, 42);
            this.lblLowHeader.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblLowHeader.ForeColor = System.Drawing.Color.Cyan;
            this.lblLowHeader.BackColor = System.Drawing.Color.FromArgb(50, 50, 55);
            this.lblLowHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLowHeader.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblLowHeader.Text = "하향등 (LOW)";
            this.lblLowHeader.Name = "lblLowHeader";
            //
            // lblLowColItem  (y=322)
            //
            this.lblLowColItem.SetBounds(20, 322, 130, 35);
            this.lblLowColItem.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblLowColItem.ForeColor = System.Drawing.Color.LightGray;
            this.lblLowColItem.BackColor = System.Drawing.Color.FromArgb(40, 40, 44);
            this.lblLowColItem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowColItem.Text = "항목";
            this.lblLowColItem.Name = "lblLowColItem";
            //
            // lblLowColLeft
            //
            this.lblLowColLeft.SetBounds(150, 322, 415, 35);
            this.lblLowColLeft.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblLowColLeft.ForeColor = System.Drawing.Color.White;
            this.lblLowColLeft.BackColor = System.Drawing.Color.FromArgb(40, 40, 44);
            this.lblLowColLeft.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowColLeft.Text = "◀ 좌측";
            this.lblLowColLeft.Name = "lblLowColLeft";
            //
            // lblLowColRight
            //
            this.lblLowColRight.SetBounds(565, 322, 415, 35);
            this.lblLowColRight.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblLowColRight.ForeColor = System.Drawing.Color.White;
            this.lblLowColRight.BackColor = System.Drawing.Color.FromArgb(40, 40, 44);
            this.lblLowColRight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowColRight.Text = "우측 ▶";
            this.lblLowColRight.Name = "lblLowColRight";
            //
            // lblLowItemCD  (y=358)
            //
            this.lblLowItemCD.SetBounds(20, 358, 130, 56);
            this.lblLowItemCD.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblLowItemCD.ForeColor = System.Drawing.Color.LightGray;
            this.lblLowItemCD.BackColor = System.Drawing.Color.FromArgb(30, 30, 33);
            this.lblLowItemCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowItemCD.Text = "광도 (CD)";
            this.lblLowItemCD.Name = "lblLowItemCD";
            //
            // lblLowLCD
            //
            this.lblLowLCD.SetBounds(150, 358, 415, 56);
            this.lblLowLCD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblLowLCD.ForeColor = System.Drawing.Color.White;
            this.lblLowLCD.BackColor = System.Drawing.Color.FromArgb(25, 25, 28);
            this.lblLowLCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowLCD.Text = "-";
            this.lblLowLCD.Name = "lblLowLCD";
            //
            // lblLowRCD
            //
            this.lblLowRCD.SetBounds(565, 358, 415, 56);
            this.lblLowRCD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblLowRCD.ForeColor = System.Drawing.Color.White;
            this.lblLowRCD.BackColor = System.Drawing.Color.FromArgb(25, 25, 28);
            this.lblLowRCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowRCD.Text = "-";
            this.lblLowRCD.Name = "lblLowRCD";
            //
            // lblLowItemUD  (y=415)
            //
            this.lblLowItemUD.SetBounds(20, 415, 130, 56);
            this.lblLowItemUD.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblLowItemUD.ForeColor = System.Drawing.Color.LightGray;
            this.lblLowItemUD.BackColor = System.Drawing.Color.FromArgb(30, 30, 33);
            this.lblLowItemUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowItemUD.Text = "상하 (UD)";
            this.lblLowItemUD.Name = "lblLowItemUD";
            //
            // lblLowLUD
            //
            this.lblLowLUD.SetBounds(150, 415, 415, 56);
            this.lblLowLUD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblLowLUD.ForeColor = System.Drawing.Color.White;
            this.lblLowLUD.BackColor = System.Drawing.Color.FromArgb(25, 25, 28);
            this.lblLowLUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowLUD.Text = "-";
            this.lblLowLUD.Name = "lblLowLUD";
            //
            // lblLowRUD
            //
            this.lblLowRUD.SetBounds(565, 415, 415, 56);
            this.lblLowRUD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblLowRUD.ForeColor = System.Drawing.Color.White;
            this.lblLowRUD.BackColor = System.Drawing.Color.FromArgb(25, 25, 28);
            this.lblLowRUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowRUD.Text = "-";
            this.lblLowRUD.Name = "lblLowRUD";
            //
            // lblLowItemLR  (y=472)
            //
            this.lblLowItemLR.SetBounds(20, 472, 130, 56);
            this.lblLowItemLR.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblLowItemLR.ForeColor = System.Drawing.Color.LightGray;
            this.lblLowItemLR.BackColor = System.Drawing.Color.FromArgb(30, 30, 33);
            this.lblLowItemLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowItemLR.Text = "좌우 (LR)";
            this.lblLowItemLR.Name = "lblLowItemLR";
            //
            // lblLowLLR
            //
            this.lblLowLLR.SetBounds(150, 472, 415, 56);
            this.lblLowLLR.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblLowLLR.ForeColor = System.Drawing.Color.White;
            this.lblLowLLR.BackColor = System.Drawing.Color.FromArgb(25, 25, 28);
            this.lblLowLLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowLLR.Text = "-";
            this.lblLowLLR.Name = "lblLowLLR";
            //
            // lblLowRLR
            //
            this.lblLowRLR.SetBounds(565, 472, 415, 56);
            this.lblLowRLR.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblLowRLR.ForeColor = System.Drawing.Color.White;
            this.lblLowRLR.BackColor = System.Drawing.Color.FromArgb(25, 25, 28);
            this.lblLowRLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowRLR.Text = "-";
            this.lblLowRLR.Name = "lblLowRLR";
            //
            // lblTotalResult  (y=538)
            //
            this.lblTotalResult.SetBounds(20, 538, 960, 70);
            this.lblTotalResult.Text = "종합 판정: -";
            this.lblTotalResult.Font = new System.Drawing.Font("맑은 고딕", 32F, System.Drawing.FontStyle.Bold);
            this.lblTotalResult.ForeColor = System.Drawing.Color.Gray;
            this.lblTotalResult.BackColor = System.Drawing.Color.FromArgb(50, 50, 55);
            this.lblTotalResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTotalResult.Name = "lblTotalResult";
            //
            // lstInfo  (y=618)
            //
            this.lstInfo.SetBounds(20, 618, 960, 60);
            this.lstInfo.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lstInfo.BackColor = System.Drawing.Color.FromArgb(30, 30, 33);
            this.lstInfo.ForeColor = System.Drawing.Color.FromArgb(249, 6, 6);
            this.lstInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstInfo.Name = "lstInfo";
            //
            // btnMain
            //
            this.btnMain.SetBounds(860, 20, 120, 40);
            this.btnMain.Text = "MAIN";
            this.btnMain.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnMain.ForeColor = System.Drawing.Color.White;
            this.btnMain.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnMain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMain.FlatAppearance.BorderSize = 0;
            this.btnMain.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMain.Name = "btnMain";
            this.btnMain.Click += new System.EventHandler(this.btnMain_Click);
            //
            // Frm_HLTResult
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.ForeColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Controls.Add(this.lblHighHeader);
            this.Controls.Add(this.lblHighColItem);
            this.Controls.Add(this.lblHighColLeft);
            this.Controls.Add(this.lblHighColRight);
            this.Controls.Add(this.lblHighItemCD);
            this.Controls.Add(this.lblHighLCD);
            this.Controls.Add(this.lblHighRCD);
            this.Controls.Add(this.lblHighItemUD);
            this.Controls.Add(this.lblHighLUD);
            this.Controls.Add(this.lblHighRUD);
            this.Controls.Add(this.lblHighItemLR);
            this.Controls.Add(this.lblHighLLR);
            this.Controls.Add(this.lblHighRLR);
            this.Controls.Add(this.lblLowHeader);
            this.Controls.Add(this.lblLowColItem);
            this.Controls.Add(this.lblLowColLeft);
            this.Controls.Add(this.lblLowColRight);
            this.Controls.Add(this.lblLowItemCD);
            this.Controls.Add(this.lblLowLCD);
            this.Controls.Add(this.lblLowRCD);
            this.Controls.Add(this.lblLowItemUD);
            this.Controls.Add(this.lblLowLUD);
            this.Controls.Add(this.lblLowRUD);
            this.Controls.Add(this.lblLowItemLR);
            this.Controls.Add(this.lblLowLLR);
            this.Controls.Add(this.lblLowRLR);
            this.Controls.Add(this.lblTotalResult);
            this.Controls.Add(this.lstInfo);
            this.Controls.Add(this.btnMain);
            this.Name = "Frm_HLTResult";
            this.Text = "HLT Result";
            this.Resize += new System.EventHandler(this.Frm_HLTResult_Resize);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblHighHeader;
        private System.Windows.Forms.Label lblHighColItem;
        private System.Windows.Forms.Label lblHighColLeft;
        private System.Windows.Forms.Label lblHighColRight;
        private System.Windows.Forms.Label lblHighItemCD;
        private System.Windows.Forms.Label lblHighItemUD;
        private System.Windows.Forms.Label lblHighItemLR;
        private System.Windows.Forms.Label lblHighLCD;
        private System.Windows.Forms.Label lblHighLUD;
        private System.Windows.Forms.Label lblHighLLR;
        private System.Windows.Forms.Label lblHighRCD;
        private System.Windows.Forms.Label lblHighRUD;
        private System.Windows.Forms.Label lblHighRLR;
        private System.Windows.Forms.Label lblLowHeader;
        private System.Windows.Forms.Label lblLowColItem;
        private System.Windows.Forms.Label lblLowColLeft;
        private System.Windows.Forms.Label lblLowColRight;
        private System.Windows.Forms.Label lblLowItemCD;
        private System.Windows.Forms.Label lblLowItemUD;
        private System.Windows.Forms.Label lblLowItemLR;
        private System.Windows.Forms.Label lblLowLCD;
        private System.Windows.Forms.Label lblLowLUD;
        private System.Windows.Forms.Label lblLowLLR;
        private System.Windows.Forms.Label lblLowRCD;
        private System.Windows.Forms.Label lblLowRUD;
        private System.Windows.Forms.Label lblLowRLR;
        private System.Windows.Forms.Label lblTotalResult;
        private System.Windows.Forms.ListBox lstInfo;
        private System.Windows.Forms.Button btnMain;
    }
}
