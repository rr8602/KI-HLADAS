namespace KI_HLADAS
{
    partial class Frm_MainFrame
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_MainFrame));
            this.stcLable = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.picBK = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.BTN_ECU = new KI_HLADAS.RoundLabel();
            this.BTN_CAM_ALIGN = new KI_HLADAS.RoundLabel();
            this.BTN_CAM_MEASURE = new KI_HLADAS.RoundLabel();
            this.BTN_PLC = new KI_HLADAS.RoundLabel();
            this.BTN_CALIBRATION = new KI_HLADAS.CButton();
            this.BTN_IO = new KI_HLADAS.CButton();
            this.BTN_CONFIG = new KI_HLADAS.CButton();
            this.BTN_MAIN = new KI_HLADAS.CButton();
            this.BTN_HLT = new KI_HLADAS.CButton();
            this.BTN_NOTICE_SHOW = new System.Windows.Forms.Button();
            this.BTN_NOTICE_HIDE = new System.Windows.Forms.Button();
            this.BTN_RESULT = new KI_HLADAS.CButton();
            this.BTN_NOTICE_TOGGLE = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBK)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // stcLable
            // 
            this.stcLable.Font = new System.Drawing.Font("Arial", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stcLable.Location = new System.Drawing.Point(292, 764);
            this.stcLable.Name = "stcLable";
            this.stcLable.Size = new System.Drawing.Size(1400, 79);
            this.stcLable.TabIndex = 557;
            this.stcLable.Text = "HLT and ADAS System Initialize ...";
            this.stcLable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::KI_HLADAS.Properties.Resources.BHM_ICO;
            this.pictureBox1.Location = new System.Drawing.Point(14, 19);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(102, 112);
            this.pictureBox1.TabIndex = 558;
            this.pictureBox1.TabStop = false;
            // 
            // picBK
            // 
            this.picBK.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.picBK.ErrorImage = global::KI_HLADAS.Properties.Resources.BHM;
            this.picBK.Image = global::KI_HLADAS.Properties.Resources.BHM;
            this.picBK.Location = new System.Drawing.Point(421, 131);
            this.picBK.Name = "picBK";
            this.picBK.Size = new System.Drawing.Size(1160, 599);
            this.picBK.TabIndex = 556;
            this.picBK.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox2.InitialImage")));
            this.pictureBox2.Location = new System.Drawing.Point(21, 870);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(77, 63);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 564;
            this.pictureBox2.TabStop = false;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(35, 953);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 18);
            this.label1.TabIndex = 563;
            this.label1.Text = "KI&&T";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // BTN_ECU
            // 
            this.BTN_ECU.BackColor = System.Drawing.Color.SeaGreen;
            this.BTN_ECU.BackgroundColor = System.Drawing.Color.SeaGreen;
            this.BTN_ECU.BorderColor = System.Drawing.Color.Gray;
            this.BTN_ECU.BorderRadius = 5;
            this.BTN_ECU.BorderSize = 0;
            this.BTN_ECU.BottomColor = System.Drawing.Color.White;
            this.BTN_ECU.BottomText = "";
            this.BTN_ECU.BottomTextSize = 10;
            this.BTN_ECU.FlatAppearance.BorderSize = 0;
            this.BTN_ECU.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_ECU.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_ECU.ForeColor = System.Drawing.Color.White;
            this.BTN_ECU.HeadColor = System.Drawing.Color.White;
            this.BTN_ECU.HeadDisplay = 0;
            this.BTN_ECU.Location = new System.Drawing.Point(258, 946);
            this.BTN_ECU.Name = "BTN_ECU";
            this.BTN_ECU.Size = new System.Drawing.Size(108, 30);
            this.BTN_ECU.TabIndex = 565;
            this.BTN_ECU.Text = "ECU";
            this.BTN_ECU.TextColor = System.Drawing.Color.White;
            this.BTN_ECU.UseVisualStyleBackColor = false;
            this.BTN_ECU.Click += new System.EventHandler(this.BTN_ECU_Click);
            // 
            // BTN_CAM_ALIGN
            // 
            this.BTN_CAM_ALIGN.BackColor = System.Drawing.Color.SeaGreen;
            this.BTN_CAM_ALIGN.BackgroundColor = System.Drawing.Color.SeaGreen;
            this.BTN_CAM_ALIGN.BorderColor = System.Drawing.Color.Gray;
            this.BTN_CAM_ALIGN.BorderRadius = 5;
            this.BTN_CAM_ALIGN.BorderSize = 0;
            this.BTN_CAM_ALIGN.BottomColor = System.Drawing.Color.White;
            this.BTN_CAM_ALIGN.BottomText = "";
            this.BTN_CAM_ALIGN.BottomTextSize = 10;
            this.BTN_CAM_ALIGN.FlatAppearance.BorderSize = 0;
            this.BTN_CAM_ALIGN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_CAM_ALIGN.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_CAM_ALIGN.ForeColor = System.Drawing.Color.White;
            this.BTN_CAM_ALIGN.HeadColor = System.Drawing.Color.White;
            this.BTN_CAM_ALIGN.HeadDisplay = 0;
            this.BTN_CAM_ALIGN.Location = new System.Drawing.Point(370, 946);
            this.BTN_CAM_ALIGN.Name = "BTN_CAM_ALIGN";
            this.BTN_CAM_ALIGN.Size = new System.Drawing.Size(108, 30);
            this.BTN_CAM_ALIGN.TabIndex = 566;
            this.BTN_CAM_ALIGN.Text = "정대CAM";
            this.BTN_CAM_ALIGN.TextColor = System.Drawing.Color.White;
            this.BTN_CAM_ALIGN.UseVisualStyleBackColor = false;
            // 
            // BTN_CAM_MEASURE
            // 
            this.BTN_CAM_MEASURE.BackColor = System.Drawing.Color.SeaGreen;
            this.BTN_CAM_MEASURE.BackgroundColor = System.Drawing.Color.SeaGreen;
            this.BTN_CAM_MEASURE.BorderColor = System.Drawing.Color.Gray;
            this.BTN_CAM_MEASURE.BorderRadius = 5;
            this.BTN_CAM_MEASURE.BorderSize = 0;
            this.BTN_CAM_MEASURE.BottomColor = System.Drawing.Color.White;
            this.BTN_CAM_MEASURE.BottomText = "";
            this.BTN_CAM_MEASURE.BottomTextSize = 10;
            this.BTN_CAM_MEASURE.FlatAppearance.BorderSize = 0;
            this.BTN_CAM_MEASURE.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_CAM_MEASURE.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_CAM_MEASURE.ForeColor = System.Drawing.Color.White;
            this.BTN_CAM_MEASURE.HeadColor = System.Drawing.Color.White;
            this.BTN_CAM_MEASURE.HeadDisplay = 0;
            this.BTN_CAM_MEASURE.Location = new System.Drawing.Point(482, 946);
            this.BTN_CAM_MEASURE.Name = "BTN_CAM_MEASURE";
            this.BTN_CAM_MEASURE.Size = new System.Drawing.Size(108, 30);
            this.BTN_CAM_MEASURE.TabIndex = 567;
            this.BTN_CAM_MEASURE.Text = "측정CAM";
            this.BTN_CAM_MEASURE.TextColor = System.Drawing.Color.White;
            this.BTN_CAM_MEASURE.UseVisualStyleBackColor = false;
            // 
            // BTN_PLC
            // 
            this.BTN_PLC.BackColor = System.Drawing.Color.SeaGreen;
            this.BTN_PLC.BackgroundColor = System.Drawing.Color.SeaGreen;
            this.BTN_PLC.BorderColor = System.Drawing.Color.Gray;
            this.BTN_PLC.BorderRadius = 5;
            this.BTN_PLC.BorderSize = 0;
            this.BTN_PLC.BottomColor = System.Drawing.Color.White;
            this.BTN_PLC.BottomText = "";
            this.BTN_PLC.BottomTextSize = 10;
            this.BTN_PLC.FlatAppearance.BorderSize = 0;
            this.BTN_PLC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_PLC.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_PLC.ForeColor = System.Drawing.Color.White;
            this.BTN_PLC.HeadColor = System.Drawing.Color.White;
            this.BTN_PLC.HeadDisplay = 0;
            this.BTN_PLC.Location = new System.Drawing.Point(144, 946);
            this.BTN_PLC.Name = "BTN_PLC";
            this.BTN_PLC.Size = new System.Drawing.Size(108, 30);
            this.BTN_PLC.TabIndex = 565;
            this.BTN_PLC.Text = "PLC";
            this.BTN_PLC.TextColor = System.Drawing.Color.White;
            this.BTN_PLC.UseVisualStyleBackColor = false;
            // 
            // BTN_CALIBRATION
            // 
            this.BTN_CALIBRATION.BackColor = System.Drawing.Color.LightGray;
            this.BTN_CALIBRATION.BorderColor = System.Drawing.Color.Gray;
            this.BTN_CALIBRATION.BorderSize = ((uint)(1u));
            this.BTN_CALIBRATION.BottomLineColor = System.Drawing.Color.DarkSlateGray;
            this.BTN_CALIBRATION.BottomLineSize = ((uint)(0u));
            this.BTN_CALIBRATION.DisabledBackColor = System.Drawing.Color.DarkGray;
            this.BTN_CALIBRATION.DisabledForeColor = System.Drawing.Color.Black;
            this.BTN_CALIBRATION.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.BTN_CALIBRATION.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_CALIBRATION.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_CALIBRATION.ForeColor = System.Drawing.Color.Black;
            this.BTN_CALIBRATION.Location = new System.Drawing.Point(14, 450);
            this.BTN_CALIBRATION.Name = "BTN_CALIBRATION";
            this.BTN_CALIBRATION.NormalBackColor = System.Drawing.Color.LightGray;
            this.BTN_CALIBRATION.NormalForeColor = System.Drawing.Color.Black;
            this.BTN_CALIBRATION.Size = new System.Drawing.Size(102, 91);
            this.BTN_CALIBRATION.TabIndex = 562;
            this.BTN_CALIBRATION.Text = "Calibration";
            this.BTN_CALIBRATION.UseVisualStyleBackColor = false;
            this.BTN_CALIBRATION.Click += new System.EventHandler(this.BTN_CALIBRATION_Click);
            // 
            // BTN_IO
            // 
            this.BTN_IO.BackColor = System.Drawing.Color.LightGray;
            this.BTN_IO.BorderColor = System.Drawing.Color.Gray;
            this.BTN_IO.BorderSize = ((uint)(1u));
            this.BTN_IO.BottomLineColor = System.Drawing.Color.DarkSlateGray;
            this.BTN_IO.BottomLineSize = ((uint)(0u));
            this.BTN_IO.DisabledBackColor = System.Drawing.Color.DarkGray;
            this.BTN_IO.DisabledForeColor = System.Drawing.Color.Black;
            this.BTN_IO.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.BTN_IO.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_IO.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_IO.ForeColor = System.Drawing.Color.Black;
            this.BTN_IO.Location = new System.Drawing.Point(14, 354);
            this.BTN_IO.Name = "BTN_IO";
            this.BTN_IO.NormalBackColor = System.Drawing.Color.LightGray;
            this.BTN_IO.NormalForeColor = System.Drawing.Color.Black;
            this.BTN_IO.Size = new System.Drawing.Size(102, 91);
            this.BTN_IO.TabIndex = 561;
            this.BTN_IO.Text = "PLC I/O";
            this.BTN_IO.UseVisualStyleBackColor = false;
            this.BTN_IO.Click += new System.EventHandler(this.BTN_IO_Click);
            // 
            // BTN_CONFIG
            // 
            this.BTN_CONFIG.BackColor = System.Drawing.Color.LightGray;
            this.BTN_CONFIG.BorderColor = System.Drawing.Color.Gray;
            this.BTN_CONFIG.BorderSize = ((uint)(1u));
            this.BTN_CONFIG.BottomLineColor = System.Drawing.Color.DarkSlateGray;
            this.BTN_CONFIG.BottomLineSize = ((uint)(0u));
            this.BTN_CONFIG.DisabledBackColor = System.Drawing.Color.DarkGray;
            this.BTN_CONFIG.DisabledForeColor = System.Drawing.Color.Black;
            this.BTN_CONFIG.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.BTN_CONFIG.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_CONFIG.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_CONFIG.ForeColor = System.Drawing.Color.Black;
            this.BTN_CONFIG.Location = new System.Drawing.Point(14, 256);
            this.BTN_CONFIG.Name = "BTN_CONFIG";
            this.BTN_CONFIG.NormalBackColor = System.Drawing.Color.LightGray;
            this.BTN_CONFIG.NormalForeColor = System.Drawing.Color.Black;
            this.BTN_CONFIG.Size = new System.Drawing.Size(102, 91);
            this.BTN_CONFIG.TabIndex = 560;
            this.BTN_CONFIG.Text = "Config";
            this.BTN_CONFIG.UseVisualStyleBackColor = false;
            this.BTN_CONFIG.Click += new System.EventHandler(this.BTN_CONFIG_Click);
            // 
            // BTN_MAIN
            // 
            this.BTN_MAIN.BackColor = System.Drawing.Color.LightGray;
            this.BTN_MAIN.BorderColor = System.Drawing.Color.Black;
            this.BTN_MAIN.BorderSize = ((uint)(1u));
            this.BTN_MAIN.BottomLineColor = System.Drawing.Color.DarkSlateGray;
            this.BTN_MAIN.BottomLineSize = ((uint)(0u));
            this.BTN_MAIN.DisabledBackColor = System.Drawing.Color.DarkGray;
            this.BTN_MAIN.DisabledForeColor = System.Drawing.Color.Black;
            this.BTN_MAIN.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.BTN_MAIN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_MAIN.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_MAIN.ForeColor = System.Drawing.Color.Black;
            this.BTN_MAIN.Location = new System.Drawing.Point(14, 158);
            this.BTN_MAIN.Name = "BTN_MAIN";
            this.BTN_MAIN.NormalBackColor = System.Drawing.Color.LightGray;
            this.BTN_MAIN.NormalForeColor = System.Drawing.Color.Black;
            this.BTN_MAIN.Size = new System.Drawing.Size(102, 91);
            this.BTN_MAIN.TabIndex = 559;
            this.BTN_MAIN.Text = "Main";
            this.BTN_MAIN.UseVisualStyleBackColor = false;
            this.BTN_MAIN.Click += new System.EventHandler(this.BTN_MAIN_Click);
            // 
            // BTN_HLT
            // 
            this.BTN_HLT.BackColor = System.Drawing.Color.LightGray;
            this.BTN_HLT.BorderColor = System.Drawing.Color.Gray;
            this.BTN_HLT.BorderSize = ((uint)(1u));
            this.BTN_HLT.BottomLineColor = System.Drawing.Color.DarkSlateGray;
            this.BTN_HLT.BottomLineSize = ((uint)(0u));
            this.BTN_HLT.DisabledBackColor = System.Drawing.Color.DarkGray;
            this.BTN_HLT.DisabledForeColor = System.Drawing.Color.Black;
            this.BTN_HLT.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.BTN_HLT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_HLT.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_HLT.ForeColor = System.Drawing.Color.Black;
            this.BTN_HLT.Location = new System.Drawing.Point(14, 547);
            this.BTN_HLT.Name = "BTN_HLT";
            this.BTN_HLT.NormalBackColor = System.Drawing.Color.LightGray;
            this.BTN_HLT.NormalForeColor = System.Drawing.Color.Black;
            this.BTN_HLT.Size = new System.Drawing.Size(102, 91);
            this.BTN_HLT.TabIndex = 567;
            this.BTN_HLT.Text = "HLT";
            this.BTN_HLT.UseVisualStyleBackColor = false;
            this.BTN_HLT.Click += new System.EventHandler(this.BTN_HLT_Click);
            // 
            // BTN_NOTICE_SHOW
            // 
            this.BTN_NOTICE_SHOW.Location = new System.Drawing.Point(1443, 953);
            this.BTN_NOTICE_SHOW.Name = "BTN_NOTICE_SHOW";
            this.BTN_NOTICE_SHOW.Size = new System.Drawing.Size(113, 37);
            this.BTN_NOTICE_SHOW.TabIndex = 566;
            this.BTN_NOTICE_SHOW.Text = "Notice Show";
            this.BTN_NOTICE_SHOW.UseVisualStyleBackColor = true;
            this.BTN_NOTICE_SHOW.Click += new System.EventHandler(this.BTN_NOTICE_SHOW_Click);
            // 
            // BTN_NOTICE_HIDE
            // 
            this.BTN_NOTICE_HIDE.Location = new System.Drawing.Point(1562, 953);
            this.BTN_NOTICE_HIDE.Name = "BTN_NOTICE_HIDE";
            this.BTN_NOTICE_HIDE.Size = new System.Drawing.Size(113, 37);
            this.BTN_NOTICE_HIDE.TabIndex = 566;
            this.BTN_NOTICE_HIDE.Text = "Notice Hide";
            this.BTN_NOTICE_HIDE.UseVisualStyleBackColor = true;
            this.BTN_NOTICE_HIDE.Click += new System.EventHandler(this.BTN_NOTICE_HIDE_Click);
            // 
            // BTN_RESULT
            // 
            this.BTN_RESULT.BackColor = System.Drawing.Color.LightGray;
            this.BTN_RESULT.BorderColor = System.Drawing.Color.Gray;
            this.BTN_RESULT.BorderSize = ((uint)(1u));
            this.BTN_RESULT.BottomLineColor = System.Drawing.Color.DarkSlateGray;
            this.BTN_RESULT.BottomLineSize = ((uint)(0u));
            this.BTN_RESULT.DisabledBackColor = System.Drawing.Color.DarkGray;
            this.BTN_RESULT.DisabledForeColor = System.Drawing.Color.Black;
            this.BTN_RESULT.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.BTN_RESULT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_RESULT.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_RESULT.ForeColor = System.Drawing.Color.Black;
            this.BTN_RESULT.Location = new System.Drawing.Point(14, 644);
            this.BTN_RESULT.Name = "BTN_RESULT";
            this.BTN_RESULT.NormalBackColor = System.Drawing.Color.LightGray;
            this.BTN_RESULT.NormalForeColor = System.Drawing.Color.Black;
            this.BTN_RESULT.Size = new System.Drawing.Size(102, 92);
            this.BTN_RESULT.TabIndex = 568;
            this.BTN_RESULT.Text = "결과조회";
            this.BTN_RESULT.UseVisualStyleBackColor = false;
            this.BTN_RESULT.Click += new System.EventHandler(this.BTN_RESULT_Click);
            // 
            // BTN_NOTICE_TOGGLE
            // 
            this.BTN_NOTICE_TOGGLE.BackColor = System.Drawing.Color.Gray;
            this.BTN_NOTICE_TOGGLE.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTN_NOTICE_TOGGLE.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.BTN_NOTICE_TOGGLE.ForeColor = System.Drawing.Color.White;
            this.BTN_NOTICE_TOGGLE.Location = new System.Drawing.Point(1764, 946);
            this.BTN_NOTICE_TOGGLE.Name = "BTN_NOTICE_TOGGLE";
            this.BTN_NOTICE_TOGGLE.Size = new System.Drawing.Size(108, 30);
            this.BTN_NOTICE_TOGGLE.TabIndex = 570;
            this.BTN_NOTICE_TOGGLE.Text = "Notice M2";
            this.BTN_NOTICE_TOGGLE.UseVisualStyleBackColor = false;
            this.BTN_NOTICE_TOGGLE.Click += new System.EventHandler(this.BTN_NOTICE_TOGGLE_Click);
            // 
            // Frm_MainFrame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1894, 1029);
            this.Controls.Add(this.BTN_RESULT);
            this.Controls.Add(this.BTN_NOTICE_HIDE);
            this.Controls.Add(this.BTN_NOTICE_SHOW);
            this.Controls.Add(this.BTN_NOTICE_TOGGLE);
            this.Controls.Add(this.BTN_ECU);
            this.Controls.Add(this.BTN_CAM_ALIGN);
            this.Controls.Add(this.BTN_CAM_MEASURE);
            this.Controls.Add(this.BTN_PLC);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BTN_HLT);
            this.Controls.Add(this.BTN_CALIBRATION);
            this.Controls.Add(this.BTN_IO);
            this.Controls.Add(this.BTN_CONFIG);
            this.Controls.Add(this.BTN_MAIN);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.stcLable);
            this.Controls.Add(this.picBK);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Frm_MainFrame";
            this.Text = "HLT 헤드램프 26.1116.01";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Frm_MainFrame_FormClosing);
            this.Load += new System.EventHandler(this.Frm_MainFrame_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBK)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox picBK;
        private System.Windows.Forms.Label stcLable;
        private System.Windows.Forms.PictureBox pictureBox1;
        private CButton BTN_MAIN;
        private CButton BTN_CONFIG;
        private CButton BTN_IO;
        private CButton BTN_CALIBRATION;
        private CButton BTN_HLT;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label1;
        private RoundLabel BTN_PLC;
        private RoundLabel BTN_ECU;
        private RoundLabel BTN_CAM_ALIGN;
        private RoundLabel BTN_CAM_MEASURE;

        private System.Windows.Forms.Button BTN_NOTICE_SHOW;
        private System.Windows.Forms.Button BTN_NOTICE_HIDE;
        private System.Windows.Forms.Button BTN_NOTICE_TOGGLE;
        private CButton BTN_RESULT;
    }
}
