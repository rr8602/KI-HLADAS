namespace KI_HLADAS
{
	partial class Frm_DevSettings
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
            this.grpAlign = new System.Windows.Forms.GroupBox();
            this.lblAlignStatus = new System.Windows.Forms.Label();
            this.lblAlignGain = new System.Windows.Forms.Label();
            this.trkAlignGain = new System.Windows.Forms.TrackBar();
            this.txtAlignGain = new System.Windows.Forms.TextBox();
            this.lblAlignBlackLevel = new System.Windows.Forms.Label();
            this.trkAlignBlackLevel = new System.Windows.Forms.TrackBar();
            this.txtAlignBlackLevel = new System.Windows.Forms.TextBox();
            this.lblAlignExposure = new System.Windows.Forms.Label();
            this.trkAlignExposure = new System.Windows.Forms.TrackBar();
            this.txtAlignExposure = new System.Windows.Forms.TextBox();
            this.lblAlignGamma = new System.Windows.Forms.Label();
            this.trkAlignGamma = new System.Windows.Forms.TrackBar();
            this.txtAlignGamma = new System.Windows.Forms.TextBox();
            this.grpMeasure = new System.Windows.Forms.GroupBox();
            this.lblMeasureStatus = new System.Windows.Forms.Label();
            this.lblMeasureGain = new System.Windows.Forms.Label();
            this.trkMeasureGain = new System.Windows.Forms.TrackBar();
            this.txtMeasureGain = new System.Windows.Forms.TextBox();
            this.lblMeasureBlackLevel = new System.Windows.Forms.Label();
            this.trkMeasureBlackLevel = new System.Windows.Forms.TrackBar();
            this.txtMeasureBlackLevel = new System.Windows.Forms.TextBox();
            this.lblMeasureExposure = new System.Windows.Forms.Label();
            this.trkMeasureExposure = new System.Windows.Forms.TrackBar();
            this.txtMeasureExposure = new System.Windows.Forms.TextBox();
            this.lblMeasureGamma = new System.Windows.Forms.Label();
            this.trkMeasureGamma = new System.Windows.Forms.TrackBar();
            this.txtMeasureGamma = new System.Windows.Forms.TextBox();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpAlign.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkAlignGain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkAlignBlackLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkAlignExposure)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkAlignGamma)).BeginInit();
            this.grpMeasure.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkMeasureGain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkMeasureBlackLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkMeasureExposure)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkMeasureGamma)).BeginInit();
            this.SuspendLayout();
            // 
            // grpAlign
            // 
            this.grpAlign.Controls.Add(this.lblAlignStatus);
            this.grpAlign.Controls.Add(this.lblAlignGain);
            this.grpAlign.Controls.Add(this.trkAlignGain);
            this.grpAlign.Controls.Add(this.txtAlignGain);
            this.grpAlign.Controls.Add(this.lblAlignBlackLevel);
            this.grpAlign.Controls.Add(this.trkAlignBlackLevel);
            this.grpAlign.Controls.Add(this.txtAlignBlackLevel);
            this.grpAlign.Controls.Add(this.lblAlignExposure);
            this.grpAlign.Controls.Add(this.trkAlignExposure);
            this.grpAlign.Controls.Add(this.txtAlignExposure);
            this.grpAlign.Controls.Add(this.lblAlignGamma);
            this.grpAlign.Controls.Add(this.trkAlignGamma);
            this.grpAlign.Controls.Add(this.txtAlignGamma);
            this.grpAlign.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpAlign.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.grpAlign.Location = new System.Drawing.Point(10, 10);
            this.grpAlign.Name = "grpAlign";
            this.grpAlign.Size = new System.Drawing.Size(485, 210);
            this.grpAlign.TabIndex = 0;
            this.grpAlign.TabStop = false;
            this.grpAlign.Text = "Alignment Camera (정대)";
            // 
            // lblAlignStatus
            // 
            this.lblAlignStatus.ForeColor = System.Drawing.Color.Red;
            this.lblAlignStatus.Location = new System.Drawing.Point(350, 0);
            this.lblAlignStatus.Name = "lblAlignStatus";
            this.lblAlignStatus.Size = new System.Drawing.Size(120, 18);
            this.lblAlignStatus.TabIndex = 0;
            this.lblAlignStatus.Text = "Disconnected";
            this.lblAlignStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblAlignGain
            // 
            this.lblAlignGain.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAlignGain.ForeColor = System.Drawing.Color.White;
            this.lblAlignGain.Location = new System.Drawing.Point(15, 30);
            this.lblAlignGain.Name = "lblAlignGain";
            this.lblAlignGain.Size = new System.Drawing.Size(100, 20);
            this.lblAlignGain.TabIndex = 1;
            this.lblAlignGain.Text = "Gain";
            // 
            // trkAlignGain
            // 
            this.trkAlignGain.Location = new System.Drawing.Point(120, 25);
            this.trkAlignGain.Maximum = 100;
            this.trkAlignGain.Name = "trkAlignGain";
            this.trkAlignGain.Size = new System.Drawing.Size(250, 45);
            this.trkAlignGain.TabIndex = 2;
            this.trkAlignGain.TickFrequency = 10;
            this.trkAlignGain.Scroll += new System.EventHandler(this.trkAlignGain_Scroll);
            // 
            // txtAlignGain
            // 
            this.txtAlignGain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtAlignGain.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtAlignGain.ForeColor = System.Drawing.Color.Yellow;
            this.txtAlignGain.Location = new System.Drawing.Point(380, 28);
            this.txtAlignGain.Name = "txtAlignGain";
            this.txtAlignGain.Size = new System.Drawing.Size(80, 22);
            this.txtAlignGain.TabIndex = 3;
            this.txtAlignGain.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAlignGain.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAlignGain_KeyDown);
            // 
            // lblAlignBlackLevel
            // 
            this.lblAlignBlackLevel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAlignBlackLevel.ForeColor = System.Drawing.Color.White;
            this.lblAlignBlackLevel.Location = new System.Drawing.Point(15, 72);
            this.lblAlignBlackLevel.Name = "lblAlignBlackLevel";
            this.lblAlignBlackLevel.Size = new System.Drawing.Size(100, 20);
            this.lblAlignBlackLevel.TabIndex = 4;
            this.lblAlignBlackLevel.Text = "BlackLevel";
            // 
            // trkAlignBlackLevel
            // 
            this.trkAlignBlackLevel.LargeChange = 12;
            this.trkAlignBlackLevel.Location = new System.Drawing.Point(120, 67);
            this.trkAlignBlackLevel.Maximum = 255;
            this.trkAlignBlackLevel.Name = "trkAlignBlackLevel";
            this.trkAlignBlackLevel.Size = new System.Drawing.Size(250, 45);
            this.trkAlignBlackLevel.TabIndex = 5;
            this.trkAlignBlackLevel.TickFrequency = 25;
            this.trkAlignBlackLevel.Scroll += new System.EventHandler(this.trkAlignBlackLevel_Scroll);
            // 
            // txtAlignBlackLevel
            // 
            this.txtAlignBlackLevel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtAlignBlackLevel.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtAlignBlackLevel.ForeColor = System.Drawing.Color.Yellow;
            this.txtAlignBlackLevel.Location = new System.Drawing.Point(380, 70);
            this.txtAlignBlackLevel.Name = "txtAlignBlackLevel";
            this.txtAlignBlackLevel.Size = new System.Drawing.Size(80, 22);
            this.txtAlignBlackLevel.TabIndex = 6;
            this.txtAlignBlackLevel.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAlignBlackLevel.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAlignBlackLevel_KeyDown);
            // 
            // lblAlignExposure
            // 
            this.lblAlignExposure.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAlignExposure.ForeColor = System.Drawing.Color.White;
            this.lblAlignExposure.Location = new System.Drawing.Point(15, 114);
            this.lblAlignExposure.Name = "lblAlignExposure";
            this.lblAlignExposure.Size = new System.Drawing.Size(100, 20);
            this.lblAlignExposure.TabIndex = 7;
            this.lblAlignExposure.Text = "Exposure (ms)";
            // 
            // trkAlignExposure
            // 
            this.trkAlignExposure.LargeChange = 25;
            this.trkAlignExposure.Location = new System.Drawing.Point(120, 109);
            this.trkAlignExposure.Maximum = 500;
            this.trkAlignExposure.Name = "trkAlignExposure";
            this.trkAlignExposure.Size = new System.Drawing.Size(250, 45);
            this.trkAlignExposure.TabIndex = 8;
            this.trkAlignExposure.TickFrequency = 50;
            this.trkAlignExposure.Scroll += new System.EventHandler(this.trkAlignExposure_Scroll);
            // 
            // txtAlignExposure
            // 
            this.txtAlignExposure.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtAlignExposure.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtAlignExposure.ForeColor = System.Drawing.Color.Yellow;
            this.txtAlignExposure.Location = new System.Drawing.Point(380, 112);
            this.txtAlignExposure.Name = "txtAlignExposure";
            this.txtAlignExposure.Size = new System.Drawing.Size(80, 22);
            this.txtAlignExposure.TabIndex = 9;
            this.txtAlignExposure.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAlignExposure.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAlignExposure_KeyDown);
            // 
            // lblAlignGamma
            // 
            this.lblAlignGamma.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAlignGamma.ForeColor = System.Drawing.Color.White;
            this.lblAlignGamma.Location = new System.Drawing.Point(15, 156);
            this.lblAlignGamma.Name = "lblAlignGamma";
            this.lblAlignGamma.Size = new System.Drawing.Size(100, 20);
            this.lblAlignGamma.TabIndex = 10;
            this.lblAlignGamma.Text = "Gamma";
            // 
            // trkAlignGamma
            // 
            this.trkAlignGamma.LargeChange = 50;
            this.trkAlignGamma.Location = new System.Drawing.Point(120, 151);
            this.trkAlignGamma.Maximum = 1000;
            this.trkAlignGamma.Minimum = 1;
            this.trkAlignGamma.Name = "trkAlignGamma";
            this.trkAlignGamma.Size = new System.Drawing.Size(250, 45);
            this.trkAlignGamma.TabIndex = 11;
            this.trkAlignGamma.TickFrequency = 100;
            this.trkAlignGamma.Value = 100;
            this.trkAlignGamma.Scroll += new System.EventHandler(this.trkAlignGamma_Scroll);
            // 
            // txtAlignGamma
            // 
            this.txtAlignGamma.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtAlignGamma.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtAlignGamma.ForeColor = System.Drawing.Color.Yellow;
            this.txtAlignGamma.Location = new System.Drawing.Point(380, 154);
            this.txtAlignGamma.Name = "txtAlignGamma";
            this.txtAlignGamma.Size = new System.Drawing.Size(80, 22);
            this.txtAlignGamma.TabIndex = 12;
            this.txtAlignGamma.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAlignGamma.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAlignGamma_KeyDown);
            // 
            // grpMeasure
            // 
            this.grpMeasure.Controls.Add(this.lblMeasureStatus);
            this.grpMeasure.Controls.Add(this.lblMeasureGain);
            this.grpMeasure.Controls.Add(this.trkMeasureGain);
            this.grpMeasure.Controls.Add(this.txtMeasureGain);
            this.grpMeasure.Controls.Add(this.lblMeasureBlackLevel);
            this.grpMeasure.Controls.Add(this.trkMeasureBlackLevel);
            this.grpMeasure.Controls.Add(this.txtMeasureBlackLevel);
            this.grpMeasure.Controls.Add(this.lblMeasureExposure);
            this.grpMeasure.Controls.Add(this.trkMeasureExposure);
            this.grpMeasure.Controls.Add(this.txtMeasureExposure);
            this.grpMeasure.Controls.Add(this.lblMeasureGamma);
            this.grpMeasure.Controls.Add(this.trkMeasureGamma);
            this.grpMeasure.Controls.Add(this.txtMeasureGamma);
            this.grpMeasure.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpMeasure.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.grpMeasure.Location = new System.Drawing.Point(10, 230);
            this.grpMeasure.Name = "grpMeasure";
            this.grpMeasure.Size = new System.Drawing.Size(485, 210);
            this.grpMeasure.TabIndex = 1;
            this.grpMeasure.TabStop = false;
            this.grpMeasure.Text = "Measurement Camera (측정)";
            // 
            // lblMeasureStatus
            // 
            this.lblMeasureStatus.ForeColor = System.Drawing.Color.Red;
            this.lblMeasureStatus.Location = new System.Drawing.Point(350, 0);
            this.lblMeasureStatus.Name = "lblMeasureStatus";
            this.lblMeasureStatus.Size = new System.Drawing.Size(120, 18);
            this.lblMeasureStatus.TabIndex = 0;
            this.lblMeasureStatus.Text = "Disconnected";
            this.lblMeasureStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblMeasureGain
            // 
            this.lblMeasureGain.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMeasureGain.ForeColor = System.Drawing.Color.White;
            this.lblMeasureGain.Location = new System.Drawing.Point(15, 30);
            this.lblMeasureGain.Name = "lblMeasureGain";
            this.lblMeasureGain.Size = new System.Drawing.Size(100, 20);
            this.lblMeasureGain.TabIndex = 1;
            this.lblMeasureGain.Text = "Gain";
            // 
            // trkMeasureGain
            // 
            this.trkMeasureGain.Location = new System.Drawing.Point(120, 25);
            this.trkMeasureGain.Maximum = 100;
            this.trkMeasureGain.Name = "trkMeasureGain";
            this.trkMeasureGain.Size = new System.Drawing.Size(250, 45);
            this.trkMeasureGain.TabIndex = 2;
            this.trkMeasureGain.TickFrequency = 10;
            this.trkMeasureGain.Scroll += new System.EventHandler(this.trkMeasureGain_Scroll);
            // 
            // txtMeasureGain
            // 
            this.txtMeasureGain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtMeasureGain.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtMeasureGain.ForeColor = System.Drawing.Color.Yellow;
            this.txtMeasureGain.Location = new System.Drawing.Point(380, 28);
            this.txtMeasureGain.Name = "txtMeasureGain";
            this.txtMeasureGain.Size = new System.Drawing.Size(80, 22);
            this.txtMeasureGain.TabIndex = 3;
            this.txtMeasureGain.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMeasureGain.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMeasureGain_KeyDown);
            // 
            // lblMeasureBlackLevel
            // 
            this.lblMeasureBlackLevel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMeasureBlackLevel.ForeColor = System.Drawing.Color.White;
            this.lblMeasureBlackLevel.Location = new System.Drawing.Point(15, 72);
            this.lblMeasureBlackLevel.Name = "lblMeasureBlackLevel";
            this.lblMeasureBlackLevel.Size = new System.Drawing.Size(100, 20);
            this.lblMeasureBlackLevel.TabIndex = 4;
            this.lblMeasureBlackLevel.Text = "BlackLevel";
            // 
            // trkMeasureBlackLevel
            // 
            this.trkMeasureBlackLevel.LargeChange = 12;
            this.trkMeasureBlackLevel.Location = new System.Drawing.Point(120, 67);
            this.trkMeasureBlackLevel.Maximum = 255;
            this.trkMeasureBlackLevel.Name = "trkMeasureBlackLevel";
            this.trkMeasureBlackLevel.Size = new System.Drawing.Size(250, 45);
            this.trkMeasureBlackLevel.TabIndex = 5;
            this.trkMeasureBlackLevel.TickFrequency = 25;
            this.trkMeasureBlackLevel.Scroll += new System.EventHandler(this.trkMeasureBlackLevel_Scroll);
            // 
            // txtMeasureBlackLevel
            // 
            this.txtMeasureBlackLevel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtMeasureBlackLevel.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtMeasureBlackLevel.ForeColor = System.Drawing.Color.Yellow;
            this.txtMeasureBlackLevel.Location = new System.Drawing.Point(380, 70);
            this.txtMeasureBlackLevel.Name = "txtMeasureBlackLevel";
            this.txtMeasureBlackLevel.Size = new System.Drawing.Size(80, 22);
            this.txtMeasureBlackLevel.TabIndex = 6;
            this.txtMeasureBlackLevel.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMeasureBlackLevel.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMeasureBlackLevel_KeyDown);
            // 
            // lblMeasureExposure
            // 
            this.lblMeasureExposure.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMeasureExposure.ForeColor = System.Drawing.Color.White;
            this.lblMeasureExposure.Location = new System.Drawing.Point(15, 114);
            this.lblMeasureExposure.Name = "lblMeasureExposure";
            this.lblMeasureExposure.Size = new System.Drawing.Size(100, 20);
            this.lblMeasureExposure.TabIndex = 7;
            this.lblMeasureExposure.Text = "Exposure (ms)";
            // 
            // trkMeasureExposure
            // 
            this.trkMeasureExposure.LargeChange = 25;
            this.trkMeasureExposure.Location = new System.Drawing.Point(120, 109);
            this.trkMeasureExposure.Maximum = 500;
            this.trkMeasureExposure.Name = "trkMeasureExposure";
            this.trkMeasureExposure.Size = new System.Drawing.Size(250, 45);
            this.trkMeasureExposure.TabIndex = 8;
            this.trkMeasureExposure.TickFrequency = 50;
            this.trkMeasureExposure.Scroll += new System.EventHandler(this.trkMeasureExposure_Scroll);
            // 
            // txtMeasureExposure
            // 
            this.txtMeasureExposure.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtMeasureExposure.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtMeasureExposure.ForeColor = System.Drawing.Color.Yellow;
            this.txtMeasureExposure.Location = new System.Drawing.Point(380, 112);
            this.txtMeasureExposure.Name = "txtMeasureExposure";
            this.txtMeasureExposure.Size = new System.Drawing.Size(80, 22);
            this.txtMeasureExposure.TabIndex = 9;
            this.txtMeasureExposure.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMeasureExposure.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMeasureExposure_KeyDown);
            // 
            // lblMeasureGamma
            // 
            this.lblMeasureGamma.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMeasureGamma.ForeColor = System.Drawing.Color.White;
            this.lblMeasureGamma.Location = new System.Drawing.Point(15, 156);
            this.lblMeasureGamma.Name = "lblMeasureGamma";
            this.lblMeasureGamma.Size = new System.Drawing.Size(100, 20);
            this.lblMeasureGamma.TabIndex = 10;
            this.lblMeasureGamma.Text = "Gamma";
            // 
            // trkMeasureGamma
            // 
            this.trkMeasureGamma.LargeChange = 50;
            this.trkMeasureGamma.Location = new System.Drawing.Point(120, 151);
            this.trkMeasureGamma.Maximum = 1000;
            this.trkMeasureGamma.Minimum = 1;
            this.trkMeasureGamma.Name = "trkMeasureGamma";
            this.trkMeasureGamma.Size = new System.Drawing.Size(250, 45);
            this.trkMeasureGamma.TabIndex = 11;
            this.trkMeasureGamma.TickFrequency = 100;
            this.trkMeasureGamma.Value = 100;
            this.trkMeasureGamma.Scroll += new System.EventHandler(this.trkMeasureGamma_Scroll);
            // 
            // txtMeasureGamma
            // 
            this.txtMeasureGamma.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtMeasureGamma.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtMeasureGamma.ForeColor = System.Drawing.Color.Yellow;
            this.txtMeasureGamma.Location = new System.Drawing.Point(380, 154);
            this.txtMeasureGamma.Name = "txtMeasureGamma";
            this.txtMeasureGamma.Size = new System.Drawing.Size(80, 22);
            this.txtMeasureGamma.TabIndex = 12;
            this.txtMeasureGamma.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMeasureGamma.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMeasureGamma_KeyDown);
            // 
            // btnApply
            // 
            this.btnApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(65)))));
            this.btnApply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApply.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnApply.ForeColor = System.Drawing.Color.White;
            this.btnApply.Location = new System.Drawing.Point(10, 454);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(153, 35);
            this.btnApply.TabIndex = 3;
            this.btnApply.Text = "적용";
            this.btnApply.UseVisualStyleBackColor = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(65)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(176, 454);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(153, 35);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "저장";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(65)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(342, 454);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(153, 35);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "닫기";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // Frm_DevSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.ClientSize = new System.Drawing.Size(504, 501);
            this.Controls.Add(this.grpAlign);
            this.Controls.Add(this.grpMeasure);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClose);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Frm_DevSettings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Developer Settings - Camera Parameters";
            this.TopMost = true;
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Frm_DevSettings_KeyDown);
            this.grpAlign.ResumeLayout(false);
            this.grpAlign.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkAlignGain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkAlignBlackLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkAlignExposure)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkAlignGamma)).EndInit();
            this.grpMeasure.ResumeLayout(false);
            this.grpMeasure.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkMeasureGain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkMeasureBlackLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkMeasureExposure)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkMeasureGamma)).EndInit();
            this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox grpAlign;
		private System.Windows.Forms.Label lblAlignStatus;
		private System.Windows.Forms.Label lblAlignGain;
		private System.Windows.Forms.TrackBar trkAlignGain;
		private System.Windows.Forms.TextBox txtAlignGain;
		private System.Windows.Forms.Label lblAlignBlackLevel;
		private System.Windows.Forms.TrackBar trkAlignBlackLevel;
		private System.Windows.Forms.TextBox txtAlignBlackLevel;
		private System.Windows.Forms.Label lblAlignExposure;
		private System.Windows.Forms.TrackBar trkAlignExposure;
		private System.Windows.Forms.TextBox txtAlignExposure;
		private System.Windows.Forms.Label lblAlignGamma;
		private System.Windows.Forms.TrackBar trkAlignGamma;
		private System.Windows.Forms.TextBox txtAlignGamma;

		private System.Windows.Forms.GroupBox grpMeasure;
		private System.Windows.Forms.Label lblMeasureStatus;
		private System.Windows.Forms.Label lblMeasureGain;
		private System.Windows.Forms.TrackBar trkMeasureGain;
		private System.Windows.Forms.TextBox txtMeasureGain;
		private System.Windows.Forms.Label lblMeasureBlackLevel;
		private System.Windows.Forms.TrackBar trkMeasureBlackLevel;
		private System.Windows.Forms.TextBox txtMeasureBlackLevel;
		private System.Windows.Forms.Label lblMeasureExposure;
		private System.Windows.Forms.TrackBar trkMeasureExposure;
		private System.Windows.Forms.TextBox txtMeasureExposure;
		private System.Windows.Forms.Label lblMeasureGamma;
		private System.Windows.Forms.TrackBar trkMeasureGamma;
		private System.Windows.Forms.TextBox txtMeasureGamma;
		private System.Windows.Forms.Button btnApply;
		private System.Windows.Forms.Button btnSave;
		private System.Windows.Forms.Button btnClose;
	}
}
