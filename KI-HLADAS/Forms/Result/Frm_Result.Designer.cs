namespace KI_HLADAS
{
    partial class Frm_Result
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
            this.dtStart = new System.Windows.Forms.DateTimePicker();
            this.dtEnd = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.BTN_SEARCH = new System.Windows.Forms.Button();
            this.BTN_SAVE = new System.Windows.Forms.Button();
            this.lblHighHeader = new System.Windows.Forms.Label();
            this.lblHighColItem = new System.Windows.Forms.Label();
            this.lblHighColLeft = new System.Windows.Forms.Label();
            this.lblHighColRight = new System.Windows.Forms.Label();
            this.lblHighItemCD = new System.Windows.Forms.Label();
            this.lblHighLCD = new System.Windows.Forms.Label();
            this.lblHighRCD = new System.Windows.Forms.Label();
            this.lblHighItemUD = new System.Windows.Forms.Label();
            this.lblHighLUD = new System.Windows.Forms.Label();
            this.lblHighRUD = new System.Windows.Forms.Label();
            this.lblHighItemLR = new System.Windows.Forms.Label();
            this.lblHighLLR = new System.Windows.Forms.Label();
            this.lblHighRLR = new System.Windows.Forms.Label();
            this.lblLowHeader = new System.Windows.Forms.Label();
            this.lblLowColItem = new System.Windows.Forms.Label();
            this.lblLowColLeft = new System.Windows.Forms.Label();
            this.lblLowColRight = new System.Windows.Forms.Label();
            this.lblLowItemCD = new System.Windows.Forms.Label();
            this.lblLowLCD = new System.Windows.Forms.Label();
            this.lblLowRCD = new System.Windows.Forms.Label();
            this.lblLowItemUD = new System.Windows.Forms.Label();
            this.lblLowLUD = new System.Windows.Forms.Label();
            this.lblLowRUD = new System.Windows.Forms.Label();
            this.lblLowItemLR = new System.Windows.Forms.Label();
            this.lblLowLLR = new System.Windows.Forms.Label();
            this.lblLowRLR = new System.Windows.Forms.Label();
            this.lblTotalResult = new System.Windows.Forms.Label();
            this.lblVin = new System.Windows.Forms.Label();
            this.lblModelName = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // listView1
            // 
            this.listView1.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(28, 72);
            this.listView1.Margin = new System.Windows.Forms.Padding(4);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(1033, 808);
            this.listView1.TabIndex = 1;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            // 
            // dtStart
            // 
            this.dtStart.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtStart.Location = new System.Drawing.Point(28, 34);
            this.dtStart.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dtStart.Name = "dtStart";
            this.dtStart.Size = new System.Drawing.Size(282, 29);
            this.dtStart.TabIndex = 2;
            this.dtStart.ValueChanged += new System.EventHandler(this.dtStart_ValueChanged);
            // 
            // dtEnd
            // 
            this.dtEnd.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtEnd.Location = new System.Drawing.Point(375, 34);
            this.dtEnd.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dtEnd.Name = "dtEnd";
            this.dtEnd.Size = new System.Drawing.Size(282, 29);
            this.dtEnd.TabIndex = 2;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(317, 32);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(50, 29);
            this.label6.TabIndex = 25;
            this.label6.Text = "~";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // BTN_SEARCH
            // 
            this.BTN_SEARCH.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_SEARCH.Location = new System.Drawing.Point(668, 34);
            this.BTN_SEARCH.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.BTN_SEARCH.Name = "BTN_SEARCH";
            this.BTN_SEARCH.Size = new System.Drawing.Size(162, 30);
            this.BTN_SEARCH.TabIndex = 26;
            this.BTN_SEARCH.Text = "조회";
            this.BTN_SEARCH.UseVisualStyleBackColor = true;
            this.BTN_SEARCH.Click += new System.EventHandler(this.BTN_SEARCH_Click);
            // 
            // BTN_SAVE
            // 
            this.BTN_SAVE.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_SAVE.Location = new System.Drawing.Point(899, 34);
            this.BTN_SAVE.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.BTN_SAVE.Name = "BTN_SAVE";
            this.BTN_SAVE.Size = new System.Drawing.Size(162, 30);
            this.BTN_SAVE.TabIndex = 26;
            this.BTN_SAVE.Text = "저장";
            this.BTN_SAVE.UseVisualStyleBackColor = true;
            this.BTN_SAVE.Click += new System.EventHandler(this.BTN_SAVE_Click);
            // 
            // lblHighHeader
            // 
            this.lblHighHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(55)))));
            this.lblHighHeader.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblHighHeader.ForeColor = System.Drawing.Color.Yellow;
            this.lblHighHeader.Location = new System.Drawing.Point(1082, 258);
            this.lblHighHeader.Name = "lblHighHeader";
            this.lblHighHeader.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblHighHeader.Size = new System.Drawing.Size(631, 42);
            this.lblHighHeader.TabIndex = 29;
            this.lblHighHeader.Text = "상향등 (HIGH)";
            this.lblHighHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHighColItem
            // 
            this.lblHighColItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(44)))));
            this.lblHighColItem.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblHighColItem.ForeColor = System.Drawing.Color.LightGray;
            this.lblHighColItem.Location = new System.Drawing.Point(1082, 301);
            this.lblHighColItem.Name = "lblHighColItem";
            this.lblHighColItem.Size = new System.Drawing.Size(130, 35);
            this.lblHighColItem.TabIndex = 30;
            this.lblHighColItem.Text = "항목";
            this.lblHighColItem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHighColLeft
            // 
            this.lblHighColLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(44)))));
            this.lblHighColLeft.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblHighColLeft.ForeColor = System.Drawing.Color.White;
            this.lblHighColLeft.Location = new System.Drawing.Point(1213, 301);
            this.lblHighColLeft.Name = "lblHighColLeft";
            this.lblHighColLeft.Size = new System.Drawing.Size(249, 35);
            this.lblHighColLeft.TabIndex = 31;
            this.lblHighColLeft.Text = "◀ 좌측";
            this.lblHighColLeft.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHighColRight
            // 
            this.lblHighColRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(44)))));
            this.lblHighColRight.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblHighColRight.ForeColor = System.Drawing.Color.White;
            this.lblHighColRight.Location = new System.Drawing.Point(1464, 301);
            this.lblHighColRight.Name = "lblHighColRight";
            this.lblHighColRight.Size = new System.Drawing.Size(249, 35);
            this.lblHighColRight.TabIndex = 32;
            this.lblHighColRight.Text = "우측 ▶";
            this.lblHighColRight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHighItemCD
            // 
            this.lblHighItemCD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(33)))));
            this.lblHighItemCD.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblHighItemCD.ForeColor = System.Drawing.Color.LightGray;
            this.lblHighItemCD.Location = new System.Drawing.Point(1082, 337);
            this.lblHighItemCD.Name = "lblHighItemCD";
            this.lblHighItemCD.Size = new System.Drawing.Size(130, 56);
            this.lblHighItemCD.TabIndex = 33;
            this.lblHighItemCD.Text = "광도 (CD)";
            this.lblHighItemCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHighLCD
            // 
            this.lblHighLCD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblHighLCD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblHighLCD.ForeColor = System.Drawing.Color.White;
            this.lblHighLCD.Location = new System.Drawing.Point(1213, 337);
            this.lblHighLCD.Name = "lblHighLCD";
            this.lblHighLCD.Size = new System.Drawing.Size(249, 56);
            this.lblHighLCD.TabIndex = 34;
            this.lblHighLCD.Text = "-";
            this.lblHighLCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHighRCD
            // 
            this.lblHighRCD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblHighRCD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblHighRCD.ForeColor = System.Drawing.Color.White;
            this.lblHighRCD.Location = new System.Drawing.Point(1464, 337);
            this.lblHighRCD.Name = "lblHighRCD";
            this.lblHighRCD.Size = new System.Drawing.Size(249, 56);
            this.lblHighRCD.TabIndex = 35;
            this.lblHighRCD.Text = "-";
            this.lblHighRCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHighItemUD
            // 
            this.lblHighItemUD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(33)))));
            this.lblHighItemUD.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblHighItemUD.ForeColor = System.Drawing.Color.LightGray;
            this.lblHighItemUD.Location = new System.Drawing.Point(1082, 394);
            this.lblHighItemUD.Name = "lblHighItemUD";
            this.lblHighItemUD.Size = new System.Drawing.Size(130, 56);
            this.lblHighItemUD.TabIndex = 36;
            this.lblHighItemUD.Text = "상하 (UD)";
            this.lblHighItemUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHighLUD
            // 
            this.lblHighLUD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblHighLUD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblHighLUD.ForeColor = System.Drawing.Color.White;
            this.lblHighLUD.Location = new System.Drawing.Point(1213, 394);
            this.lblHighLUD.Name = "lblHighLUD";
            this.lblHighLUD.Size = new System.Drawing.Size(249, 56);
            this.lblHighLUD.TabIndex = 37;
            this.lblHighLUD.Text = "-";
            this.lblHighLUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHighRUD
            // 
            this.lblHighRUD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblHighRUD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblHighRUD.ForeColor = System.Drawing.Color.White;
            this.lblHighRUD.Location = new System.Drawing.Point(1464, 394);
            this.lblHighRUD.Name = "lblHighRUD";
            this.lblHighRUD.Size = new System.Drawing.Size(249, 56);
            this.lblHighRUD.TabIndex = 38;
            this.lblHighRUD.Text = "-";
            this.lblHighRUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHighItemLR
            // 
            this.lblHighItemLR.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(33)))));
            this.lblHighItemLR.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblHighItemLR.ForeColor = System.Drawing.Color.LightGray;
            this.lblHighItemLR.Location = new System.Drawing.Point(1082, 451);
            this.lblHighItemLR.Name = "lblHighItemLR";
            this.lblHighItemLR.Size = new System.Drawing.Size(130, 56);
            this.lblHighItemLR.TabIndex = 39;
            this.lblHighItemLR.Text = "좌우 (LR)";
            this.lblHighItemLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHighLLR
            // 
            this.lblHighLLR.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblHighLLR.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblHighLLR.ForeColor = System.Drawing.Color.White;
            this.lblHighLLR.Location = new System.Drawing.Point(1213, 451);
            this.lblHighLLR.Name = "lblHighLLR";
            this.lblHighLLR.Size = new System.Drawing.Size(249, 56);
            this.lblHighLLR.TabIndex = 40;
            this.lblHighLLR.Text = "-";
            this.lblHighLLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHighRLR
            // 
            this.lblHighRLR.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblHighRLR.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblHighRLR.ForeColor = System.Drawing.Color.White;
            this.lblHighRLR.Location = new System.Drawing.Point(1464, 451);
            this.lblHighRLR.Name = "lblHighRLR";
            this.lblHighRLR.Size = new System.Drawing.Size(249, 56);
            this.lblHighRLR.TabIndex = 41;
            this.lblHighRLR.Text = "-";
            this.lblHighRLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowHeader
            // 
            this.lblLowHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(55)))));
            this.lblLowHeader.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblLowHeader.ForeColor = System.Drawing.Color.Cyan;
            this.lblLowHeader.Location = new System.Drawing.Point(1082, 511);
            this.lblLowHeader.Name = "lblLowHeader";
            this.lblLowHeader.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblLowHeader.Size = new System.Drawing.Size(631, 42);
            this.lblLowHeader.TabIndex = 42;
            this.lblLowHeader.Text = "하향등 (LOW)";
            this.lblLowHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblLowColItem
            // 
            this.lblLowColItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(44)))));
            this.lblLowColItem.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblLowColItem.ForeColor = System.Drawing.Color.LightGray;
            this.lblLowColItem.Location = new System.Drawing.Point(1082, 554);
            this.lblLowColItem.Name = "lblLowColItem";
            this.lblLowColItem.Size = new System.Drawing.Size(130, 35);
            this.lblLowColItem.TabIndex = 43;
            this.lblLowColItem.Text = "항목";
            this.lblLowColItem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowColLeft
            // 
            this.lblLowColLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(44)))));
            this.lblLowColLeft.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblLowColLeft.ForeColor = System.Drawing.Color.White;
            this.lblLowColLeft.Location = new System.Drawing.Point(1213, 554);
            this.lblLowColLeft.Name = "lblLowColLeft";
            this.lblLowColLeft.Size = new System.Drawing.Size(249, 35);
            this.lblLowColLeft.TabIndex = 44;
            this.lblLowColLeft.Text = "◀ 좌측";
            this.lblLowColLeft.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowColRight
            // 
            this.lblLowColRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(44)))));
            this.lblLowColRight.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblLowColRight.ForeColor = System.Drawing.Color.White;
            this.lblLowColRight.Location = new System.Drawing.Point(1464, 554);
            this.lblLowColRight.Name = "lblLowColRight";
            this.lblLowColRight.Size = new System.Drawing.Size(249, 35);
            this.lblLowColRight.TabIndex = 45;
            this.lblLowColRight.Text = "우측 ▶";
            this.lblLowColRight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowItemCD
            // 
            this.lblLowItemCD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(33)))));
            this.lblLowItemCD.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblLowItemCD.ForeColor = System.Drawing.Color.LightGray;
            this.lblLowItemCD.Location = new System.Drawing.Point(1082, 590);
            this.lblLowItemCD.Name = "lblLowItemCD";
            this.lblLowItemCD.Size = new System.Drawing.Size(130, 56);
            this.lblLowItemCD.TabIndex = 46;
            this.lblLowItemCD.Text = "광도 (CD)";
            this.lblLowItemCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowLCD
            // 
            this.lblLowLCD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblLowLCD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblLowLCD.ForeColor = System.Drawing.Color.White;
            this.lblLowLCD.Location = new System.Drawing.Point(1213, 590);
            this.lblLowLCD.Name = "lblLowLCD";
            this.lblLowLCD.Size = new System.Drawing.Size(249, 56);
            this.lblLowLCD.TabIndex = 47;
            this.lblLowLCD.Text = "-";
            this.lblLowLCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowRCD
            // 
            this.lblLowRCD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblLowRCD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblLowRCD.ForeColor = System.Drawing.Color.White;
            this.lblLowRCD.Location = new System.Drawing.Point(1464, 590);
            this.lblLowRCD.Name = "lblLowRCD";
            this.lblLowRCD.Size = new System.Drawing.Size(249, 56);
            this.lblLowRCD.TabIndex = 48;
            this.lblLowRCD.Text = "-";
            this.lblLowRCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowItemUD
            // 
            this.lblLowItemUD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(33)))));
            this.lblLowItemUD.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblLowItemUD.ForeColor = System.Drawing.Color.LightGray;
            this.lblLowItemUD.Location = new System.Drawing.Point(1082, 647);
            this.lblLowItemUD.Name = "lblLowItemUD";
            this.lblLowItemUD.Size = new System.Drawing.Size(130, 56);
            this.lblLowItemUD.TabIndex = 49;
            this.lblLowItemUD.Text = "상하 (UD)";
            this.lblLowItemUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowLUD
            // 
            this.lblLowLUD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblLowLUD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblLowLUD.ForeColor = System.Drawing.Color.White;
            this.lblLowLUD.Location = new System.Drawing.Point(1213, 647);
            this.lblLowLUD.Name = "lblLowLUD";
            this.lblLowLUD.Size = new System.Drawing.Size(249, 56);
            this.lblLowLUD.TabIndex = 50;
            this.lblLowLUD.Text = "-";
            this.lblLowLUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowRUD
            // 
            this.lblLowRUD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblLowRUD.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblLowRUD.ForeColor = System.Drawing.Color.White;
            this.lblLowRUD.Location = new System.Drawing.Point(1464, 647);
            this.lblLowRUD.Name = "lblLowRUD";
            this.lblLowRUD.Size = new System.Drawing.Size(249, 56);
            this.lblLowRUD.TabIndex = 51;
            this.lblLowRUD.Text = "-";
            this.lblLowRUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowItemLR
            // 
            this.lblLowItemLR.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(33)))));
            this.lblLowItemLR.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblLowItemLR.ForeColor = System.Drawing.Color.LightGray;
            this.lblLowItemLR.Location = new System.Drawing.Point(1082, 704);
            this.lblLowItemLR.Name = "lblLowItemLR";
            this.lblLowItemLR.Size = new System.Drawing.Size(130, 56);
            this.lblLowItemLR.TabIndex = 52;
            this.lblLowItemLR.Text = "좌우 (LR)";
            this.lblLowItemLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowLLR
            // 
            this.lblLowLLR.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblLowLLR.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblLowLLR.ForeColor = System.Drawing.Color.White;
            this.lblLowLLR.Location = new System.Drawing.Point(1213, 704);
            this.lblLowLLR.Name = "lblLowLLR";
            this.lblLowLLR.Size = new System.Drawing.Size(249, 56);
            this.lblLowLLR.TabIndex = 53;
            this.lblLowLLR.Text = "-";
            this.lblLowLLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowRLR
            // 
            this.lblLowRLR.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblLowRLR.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblLowRLR.ForeColor = System.Drawing.Color.White;
            this.lblLowRLR.Location = new System.Drawing.Point(1464, 704);
            this.lblLowRLR.Name = "lblLowRLR";
            this.lblLowRLR.Size = new System.Drawing.Size(249, 56);
            this.lblLowRLR.TabIndex = 54;
            this.lblLowRLR.Text = "-";
            this.lblLowRLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalResult
            // 
            this.lblTotalResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(55)))));
            this.lblTotalResult.Font = new System.Drawing.Font("맑은 고딕", 32F, System.Drawing.FontStyle.Bold);
            this.lblTotalResult.ForeColor = System.Drawing.Color.Gray;
            this.lblTotalResult.Location = new System.Drawing.Point(1082, 770);
            this.lblTotalResult.Name = "lblTotalResult";
            this.lblTotalResult.Size = new System.Drawing.Size(631, 110);
            this.lblTotalResult.TabIndex = 55;
            this.lblTotalResult.Text = "종합 판정: -";
            this.lblTotalResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblVin
            // 
            this.lblVin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(55)))));
            this.lblVin.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblVin.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblVin.Location = new System.Drawing.Point(1082, 160);
            this.lblVin.Name = "lblVin";
            this.lblVin.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblVin.Size = new System.Drawing.Size(631, 42);
            this.lblVin.TabIndex = 29;
            this.lblVin.Text = "VIN : ";
            this.lblVin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblModelName
            // 
            this.lblModelName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(55)))));
            this.lblModelName.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblModelName.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblModelName.Location = new System.Drawing.Point(1082, 204);
            this.lblModelName.Name = "lblModelName";
            this.lblModelName.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblModelName.Size = new System.Drawing.Size(631, 42);
            this.lblModelName.TabIndex = 29;
            this.lblModelName.Text = "모델명 : ";
            this.lblModelName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(55)))));
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 32F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Gray;
            this.label1.Location = new System.Drawing.Point(1082, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(631, 76);
            this.label1.TabIndex = 55;
            this.label1.Text = "검사결과";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Frm_Result
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2208, 992);
            this.Controls.Add(this.lblModelName);
            this.Controls.Add(this.lblVin);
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
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblTotalResult);
            this.Controls.Add(this.BTN_SAVE);
            this.Controls.Add(this.BTN_SEARCH);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dtEnd);
            this.Controls.Add(this.dtStart);
            this.Controls.Add(this.listView1);
            this.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Frm_Result";
            this.Text = "Frm_Report";
            this.Load += new System.EventHandler(this.Frm_Result_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.DateTimePicker dtStart;
        private System.Windows.Forms.DateTimePicker dtEnd;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button BTN_SEARCH;
        private System.Windows.Forms.Button BTN_SAVE;
        private System.Windows.Forms.Label lblHighHeader;
        private System.Windows.Forms.Label lblHighColItem;
        private System.Windows.Forms.Label lblHighColLeft;
        private System.Windows.Forms.Label lblHighColRight;
        private System.Windows.Forms.Label lblHighItemCD;
        private System.Windows.Forms.Label lblHighLCD;
        private System.Windows.Forms.Label lblHighRCD;
        private System.Windows.Forms.Label lblHighItemUD;
        private System.Windows.Forms.Label lblHighLUD;
        private System.Windows.Forms.Label lblHighRUD;
        private System.Windows.Forms.Label lblHighItemLR;
        private System.Windows.Forms.Label lblHighLLR;
        private System.Windows.Forms.Label lblHighRLR;
        private System.Windows.Forms.Label lblLowHeader;
        private System.Windows.Forms.Label lblLowColItem;
        private System.Windows.Forms.Label lblLowColLeft;
        private System.Windows.Forms.Label lblLowColRight;
        private System.Windows.Forms.Label lblLowItemCD;
        private System.Windows.Forms.Label lblLowLCD;
        private System.Windows.Forms.Label lblLowRCD;
        private System.Windows.Forms.Label lblLowItemUD;
        private System.Windows.Forms.Label lblLowLUD;
        private System.Windows.Forms.Label lblLowRUD;
        private System.Windows.Forms.Label lblLowItemLR;
        private System.Windows.Forms.Label lblLowLLR;
        private System.Windows.Forms.Label lblLowRLR;
        private System.Windows.Forms.Label lblTotalResult;
        private System.Windows.Forms.Label lblVin;
        private System.Windows.Forms.Label lblModelName;
        private System.Windows.Forms.Label label1;
    }
}