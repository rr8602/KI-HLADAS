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
            // lblHighHeader
            // 
            this.lblHighHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(55)))));
            this.lblHighHeader.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblHighHeader.ForeColor = System.Drawing.Color.Yellow;
            this.lblHighHeader.Location = new System.Drawing.Point(20, 20);
            this.lblHighHeader.Name = "lblHighHeader";
            this.lblHighHeader.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblHighHeader.Size = new System.Drawing.Size(960, 42);
            this.lblHighHeader.TabIndex = 0;
            this.lblHighHeader.Text = "상향등 (HIGH)";
            this.lblHighHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHighColItem
            // 
            this.lblHighColItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(44)))));
            this.lblHighColItem.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblHighColItem.ForeColor = System.Drawing.Color.LightGray;
            this.lblHighColItem.Location = new System.Drawing.Point(20, 63);
            this.lblHighColItem.Name = "lblHighColItem";
            this.lblHighColItem.Size = new System.Drawing.Size(130, 35);
            this.lblHighColItem.TabIndex = 1;
            this.lblHighColItem.Text = "항목";
            this.lblHighColItem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHighColLeft
            // 
            this.lblHighColLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(44)))));
            this.lblHighColLeft.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblHighColLeft.ForeColor = System.Drawing.Color.White;
            this.lblHighColLeft.Location = new System.Drawing.Point(150, 63);
            this.lblHighColLeft.Name = "lblHighColLeft";
            this.lblHighColLeft.Size = new System.Drawing.Size(415, 35);
            this.lblHighColLeft.TabIndex = 2;
            this.lblHighColLeft.Text = "◀ 좌측";
            this.lblHighColLeft.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHighColRight
            // 
            this.lblHighColRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(44)))));
            this.lblHighColRight.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblHighColRight.ForeColor = System.Drawing.Color.White;
            this.lblHighColRight.Location = new System.Drawing.Point(565, 63);
            this.lblHighColRight.Name = "lblHighColRight";
            this.lblHighColRight.Size = new System.Drawing.Size(415, 35);
            this.lblHighColRight.TabIndex = 3;
            this.lblHighColRight.Text = "우측 ▶";
            this.lblHighColRight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHighItemCD
            // 
            this.lblHighItemCD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(33)))));
            this.lblHighItemCD.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblHighItemCD.ForeColor = System.Drawing.Color.LightGray;
            this.lblHighItemCD.Location = new System.Drawing.Point(20, 99);
            this.lblHighItemCD.Name = "lblHighItemCD";
            this.lblHighItemCD.Size = new System.Drawing.Size(130, 56);
            this.lblHighItemCD.TabIndex = 4;
            this.lblHighItemCD.Text = "광도 (CD)";
            this.lblHighItemCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHighItemUD
            // 
            this.lblHighItemUD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(33)))));
            this.lblHighItemUD.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblHighItemUD.ForeColor = System.Drawing.Color.LightGray;
            this.lblHighItemUD.Location = new System.Drawing.Point(20, 156);
            this.lblHighItemUD.Name = "lblHighItemUD";
            this.lblHighItemUD.Size = new System.Drawing.Size(130, 56);
            this.lblHighItemUD.TabIndex = 7;
            this.lblHighItemUD.Text = "상하 (UD)";
            this.lblHighItemUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHighItemLR
            // 
            this.lblHighItemLR.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(33)))));
            this.lblHighItemLR.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblHighItemLR.ForeColor = System.Drawing.Color.LightGray;
            this.lblHighItemLR.Location = new System.Drawing.Point(20, 213);
            this.lblHighItemLR.Name = "lblHighItemLR";
            this.lblHighItemLR.Size = new System.Drawing.Size(130, 56);
            this.lblHighItemLR.TabIndex = 10;
            this.lblHighItemLR.Text = "좌우 (LR)";
            this.lblHighItemLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHighLCD
            // 
            this.lblHighLCD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblHighLCD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblHighLCD.ForeColor = System.Drawing.Color.White;
            this.lblHighLCD.Location = new System.Drawing.Point(150, 99);
            this.lblHighLCD.Name = "lblHighLCD";
            this.lblHighLCD.Size = new System.Drawing.Size(415, 56);
            this.lblHighLCD.TabIndex = 5;
            this.lblHighLCD.Text = "-";
            this.lblHighLCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHighLUD
            // 
            this.lblHighLUD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblHighLUD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblHighLUD.ForeColor = System.Drawing.Color.White;
            this.lblHighLUD.Location = new System.Drawing.Point(150, 156);
            this.lblHighLUD.Name = "lblHighLUD";
            this.lblHighLUD.Size = new System.Drawing.Size(415, 56);
            this.lblHighLUD.TabIndex = 8;
            this.lblHighLUD.Text = "-";
            this.lblHighLUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHighLLR
            // 
            this.lblHighLLR.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblHighLLR.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblHighLLR.ForeColor = System.Drawing.Color.White;
            this.lblHighLLR.Location = new System.Drawing.Point(150, 213);
            this.lblHighLLR.Name = "lblHighLLR";
            this.lblHighLLR.Size = new System.Drawing.Size(415, 56);
            this.lblHighLLR.TabIndex = 11;
            this.lblHighLLR.Text = "-";
            this.lblHighLLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHighRCD
            // 
            this.lblHighRCD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblHighRCD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblHighRCD.ForeColor = System.Drawing.Color.White;
            this.lblHighRCD.Location = new System.Drawing.Point(565, 99);
            this.lblHighRCD.Name = "lblHighRCD";
            this.lblHighRCD.Size = new System.Drawing.Size(415, 56);
            this.lblHighRCD.TabIndex = 6;
            this.lblHighRCD.Text = "-";
            this.lblHighRCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHighRUD
            // 
            this.lblHighRUD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblHighRUD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblHighRUD.ForeColor = System.Drawing.Color.White;
            this.lblHighRUD.Location = new System.Drawing.Point(565, 156);
            this.lblHighRUD.Name = "lblHighRUD";
            this.lblHighRUD.Size = new System.Drawing.Size(415, 56);
            this.lblHighRUD.TabIndex = 9;
            this.lblHighRUD.Text = "-";
            this.lblHighRUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHighRLR
            // 
            this.lblHighRLR.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblHighRLR.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblHighRLR.ForeColor = System.Drawing.Color.White;
            this.lblHighRLR.Location = new System.Drawing.Point(565, 213);
            this.lblHighRLR.Name = "lblHighRLR";
            this.lblHighRLR.Size = new System.Drawing.Size(415, 56);
            this.lblHighRLR.TabIndex = 12;
            this.lblHighRLR.Text = "-";
            this.lblHighRLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowHeader
            // 
            this.lblLowHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(55)))));
            this.lblLowHeader.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblLowHeader.ForeColor = System.Drawing.Color.Cyan;
            this.lblLowHeader.Location = new System.Drawing.Point(20, 279);
            this.lblLowHeader.Name = "lblLowHeader";
            this.lblLowHeader.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblLowHeader.Size = new System.Drawing.Size(960, 42);
            this.lblLowHeader.TabIndex = 13;
            this.lblLowHeader.Text = "하향등 (LOW)";
            this.lblLowHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblLowColItem
            // 
            this.lblLowColItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(44)))));
            this.lblLowColItem.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblLowColItem.ForeColor = System.Drawing.Color.LightGray;
            this.lblLowColItem.Location = new System.Drawing.Point(20, 322);
            this.lblLowColItem.Name = "lblLowColItem";
            this.lblLowColItem.Size = new System.Drawing.Size(130, 35);
            this.lblLowColItem.TabIndex = 14;
            this.lblLowColItem.Text = "항목";
            this.lblLowColItem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowColLeft
            // 
            this.lblLowColLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(44)))));
            this.lblLowColLeft.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblLowColLeft.ForeColor = System.Drawing.Color.White;
            this.lblLowColLeft.Location = new System.Drawing.Point(150, 322);
            this.lblLowColLeft.Name = "lblLowColLeft";
            this.lblLowColLeft.Size = new System.Drawing.Size(415, 35);
            this.lblLowColLeft.TabIndex = 15;
            this.lblLowColLeft.Text = "◀ 좌측";
            this.lblLowColLeft.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowColRight
            // 
            this.lblLowColRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(44)))));
            this.lblLowColRight.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblLowColRight.ForeColor = System.Drawing.Color.White;
            this.lblLowColRight.Location = new System.Drawing.Point(565, 322);
            this.lblLowColRight.Name = "lblLowColRight";
            this.lblLowColRight.Size = new System.Drawing.Size(415, 35);
            this.lblLowColRight.TabIndex = 16;
            this.lblLowColRight.Text = "우측 ▶";
            this.lblLowColRight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowItemCD
            // 
            this.lblLowItemCD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(33)))));
            this.lblLowItemCD.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblLowItemCD.ForeColor = System.Drawing.Color.LightGray;
            this.lblLowItemCD.Location = new System.Drawing.Point(20, 358);
            this.lblLowItemCD.Name = "lblLowItemCD";
            this.lblLowItemCD.Size = new System.Drawing.Size(130, 56);
            this.lblLowItemCD.TabIndex = 17;
            this.lblLowItemCD.Text = "광도 (CD)";
            this.lblLowItemCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowItemUD
            // 
            this.lblLowItemUD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(33)))));
            this.lblLowItemUD.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblLowItemUD.ForeColor = System.Drawing.Color.LightGray;
            this.lblLowItemUD.Location = new System.Drawing.Point(20, 415);
            this.lblLowItemUD.Name = "lblLowItemUD";
            this.lblLowItemUD.Size = new System.Drawing.Size(130, 56);
            this.lblLowItemUD.TabIndex = 20;
            this.lblLowItemUD.Text = "상하 (UD)";
            this.lblLowItemUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowItemLR
            // 
            this.lblLowItemLR.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(33)))));
            this.lblLowItemLR.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblLowItemLR.ForeColor = System.Drawing.Color.LightGray;
            this.lblLowItemLR.Location = new System.Drawing.Point(20, 472);
            this.lblLowItemLR.Name = "lblLowItemLR";
            this.lblLowItemLR.Size = new System.Drawing.Size(130, 56);
            this.lblLowItemLR.TabIndex = 23;
            this.lblLowItemLR.Text = "좌우 (LR)";
            this.lblLowItemLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowLCD
            // 
            this.lblLowLCD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblLowLCD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblLowLCD.ForeColor = System.Drawing.Color.White;
            this.lblLowLCD.Location = new System.Drawing.Point(150, 358);
            this.lblLowLCD.Name = "lblLowLCD";
            this.lblLowLCD.Size = new System.Drawing.Size(415, 56);
            this.lblLowLCD.TabIndex = 18;
            this.lblLowLCD.Text = "-";
            this.lblLowLCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowLUD
            // 
            this.lblLowLUD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblLowLUD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblLowLUD.ForeColor = System.Drawing.Color.White;
            this.lblLowLUD.Location = new System.Drawing.Point(150, 415);
            this.lblLowLUD.Name = "lblLowLUD";
            this.lblLowLUD.Size = new System.Drawing.Size(415, 56);
            this.lblLowLUD.TabIndex = 21;
            this.lblLowLUD.Text = "-";
            this.lblLowLUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowLLR
            // 
            this.lblLowLLR.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblLowLLR.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblLowLLR.ForeColor = System.Drawing.Color.White;
            this.lblLowLLR.Location = new System.Drawing.Point(150, 472);
            this.lblLowLLR.Name = "lblLowLLR";
            this.lblLowLLR.Size = new System.Drawing.Size(415, 56);
            this.lblLowLLR.TabIndex = 24;
            this.lblLowLLR.Text = "-";
            this.lblLowLLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowRCD
            // 
            this.lblLowRCD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblLowRCD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblLowRCD.ForeColor = System.Drawing.Color.White;
            this.lblLowRCD.Location = new System.Drawing.Point(565, 358);
            this.lblLowRCD.Name = "lblLowRCD";
            this.lblLowRCD.Size = new System.Drawing.Size(415, 56);
            this.lblLowRCD.TabIndex = 19;
            this.lblLowRCD.Text = "-";
            this.lblLowRCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowRUD
            // 
            this.lblLowRUD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblLowRUD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblLowRUD.ForeColor = System.Drawing.Color.White;
            this.lblLowRUD.Location = new System.Drawing.Point(565, 415);
            this.lblLowRUD.Name = "lblLowRUD";
            this.lblLowRUD.Size = new System.Drawing.Size(415, 56);
            this.lblLowRUD.TabIndex = 22;
            this.lblLowRUD.Text = "-";
            this.lblLowRUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowRLR
            // 
            this.lblLowRLR.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblLowRLR.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblLowRLR.ForeColor = System.Drawing.Color.White;
            this.lblLowRLR.Location = new System.Drawing.Point(565, 472);
            this.lblLowRLR.Name = "lblLowRLR";
            this.lblLowRLR.Size = new System.Drawing.Size(415, 56);
            this.lblLowRLR.TabIndex = 25;
            this.lblLowRLR.Text = "-";
            this.lblLowRLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalResult
            // 
            this.lblTotalResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(55)))));
            this.lblTotalResult.Font = new System.Drawing.Font("맑은 고딕", 32F, System.Drawing.FontStyle.Bold);
            this.lblTotalResult.ForeColor = System.Drawing.Color.Gray;
            this.lblTotalResult.Location = new System.Drawing.Point(20, 538);
            this.lblTotalResult.Name = "lblTotalResult";
            this.lblTotalResult.Size = new System.Drawing.Size(960, 70);
            this.lblTotalResult.TabIndex = 26;
            this.lblTotalResult.Text = "종합 판정: -";
            this.lblTotalResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lstInfo
            // 
            this.lstInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(33)))));
            this.lstInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstInfo.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lstInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(6)))), ((int)(((byte)(6)))));
            this.lstInfo.ItemHeight = 20;
            this.lstInfo.Location = new System.Drawing.Point(20, 618);
            this.lstInfo.Name = "lstInfo";
            this.lstInfo.Size = new System.Drawing.Size(960, 42);
            this.lstInfo.TabIndex = 27;
            // 
            // btnMain
            // 
            this.btnMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnMain.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMain.FlatAppearance.BorderSize = 0;
            this.btnMain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMain.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnMain.ForeColor = System.Drawing.Color.White;
            this.btnMain.Location = new System.Drawing.Point(860, 20);
            this.btnMain.Name = "btnMain";
            this.btnMain.Size = new System.Drawing.Size(120, 40);
            this.btnMain.TabIndex = 28;
            this.btnMain.Text = "MAIN";
            this.btnMain.UseVisualStyleBackColor = false;
            this.btnMain.Click += new System.EventHandler(this.btnMain_Click);
            // 
            // Frm_HLTResult
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(1000, 700);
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
            this.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Frm_HLTResult";
            this.Text = "HLT Result";
            this.Load += new System.EventHandler(this.Frm_HLTResult_Load);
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
