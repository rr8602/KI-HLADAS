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
            this.picMainView = new System.Windows.Forms.PictureBox();

            this.lblPhaseIndicator = new System.Windows.Forms.Label();

            this.panelControls = new System.Windows.Forms.Panel();
            this.panelResultControls = new System.Windows.Forms.Panel();
            this.btnMainFromResult = new System.Windows.Forms.Button();

            this.panelAlignControls = new System.Windows.Forms.Panel();
            this.lblAlignCameraLabel = new System.Windows.Forms.Label();
            this.cboAlignCamera = new System.Windows.Forms.ComboBox();
            this.btnAlignConnect = new System.Windows.Forms.Button();
            this.lblAlignCameraStatus = new System.Windows.Forms.Label();
            this.btnStartAlign = new System.Windows.Forms.Button();
            this.btnStopAlign = new System.Windows.Forms.Button();
            this.lblAlignStatusLabel = new System.Windows.Forms.Label();
            this.lblAlignStatus = new System.Windows.Forms.Label();
            this.btnAlignNext = new System.Windows.Forms.Button();

            this.panelMeasureControls = new System.Windows.Forms.Panel();
            this.lblMeasureCameraLabel = new System.Windows.Forms.Label();
            this.cboMeasureCamera = new System.Windows.Forms.ComboBox();
            this.btnMeasureConnect = new System.Windows.Forms.Button();
            this.lblMeasureCameraStatus = new System.Windows.Forms.Label();
            this.btnStartMeasure = new System.Windows.Forms.Button();
            this.btnStopMeasure = new System.Windows.Forms.Button();
            this.lblBeamTypeLabel = new System.Windows.Forms.Label();
            this.btnHighBeam = new System.Windows.Forms.Button();
            this.btnLowBeam = new System.Windows.Forms.Button();
            this.lblSideLabel = new System.Windows.Forms.Label();
            this.btnLeftLamp = new System.Windows.Forms.Button();
            this.btnRightLamp = new System.Windows.Forms.Button();
            this.lblAlgorithmLabel = new System.Windows.Forms.Label();
            this.cboAlgorithm = new System.Windows.Forms.ComboBox();
            this.lblModelLabel = new System.Windows.Forms.Label();
            this.cboModel = new System.Windows.Forms.ComboBox();
            this.btnBackToAlign = new System.Windows.Forms.Button();
            this.btnCalibration = new System.Windows.Forms.Button();

            this.lblParamTitle = new System.Windows.Forms.Label();
            this.lblGainLabel = new System.Windows.Forms.Label();
            this.trkGain = new System.Windows.Forms.TrackBar();
            this.txtGainValue = new System.Windows.Forms.TextBox();
            this.lblBlackLevelLabel = new System.Windows.Forms.Label();
            this.trkBlackLevel = new System.Windows.Forms.TrackBar();
            this.txtBlackLevelValue = new System.Windows.Forms.TextBox();

            this.panelStatus = new System.Windows.Forms.Panel();
            this.lblBeamType = new System.Windows.Forms.Label();
            this.lblModelName = new System.Windows.Forms.Label();
            this.lblSide = new System.Windows.Forms.Label();
            this.lblAngle = new System.Windows.Forms.Label();
            this.lblCandela = new System.Windows.Forms.Label();
            this.lblJudgment = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.picMainView)).BeginInit();
            this.panelControls.SuspendLayout();
            this.panelAlignControls.SuspendLayout();
            this.panelMeasureControls.SuspendLayout();
            this.panelStatus.SuspendLayout();
            this.SuspendLayout();

            this.picMainView.BackColor = System.Drawing.Color.Black;
            this.picMainView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.picMainView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picMainView.Name = "picMainView";
            this.picMainView.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Normal;
            this.picMainView.TabIndex = 0;
            this.picMainView.TabStop = false;

            this.lblPhaseIndicator.AutoSize = false;
            this.lblPhaseIndicator.BackColor = System.Drawing.Color.Transparent;
            this.lblPhaseIndicator.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblPhaseIndicator.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblPhaseIndicator.Location = new System.Drawing.Point(20, 760);
            this.lblPhaseIndicator.Name = "lblPhaseIndicator";
            this.lblPhaseIndicator.Size = new System.Drawing.Size(400, 40);
            this.lblPhaseIndicator.TabIndex = 1;
            this.lblPhaseIndicator.Text = "[ 정대 모드 ]";
            this.lblPhaseIndicator.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.panelControls.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.panelControls.Controls.Add(this.panelAlignControls);
            this.panelControls.Controls.Add(this.panelMeasureControls);
            this.panelControls.Controls.Add(this.panelResultControls);
            this.panelControls.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelControls.Name = "panelControls";
            this.panelControls.Size = new System.Drawing.Size(430, 810);
            this.panelControls.TabIndex = 2;

            this.panelAlignControls.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.panelAlignControls.Controls.Add(this.lblAlignCameraLabel);
            this.panelAlignControls.Controls.Add(this.cboAlignCamera);
            this.panelAlignControls.Controls.Add(this.btnAlignConnect);
            this.panelAlignControls.Controls.Add(this.lblAlignCameraStatus);
            this.panelAlignControls.Controls.Add(this.btnStartAlign);
            this.panelAlignControls.Controls.Add(this.btnStopAlign);
            this.panelAlignControls.Controls.Add(this.lblAlignStatusLabel);
            this.panelAlignControls.Controls.Add(this.lblAlignStatus);
            this.panelAlignControls.Controls.Add(this.btnAlignNext);
            this.panelAlignControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAlignControls.Name = "panelAlignControls";
            this.panelAlignControls.TabIndex = 0;

            this.lblAlignCameraLabel.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblAlignCameraLabel.ForeColor = System.Drawing.Color.White;
            this.lblAlignCameraLabel.Location = new System.Drawing.Point(15, 15);
            this.lblAlignCameraLabel.Name = "lblAlignCameraLabel";
            this.lblAlignCameraLabel.Size = new System.Drawing.Size(100, 20);
            this.lblAlignCameraLabel.TabIndex = 0;
            this.lblAlignCameraLabel.Text = "카메라:";

            this.cboAlignCamera.BackColor = System.Drawing.Color.FromArgb(60, 60, 65);
            this.cboAlignCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAlignCamera.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.cboAlignCamera.ForeColor = System.Drawing.Color.White;
            this.cboAlignCamera.Location = new System.Drawing.Point(15, 37);
            this.cboAlignCamera.Name = "cboAlignCamera";
            this.cboAlignCamera.Size = new System.Drawing.Size(260, 22);
            this.cboAlignCamera.TabIndex = 1;

            this.btnAlignConnect.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnAlignConnect.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnAlignConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlignConnect.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnAlignConnect.ForeColor = System.Drawing.Color.White;
            this.btnAlignConnect.Location = new System.Drawing.Point(285, 34);
            this.btnAlignConnect.Name = "btnAlignConnect";
            this.btnAlignConnect.Size = new System.Drawing.Size(120, 28);
            this.btnAlignConnect.TabIndex = 2;
            this.btnAlignConnect.Text = "연결";
            this.btnAlignConnect.UseVisualStyleBackColor = false;
            this.btnAlignConnect.Click += new System.EventHandler(this.btnAlignConnect_Click);

            this.lblAlignCameraStatus.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblAlignCameraStatus.ForeColor = System.Drawing.Color.Red;
            this.lblAlignCameraStatus.Location = new System.Drawing.Point(15, 65);
            this.lblAlignCameraStatus.Name = "lblAlignCameraStatus";
            this.lblAlignCameraStatus.Size = new System.Drawing.Size(390, 18);
            this.lblAlignCameraStatus.TabIndex = 3;
            this.lblAlignCameraStatus.Text = "연결 안됨";

            this.btnStartAlign.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnStartAlign.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnStartAlign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartAlign.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnStartAlign.ForeColor = System.Drawing.Color.White;
            this.btnStartAlign.Location = new System.Drawing.Point(15, 90);
            this.btnStartAlign.Name = "btnStartAlign";
            this.btnStartAlign.Size = new System.Drawing.Size(190, 50);
            this.btnStartAlign.TabIndex = 4;
            this.btnStartAlign.Text = "START";
            this.btnStartAlign.UseVisualStyleBackColor = false;
            this.btnStartAlign.Enabled = false;
            this.btnStartAlign.Click += new System.EventHandler(this.btnStartAlign_Click);

            this.btnStopAlign.BackColor = System.Drawing.Color.FromArgb(200, 50, 50);
            this.btnStopAlign.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 50, 50);
            this.btnStopAlign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStopAlign.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnStopAlign.ForeColor = System.Drawing.Color.White;
            this.btnStopAlign.Location = new System.Drawing.Point(215, 90);
            this.btnStopAlign.Name = "btnStopAlign";
            this.btnStopAlign.Size = new System.Drawing.Size(190, 50);
            this.btnStopAlign.TabIndex = 5;
            this.btnStopAlign.Text = "STOP";
            this.btnStopAlign.UseVisualStyleBackColor = false;
            this.btnStopAlign.Enabled = false;
            this.btnStopAlign.Click += new System.EventHandler(this.btnStopAlign_Click);

            this.lblAlignStatusLabel.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblAlignStatusLabel.ForeColor = System.Drawing.Color.White;
            this.lblAlignStatusLabel.Location = new System.Drawing.Point(15, 150);
            this.lblAlignStatusLabel.Name = "lblAlignStatusLabel";
            this.lblAlignStatusLabel.Size = new System.Drawing.Size(390, 20);
            this.lblAlignStatusLabel.TabIndex = 6;
            this.lblAlignStatusLabel.Text = "상태:";

            this.lblAlignStatus.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.lblAlignStatus.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.lblAlignStatus.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblAlignStatus.Location = new System.Drawing.Point(15, 175);
            this.lblAlignStatus.Name = "lblAlignStatus";
            this.lblAlignStatus.Size = new System.Drawing.Size(390, 120);
            this.lblAlignStatus.TabIndex = 7;
            this.lblAlignStatus.Text = "카메라를 선택하고 연결하세요";
            this.lblAlignStatus.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblAlignStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.lblHeightLabel = new System.Windows.Forms.Label();
            this.lblHeightLabel.Text = "램프 높이 (mm):";
            this.lblHeightLabel.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lblHeightLabel.ForeColor = System.Drawing.Color.White;
            this.lblHeightLabel.Location = new System.Drawing.Point(15, 305);
            this.lblHeightLabel.Size = new System.Drawing.Size(130, 25);
            this.lblHeightLabel.Name = "lblHeightLabel";

            this.txtHeight = new System.Windows.Forms.TextBox();
            this.txtHeight.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.txtHeight.BackColor = System.Drawing.Color.FromArgb(30, 30, 33);
            this.txtHeight.ForeColor = System.Drawing.Color.Yellow;
            this.txtHeight.Location = new System.Drawing.Point(150, 300);
            this.txtHeight.Size = new System.Drawing.Size(120, 35);
            this.txtHeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtHeight.Text = "0";
            this.txtHeight.Name = "txtHeight";

            this.panelAlignControls.Controls.Add(this.lblHeightLabel);
            this.panelAlignControls.Controls.Add(this.txtHeight);

            this.btnAlignNext.BackColor = System.Drawing.Color.FromArgb(0, 150, 50);
            this.btnAlignNext.FlatAppearance.BorderSize = 0;
            this.btnAlignNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlignNext.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnAlignNext.ForeColor = System.Drawing.Color.White;
            this.btnAlignNext.Location = new System.Drawing.Point(15, 345);
            this.btnAlignNext.Name = "btnAlignNext";
            this.btnAlignNext.Size = new System.Drawing.Size(390, 45);
            this.btnAlignNext.TabIndex = 8;
            this.btnAlignNext.Text = "NEXT ▶";
            this.btnAlignNext.UseVisualStyleBackColor = false;
            this.btnAlignNext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAlignNext.Enabled = true;
            this.btnAlignNext.Click += new System.EventHandler(this.btnAlignNext_Click);

            this.panelMeasureControls.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.panelMeasureControls.Controls.Add(this.lblMeasureCameraLabel);
            this.panelMeasureControls.Controls.Add(this.cboMeasureCamera);
            this.panelMeasureControls.Controls.Add(this.btnMeasureConnect);
            this.panelMeasureControls.Controls.Add(this.lblMeasureCameraStatus);
            this.panelMeasureControls.Controls.Add(this.btnStartMeasure);
            this.panelMeasureControls.Controls.Add(this.btnStopMeasure);
            this.panelMeasureControls.Controls.Add(this.lblBeamTypeLabel);
            this.panelMeasureControls.Controls.Add(this.btnHighBeam);
            this.panelMeasureControls.Controls.Add(this.btnLowBeam);
            this.panelMeasureControls.Controls.Add(this.lblSideLabel);
            this.panelMeasureControls.Controls.Add(this.btnLeftLamp);
            this.panelMeasureControls.Controls.Add(this.btnRightLamp);
            this.panelMeasureControls.Controls.Add(this.lblAlgorithmLabel);
            this.panelMeasureControls.Controls.Add(this.cboAlgorithm);
            this.panelMeasureControls.Controls.Add(this.lblModelLabel);
            this.panelMeasureControls.Controls.Add(this.cboModel);
            this.panelMeasureControls.Controls.Add(this.btnBackToAlign);
            this.panelMeasureControls.Controls.Add(this.btnCalibration);
            this.panelMeasureControls.Controls.Add(this.lblParamTitle);
            this.panelMeasureControls.Controls.Add(this.lblGainLabel);
            this.panelMeasureControls.Controls.Add(this.trkGain);
            this.panelMeasureControls.Controls.Add(this.txtGainValue);
            this.panelMeasureControls.Controls.Add(this.lblBlackLevelLabel);
            this.panelMeasureControls.Controls.Add(this.trkBlackLevel);
            this.panelMeasureControls.Controls.Add(this.txtBlackLevelValue);
            this.panelMeasureControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMeasureControls.AutoScroll = true;
            this.panelMeasureControls.Name = "panelMeasureControls";
            this.panelMeasureControls.TabIndex = 1;
            this.panelMeasureControls.Visible = false;

            this.lblMeasureCameraLabel.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblMeasureCameraLabel.ForeColor = System.Drawing.Color.White;
            this.lblMeasureCameraLabel.Location = new System.Drawing.Point(15, 15);
            this.lblMeasureCameraLabel.Name = "lblMeasureCameraLabel";
            this.lblMeasureCameraLabel.Size = new System.Drawing.Size(100, 20);
            this.lblMeasureCameraLabel.TabIndex = 0;
            this.lblMeasureCameraLabel.Text = "카메라:";

            this.cboMeasureCamera.BackColor = System.Drawing.Color.FromArgb(60, 60, 65);
            this.cboMeasureCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMeasureCamera.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular);
            this.cboMeasureCamera.ForeColor = System.Drawing.Color.White;
            this.cboMeasureCamera.Location = new System.Drawing.Point(15, 37);
            this.cboMeasureCamera.Name = "cboMeasureCamera";
            this.cboMeasureCamera.Size = new System.Drawing.Size(260, 22);
            this.cboMeasureCamera.TabIndex = 1;

            this.btnMeasureConnect.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnMeasureConnect.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnMeasureConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMeasureConnect.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnMeasureConnect.ForeColor = System.Drawing.Color.White;
            this.btnMeasureConnect.Location = new System.Drawing.Point(285, 34);
            this.btnMeasureConnect.Name = "btnMeasureConnect";
            this.btnMeasureConnect.Size = new System.Drawing.Size(120, 28);
            this.btnMeasureConnect.TabIndex = 2;
            this.btnMeasureConnect.Text = "연결";
            this.btnMeasureConnect.UseVisualStyleBackColor = false;
            this.btnMeasureConnect.Click += new System.EventHandler(this.btnMeasureConnect_Click);

            this.lblMeasureCameraStatus.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblMeasureCameraStatus.ForeColor = System.Drawing.Color.Red;
            this.lblMeasureCameraStatus.Location = new System.Drawing.Point(15, 65);
            this.lblMeasureCameraStatus.Name = "lblMeasureCameraStatus";
            this.lblMeasureCameraStatus.Size = new System.Drawing.Size(390, 18);
            this.lblMeasureCameraStatus.TabIndex = 3;
            this.lblMeasureCameraStatus.Text = "연결 안됨";

            this.btnStartMeasure.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnStartMeasure.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnStartMeasure.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartMeasure.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnStartMeasure.ForeColor = System.Drawing.Color.White;
            this.btnStartMeasure.Location = new System.Drawing.Point(15, 82);
            this.btnStartMeasure.Name = "btnStartMeasure";
            this.btnStartMeasure.Size = new System.Drawing.Size(190, 42);
            this.btnStartMeasure.TabIndex = 4;
            this.btnStartMeasure.Text = "START";
            this.btnStartMeasure.UseVisualStyleBackColor = false;
            this.btnStartMeasure.Enabled = false;
            this.btnStartMeasure.Click += new System.EventHandler(this.btnStartMeasure_Click);

            this.btnStopMeasure.BackColor = System.Drawing.Color.FromArgb(200, 50, 50);
            this.btnStopMeasure.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 50, 50);
            this.btnStopMeasure.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStopMeasure.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnStopMeasure.ForeColor = System.Drawing.Color.White;
            this.btnStopMeasure.Location = new System.Drawing.Point(215, 82);
            this.btnStopMeasure.Name = "btnStopMeasure";
            this.btnStopMeasure.Size = new System.Drawing.Size(190, 42);
            this.btnStopMeasure.TabIndex = 5;
            this.btnStopMeasure.Text = "STOP";
            this.btnStopMeasure.UseVisualStyleBackColor = false;
            this.btnStopMeasure.Enabled = false;
            this.btnStopMeasure.Click += new System.EventHandler(this.btnStopMeasure_Click);

            this.lblBeamTypeLabel.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblBeamTypeLabel.ForeColor = System.Drawing.Color.White;
            this.lblBeamTypeLabel.Location = new System.Drawing.Point(15, 130);
            this.lblBeamTypeLabel.Name = "lblBeamTypeLabel";
            this.lblBeamTypeLabel.Size = new System.Drawing.Size(390, 20);
            this.lblBeamTypeLabel.TabIndex = 6;
            this.lblBeamTypeLabel.Text = "Beam Type:";

            this.btnHighBeam.BackColor = System.Drawing.Color.FromArgb(80, 80, 85);
            this.btnHighBeam.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnHighBeam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHighBeam.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnHighBeam.ForeColor = System.Drawing.Color.White;
            this.btnHighBeam.Location = new System.Drawing.Point(15, 148);
            this.btnHighBeam.Name = "btnHighBeam";
            this.btnHighBeam.Size = new System.Drawing.Size(190, 32);
            this.btnHighBeam.TabIndex = 7;
            this.btnHighBeam.Text = "HIGH";
            this.btnHighBeam.UseVisualStyleBackColor = false;
            this.btnHighBeam.Click += new System.EventHandler(this.btnHighBeam_Click);

            this.btnLowBeam.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnLowBeam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnLowBeam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLowBeam.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnLowBeam.ForeColor = System.Drawing.Color.White;
            this.btnLowBeam.Location = new System.Drawing.Point(215, 148);
            this.btnLowBeam.Name = "btnLowBeam";
            this.btnLowBeam.Size = new System.Drawing.Size(190, 32);
            this.btnLowBeam.TabIndex = 8;
            this.btnLowBeam.Text = "LOW";
            this.btnLowBeam.UseVisualStyleBackColor = false;
            this.btnLowBeam.Click += new System.EventHandler(this.btnLowBeam_Click);

            this.lblSideLabel.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblSideLabel.ForeColor = System.Drawing.Color.White;
            this.lblSideLabel.Location = new System.Drawing.Point(15, 186);
            this.lblSideLabel.Name = "lblSideLabel";
            this.lblSideLabel.Size = new System.Drawing.Size(390, 20);
            this.lblSideLabel.TabIndex = 9;
            this.lblSideLabel.Text = "Lamp Side:";

            this.btnLeftLamp.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnLeftLamp.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnLeftLamp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLeftLamp.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnLeftLamp.ForeColor = System.Drawing.Color.White;
            this.btnLeftLamp.Location = new System.Drawing.Point(15, 204);
            this.btnLeftLamp.Name = "btnLeftLamp";
            this.btnLeftLamp.Size = new System.Drawing.Size(190, 32);
            this.btnLeftLamp.TabIndex = 10;
            this.btnLeftLamp.Text = "LEFT";
            this.btnLeftLamp.UseVisualStyleBackColor = false;
            this.btnLeftLamp.Click += new System.EventHandler(this.btnLeftLamp_Click);

            this.btnRightLamp.BackColor = System.Drawing.Color.FromArgb(80, 80, 85);
            this.btnRightLamp.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnRightLamp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRightLamp.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnRightLamp.ForeColor = System.Drawing.Color.White;
            this.btnRightLamp.Location = new System.Drawing.Point(215, 204);
            this.btnRightLamp.Name = "btnRightLamp";
            this.btnRightLamp.Size = new System.Drawing.Size(190, 32);
            this.btnRightLamp.TabIndex = 11;
            this.btnRightLamp.Text = "RIGHT";
            this.btnRightLamp.UseVisualStyleBackColor = false;
            this.btnRightLamp.Click += new System.EventHandler(this.btnRightLamp_Click);

            this.lblAlgorithmLabel.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblAlgorithmLabel.ForeColor = System.Drawing.Color.White;
            this.lblAlgorithmLabel.Location = new System.Drawing.Point(15, 242);
            this.lblAlgorithmLabel.Name = "lblAlgorithmLabel";
            this.lblAlgorithmLabel.Size = new System.Drawing.Size(390, 20);
            this.lblAlgorithmLabel.TabIndex = 8;
            this.lblAlgorithmLabel.Text = "Algorithm:";

            this.cboAlgorithm.BackColor = System.Drawing.Color.FromArgb(60, 60, 65);
            this.cboAlgorithm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAlgorithm.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular);
            this.cboAlgorithm.ForeColor = System.Drawing.Color.White;
            this.cboAlgorithm.Location = new System.Drawing.Point(15, 260);
            this.cboAlgorithm.Name = "cboAlgorithm";
            this.cboAlgorithm.Size = new System.Drawing.Size(390, 24);
            this.cboAlgorithm.TabIndex = 9;
            this.cboAlgorithm.Items.AddRange(new object[] {
                "None (오프셋)",
                "Edge (교점)",
                "Fog (안개등)",
                "Combined (복합)"
            });
            this.cboAlgorithm.SelectedIndex = 0;

            this.lblModelLabel.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblModelLabel.ForeColor = System.Drawing.Color.White;
            this.lblModelLabel.Location = new System.Drawing.Point(15, 288);
            this.lblModelLabel.Name = "lblModelLabel";
            this.lblModelLabel.Size = new System.Drawing.Size(390, 20);
            this.lblModelLabel.TabIndex = 10;
            this.lblModelLabel.Text = "Vehicle Model:";

            this.cboModel.BackColor = System.Drawing.Color.FromArgb(60, 60, 65);
            this.cboModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboModel.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular);
            this.cboModel.ForeColor = System.Drawing.Color.White;
            this.cboModel.Location = new System.Drawing.Point(15, 306);
            this.cboModel.Name = "cboModel";
            this.cboModel.Size = new System.Drawing.Size(390, 24);
            this.cboModel.TabIndex = 11;
            this.cboModel.SelectedIndexChanged += new System.EventHandler(this.cboModel_SelectedIndexChanged);

            this.btnCalibration.BackColor = System.Drawing.Color.FromArgb(100, 60, 150);
            this.btnCalibration.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(130, 80, 180);
            this.btnCalibration.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalibration.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnCalibration.ForeColor = System.Drawing.Color.White;
            this.btnCalibration.Location = new System.Drawing.Point(15, 336);
            this.btnCalibration.Name = "btnCalibration";
            this.btnCalibration.Size = new System.Drawing.Size(390, 34);
            this.btnCalibration.TabIndex = 13;
            this.btnCalibration.Text = "캘리브레이션 (Calibration)";
            this.btnCalibration.UseVisualStyleBackColor = false;
            this.btnCalibration.Click += new System.EventHandler(this.btnCalibration_Click);

            this.lblParamTitle.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblParamTitle.ForeColor = System.Drawing.Color.FromArgb(0, 180, 255);
            this.lblParamTitle.Location = new System.Drawing.Point(15, 376);
            this.lblParamTitle.Name = "lblParamTitle";
            this.lblParamTitle.Size = new System.Drawing.Size(390, 16);
            this.lblParamTitle.Text = "── Camera ──";
            this.lblParamTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;


            this.lblGainLabel.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Bold);
            this.lblGainLabel.ForeColor = System.Drawing.Color.LightGray;
            this.lblGainLabel.Location = new System.Drawing.Point(15, 400);
            this.lblGainLabel.Name = "lblGainLabel";
            this.lblGainLabel.Size = new System.Drawing.Size(65, 18);
            this.lblGainLabel.Text = "게인";
            this.lblGainLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            ((System.ComponentModel.ISupportInitialize)(this.trkGain)).BeginInit();
            this.trkGain.Location = new System.Drawing.Point(80, 394);
            this.trkGain.Name = "trkGain";
            this.trkGain.Size = new System.Drawing.Size(230, 28);
            this.trkGain.Minimum = 0;
            this.trkGain.Maximum = 100;
            this.trkGain.Value = 0;
            this.trkGain.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trkGain.SmallChange = 1;
            this.trkGain.LargeChange = 5;
            this.trkGain.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.trkGain.Scroll += new System.EventHandler(this.trkGain_Scroll);
            ((System.ComponentModel.ISupportInitialize)(this.trkGain)).EndInit();

            this.txtGainValue.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
            this.txtGainValue.ForeColor = System.Drawing.Color.Yellow;
            this.txtGainValue.BackColor = System.Drawing.Color.FromArgb(50, 50, 55);
            this.txtGainValue.Location = new System.Drawing.Point(315, 398);
            this.txtGainValue.Name = "txtGainValue";
            this.txtGainValue.Size = new System.Drawing.Size(85, 22);
            this.txtGainValue.Text = "0";
            this.txtGainValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtGainValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGainValue.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGainValue_KeyDown);

            this.lblBlackLevelLabel.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Bold);
            this.lblBlackLevelLabel.ForeColor = System.Drawing.Color.LightGray;
            this.lblBlackLevelLabel.Location = new System.Drawing.Point(15, 436);
            this.lblBlackLevelLabel.Name = "lblBlackLevelLabel";
            this.lblBlackLevelLabel.Size = new System.Drawing.Size(65, 18);
            this.lblBlackLevelLabel.Text = "흑색레벨";
            this.lblBlackLevelLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            ((System.ComponentModel.ISupportInitialize)(this.trkBlackLevel)).BeginInit();
            this.trkBlackLevel.Location = new System.Drawing.Point(80, 430);
            this.trkBlackLevel.Name = "trkBlackLevel";
            this.trkBlackLevel.Size = new System.Drawing.Size(230, 28);
            this.trkBlackLevel.Minimum = 0;
            this.trkBlackLevel.Maximum = 255;
            this.trkBlackLevel.Value = 0;
            this.trkBlackLevel.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trkBlackLevel.SmallChange = 1;
            this.trkBlackLevel.LargeChange = 10;
            this.trkBlackLevel.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.trkBlackLevel.Scroll += new System.EventHandler(this.trkBlackLevel_Scroll);
            ((System.ComponentModel.ISupportInitialize)(this.trkBlackLevel)).EndInit();

            this.txtBlackLevelValue.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
            this.txtBlackLevelValue.ForeColor = System.Drawing.Color.Yellow;
            this.txtBlackLevelValue.BackColor = System.Drawing.Color.FromArgb(50, 50, 55);
            this.txtBlackLevelValue.Location = new System.Drawing.Point(315, 434);
            this.txtBlackLevelValue.Name = "txtBlackLevelValue";
            this.txtBlackLevelValue.Size = new System.Drawing.Size(85, 22);
            this.txtBlackLevelValue.Text = "0";
            this.txtBlackLevelValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtBlackLevelValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBlackLevelValue.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBlackLevelValue_KeyDown);

            this.btnMeasureNext = new System.Windows.Forms.Button();
            this.btnMeasureNext.Text = "NEXT ▶";
            this.btnMeasureNext.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.btnMeasureNext.ForeColor = System.Drawing.Color.White;
            this.btnMeasureNext.BackColor = System.Drawing.Color.FromArgb(0, 150, 50);
            this.btnMeasureNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMeasureNext.FlatAppearance.BorderSize = 0;
            this.btnMeasureNext.Size = new System.Drawing.Size(390, 36);
            this.btnMeasureNext.Location = new System.Drawing.Point(15, 468);
            this.btnMeasureNext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMeasureNext.Visible = false;
            this.btnMeasureNext.Name = "btnMeasureNext";
            this.btnMeasureNext.Click += new System.EventHandler(this.btnMeasureNext_Click);
            this.panelMeasureControls.Controls.Add(this.btnMeasureNext);

            this.btnBackToAlign.BackColor = System.Drawing.Color.FromArgb(80, 80, 85);
            this.btnBackToAlign.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnBackToAlign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackToAlign.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnBackToAlign.ForeColor = System.Drawing.Color.White;
            this.btnBackToAlign.Location = new System.Drawing.Point(15, 508);
            this.btnBackToAlign.Name = "btnBackToAlign";
            this.btnBackToAlign.Size = new System.Drawing.Size(390, 32);
            this.btnBackToAlign.TabIndex = 12;
            this.btnBackToAlign.Text = "← 정대로 돌아가기";
            this.btnBackToAlign.UseVisualStyleBackColor = false;
            this.btnBackToAlign.Click += new System.EventHandler(this.btnBackToAlign_Click);

            this.panelResultControls.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.panelResultControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelResultControls.Name = "panelResultControls";
            this.panelResultControls.Visible = false;

            this.btnMainFromResult.Text = "MAIN";
            this.btnMainFromResult.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.btnMainFromResult.ForeColor = System.Drawing.Color.White;
            this.btnMainFromResult.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnMainFromResult.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMainFromResult.FlatAppearance.BorderSize = 0;
            this.btnMainFromResult.Location = new System.Drawing.Point(15, 30);
            this.btnMainFromResult.Size = new System.Drawing.Size(400, 55);
            this.btnMainFromResult.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMainFromResult.Name = "btnMainFromResult";
            this.btnMainFromResult.Click += new System.EventHandler(this.btnMainFromResult_Click);
            this.panelResultControls.Controls.Add(this.btnMainFromResult);

            this.panelStatus.BackColor = System.Drawing.Color.FromArgb(30, 30, 33);
            this.panelStatus.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.panelStatus.Controls.Add(this.lblBeamType);
            this.panelStatus.Controls.Add(this.lblModelName);
            this.panelStatus.Controls.Add(this.lblSide);
            this.panelStatus.Controls.Add(this.lblAngle);
            this.panelStatus.Controls.Add(this.lblCandela);
            this.panelStatus.Controls.Add(this.lblJudgment);
            this.panelStatus.Controls.Add(this.lblMessage);
            this.panelStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelStatus.Name = "panelStatus";
            this.panelStatus.Size = new System.Drawing.Size(1750, 70);
            this.panelStatus.TabIndex = 3;
            this.panelStatus.Resize += new System.EventHandler(this.panelStatus_Resize);
            this.panelStatus.Paint += new System.Windows.Forms.PaintEventHandler(this.panelStatus_Paint);

            this.lblBeamType.Font = new System.Drawing.Font("맑은 고딕", 13F, System.Drawing.FontStyle.Bold);
            this.lblBeamType.ForeColor = System.Drawing.Color.Yellow;
            this.lblBeamType.Name = "lblBeamType";
            this.lblBeamType.TabIndex = 0;
            this.lblBeamType.Text = "LOW";
            this.lblBeamType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblModelName.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblModelName.ForeColor = System.Drawing.Color.White;
            this.lblModelName.Name = "lblModelName";
            this.lblModelName.TabIndex = 1;
            this.lblModelName.Text = "-";
            this.lblModelName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblSide.Font = new System.Drawing.Font("맑은 고딕", 13F, System.Drawing.FontStyle.Bold);
            this.lblSide.ForeColor = System.Drawing.Color.Cyan;
            this.lblSide.Name = "lblSide";
            this.lblSide.TabIndex = 2;
            this.lblSide.Text = "LEFT";
            this.lblSide.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblAngle.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblAngle.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblAngle.Name = "lblAngle";
            this.lblAngle.TabIndex = 3;
            this.lblAngle.Text = "H: 0.0'  V: 0.0'";
            this.lblAngle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAngle.Visible = false;

            this.lblCandela.Font = new System.Drawing.Font("맑은 고딕", 13F, System.Drawing.FontStyle.Bold);
            this.lblCandela.ForeColor = System.Drawing.Color.Orange;
            this.lblCandela.Name = "lblCandela";
            this.lblCandela.TabIndex = 4;
            this.lblCandela.Text = "0 cd";
            this.lblCandela.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCandela.Visible = false;

            this.lblJudgment.Font = new System.Drawing.Font("맑은 고딕", 20F, System.Drawing.FontStyle.Bold);
            this.lblJudgment.ForeColor = System.Drawing.Color.White;
            this.lblJudgment.Name = "lblJudgment";
            this.lblJudgment.TabIndex = 5;
            this.lblJudgment.Text = "";
            this.lblJudgment.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblJudgment.Visible = false;

            this.lblMessage.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Regular);
            this.lblMessage.ForeColor = System.Drawing.Color.LightGray;
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.TabIndex = 6;
            this.lblMessage.Text = "Ready";
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblStepInfo = new System.Windows.Forms.Label();
            this.lblStepInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStepInfo.Height = 35;
            this.lblStepInfo.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.lblStepInfo.ForeColor = System.Drawing.Color.Yellow;
            this.lblStepInfo.BackColor = System.Drawing.Color.FromArgb(30, 30, 33);
            this.lblStepInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStepInfo.Visible = false;
            this.lblStepInfo.Name = "lblStepInfo";

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.ClientSize = new System.Drawing.Size(1750, 910);
            this.Controls.Add(this.picMainView);
            this.Controls.Add(this.lblPhaseIndicator);
            this.Controls.Add(this.lblStepInfo);
            this.Controls.Add(this.panelControls);
            this.Controls.Add(this.panelStatus);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Frm_HLTView";
            this.Text = "HLT Inspection View";
            this.Load += new System.EventHandler(this.Frm_HLTView_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Frm_HLTView_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.picMainView)).EndInit();
            this.panelControls.ResumeLayout(false);
            this.panelAlignControls.ResumeLayout(false);
            this.panelMeasureControls.ResumeLayout(false);
            this.panelStatus.ResumeLayout(false);
            this.ResumeLayout(false);
        }


        private System.Windows.Forms.PictureBox picMainView;
        private System.Windows.Forms.Label lblPhaseIndicator;

        private System.Windows.Forms.Panel panelControls;
        private System.Windows.Forms.Panel panelAlignControls;
        private System.Windows.Forms.Panel panelMeasureControls;
        private System.Windows.Forms.Panel panelResultControls;
        private System.Windows.Forms.Button btnMainFromResult;

        private System.Windows.Forms.Label lblAlignCameraLabel;
        private System.Windows.Forms.ComboBox cboAlignCamera;
        private System.Windows.Forms.Button btnAlignConnect;
        private System.Windows.Forms.Label lblAlignCameraStatus;
        private System.Windows.Forms.Button btnStartAlign;
        private System.Windows.Forms.Button btnStopAlign;
        private System.Windows.Forms.Label lblAlignStatusLabel;
        private System.Windows.Forms.Label lblAlignStatus;
        private System.Windows.Forms.Button btnAlignNext;

        private System.Windows.Forms.Label lblMeasureCameraLabel;
        private System.Windows.Forms.ComboBox cboMeasureCamera;
        private System.Windows.Forms.Button btnMeasureConnect;
        private System.Windows.Forms.Label lblMeasureCameraStatus;
        private System.Windows.Forms.Button btnStartMeasure;
        private System.Windows.Forms.Button btnStopMeasure;
        private System.Windows.Forms.Label lblBeamTypeLabel;
        private System.Windows.Forms.Button btnHighBeam;
        private System.Windows.Forms.Button btnLowBeam;
        private System.Windows.Forms.Label lblSideLabel;
        private System.Windows.Forms.Button btnLeftLamp;
        private System.Windows.Forms.Button btnRightLamp;
        private System.Windows.Forms.Label lblAlgorithmLabel;
        private System.Windows.Forms.ComboBox cboAlgorithm;
        private System.Windows.Forms.Label lblModelLabel;
        private System.Windows.Forms.ComboBox cboModel;
        private System.Windows.Forms.Button btnBackToAlign;
        private System.Windows.Forms.Button btnCalibration;

        private System.Windows.Forms.Panel panelStatus;
        private System.Windows.Forms.Label lblBeamType;
        private System.Windows.Forms.Label lblModelName;
        private System.Windows.Forms.Label lblSide;
        private System.Windows.Forms.Label lblAngle;
        private System.Windows.Forms.Label lblCandela;
        private System.Windows.Forms.Label lblJudgment;
        private System.Windows.Forms.Label lblMessage;

        private System.Windows.Forms.Label lblStepInfo;
        private System.Windows.Forms.Label lblHeightLabel;
        private System.Windows.Forms.TextBox txtHeight;
        private System.Windows.Forms.Button btnMeasureNext;

        private System.Windows.Forms.Label lblParamTitle;
        private System.Windows.Forms.Label lblGainLabel;
        private System.Windows.Forms.TextBox txtGainValue;
        private System.Windows.Forms.TrackBar trkGain;
        private System.Windows.Forms.Label lblBlackLevelLabel;
        private System.Windows.Forms.TextBox txtBlackLevelValue;
        private System.Windows.Forms.TrackBar trkBlackLevel;
    }
}
