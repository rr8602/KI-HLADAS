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
            this.lblCount = new System.Windows.Forms.Label();
            this.BTN_RESULT_SAVE = new System.Windows.Forms.Button();
            this.btnToday = new System.Windows.Forms.Button();
            this.btnRegisterVehicle = new System.Windows.Forms.Button();
            this.panelHLT = new System.Windows.Forms.Panel();
            this.grpResult = new System.Windows.Forms.GroupBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.lblHighLeftTitle = new System.Windows.Forms.Label();
            this.lblHighRightTitle = new System.Windows.Forms.Label();
            this.lblHighLeftCD = new System.Windows.Forms.Label();
            this.lblHighLeftUD = new System.Windows.Forms.Label();
            this.lblHighLeftLR = new System.Windows.Forms.Label();
            this.lblHighRightCD = new System.Windows.Forms.Label();
            this.lblHighRightUD = new System.Windows.Forms.Label();
            this.lblHighRightLR = new System.Windows.Forms.Label();
            this.sepCards = new System.Windows.Forms.Label();
            this.lblLowLeftTitle = new System.Windows.Forms.Label();
            this.lblLowRightTitle = new System.Windows.Forms.Label();
            this.lblLowLeftCD = new System.Windows.Forms.Label();
            this.lblLowLeftUD = new System.Windows.Forms.Label();
            this.lblLowLeftLR = new System.Windows.Forms.Label();
            this.lblLowRightCD = new System.Windows.Forms.Label();
            this.lblLowRightUD = new System.Windows.Forms.Label();
            this.lblLowRightLR = new System.Windows.Forms.Label();
            this.sepSummary = new System.Windows.Forms.Label();
            this.lblHighPan = new System.Windows.Forms.Label();
            this.lblLowPan = new System.Windows.Forms.Label();
            this.lblTotalPan = new System.Windows.Forms.Label();
            this.lblModelSelect = new System.Windows.Forms.Label();
            this.cboModel = new System.Windows.Forms.ComboBox();
            this.lblVIN = new System.Windows.Forms.Label();
            this.txtVIN = new System.Windows.Forms.TextBox();
            this.chkADAS = new System.Windows.Forms.CheckBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.lblStatusTitle = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnStop = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.BTN_DATE = new KI_HLADAS.CButton();
            this.panelHLT.SuspendLayout();
            this.grpResult.SuspendLayout();
            this.SuspendLayout();
            // 
            // listView1
            // 
            this.listView1.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.listView1.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(27, 66);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(938, 779);
            this.listView1.TabIndex = 0;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.ItemSelectionChanged += new System.Windows.Forms.ListViewItemSelectionChangedEventHandler(this.listView1_ItemSelectionChanged);
            // 
            // lblCount
            // 
            this.lblCount.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCount.ForeColor = System.Drawing.Color.Black;
            this.lblCount.Location = new System.Drawing.Point(704, 13);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(270, 40);
            this.lblCount.TabIndex = 190;
            this.lblCount.Text = "Result : 0";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // BTN_RESULT_SAVE
            // 
            this.BTN_RESULT_SAVE.Location = new System.Drawing.Point(27, 859);
            this.BTN_RESULT_SAVE.Name = "BTN_RESULT_SAVE";
            this.BTN_RESULT_SAVE.Size = new System.Drawing.Size(126, 39);
            this.BTN_RESULT_SAVE.TabIndex = 191;
            this.BTN_RESULT_SAVE.Text = "Result Save Test";
            this.BTN_RESULT_SAVE.UseVisualStyleBackColor = true;
            this.BTN_RESULT_SAVE.Click += new System.EventHandler(this.BTN_RESULT_SAVE_Click);
            // 
            // btnToday
            // 
            this.btnToday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.btnToday.FlatAppearance.BorderSize = 0;
            this.btnToday.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToday.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnToday.ForeColor = System.Drawing.Color.White;
            this.btnToday.Location = new System.Drawing.Point(190, 13);
            this.btnToday.Name = "btnToday";
            this.btnToday.Size = new System.Drawing.Size(80, 36);
            this.btnToday.TabIndex = 2;
            this.btnToday.Text = "오늘";
            this.btnToday.UseVisualStyleBackColor = false;
            this.btnToday.Click += new System.EventHandler(this.btnToday_Click);
            // 
            // btnRegisterVehicle
            // 
            this.btnRegisterVehicle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnRegisterVehicle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegisterVehicle.FlatAppearance.BorderSize = 0;
            this.btnRegisterVehicle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegisterVehicle.Font = new System.Drawing.Font("맑은 고딕", 16F, System.Drawing.FontStyle.Bold);
            this.btnRegisterVehicle.ForeColor = System.Drawing.Color.White;
            this.btnRegisterVehicle.Location = new System.Drawing.Point(20, 292);
            this.btnRegisterVehicle.Name = "btnRegisterVehicle";
            this.btnRegisterVehicle.Size = new System.Drawing.Size(660, 65);
            this.btnRegisterVehicle.TabIndex = 207;
            this.btnRegisterVehicle.Text = "차량 등록";
            this.btnRegisterVehicle.UseVisualStyleBackColor = false;
            this.btnRegisterVehicle.Click += new System.EventHandler(this.btnRegisterVehicle_Click);
            // 
            // panelHLT
            // 
            this.panelHLT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelHLT.Controls.Add(this.grpResult);
            this.panelHLT.Controls.Add(this.lblModelSelect);
            this.panelHLT.Controls.Add(this.cboModel);
            this.panelHLT.Controls.Add(this.lblVIN);
            this.panelHLT.Controls.Add(this.txtVIN);
            this.panelHLT.Controls.Add(this.chkADAS);
            this.panelHLT.Controls.Add(this.btnStart);
            this.panelHLT.Controls.Add(this.btnRegisterVehicle);
            this.panelHLT.Controls.Add(this.lblStatusTitle);
            this.panelHLT.Controls.Add(this.lblStatus);
            this.panelHLT.Location = new System.Drawing.Point(1000, 66);
            this.panelHLT.Name = "panelHLT";
            this.panelHLT.Size = new System.Drawing.Size(700, 832);
            this.panelHLT.TabIndex = 200;
            // 
            // grpResult
            // 
            this.grpResult.BackColor = System.Drawing.Color.White;
            this.grpResult.Controls.Add(this.lblModel);
            this.grpResult.Controls.Add(this.lblHighLeftTitle);
            this.grpResult.Controls.Add(this.lblHighRightTitle);
            this.grpResult.Controls.Add(this.lblHighLeftCD);
            this.grpResult.Controls.Add(this.lblHighLeftUD);
            this.grpResult.Controls.Add(this.lblHighLeftLR);
            this.grpResult.Controls.Add(this.lblHighRightCD);
            this.grpResult.Controls.Add(this.lblHighRightUD);
            this.grpResult.Controls.Add(this.lblHighRightLR);
            this.grpResult.Controls.Add(this.sepCards);
            this.grpResult.Controls.Add(this.lblLowLeftTitle);
            this.grpResult.Controls.Add(this.lblLowRightTitle);
            this.grpResult.Controls.Add(this.lblLowLeftCD);
            this.grpResult.Controls.Add(this.lblLowLeftUD);
            this.grpResult.Controls.Add(this.lblLowLeftLR);
            this.grpResult.Controls.Add(this.lblLowRightCD);
            this.grpResult.Controls.Add(this.lblLowRightUD);
            this.grpResult.Controls.Add(this.lblLowRightLR);
            this.grpResult.Controls.Add(this.sepSummary);
            this.grpResult.Controls.Add(this.lblHighPan);
            this.grpResult.Controls.Add(this.lblLowPan);
            this.grpResult.Controls.Add(this.lblTotalPan);
            this.grpResult.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.grpResult.ForeColor = System.Drawing.Color.Black;
            this.grpResult.Location = new System.Drawing.Point(20, 477);
            this.grpResult.Name = "grpResult";
            this.grpResult.Size = new System.Drawing.Size(660, 310);
            this.grpResult.TabIndex = 300;
            this.grpResult.TabStop = false;
            this.grpResult.Text = "검사 결과";
            // 
            // lblModel
            // 
            this.lblModel.Font = new System.Drawing.Font("Consolas", 13F, System.Drawing.FontStyle.Bold);
            this.lblModel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(108)))), ((int)(((byte)(189)))));
            this.lblModel.Location = new System.Drawing.Point(15, 25);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(630, 24);
            this.lblModel.TabIndex = 0;
            this.lblModel.Text = "모델: -";
            // 
            // lblHighLeftTitle
            // 
            this.lblHighLeftTitle.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lblHighLeftTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(85)))), ((int)(((byte)(85)))));
            this.lblHighLeftTitle.Location = new System.Drawing.Point(15, 55);
            this.lblHighLeftTitle.Name = "lblHighLeftTitle";
            this.lblHighLeftTitle.Size = new System.Drawing.Size(310, 20);
            this.lblHighLeftTitle.TabIndex = 16;
            this.lblHighLeftTitle.Text = "상향 · 좌";
            // 
            // lblHighRightTitle
            // 
            this.lblHighRightTitle.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lblHighRightTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(85)))), ((int)(((byte)(85)))));
            this.lblHighRightTitle.Location = new System.Drawing.Point(340, 55);
            this.lblHighRightTitle.Name = "lblHighRightTitle";
            this.lblHighRightTitle.Size = new System.Drawing.Size(310, 20);
            this.lblHighRightTitle.TabIndex = 17;
            this.lblHighRightTitle.Text = "상향 · 우";
            // 
            // lblHighLeftCD
            // 
            this.lblHighLeftCD.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.lblHighLeftCD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblHighLeftCD.Location = new System.Drawing.Point(15, 75);
            this.lblHighLeftCD.Name = "lblHighLeftCD";
            this.lblHighLeftCD.Size = new System.Drawing.Size(310, 20);
            this.lblHighLeftCD.TabIndex = 1;
            this.lblHighLeftCD.Text = "CD: -";
            // 
            // lblHighLeftUD
            // 
            this.lblHighLeftUD.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.lblHighLeftUD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblHighLeftUD.Location = new System.Drawing.Point(15, 95);
            this.lblHighLeftUD.Name = "lblHighLeftUD";
            this.lblHighLeftUD.Size = new System.Drawing.Size(310, 20);
            this.lblHighLeftUD.TabIndex = 2;
            this.lblHighLeftUD.Text = "UD: -";
            // 
            // lblHighLeftLR
            // 
            this.lblHighLeftLR.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.lblHighLeftLR.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblHighLeftLR.Location = new System.Drawing.Point(15, 115);
            this.lblHighLeftLR.Name = "lblHighLeftLR";
            this.lblHighLeftLR.Size = new System.Drawing.Size(310, 20);
            this.lblHighLeftLR.TabIndex = 3;
            this.lblHighLeftLR.Text = "LR: -";
            // 
            // lblHighRightCD
            // 
            this.lblHighRightCD.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.lblHighRightCD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblHighRightCD.Location = new System.Drawing.Point(340, 75);
            this.lblHighRightCD.Name = "lblHighRightCD";
            this.lblHighRightCD.Size = new System.Drawing.Size(310, 20);
            this.lblHighRightCD.TabIndex = 4;
            this.lblHighRightCD.Text = "CD: -";
            // 
            // lblHighRightUD
            // 
            this.lblHighRightUD.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.lblHighRightUD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblHighRightUD.Location = new System.Drawing.Point(340, 95);
            this.lblHighRightUD.Name = "lblHighRightUD";
            this.lblHighRightUD.Size = new System.Drawing.Size(310, 20);
            this.lblHighRightUD.TabIndex = 5;
            this.lblHighRightUD.Text = "UD: -";
            // 
            // lblHighRightLR
            // 
            this.lblHighRightLR.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.lblHighRightLR.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblHighRightLR.Location = new System.Drawing.Point(340, 115);
            this.lblHighRightLR.Name = "lblHighRightLR";
            this.lblHighRightLR.Size = new System.Drawing.Size(310, 20);
            this.lblHighRightLR.TabIndex = 6;
            this.lblHighRightLR.Text = "LR: -";
            // 
            // sepCards
            // 
            this.sepCards.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            this.sepCards.Location = new System.Drawing.Point(15, 145);
            this.sepCards.Name = "sepCards";
            this.sepCards.Size = new System.Drawing.Size(630, 1);
            this.sepCards.TabIndex = 20;
            // 
            // lblLowLeftTitle
            // 
            this.lblLowLeftTitle.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lblLowLeftTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(85)))), ((int)(((byte)(85)))));
            this.lblLowLeftTitle.Location = new System.Drawing.Point(15, 160);
            this.lblLowLeftTitle.Name = "lblLowLeftTitle";
            this.lblLowLeftTitle.Size = new System.Drawing.Size(310, 20);
            this.lblLowLeftTitle.TabIndex = 18;
            this.lblLowLeftTitle.Text = "하향 · 좌";
            // 
            // lblLowRightTitle
            // 
            this.lblLowRightTitle.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lblLowRightTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(85)))), ((int)(((byte)(85)))));
            this.lblLowRightTitle.Location = new System.Drawing.Point(340, 160);
            this.lblLowRightTitle.Name = "lblLowRightTitle";
            this.lblLowRightTitle.Size = new System.Drawing.Size(310, 20);
            this.lblLowRightTitle.TabIndex = 19;
            this.lblLowRightTitle.Text = "하향 · 우";
            // 
            // lblLowLeftCD
            // 
            this.lblLowLeftCD.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.lblLowLeftCD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblLowLeftCD.Location = new System.Drawing.Point(15, 180);
            this.lblLowLeftCD.Name = "lblLowLeftCD";
            this.lblLowLeftCD.Size = new System.Drawing.Size(310, 20);
            this.lblLowLeftCD.TabIndex = 7;
            this.lblLowLeftCD.Text = "CD: -";
            // 
            // lblLowLeftUD
            // 
            this.lblLowLeftUD.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.lblLowLeftUD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblLowLeftUD.Location = new System.Drawing.Point(15, 200);
            this.lblLowLeftUD.Name = "lblLowLeftUD";
            this.lblLowLeftUD.Size = new System.Drawing.Size(310, 20);
            this.lblLowLeftUD.TabIndex = 8;
            this.lblLowLeftUD.Text = "UD: -";
            // 
            // lblLowLeftLR
            // 
            this.lblLowLeftLR.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.lblLowLeftLR.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblLowLeftLR.Location = new System.Drawing.Point(15, 220);
            this.lblLowLeftLR.Name = "lblLowLeftLR";
            this.lblLowLeftLR.Size = new System.Drawing.Size(310, 20);
            this.lblLowLeftLR.TabIndex = 9;
            this.lblLowLeftLR.Text = "LR: -";
            // 
            // lblLowRightCD
            // 
            this.lblLowRightCD.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.lblLowRightCD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblLowRightCD.Location = new System.Drawing.Point(340, 180);
            this.lblLowRightCD.Name = "lblLowRightCD";
            this.lblLowRightCD.Size = new System.Drawing.Size(310, 20);
            this.lblLowRightCD.TabIndex = 10;
            this.lblLowRightCD.Text = "CD: -";
            // 
            // lblLowRightUD
            // 
            this.lblLowRightUD.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.lblLowRightUD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblLowRightUD.Location = new System.Drawing.Point(340, 200);
            this.lblLowRightUD.Name = "lblLowRightUD";
            this.lblLowRightUD.Size = new System.Drawing.Size(310, 20);
            this.lblLowRightUD.TabIndex = 11;
            this.lblLowRightUD.Text = "UD: -";
            // 
            // lblLowRightLR
            // 
            this.lblLowRightLR.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.lblLowRightLR.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblLowRightLR.Location = new System.Drawing.Point(340, 220);
            this.lblLowRightLR.Name = "lblLowRightLR";
            this.lblLowRightLR.Size = new System.Drawing.Size(310, 20);
            this.lblLowRightLR.TabIndex = 12;
            this.lblLowRightLR.Text = "LR: -";
            // 
            // sepSummary
            // 
            this.sepSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(229)))), ((int)(((byte)(229)))));
            this.sepSummary.Location = new System.Drawing.Point(15, 250);
            this.sepSummary.Name = "sepSummary";
            this.sepSummary.Size = new System.Drawing.Size(630, 1);
            this.sepSummary.TabIndex = 21;
            // 
            // lblHighPan
            // 
            this.lblHighPan.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblHighPan.ForeColor = System.Drawing.Color.Gray;
            this.lblHighPan.Location = new System.Drawing.Point(15, 270);
            this.lblHighPan.Name = "lblHighPan";
            this.lblHighPan.Size = new System.Drawing.Size(200, 50);
            this.lblHighPan.TabIndex = 13;
            this.lblHighPan.Text = "상향등: -";
            // 
            // lblLowPan
            // 
            this.lblLowPan.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblLowPan.ForeColor = System.Drawing.Color.Gray;
            this.lblLowPan.Location = new System.Drawing.Point(235, 270);
            this.lblLowPan.Name = "lblLowPan";
            this.lblLowPan.Size = new System.Drawing.Size(200, 50);
            this.lblLowPan.TabIndex = 14;
            this.lblLowPan.Text = "하향등: -";
            // 
            // lblTotalPan
            // 
            this.lblTotalPan.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalPan.ForeColor = System.Drawing.Color.Gray;
            this.lblTotalPan.Location = new System.Drawing.Point(455, 270);
            this.lblTotalPan.Name = "lblTotalPan";
            this.lblTotalPan.Size = new System.Drawing.Size(195, 50);
            this.lblTotalPan.TabIndex = 15;
            this.lblTotalPan.Text = "종합: -";
            // 
            // lblModelSelect
            // 
            this.lblModelSelect.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblModelSelect.ForeColor = System.Drawing.Color.Black;
            this.lblModelSelect.Location = new System.Drawing.Point(20, 103);
            this.lblModelSelect.Name = "lblModelSelect";
            this.lblModelSelect.Size = new System.Drawing.Size(160, 35);
            this.lblModelSelect.TabIndex = 301;
            this.lblModelSelect.Text = "모델";
            this.lblModelSelect.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboModel
            // 
            this.cboModel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(55)))));
            this.cboModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboModel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboModel.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold);
            this.cboModel.ForeColor = System.Drawing.Color.White;
            this.cboModel.Location = new System.Drawing.Point(20, 141);
            this.cboModel.Name = "cboModel";
            this.cboModel.Size = new System.Drawing.Size(660, 40);
            this.cboModel.TabIndex = 310;
            // 
            // lblVIN
            // 
            this.lblVIN.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblVIN.ForeColor = System.Drawing.Color.Black;
            this.lblVIN.Location = new System.Drawing.Point(20, 20);
            this.lblVIN.Name = "lblVIN";
            this.lblVIN.Size = new System.Drawing.Size(160, 35);
            this.lblVIN.TabIndex = 1;
            this.lblVIN.Text = "VIN";
            this.lblVIN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtVIN
            // 
            this.txtVIN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(55)))));
            this.txtVIN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVIN.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold);
            this.txtVIN.ForeColor = System.Drawing.Color.White;
            this.txtVIN.Location = new System.Drawing.Point(20, 58);
            this.txtVIN.MaxLength = 30;
            this.txtVIN.Name = "txtVIN";
            this.txtVIN.Size = new System.Drawing.Size(660, 39);
            this.txtVIN.TabIndex = 201;
            // 
            // chkADAS
            // 
            this.chkADAS.AutoSize = true;
            this.chkADAS.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.chkADAS.ForeColor = System.Drawing.Color.Black;
            this.chkADAS.Location = new System.Drawing.Point(543, 15);
            this.chkADAS.Name = "chkADAS";
            this.chkADAS.Size = new System.Drawing.Size(127, 29);
            this.chkADAS.TabIndex = 208;
            this.chkADAS.Text = "ADAS 검사";
            this.chkADAS.UseVisualStyleBackColor = true;
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("맑은 고딕", 22F, System.Drawing.FontStyle.Bold);
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Location = new System.Drawing.Point(20, 186);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(660, 100);
            this.btnStart.TabIndex = 202;
            this.btnStart.Text = "▶  시작";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // lblStatusTitle
            // 
            this.lblStatusTitle.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblStatusTitle.ForeColor = System.Drawing.Color.Black;
            this.lblStatusTitle.Location = new System.Drawing.Point(20, 372);
            this.lblStatusTitle.Name = "lblStatusTitle";
            this.lblStatusTitle.Size = new System.Drawing.Size(160, 30);
            this.lblStatusTitle.TabIndex = 204;
            this.lblStatusTitle.Text = "상태";
            this.lblStatusTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(28)))));
            this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStatus.Font = new System.Drawing.Font("맑은 고딕", 16F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(83)))));
            this.lblStatus.Location = new System.Drawing.Point(20, 412);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(660, 60);
            this.lblStatus.TabIndex = 205;
            this.lblStatus.Text = "대기";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnStop
            // 
            this.btnStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnStop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStop.Enabled = false;
            this.btnStop.FlatAppearance.BorderSize = 0;
            this.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStop.Font = new System.Drawing.Font("맑은 고딕", 22F, System.Drawing.FontStyle.Bold);
            this.btnStop.ForeColor = System.Drawing.Color.White;
            this.btnStop.Location = new System.Drawing.Point(45, 787);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(620, 100);
            this.btnStop.TabIndex = 203;
            this.btnStop.Text = "■  멈춤";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Visible = false;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(839, 859);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(126, 39);
            this.button1.TabIndex = 201;
            this.button1.Text = "Next Step";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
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
            // Frm_TestMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1750, 910);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panelHLT);
            this.Controls.Add(this.BTN_RESULT_SAVE);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.btnToday);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.BTN_DATE);
            this.Controls.Add(this.listView1);
            this.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Frm_TestMain";
            this.Text = "Frm_TestMain";
            this.Load += new System.EventHandler(this.Frm_TestMain_Load);
            this.panelHLT.ResumeLayout(false);
            this.panelHLT.PerformLayout();
            this.grpResult.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView listView1;
        private CButton BTN_DATE;
        private System.Windows.Forms.Button btnToday;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button BTN_RESULT_SAVE;
        private System.Windows.Forms.Panel panelHLT;
        private System.Windows.Forms.Label lblModelSelect;
        private System.Windows.Forms.ComboBox cboModel;
        private System.Windows.Forms.GroupBox grpResult;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.Label lblHighLeftCD;
        private System.Windows.Forms.Label lblHighLeftUD;
        private System.Windows.Forms.Label lblHighLeftLR;
        private System.Windows.Forms.Label lblHighRightCD;
        private System.Windows.Forms.Label lblHighRightUD;
        private System.Windows.Forms.Label lblHighRightLR;
        private System.Windows.Forms.Label lblLowLeftCD;
        private System.Windows.Forms.Label lblLowLeftUD;
        private System.Windows.Forms.Label lblLowLeftLR;
        private System.Windows.Forms.Label lblLowRightCD;
        private System.Windows.Forms.Label lblLowRightUD;
        private System.Windows.Forms.Label lblLowRightLR;
        private System.Windows.Forms.Label lblHighPan;
        private System.Windows.Forms.Label lblLowPan;
        private System.Windows.Forms.Label lblTotalPan;
        private System.Windows.Forms.Label lblVIN;
        private System.Windows.Forms.TextBox txtVIN;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnRegisterVehicle;
        private System.Windows.Forms.Label lblStatusTitle;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.CheckBox chkADAS;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label lblHighLeftTitle;
        private System.Windows.Forms.Label lblHighRightTitle;
        private System.Windows.Forms.Label lblLowLeftTitle;
        private System.Windows.Forms.Label lblLowRightTitle;
        private System.Windows.Forms.Label sepCards;
        private System.Windows.Forms.Label sepSummary;
    }
}
