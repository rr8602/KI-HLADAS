namespace KI_HLADAS
{
    partial class Frm_HLTView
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
            this.picMainView = new KI_HLADAS.HLT.DoubleBufferedPictureBox();
            this.lblPhaseIndicator = new System.Windows.Forms.Label();
            this.panelControls = new System.Windows.Forms.Panel();
            this.panelAlignControls = new System.Windows.Forms.Panel();
            this.lblAlignStatus = new System.Windows.Forms.Label();
            this.panelMeasureControls = new System.Windows.Forms.Panel();
            this.lblMeasureCameraLabel = new System.Windows.Forms.Label();
            this.cboMeasureCamera = new System.Windows.Forms.ComboBox();
            this.btnMeasureConnect = new System.Windows.Forms.Button();
            this.lblMeasureCameraStatus = new System.Windows.Forms.Label();
            this.btnStartMeasure = new System.Windows.Forms.Button();
            this.btnStopMeasure = new System.Windows.Forms.Button();
            this.lblAlgorithmLabel = new System.Windows.Forms.Label();
            this.cboAlgorithm = new System.Windows.Forms.ComboBox();
            this.lblModelLabel = new System.Windows.Forms.Label();
            this.cboModel = new System.Windows.Forms.ComboBox();
            this.btnBackToAlign = new System.Windows.Forms.Button();
            this.btnCalibration = new System.Windows.Forms.Button();
            this.btnMeasureNext = new System.Windows.Forms.Button();
            this.panelResultControls = new System.Windows.Forms.Panel();
            this.btnMainFromResult = new System.Windows.Forms.Button();
            this.panelStatus = new System.Windows.Forms.Panel();
            this.lblBeamType = new System.Windows.Forms.Label();
            this.lblModelName = new System.Windows.Forms.Label();
            this.lblSide = new System.Windows.Forms.Label();
            this.lblAngle = new System.Windows.Forms.Label();
            this.lblCandela = new System.Windows.Forms.Label();
            this.lblJudgment = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            this.lblStepInfo = new System.Windows.Forms.Label();
            this.lblAlignCoord = new System.Windows.Forms.Label();
            this.lblAlignStatusLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picMainView)).BeginInit();
            this.panelControls.SuspendLayout();
            this.panelAlignControls.SuspendLayout();
            this.panelMeasureControls.SuspendLayout();
            this.panelResultControls.SuspendLayout();
            this.panelStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // picMainView
            // 
            this.picMainView.BackColor = System.Drawing.Color.Black;
            this.picMainView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picMainView.Location = new System.Drawing.Point(0, 35);
            this.picMainView.Name = "picMainView";
            this.picMainView.Size = new System.Drawing.Size(1320, 805);
            this.picMainView.TabIndex = 0;
            this.picMainView.TabStop = false;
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
            this.panelControls.Controls.Add(this.panelMeasureControls);
            this.panelControls.Controls.Add(this.panelResultControls);
            this.panelControls.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelControls.Location = new System.Drawing.Point(1320, 0);
            this.panelControls.Name = "panelControls";
            this.panelControls.Size = new System.Drawing.Size(430, 840);
            this.panelControls.TabIndex = 2;
            // 
            // panelAlignControls
            // 
            this.panelAlignControls.Controls.Add(this.lblAlignStatusLabel);
            this.panelAlignControls.Controls.Add(this.lblAlignStatus);
            this.panelAlignControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAlignControls.Location = new System.Drawing.Point(0, 0);
            this.panelAlignControls.Name = "panelAlignControls";
            this.panelAlignControls.Size = new System.Drawing.Size(430, 840);
            this.panelAlignControls.TabIndex = 0;
            // 
            // lblAlignStatus
            // 
            this.lblAlignStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.lblAlignStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAlignStatus.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.lblAlignStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.lblAlignStatus.Location = new System.Drawing.Point(18, 38);
            this.lblAlignStatus.Name = "lblAlignStatus";
            this.lblAlignStatus.Size = new System.Drawing.Size(390, 120);
            this.lblAlignStatus.TabIndex = 7;
            this.lblAlignStatus.Text = "카메라를 선택하고 연결하세요";
            // 
            // panelMeasureControls
            // 
            this.panelMeasureControls.AutoScroll = true;
            this.panelMeasureControls.Controls.Add(this.lblMeasureCameraLabel);
            this.panelMeasureControls.Controls.Add(this.cboMeasureCamera);
            this.panelMeasureControls.Controls.Add(this.btnMeasureConnect);
            this.panelMeasureControls.Controls.Add(this.lblMeasureCameraStatus);
            this.panelMeasureControls.Controls.Add(this.btnStartMeasure);
            this.panelMeasureControls.Controls.Add(this.btnStopMeasure);
            this.panelMeasureControls.Controls.Add(this.lblAlgorithmLabel);
            this.panelMeasureControls.Controls.Add(this.cboAlgorithm);
            this.panelMeasureControls.Controls.Add(this.lblModelLabel);
            this.panelMeasureControls.Controls.Add(this.cboModel);
            this.panelMeasureControls.Controls.Add(this.btnBackToAlign);
            this.panelMeasureControls.Controls.Add(this.btnCalibration);
            this.panelMeasureControls.Controls.Add(this.btnMeasureNext);
            this.panelMeasureControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMeasureControls.Location = new System.Drawing.Point(0, 0);
            this.panelMeasureControls.Name = "panelMeasureControls";
            this.panelMeasureControls.Size = new System.Drawing.Size(430, 840);
            this.panelMeasureControls.TabIndex = 1;
            // 
            // lblMeasureCameraLabel
            // 
            this.lblMeasureCameraLabel.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblMeasureCameraLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.lblMeasureCameraLabel.Location = new System.Drawing.Point(15, 15);
            this.lblMeasureCameraLabel.Name = "lblMeasureCameraLabel";
            this.lblMeasureCameraLabel.Size = new System.Drawing.Size(100, 20);
            this.lblMeasureCameraLabel.TabIndex = 0;
            this.lblMeasureCameraLabel.Text = "카메라:";
            // 
            // cboMeasureCamera
            // 
            this.cboMeasureCamera.BackColor = System.Drawing.SystemColors.Window;
            this.cboMeasureCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMeasureCamera.Font = new System.Drawing.Font("Arial", 9F);
            this.cboMeasureCamera.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.cboMeasureCamera.Location = new System.Drawing.Point(15, 37);
            this.cboMeasureCamera.Name = "cboMeasureCamera";
            this.cboMeasureCamera.Size = new System.Drawing.Size(260, 23);
            this.cboMeasureCamera.TabIndex = 1;
            // 
            // lblMeasureCameraStatus
            // 
            this.lblMeasureCameraStatus.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblMeasureCameraStatus.ForeColor = System.Drawing.Color.Red;
            this.lblMeasureCameraStatus.Location = new System.Drawing.Point(15, 65);
            this.lblMeasureCameraStatus.Name = "lblMeasureCameraStatus";
            this.lblMeasureCameraStatus.Size = new System.Drawing.Size(390, 18);
            this.lblMeasureCameraStatus.TabIndex = 3;
            this.lblMeasureCameraStatus.Text = "연결 안됨";
            // 
            // lblAlgorithmLabel
            // 
            this.lblAlgorithmLabel.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblAlgorithmLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.lblAlgorithmLabel.Location = new System.Drawing.Point(15, 130);
            this.lblAlgorithmLabel.Name = "lblAlgorithmLabel";
            this.lblAlgorithmLabel.Size = new System.Drawing.Size(390, 20);
            this.lblAlgorithmLabel.TabIndex = 8;
            this.lblAlgorithmLabel.Text = "Algorithm:";
            // 
            // cboAlgorithm
            // 
            this.cboAlgorithm.BackColor = System.Drawing.SystemColors.Window;
            this.cboAlgorithm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAlgorithm.Font = new System.Drawing.Font("Arial", 10F);
            this.cboAlgorithm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.cboAlgorithm.Items.AddRange(new object[] {
            "None (오프셋)",
            "Edge (교점)",
            "Fog (안개등)",
            "Combined (복합)"});
            this.cboAlgorithm.Location = new System.Drawing.Point(15, 148);
            this.cboAlgorithm.Name = "cboAlgorithm";
            this.cboAlgorithm.Size = new System.Drawing.Size(390, 24);
            this.cboAlgorithm.TabIndex = 9;
            // 
            // lblModelLabel
            // 
            this.lblModelLabel.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblModelLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.lblModelLabel.Location = new System.Drawing.Point(15, 176);
            this.lblModelLabel.Name = "lblModelLabel";
            this.lblModelLabel.Size = new System.Drawing.Size(390, 20);
            this.lblModelLabel.TabIndex = 10;
            this.lblModelLabel.Text = "Vehicle Model:";
            // 
            // cboModel
            // 
            this.cboModel.BackColor = System.Drawing.SystemColors.Window;
            this.cboModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboModel.Font = new System.Drawing.Font("Arial", 10F);
            this.cboModel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.cboModel.Location = new System.Drawing.Point(15, 194);
            this.cboModel.Name = "cboModel";
            this.cboModel.Size = new System.Drawing.Size(390, 24);
            this.cboModel.TabIndex = 11;
            this.cboModel.SelectedIndexChanged += new System.EventHandler(this.cboModel_SelectedIndexChanged);
            // 
            // btnBackToAlign
            // 
            this.btnBackToAlign.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(85)))));
            this.btnBackToAlign.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnBackToAlign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackToAlign.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnBackToAlign.ForeColor = System.Drawing.Color.White;
            this.btnBackToAlign.Location = new System.Drawing.Point(15, 310);
            this.btnBackToAlign.Name = "btnBackToAlign";
            this.btnBackToAlign.Size = new System.Drawing.Size(390, 32);
            this.btnBackToAlign.TabIndex = 12;
            this.btnBackToAlign.Text = "← 정대로 돌아가기";
            this.btnBackToAlign.UseVisualStyleBackColor = false;
            this.btnBackToAlign.Click += new System.EventHandler(this.btnBackToAlign_Click);
            // 
            // btnCalibration
            // 
            this.btnCalibration.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(60)))), ((int)(((byte)(150)))));
            this.btnCalibration.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(80)))), ((int)(((byte)(180)))));
            this.btnCalibration.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalibration.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnCalibration.ForeColor = System.Drawing.Color.White;
            this.btnCalibration.Location = new System.Drawing.Point(15, 224);
            this.btnCalibration.Name = "btnCalibration";
            this.btnCalibration.Size = new System.Drawing.Size(390, 34);
            this.btnCalibration.TabIndex = 13;
            this.btnCalibration.Text = "캘리브레이션 (Calibration)";
            this.btnCalibration.UseVisualStyleBackColor = false;
            this.btnCalibration.Click += new System.EventHandler(this.btnCalibration_Click);
            // 
            // btnMeasureNext
            // 
            this.btnMeasureNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(50)))));
            this.btnMeasureNext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMeasureNext.FlatAppearance.BorderSize = 0;
            this.btnMeasureNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMeasureNext.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.btnMeasureNext.ForeColor = System.Drawing.Color.White;
            this.btnMeasureNext.Location = new System.Drawing.Point(15, 268);
            this.btnMeasureNext.Name = "btnMeasureNext";
            this.btnMeasureNext.Size = new System.Drawing.Size(390, 36);
            this.btnMeasureNext.TabIndex = 14;
            this.btnMeasureNext.Text = "NEXT ▶";
            this.btnMeasureNext.UseVisualStyleBackColor = false;
            this.btnMeasureNext.Click += new System.EventHandler(this.btnMeasureNext_Click);
            // 
            // panelResultControls
            // 
            this.panelResultControls.Controls.Add(this.btnMainFromResult);
            this.panelResultControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelResultControls.Location = new System.Drawing.Point(0, 0);
            this.panelResultControls.Name = "panelResultControls";
            this.panelResultControls.Size = new System.Drawing.Size(430, 840);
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
            // panelStatus
            // 
            this.panelStatus.Controls.Add(this.lblBeamType);
            this.panelStatus.Controls.Add(this.lblModelName);
            this.panelStatus.Controls.Add(this.lblSide);
            this.panelStatus.Controls.Add(this.lblAngle);
            this.panelStatus.Controls.Add(this.lblCandela);
            this.panelStatus.Controls.Add(this.lblJudgment);
            this.panelStatus.Controls.Add(this.lblMessage);
            this.panelStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelStatus.Location = new System.Drawing.Point(0, 840);
            this.panelStatus.Name = "panelStatus";
            this.panelStatus.Size = new System.Drawing.Size(1750, 70);
            this.panelStatus.TabIndex = 3;
            this.panelStatus.Paint += new System.Windows.Forms.PaintEventHandler(this.panelStatus_Paint);
            this.panelStatus.Resize += new System.EventHandler(this.panelStatus_Resize);
            // 
            // lblBeamType
            // 
            this.lblBeamType.Font = new System.Drawing.Font("맑은 고딕", 13F, System.Drawing.FontStyle.Bold);
            this.lblBeamType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(204)))));
            this.lblBeamType.Location = new System.Drawing.Point(0, 0);
            this.lblBeamType.Name = "lblBeamType";
            this.lblBeamType.Size = new System.Drawing.Size(100, 23);
            this.lblBeamType.TabIndex = 0;
            this.lblBeamType.Text = "LOW";
            this.lblBeamType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblModelName
            // 
            this.lblModelName.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblModelName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.lblModelName.Location = new System.Drawing.Point(0, 0);
            this.lblModelName.Name = "lblModelName";
            this.lblModelName.Size = new System.Drawing.Size(100, 23);
            this.lblModelName.TabIndex = 1;
            this.lblModelName.Text = "-";
            this.lblModelName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSide
            // 
            this.lblSide.Font = new System.Drawing.Font("맑은 고딕", 13F, System.Drawing.FontStyle.Bold);
            this.lblSide.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.lblSide.Location = new System.Drawing.Point(0, 0);
            this.lblSide.Name = "lblSide";
            this.lblSide.Size = new System.Drawing.Size(100, 23);
            this.lblSide.TabIndex = 2;
            this.lblSide.Text = "LEFT";
            this.lblSide.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAngle
            // 
            this.lblAngle.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblAngle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.lblAngle.Location = new System.Drawing.Point(0, 0);
            this.lblAngle.Name = "lblAngle";
            this.lblAngle.Size = new System.Drawing.Size(100, 23);
            this.lblAngle.TabIndex = 3;
            this.lblAngle.Text = "H: 0.0\'  V: 0.0\'";
            this.lblAngle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAngle.Visible = false;
            // 
            // lblCandela
            // 
            this.lblCandela.Font = new System.Drawing.Font("맑은 고딕", 13F, System.Drawing.FontStyle.Bold);
            this.lblCandela.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(90)))), ((int)(((byte)(0)))));
            this.lblCandela.Location = new System.Drawing.Point(0, 0);
            this.lblCandela.Name = "lblCandela";
            this.lblCandela.Size = new System.Drawing.Size(100, 23);
            this.lblCandela.TabIndex = 4;
            this.lblCandela.Text = "0 cd";
            this.lblCandela.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCandela.Visible = false;
            // 
            // lblJudgment
            // 
            this.lblJudgment.Font = new System.Drawing.Font("맑은 고딕", 20F, System.Drawing.FontStyle.Bold);
            this.lblJudgment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.lblJudgment.Location = new System.Drawing.Point(0, 0);
            this.lblJudgment.Name = "lblJudgment";
            this.lblJudgment.Size = new System.Drawing.Size(100, 23);
            this.lblJudgment.TabIndex = 5;
            this.lblJudgment.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblJudgment.Visible = false;
            // 
            // lblMessage
            // 
            this.lblMessage.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lblMessage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.lblMessage.Location = new System.Drawing.Point(0, 0);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(100, 23);
            this.lblMessage.TabIndex = 6;
            this.lblMessage.Text = "Ready";
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStepInfo
            // 
            this.lblStepInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(33)))));
            this.lblStepInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStepInfo.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblStepInfo.ForeColor = System.Drawing.Color.Yellow;
            this.lblStepInfo.Location = new System.Drawing.Point(0, 0);
            this.lblStepInfo.Name = "lblStepInfo";
            this.lblStepInfo.Size = new System.Drawing.Size(1320, 35);
            this.lblStepInfo.TabIndex = 2;
            this.lblStepInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStepInfo.Visible = false;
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
            // lblAlignStatusLabel
            // 
            this.lblAlignStatusLabel.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblAlignStatusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.lblAlignStatusLabel.Location = new System.Drawing.Point(18, 13);
            this.lblAlignStatusLabel.Name = "lblAlignStatusLabel";
            this.lblAlignStatusLabel.Size = new System.Drawing.Size(390, 20);
            this.lblAlignStatusLabel.TabIndex = 6;
            this.lblAlignStatusLabel.Text = "상태:";
            // 
            // Frm_HLTView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1750, 910);
            this.Controls.Add(this.picMainView);
            this.Controls.Add(this.lblPhaseIndicator);
            this.Controls.Add(this.lblStepInfo);
            this.Controls.Add(this.panelControls);
            this.Controls.Add(this.lblAlignCoord);
            this.Controls.Add(this.panelStatus);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Frm_HLTView";
            this.Text = "HLT Inspection View";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Frm_HLTView_FormClosing);
            this.Load += new System.EventHandler(this.Frm_HLTView_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picMainView)).EndInit();
            this.panelControls.ResumeLayout(false);
            this.panelAlignControls.ResumeLayout(false);
            this.panelMeasureControls.ResumeLayout(false);
            this.panelResultControls.ResumeLayout(false);
            this.panelStatus.ResumeLayout(false);
            this.ResumeLayout(false);

        }


        private KI_HLADAS.HLT.DoubleBufferedPictureBox picMainView;
        private System.Windows.Forms.Label lblPhaseIndicator;

        private System.Windows.Forms.Panel panelControls;
        private System.Windows.Forms.Panel panelAlignControls;
        private System.Windows.Forms.Panel panelMeasureControls;
        private System.Windows.Forms.Panel panelResultControls;
        private System.Windows.Forms.Button btnMainFromResult;
        private System.Windows.Forms.Label lblAlignStatus;


        private System.Windows.Forms.Label lblMeasureCameraLabel;
        private System.Windows.Forms.ComboBox cboMeasureCamera;
        private System.Windows.Forms.Button btnMeasureConnect;
        private System.Windows.Forms.Label lblMeasureCameraStatus;
        private System.Windows.Forms.Button btnStartMeasure;
        private System.Windows.Forms.Button btnStopMeasure;
        private System.Windows.Forms.Label lblAlgorithmLabel;
        private System.Windows.Forms.ComboBox cboAlgorithm;
        private System.Windows.Forms.Label lblModelLabel;
        private System.Windows.Forms.ComboBox cboModel;
        private System.Windows.Forms.Button btnBackToAlign;
        private System.Windows.Forms.Button btnCalibration;
        private System.Windows.Forms.Button btnMeasureNext;

        private System.Windows.Forms.Panel panelStatus;
        private System.Windows.Forms.Label lblBeamType;
        private System.Windows.Forms.Label lblModelName;
        private System.Windows.Forms.Label lblSide;
        private System.Windows.Forms.Label lblAngle;
        private System.Windows.Forms.Label lblCandela;
        private System.Windows.Forms.Label lblJudgment;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label lblStepInfo;
        private System.Windows.Forms.Label lblAlignCoord;
        private System.Windows.Forms.Label lblAlignStatusLabel;
    }
}