namespace KI_HLADAS
{
    partial class Frm_ConfigSetting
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
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.comMeasureDirection = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.comMeasureOrder = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.comMeasureUnit = new System.Windows.Forms.ComboBox();
            this.labelSeparator = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.editMeasureALIGN_RANGE = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label14 = new System.Windows.Forms.Label();
            this.editSecJudge = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.editSecDisplay = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.editPLCIP = new System.Windows.Forms.TextBox();
            this.editPLCPort = new System.Windows.Forms.TextBox();
            this.lblServer = new System.Windows.Forms.Label();
            this.editServerIP = new System.Windows.Forms.TextBox();
            this.editServerPort = new System.Windows.Forms.TextBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.editDistanceVehicleCenter = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.editDistanceSTDHeight = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.editDistanceSTDHeight_ADAS = new System.Windows.Forms.TextBox();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.label15 = new System.Windows.Forms.Label();
            this.editDistanceLRMaxLimit = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.editDistanceLRMaxLimit_ADAS = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.editDistanceUDMaxLimit = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.editDistanceUDMaxLimit_ADAS = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.editDistanceFRMaxLimit = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.editDistanceFRMaxLimit_ADAS = new System.Windows.Forms.TextBox();
            this.BTN_CAM_SAVE = new System.Windows.Forms.Button();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.label17 = new System.Windows.Forms.Label();
            this.editAutoHomeCount = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.SuspendLayout();
            //
            // label1
            //
            this.label1.BackColor = System.Drawing.ColorTranslator.FromHtml("#0F6CBD");
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1402, 50);
            this.label1.TabIndex = 0;
            this.label1.Text = "  Setting";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // groupBox1 - 측정 설정
            //
            this.groupBox1.BackColor = System.Drawing.ColorTranslator.FromHtml("#F8F8F8");
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.comMeasureDirection);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.comMeasureOrder);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.comMeasureUnit);
            this.groupBox1.Controls.Add(this.labelSeparator);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.editMeasureALIGN_RANGE);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.groupBox1.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0F6CBD");
            this.groupBox1.Location = new System.Drawing.Point(20, 60);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(670, 380);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "측정 설정";
            //
            // label5
            //
            this.label5.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular);
            this.label5.ForeColor = System.Drawing.ColorTranslator.FromHtml("#333333");
            this.label5.Location = new System.Drawing.Point(20, 35);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(170, 30);
            this.label5.TabIndex = 0;
            this.label5.Text = "측정 방향";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // comMeasureDirection
            //
            this.comMeasureDirection.BackColor = System.Drawing.Color.White;
            this.comMeasureDirection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comMeasureDirection.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.comMeasureDirection.FormattingEnabled = true;
            this.comMeasureDirection.Items.AddRange(new object[] {
            "좌->우",
            "우->좌"});
            this.comMeasureDirection.Location = new System.Drawing.Point(200, 35);
            this.comMeasureDirection.Name = "comMeasureDirection";
            this.comMeasureDirection.Size = new System.Drawing.Size(440, 30);
            this.comMeasureDirection.TabIndex = 1;
            //
            // label6
            //
            this.label6.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular);
            this.label6.ForeColor = System.Drawing.ColorTranslator.FromHtml("#333333");
            this.label6.Location = new System.Drawing.Point(20, 80);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(170, 30);
            this.label6.TabIndex = 2;
            this.label6.Text = "측정 순서";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // comMeasureOrder
            //
            this.comMeasureOrder.BackColor = System.Drawing.Color.White;
            this.comMeasureOrder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comMeasureOrder.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.comMeasureOrder.FormattingEnabled = true;
            this.comMeasureOrder.Items.AddRange(new object[] {
            "상항등->하향등",
            "하향등->상향등"});
            this.comMeasureOrder.Location = new System.Drawing.Point(200, 80);
            this.comMeasureOrder.Name = "comMeasureOrder";
            this.comMeasureOrder.Size = new System.Drawing.Size(440, 30);
            this.comMeasureOrder.TabIndex = 3;
            //
            // label7
            //
            this.label7.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular);
            this.label7.ForeColor = System.Drawing.ColorTranslator.FromHtml("#333333");
            this.label7.Location = new System.Drawing.Point(20, 125);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(170, 30);
            this.label7.TabIndex = 4;
            this.label7.Text = "표시 단위";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // comMeasureUnit
            //
            this.comMeasureUnit.BackColor = System.Drawing.Color.White;
            this.comMeasureUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comMeasureUnit.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.comMeasureUnit.FormattingEnabled = true;
            this.comMeasureUnit.Items.AddRange(new object[] {
            "mm",
            "각도"});
            this.comMeasureUnit.Location = new System.Drawing.Point(200, 125);
            this.comMeasureUnit.Name = "comMeasureUnit";
            this.comMeasureUnit.Size = new System.Drawing.Size(440, 30);
            this.comMeasureUnit.TabIndex = 5;
            //
            // labelSeparator
            //
            this.labelSeparator.BackColor = System.Drawing.ColorTranslator.FromHtml("#DDDDDD");
            this.labelSeparator.Location = new System.Drawing.Point(20, 175);
            this.labelSeparator.Name = "labelSeparator";
            this.labelSeparator.Size = new System.Drawing.Size(630, 1);
            this.labelSeparator.TabIndex = 6;
            //
            // label8
            //
            this.label8.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular);
            this.label8.ForeColor = System.Drawing.ColorTranslator.FromHtml("#333333");
            this.label8.Location = new System.Drawing.Point(20, 195);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(170, 30);
            this.label8.TabIndex = 7;
            this.label8.Text = "정대 합격 범위";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // editMeasureALIGN_RANGE
            //
            this.editMeasureALIGN_RANGE.BackColor = System.Drawing.Color.White;
            this.editMeasureALIGN_RANGE.Font = new System.Drawing.Font("Consolas", 13F);
            this.editMeasureALIGN_RANGE.Location = new System.Drawing.Point(200, 195);
            this.editMeasureALIGN_RANGE.Name = "editMeasureALIGN_RANGE";
            this.editMeasureALIGN_RANGE.Size = new System.Drawing.Size(440, 30);
            this.editMeasureALIGN_RANGE.TabIndex = 8;
            this.editMeasureALIGN_RANGE.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            //
            // groupBox2 - 시간 설정 (초)
            //
            this.groupBox2.BackColor = System.Drawing.ColorTranslator.FromHtml("#F8F8F8");
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.editSecJudge);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.editSecDisplay);
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.groupBox2.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0F6CBD");
            this.groupBox2.Location = new System.Drawing.Point(710, 60);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(672, 170);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "시간 설정 (초)";
            //
            // label14
            //
            this.label14.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular);
            this.label14.ForeColor = System.Drawing.ColorTranslator.FromHtml("#333333");
            this.label14.Location = new System.Drawing.Point(20, 35);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(170, 30);
            this.label14.TabIndex = 0;
            this.label14.Text = "판정 OK 시간";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // editSecJudge
            //
            this.editSecJudge.BackColor = System.Drawing.Color.White;
            this.editSecJudge.Font = new System.Drawing.Font("Consolas", 13F);
            this.editSecJudge.Location = new System.Drawing.Point(200, 35);
            this.editSecJudge.Name = "editSecJudge";
            this.editSecJudge.Size = new System.Drawing.Size(440, 30);
            this.editSecJudge.TabIndex = 1;
            this.editSecJudge.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            //
            // label13
            //
            this.label13.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular);
            this.label13.ForeColor = System.Drawing.ColorTranslator.FromHtml("#333333");
            this.label13.Location = new System.Drawing.Point(20, 80);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(170, 30);
            this.label13.TabIndex = 2;
            this.label13.Text = "결과 표시 시간";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // editSecDisplay
            //
            this.editSecDisplay.BackColor = System.Drawing.Color.White;
            this.editSecDisplay.Font = new System.Drawing.Font("Consolas", 13F);
            this.editSecDisplay.Location = new System.Drawing.Point(200, 80);
            this.editSecDisplay.Name = "editSecDisplay";
            this.editSecDisplay.Size = new System.Drawing.Size(440, 30);
            this.editSecDisplay.TabIndex = 3;
            this.editSecDisplay.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            //
            // groupBox3 - 통신 설정
            //
            this.groupBox3.BackColor = System.Drawing.ColorTranslator.FromHtml("#F8F8F8");
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.editPLCIP);
            this.groupBox3.Controls.Add(this.editPLCPort);
            this.groupBox3.Controls.Add(this.lblServer);
            this.groupBox3.Controls.Add(this.editServerIP);
            this.groupBox3.Controls.Add(this.editServerPort);
            this.groupBox3.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.groupBox3.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0F6CBD");
            this.groupBox3.Location = new System.Drawing.Point(710, 240);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(672, 145);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "통신 설정";
            //
            // label3
            //
            this.label3.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.ColorTranslator.FromHtml("#333333");
            this.label3.Location = new System.Drawing.Point(20, 35);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 30);
            this.label3.TabIndex = 0;
            this.label3.Text = "PLC";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // editPLCIP
            //
            this.editPLCIP.BackColor = System.Drawing.Color.White;
            this.editPLCIP.Font = new System.Drawing.Font("Consolas", 13F);
            this.editPLCIP.Location = new System.Drawing.Point(100, 35);
            this.editPLCIP.Name = "editPLCIP";
            this.editPLCIP.Size = new System.Drawing.Size(390, 30);
            this.editPLCIP.TabIndex = 1;
            this.editPLCIP.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            //
            // editPLCPort
            //
            this.editPLCPort.BackColor = System.Drawing.Color.White;
            this.editPLCPort.Font = new System.Drawing.Font("Consolas", 13F);
            this.editPLCPort.Location = new System.Drawing.Point(500, 35);
            this.editPLCPort.Name = "editPLCPort";
            this.editPLCPort.Size = new System.Drawing.Size(140, 30);
            this.editPLCPort.TabIndex = 2;
            this.editPLCPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            //
            // lblServer
            //
            this.lblServer.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblServer.ForeColor = System.Drawing.ColorTranslator.FromHtml("#333333");
            this.lblServer.Location = new System.Drawing.Point(20, 75);
            this.lblServer.Name = "lblServer";
            this.lblServer.Size = new System.Drawing.Size(70, 30);
            this.lblServer.TabIndex = 3;
            this.lblServer.Text = "서버";
            this.lblServer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // editServerIP
            //
            this.editServerIP.BackColor = System.Drawing.Color.White;
            this.editServerIP.Font = new System.Drawing.Font("Consolas", 13F);
            this.editServerIP.Location = new System.Drawing.Point(100, 75);
            this.editServerIP.Name = "editServerIP";
            this.editServerIP.Size = new System.Drawing.Size(390, 30);
            this.editServerIP.TabIndex = 4;
            this.editServerIP.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            //
            // editServerPort
            //
            this.editServerPort.BackColor = System.Drawing.Color.White;
            this.editServerPort.Font = new System.Drawing.Font("Consolas", 13F);
            this.editServerPort.Location = new System.Drawing.Point(500, 75);
            this.editServerPort.Name = "editServerPort";
            this.editServerPort.Size = new System.Drawing.Size(140, 30);
            this.editServerPort.TabIndex = 5;
            this.editServerPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            //
            // groupBox4 - 거리 설정 (mm)
            //
            this.groupBox4.BackColor = System.Drawing.ColorTranslator.FromHtml("#F8F8F8");
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Controls.Add(this.editDistanceVehicleCenter);
            this.groupBox4.Controls.Add(this.label4);
            this.groupBox4.Controls.Add(this.editDistanceSTDHeight);
            this.groupBox4.Controls.Add(this.label10);
            this.groupBox4.Controls.Add(this.editDistanceSTDHeight_ADAS);
            this.groupBox4.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.groupBox4.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0F6CBD");
            this.groupBox4.Location = new System.Drawing.Point(20, 450);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(670, 230);
            this.groupBox4.TabIndex = 4;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "거리 설정 (mm)";
            //
            // label2
            //
            this.label2.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular);
            this.label2.ForeColor = System.Drawing.ColorTranslator.FromHtml("#333333");
            this.label2.Location = new System.Drawing.Point(20, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(170, 30);
            this.label2.TabIndex = 0;
            this.label2.Text = "HLT 중심 거리";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // editDistanceVehicleCenter
            //
            this.editDistanceVehicleCenter.BackColor = System.Drawing.Color.White;
            this.editDistanceVehicleCenter.Font = new System.Drawing.Font("Consolas", 13F);
            this.editDistanceVehicleCenter.Location = new System.Drawing.Point(200, 35);
            this.editDistanceVehicleCenter.Name = "editDistanceVehicleCenter";
            this.editDistanceVehicleCenter.Size = new System.Drawing.Size(440, 30);
            this.editDistanceVehicleCenter.TabIndex = 1;
            this.editDistanceVehicleCenter.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            //
            // label4
            //
            this.label4.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular);
            this.label4.ForeColor = System.Drawing.ColorTranslator.FromHtml("#333333");
            this.label4.Location = new System.Drawing.Point(20, 80);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(170, 30);
            this.label4.TabIndex = 2;
            this.label4.Text = "HLT 기준 높이";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // editDistanceSTDHeight
            //
            this.editDistanceSTDHeight.BackColor = System.Drawing.Color.White;
            this.editDistanceSTDHeight.Font = new System.Drawing.Font("Consolas", 13F);
            this.editDistanceSTDHeight.Location = new System.Drawing.Point(200, 80);
            this.editDistanceSTDHeight.Name = "editDistanceSTDHeight";
            this.editDistanceSTDHeight.Size = new System.Drawing.Size(440, 30);
            this.editDistanceSTDHeight.TabIndex = 3;
            this.editDistanceSTDHeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            //
            // label10
            //
            this.label10.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular);
            this.label10.ForeColor = System.Drawing.ColorTranslator.FromHtml("#333333");
            this.label10.Location = new System.Drawing.Point(20, 125);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(170, 30);
            this.label10.TabIndex = 4;
            this.label10.Text = "AEB 기준 높이";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // editDistanceSTDHeight_ADAS
            //
            this.editDistanceSTDHeight_ADAS.BackColor = System.Drawing.Color.White;
            this.editDistanceSTDHeight_ADAS.Font = new System.Drawing.Font("Consolas", 13F);
            this.editDistanceSTDHeight_ADAS.Location = new System.Drawing.Point(200, 125);
            this.editDistanceSTDHeight_ADAS.Name = "editDistanceSTDHeight_ADAS";
            this.editDistanceSTDHeight_ADAS.Size = new System.Drawing.Size(440, 30);
            this.editDistanceSTDHeight_ADAS.TabIndex = 5;
            this.editDistanceSTDHeight_ADAS.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            //
            // groupBox6 - 최대 거리 설정 (mm)
            //
            this.groupBox6.BackColor = System.Drawing.ColorTranslator.FromHtml("#F8F8F8");
            this.groupBox6.Controls.Add(this.label15);
            this.groupBox6.Controls.Add(this.editDistanceLRMaxLimit);
            this.groupBox6.Controls.Add(this.label20);
            this.groupBox6.Controls.Add(this.editDistanceLRMaxLimit_ADAS);
            this.groupBox6.Controls.Add(this.label9);
            this.groupBox6.Controls.Add(this.editDistanceUDMaxLimit);
            this.groupBox6.Controls.Add(this.label19);
            this.groupBox6.Controls.Add(this.editDistanceUDMaxLimit_ADAS);
            this.groupBox6.Controls.Add(this.label16);
            this.groupBox6.Controls.Add(this.editDistanceFRMaxLimit);
            this.groupBox6.Controls.Add(this.label18);
            this.groupBox6.Controls.Add(this.editDistanceFRMaxLimit_ADAS);
            this.groupBox6.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.groupBox6.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0F6CBD");
            this.groupBox6.Location = new System.Drawing.Point(710, 395);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(672, 330);
            this.groupBox6.TabIndex = 5;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "최대 거리 설정 (mm)";
            //
            // label15
            //
            this.label15.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular);
            this.label15.ForeColor = System.Drawing.ColorTranslator.FromHtml("#333333");
            this.label15.Location = new System.Drawing.Point(20, 35);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(130, 30);
            this.label15.TabIndex = 0;
            this.label15.Text = "HLT 좌/우";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // editDistanceLRMaxLimit
            //
            this.editDistanceLRMaxLimit.BackColor = System.Drawing.Color.White;
            this.editDistanceLRMaxLimit.Font = new System.Drawing.Font("Consolas", 13F);
            this.editDistanceLRMaxLimit.Location = new System.Drawing.Point(155, 35);
            this.editDistanceLRMaxLimit.Name = "editDistanceLRMaxLimit";
            this.editDistanceLRMaxLimit.Size = new System.Drawing.Size(150, 30);
            this.editDistanceLRMaxLimit.TabIndex = 1;
            this.editDistanceLRMaxLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            //
            // label20
            //
            this.label20.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular);
            this.label20.ForeColor = System.Drawing.ColorTranslator.FromHtml("#333333");
            this.label20.Location = new System.Drawing.Point(330, 35);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(140, 30);
            this.label20.TabIndex = 2;
            this.label20.Text = "ADAS 좌/우";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // editDistanceLRMaxLimit_ADAS
            //
            this.editDistanceLRMaxLimit_ADAS.BackColor = System.Drawing.Color.White;
            this.editDistanceLRMaxLimit_ADAS.Font = new System.Drawing.Font("Consolas", 13F);
            this.editDistanceLRMaxLimit_ADAS.Location = new System.Drawing.Point(475, 35);
            this.editDistanceLRMaxLimit_ADAS.Name = "editDistanceLRMaxLimit_ADAS";
            this.editDistanceLRMaxLimit_ADAS.Size = new System.Drawing.Size(150, 30);
            this.editDistanceLRMaxLimit_ADAS.TabIndex = 3;
            this.editDistanceLRMaxLimit_ADAS.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            //
            // label9
            //
            this.label9.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular);
            this.label9.ForeColor = System.Drawing.ColorTranslator.FromHtml("#333333");
            this.label9.Location = new System.Drawing.Point(20, 80);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(130, 30);
            this.label9.TabIndex = 4;
            this.label9.Text = "HLT 상/하";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // editDistanceUDMaxLimit
            //
            this.editDistanceUDMaxLimit.BackColor = System.Drawing.Color.White;
            this.editDistanceUDMaxLimit.Font = new System.Drawing.Font("Consolas", 13F);
            this.editDistanceUDMaxLimit.Location = new System.Drawing.Point(155, 80);
            this.editDistanceUDMaxLimit.Name = "editDistanceUDMaxLimit";
            this.editDistanceUDMaxLimit.Size = new System.Drawing.Size(150, 30);
            this.editDistanceUDMaxLimit.TabIndex = 5;
            this.editDistanceUDMaxLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            //
            // label19
            //
            this.label19.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular);
            this.label19.ForeColor = System.Drawing.ColorTranslator.FromHtml("#333333");
            this.label19.Location = new System.Drawing.Point(330, 80);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(140, 30);
            this.label19.TabIndex = 6;
            this.label19.Text = "ADAS 상/하";
            this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // editDistanceUDMaxLimit_ADAS
            //
            this.editDistanceUDMaxLimit_ADAS.BackColor = System.Drawing.Color.White;
            this.editDistanceUDMaxLimit_ADAS.Font = new System.Drawing.Font("Consolas", 13F);
            this.editDistanceUDMaxLimit_ADAS.Location = new System.Drawing.Point(475, 80);
            this.editDistanceUDMaxLimit_ADAS.Name = "editDistanceUDMaxLimit_ADAS";
            this.editDistanceUDMaxLimit_ADAS.Size = new System.Drawing.Size(150, 30);
            this.editDistanceUDMaxLimit_ADAS.TabIndex = 7;
            this.editDistanceUDMaxLimit_ADAS.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            //
            // label16
            //
            this.label16.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular);
            this.label16.ForeColor = System.Drawing.ColorTranslator.FromHtml("#333333");
            this.label16.Location = new System.Drawing.Point(20, 125);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(130, 30);
            this.label16.TabIndex = 8;
            this.label16.Text = "HLT 전/후";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // editDistanceFRMaxLimit
            //
            this.editDistanceFRMaxLimit.BackColor = System.Drawing.Color.White;
            this.editDistanceFRMaxLimit.Font = new System.Drawing.Font("Consolas", 13F);
            this.editDistanceFRMaxLimit.Location = new System.Drawing.Point(155, 125);
            this.editDistanceFRMaxLimit.Name = "editDistanceFRMaxLimit";
            this.editDistanceFRMaxLimit.Size = new System.Drawing.Size(150, 30);
            this.editDistanceFRMaxLimit.TabIndex = 9;
            this.editDistanceFRMaxLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            //
            // label18
            //
            this.label18.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular);
            this.label18.ForeColor = System.Drawing.ColorTranslator.FromHtml("#333333");
            this.label18.Location = new System.Drawing.Point(330, 125);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(140, 30);
            this.label18.TabIndex = 10;
            this.label18.Text = "ADAS 전/후";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // editDistanceFRMaxLimit_ADAS
            //
            this.editDistanceFRMaxLimit_ADAS.BackColor = System.Drawing.Color.White;
            this.editDistanceFRMaxLimit_ADAS.Font = new System.Drawing.Font("Consolas", 13F);
            this.editDistanceFRMaxLimit_ADAS.Location = new System.Drawing.Point(475, 125);
            this.editDistanceFRMaxLimit_ADAS.Name = "editDistanceFRMaxLimit_ADAS";
            this.editDistanceFRMaxLimit_ADAS.Size = new System.Drawing.Size(150, 30);
            this.editDistanceFRMaxLimit_ADAS.TabIndex = 11;
            this.editDistanceFRMaxLimit_ADAS.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            //
            // BTN_CAM_SAVE
            //
            this.BTN_CAM_SAVE.BackColor = System.Drawing.ColorTranslator.FromHtml("#0F6CBD");
            this.BTN_CAM_SAVE.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#0A5FA8");
            this.BTN_CAM_SAVE.FlatAppearance.BorderSize = 1;
            this.BTN_CAM_SAVE.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_CAM_SAVE.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.BTN_CAM_SAVE.ForeColor = System.Drawing.Color.White;
            this.BTN_CAM_SAVE.Location = new System.Drawing.Point(1242, 790);
            this.BTN_CAM_SAVE.Name = "BTN_CAM_SAVE";
            this.BTN_CAM_SAVE.Size = new System.Drawing.Size(140, 44);
            this.BTN_CAM_SAVE.TabIndex = 6;
            this.BTN_CAM_SAVE.Text = "저장";
            this.BTN_CAM_SAVE.UseVisualStyleBackColor = false;
            this.BTN_CAM_SAVE.Click += new System.EventHandler(this.BTN_CAM_SAVE_Click);
            //
            // groupBox5
            //
            this.groupBox5.Controls.Add(this.label17);
            this.groupBox5.Controls.Add(this.editAutoHomeCount);
            this.groupBox5.Controls.Add(this.label12);
            this.groupBox5.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(0, 900);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(217, 77);
            this.groupBox5.TabIndex = 30;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "기타 설정";
            this.groupBox5.Visible = false;
            //
            // label17
            //
            this.label17.Location = new System.Drawing.Point(20, 46);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(196, 29);
            this.label17.TabIndex = 12;
            this.label17.Text = "자동 홈포지션";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // editAutoHomeCount
            //
            this.editAutoHomeCount.Location = new System.Drawing.Point(238, 42);
            this.editAutoHomeCount.Name = "editAutoHomeCount";
            this.editAutoHomeCount.Size = new System.Drawing.Size(142, 35);
            this.editAutoHomeCount.TabIndex = 14;
            this.editAutoHomeCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // label12
            //
            this.label12.Location = new System.Drawing.Point(386, 46);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(31, 29);
            this.label12.TabIndex = 17;
            this.label12.Text = "회";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // Frm_ConfigSetting
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.ColorTranslator.FromHtml("#F0F0F0");
            this.ClientSize = new System.Drawing.Size(1402, 844);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox6);
            this.Controls.Add(this.BTN_CAM_SAVE);
            this.Controls.Add(this.groupBox5);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Frm_ConfigSetting";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "설정";
            this.Load += new System.EventHandler(this.Frm_ConfigSetting_Load);
            this.VisibleChanged += new System.EventHandler(this.Frm_ConfigSetting_VisibleChanged);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox comMeasureDirection;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox comMeasureOrder;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox comMeasureUnit;
        private System.Windows.Forms.Label labelSeparator;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox editMeasureALIGN_RANGE;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox editSecJudge;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox editSecDisplay;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox editPLCIP;
        private System.Windows.Forms.TextBox editPLCPort;
        private System.Windows.Forms.Label lblServer;
        private System.Windows.Forms.TextBox editServerIP;
        private System.Windows.Forms.TextBox editServerPort;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox editDistanceVehicleCenter;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox editDistanceSTDHeight;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox editDistanceSTDHeight_ADAS;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox editDistanceLRMaxLimit;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox editDistanceLRMaxLimit_ADAS;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox editDistanceUDMaxLimit;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox editDistanceUDMaxLimit_ADAS;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox editDistanceFRMaxLimit;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox editDistanceFRMaxLimit_ADAS;
        private System.Windows.Forms.Button BTN_CAM_SAVE;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox editAutoHomeCount;
        private System.Windows.Forms.Label label12;
    }
}
