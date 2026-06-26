namespace KI_HLADAS.Sample.Forms
{
    partial class Frm_Config
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabModel = new System.Windows.Forms.TabPage();
            this.lstModels = new System.Windows.Forms.ListBox();
            this.grpModelParam = new System.Windows.Forms.GroupBox();
            this.lblModelName = new System.Windows.Forms.Label();
            this.txtModelName = new System.Windows.Forms.TextBox();
            this.lblMeasureType = new System.Windows.Forms.Label();
            this.cboMeasureType = new System.Windows.Forms.ComboBox();
            this.lblSidePriority = new System.Windows.Forms.Label();
            this.cboSidePriority = new System.Windows.Forms.ComboBox();
            this.lblBeamPriority = new System.Windows.Forms.Label();
            this.cboBeamPriority = new System.Windows.Forms.ComboBox();
            this.lblExposure = new System.Windows.Forms.Label();
            this.txtExposure = new System.Windows.Forms.TextBox();
            this.lblHandle = new System.Windows.Forms.Label();
            this.cboHandle = new System.Windows.Forms.ComboBox();
            this.lblCutoffAlg = new System.Windows.Forms.Label();
            this.cboCutoffAlg = new System.Windows.Forms.ComboBox();
            this.btnModelAdd = new System.Windows.Forms.Button();
            this.btnModelSave = new System.Windows.Forms.Button();
            this.btnModelDelete = new System.Windows.Forms.Button();
            this.tabCalibration = new System.Windows.Forms.TabPage();
            this.grpAngle = new System.Windows.Forms.GroupBox();
            this.lblCalBeam = new System.Windows.Forms.Label();
            this.cboCalBeam = new System.Windows.Forms.ComboBox();
            this.btnZero = new System.Windows.Forms.Button();
            this.btnLeft = new System.Windows.Forms.Button();
            this.btnRight = new System.Windows.Forms.Button();
            this.btnUp = new System.Windows.Forms.Button();
            this.btnDown = new System.Windows.Forms.Button();
            this.grpCD = new System.Windows.Forms.GroupBox();
            this.btnCD0 = new System.Windows.Forms.Button();
            this.btnCD1 = new System.Windows.Forms.Button();
            this.btnCD2 = new System.Windows.Forms.Button();
            this.btnCD3 = new System.Windows.Forms.Button();
            this.btnCD4 = new System.Windows.Forms.Button();
            this.btnCD5 = new System.Windows.Forms.Button();
            this.btnCD6 = new System.Windows.Forms.Button();
            this.btnCD7 = new System.Windows.Forms.Button();
            this.btnCD8 = new System.Windows.Forms.Button();
            this.btnCD9 = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabModel.SuspendLayout();
            this.grpModelParam.SuspendLayout();
            this.tabCalibration.SuspendLayout();
            this.grpAngle.SuspendLayout();
            this.grpCD.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(45)))));
            this.panelTop.Controls.Add(this.lblPageTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1720, 50);
            this.panelTop.TabIndex = 1;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("맑은 고딕", 16F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.White;
            this.lblPageTitle.Location = new System.Drawing.Point(15, 10);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(57, 30);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "설정";
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabModel);
            this.tabControl.Controls.Add(this.tabCalibration);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("맑은 고딕", 11F);
            this.tabControl.Location = new System.Drawing.Point(0, 50);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1720, 991);
            this.tabControl.TabIndex = 0;
            // 
            // tabModel
            // 
            this.tabModel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.tabModel.Controls.Add(this.lstModels);
            this.tabModel.Controls.Add(this.grpModelParam);
            this.tabModel.Controls.Add(this.btnModelAdd);
            this.tabModel.Controls.Add(this.btnModelSave);
            this.tabModel.Controls.Add(this.btnModelDelete);
            this.tabModel.Location = new System.Drawing.Point(4, 29);
            this.tabModel.Name = "tabModel";
            this.tabModel.Size = new System.Drawing.Size(1712, 958);
            this.tabModel.TabIndex = 0;
            this.tabModel.Text = "모델";
            // 
            // lstModels
            // 
            this.lstModels.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(35)))));
            this.lstModels.Font = new System.Drawing.Font("맑은 고딕", 11F);
            this.lstModels.ForeColor = System.Drawing.Color.White;
            this.lstModels.ItemHeight = 20;
            this.lstModels.Location = new System.Drawing.Point(15, 15);
            this.lstModels.Name = "lstModels";
            this.lstModels.Size = new System.Drawing.Size(200, 484);
            this.lstModels.TabIndex = 0;
            this.lstModels.SelectedIndexChanged += new System.EventHandler(this.lstModels_SelectedIndexChanged);
            // 
            // grpModelParam
            // 
            this.grpModelParam.Controls.Add(this.lblModelName);
            this.grpModelParam.Controls.Add(this.txtModelName);
            this.grpModelParam.Controls.Add(this.lblMeasureType);
            this.grpModelParam.Controls.Add(this.cboMeasureType);
            this.grpModelParam.Controls.Add(this.lblSidePriority);
            this.grpModelParam.Controls.Add(this.cboSidePriority);
            this.grpModelParam.Controls.Add(this.lblBeamPriority);
            this.grpModelParam.Controls.Add(this.cboBeamPriority);
            this.grpModelParam.Controls.Add(this.lblExposure);
            this.grpModelParam.Controls.Add(this.txtExposure);
            this.grpModelParam.Controls.Add(this.lblHandle);
            this.grpModelParam.Controls.Add(this.cboHandle);
            this.grpModelParam.Controls.Add(this.lblCutoffAlg);
            this.grpModelParam.Controls.Add(this.cboCutoffAlg);
            this.grpModelParam.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.grpModelParam.ForeColor = System.Drawing.Color.White;
            this.grpModelParam.Location = new System.Drawing.Point(230, 15);
            this.grpModelParam.Name = "grpModelParam";
            this.grpModelParam.Size = new System.Drawing.Size(600, 400);
            this.grpModelParam.TabIndex = 1;
            this.grpModelParam.TabStop = false;
            this.grpModelParam.Text = "모델 파라미터";
            // 
            // lblModelName
            // 
            this.lblModelName.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lblModelName.Location = new System.Drawing.Point(20, 35);
            this.lblModelName.Name = "lblModelName";
            this.lblModelName.Size = new System.Drawing.Size(100, 26);
            this.lblModelName.TabIndex = 0;
            this.lblModelName.Text = "모델명";
            // 
            // txtModelName
            // 
            this.txtModelName.Font = new System.Drawing.Font("맑은 고딕", 11F);
            this.txtModelName.Location = new System.Drawing.Point(140, 33);
            this.txtModelName.Name = "txtModelName";
            this.txtModelName.Size = new System.Drawing.Size(300, 27);
            this.txtModelName.TabIndex = 1;
            // 
            // lblMeasureType
            // 
            this.lblMeasureType.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lblMeasureType.Location = new System.Drawing.Point(20, 77);
            this.lblMeasureType.Name = "lblMeasureType";
            this.lblMeasureType.Size = new System.Drawing.Size(100, 26);
            this.lblMeasureType.TabIndex = 2;
            this.lblMeasureType.Text = "측정 유형";
            // 
            // cboMeasureType
            // 
            this.cboMeasureType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMeasureType.Items.AddRange(new object[] {
            "상향등만",
            "하향등만",
            "상/하향등"});
            this.cboMeasureType.Location = new System.Drawing.Point(140, 75);
            this.cboMeasureType.Name = "cboMeasureType";
            this.cboMeasureType.Size = new System.Drawing.Size(200, 25);
            this.cboMeasureType.TabIndex = 3;
            // 
            // lblSidePriority
            // 
            this.lblSidePriority.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lblSidePriority.Location = new System.Drawing.Point(20, 119);
            this.lblSidePriority.Name = "lblSidePriority";
            this.lblSidePriority.Size = new System.Drawing.Size(100, 26);
            this.lblSidePriority.TabIndex = 4;
            this.lblSidePriority.Text = "측정 방향";
            // 
            // cboSidePriority
            // 
            this.cboSidePriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSidePriority.Items.AddRange(new object[] {
            "좌->우",
            "우->좌"});
            this.cboSidePriority.Location = new System.Drawing.Point(140, 117);
            this.cboSidePriority.Name = "cboSidePriority";
            this.cboSidePriority.Size = new System.Drawing.Size(200, 25);
            this.cboSidePriority.TabIndex = 5;
            // 
            // lblBeamPriority
            // 
            this.lblBeamPriority.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lblBeamPriority.Location = new System.Drawing.Point(20, 161);
            this.lblBeamPriority.Name = "lblBeamPriority";
            this.lblBeamPriority.Size = new System.Drawing.Size(100, 26);
            this.lblBeamPriority.TabIndex = 6;
            this.lblBeamPriority.Text = "빔 순서";
            // 
            // cboBeamPriority
            // 
            this.cboBeamPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBeamPriority.Items.AddRange(new object[] {
            "상향등 우선",
            "하향등 우선"});
            this.cboBeamPriority.Location = new System.Drawing.Point(140, 159);
            this.cboBeamPriority.Name = "cboBeamPriority";
            this.cboBeamPriority.Size = new System.Drawing.Size(200, 25);
            this.cboBeamPriority.TabIndex = 7;
            // 
            // lblExposure
            // 
            this.lblExposure.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lblExposure.Location = new System.Drawing.Point(20, 203);
            this.lblExposure.Name = "lblExposure";
            this.lblExposure.Size = new System.Drawing.Size(100, 26);
            this.lblExposure.TabIndex = 8;
            this.lblExposure.Text = "노출 시간";
            // 
            // txtExposure
            // 
            this.txtExposure.Font = new System.Drawing.Font("맑은 고딕", 11F);
            this.txtExposure.Location = new System.Drawing.Point(140, 201);
            this.txtExposure.Name = "txtExposure";
            this.txtExposure.Size = new System.Drawing.Size(140, 27);
            this.txtExposure.TabIndex = 9;
            this.txtExposure.Text = "10.0";
            // 
            // lblHandle
            // 
            this.lblHandle.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lblHandle.Location = new System.Drawing.Point(20, 245);
            this.lblHandle.Name = "lblHandle";
            this.lblHandle.Size = new System.Drawing.Size(100, 26);
            this.lblHandle.TabIndex = 10;
            this.lblHandle.Text = "핸들 위치";
            // 
            // cboHandle
            // 
            this.cboHandle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHandle.Items.AddRange(new object[] {
            "좌",
            "우"});
            this.cboHandle.Location = new System.Drawing.Point(140, 243);
            this.cboHandle.Name = "cboHandle";
            this.cboHandle.Size = new System.Drawing.Size(140, 25);
            this.cboHandle.TabIndex = 11;
            // 
            // lblCutoffAlg
            // 
            this.lblCutoffAlg.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lblCutoffAlg.Location = new System.Drawing.Point(20, 287);
            this.lblCutoffAlg.Name = "lblCutoffAlg";
            this.lblCutoffAlg.Size = new System.Drawing.Size(100, 26);
            this.lblCutoffAlg.TabIndex = 12;
            this.lblCutoffAlg.Text = "컷오프";
            // 
            // cboCutoffAlg
            // 
            this.cboCutoffAlg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCutoffAlg.Items.AddRange(new object[] {
            "None",
            "Edge",
            "Fog",
            "Combined"});
            this.cboCutoffAlg.Location = new System.Drawing.Point(140, 285);
            this.cboCutoffAlg.Name = "cboCutoffAlg";
            this.cboCutoffAlg.Size = new System.Drawing.Size(200, 25);
            this.cboCutoffAlg.TabIndex = 13;
            // 
            // btnModelAdd
            // 
            this.btnModelAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btnModelAdd.FlatAppearance.BorderSize = 0;
            this.btnModelAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModelAdd.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.btnModelAdd.ForeColor = System.Drawing.Color.White;
            this.btnModelAdd.Location = new System.Drawing.Point(230, 430);
            this.btnModelAdd.Name = "btnModelAdd";
            this.btnModelAdd.Size = new System.Drawing.Size(130, 40);
            this.btnModelAdd.TabIndex = 2;
            this.btnModelAdd.Text = "추가";
            this.btnModelAdd.UseVisualStyleBackColor = false;
            this.btnModelAdd.Click += new System.EventHandler(this.btnModelAdd_Click);
            // 
            // btnModelSave
            // 
            this.btnModelSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(100)))), ((int)(((byte)(180)))));
            this.btnModelSave.FlatAppearance.BorderSize = 0;
            this.btnModelSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModelSave.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.btnModelSave.ForeColor = System.Drawing.Color.White;
            this.btnModelSave.Location = new System.Drawing.Point(370, 430);
            this.btnModelSave.Name = "btnModelSave";
            this.btnModelSave.Size = new System.Drawing.Size(130, 40);
            this.btnModelSave.TabIndex = 3;
            this.btnModelSave.Text = "저장";
            this.btnModelSave.UseVisualStyleBackColor = false;
            this.btnModelSave.Click += new System.EventHandler(this.btnModelSave_Click);
            // 
            // btnModelDelete
            // 
            this.btnModelDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnModelDelete.FlatAppearance.BorderSize = 0;
            this.btnModelDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModelDelete.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.btnModelDelete.ForeColor = System.Drawing.Color.White;
            this.btnModelDelete.Location = new System.Drawing.Point(510, 430);
            this.btnModelDelete.Name = "btnModelDelete";
            this.btnModelDelete.Size = new System.Drawing.Size(130, 40);
            this.btnModelDelete.TabIndex = 4;
            this.btnModelDelete.Text = "삭제";
            this.btnModelDelete.UseVisualStyleBackColor = false;
            this.btnModelDelete.Click += new System.EventHandler(this.btnModelDelete_Click);
            // 
            // tabCalibration
            // 
            this.tabCalibration.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.tabCalibration.Controls.Add(this.grpAngle);
            this.tabCalibration.Controls.Add(this.grpCD);
            this.tabCalibration.Location = new System.Drawing.Point(4, 29);
            this.tabCalibration.Name = "tabCalibration";
            this.tabCalibration.Size = new System.Drawing.Size(1712, 958);
            this.tabCalibration.TabIndex = 1;
            this.tabCalibration.Text = "캘리브레이션";
            // 
            // grpAngle
            // 
            this.grpAngle.Controls.Add(this.lblCalBeam);
            this.grpAngle.Controls.Add(this.cboCalBeam);
            this.grpAngle.Controls.Add(this.btnZero);
            this.grpAngle.Controls.Add(this.btnLeft);
            this.grpAngle.Controls.Add(this.btnRight);
            this.grpAngle.Controls.Add(this.btnUp);
            this.grpAngle.Controls.Add(this.btnDown);
            this.grpAngle.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.grpAngle.ForeColor = System.Drawing.Color.White;
            this.grpAngle.Location = new System.Drawing.Point(15, 15);
            this.grpAngle.Name = "grpAngle";
            this.grpAngle.Size = new System.Drawing.Size(500, 277);
            this.grpAngle.TabIndex = 0;
            this.grpAngle.TabStop = false;
            this.grpAngle.Text = "각도 캘리브레이션";
            // 
            // lblCalBeam
            // 
            this.lblCalBeam.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lblCalBeam.Location = new System.Drawing.Point(20, 35);
            this.lblCalBeam.Name = "lblCalBeam";
            this.lblCalBeam.Size = new System.Drawing.Size(70, 24);
            this.lblCalBeam.TabIndex = 0;
            this.lblCalBeam.Text = "빔 타입";
            // 
            // cboCalBeam
            // 
            this.cboCalBeam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCalBeam.Items.AddRange(new object[] {
            "상향등",
            "하향등"});
            this.cboCalBeam.Location = new System.Drawing.Point(95, 33);
            this.cboCalBeam.Name = "cboCalBeam";
            this.cboCalBeam.Size = new System.Drawing.Size(150, 25);
            this.cboCalBeam.TabIndex = 1;
            // 
            // btnZero
            // 
            this.btnZero.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.btnZero.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnZero.ForeColor = System.Drawing.Color.White;
            this.btnZero.Location = new System.Drawing.Point(200, 90);
            this.btnZero.Name = "btnZero";
            this.btnZero.Size = new System.Drawing.Size(100, 50);
            this.btnZero.TabIndex = 2;
            this.btnZero.Text = "ZERO";
            this.btnZero.UseVisualStyleBackColor = false;
            this.btnZero.Click += new System.EventHandler(this.btnCalAngle_Click);
            // 
            // btnLeft
            // 
            this.btnLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.btnLeft.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLeft.ForeColor = System.Drawing.Color.White;
            this.btnLeft.Location = new System.Drawing.Point(85, 90);
            this.btnLeft.Name = "btnLeft";
            this.btnLeft.Size = new System.Drawing.Size(100, 50);
            this.btnLeft.TabIndex = 3;
            this.btnLeft.Tag = "L";
            this.btnLeft.Text = "LEFT";
            this.btnLeft.UseVisualStyleBackColor = false;
            this.btnLeft.Click += new System.EventHandler(this.btnCalAngle_Click);
            // 
            // btnRight
            // 
            this.btnRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.btnRight.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRight.ForeColor = System.Drawing.Color.White;
            this.btnRight.Location = new System.Drawing.Point(315, 90);
            this.btnRight.Name = "btnRight";
            this.btnRight.Size = new System.Drawing.Size(100, 50);
            this.btnRight.TabIndex = 4;
            this.btnRight.Tag = "R";
            this.btnRight.Text = "RIGHT";
            this.btnRight.UseVisualStyleBackColor = false;
            this.btnRight.Click += new System.EventHandler(this.btnCalAngle_Click);
            // 
            // btnUp
            // 
            this.btnUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.btnUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUp.ForeColor = System.Drawing.Color.White;
            this.btnUp.Location = new System.Drawing.Point(200, 150);
            this.btnUp.Name = "btnUp";
            this.btnUp.Size = new System.Drawing.Size(100, 50);
            this.btnUp.TabIndex = 5;
            this.btnUp.Tag = "U";
            this.btnUp.Text = "UP";
            this.btnUp.UseVisualStyleBackColor = false;
            this.btnUp.Click += new System.EventHandler(this.btnCalAngle_Click);
            // 
            // btnDown
            // 
            this.btnDown.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.btnDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDown.ForeColor = System.Drawing.Color.White;
            this.btnDown.Location = new System.Drawing.Point(200, 210);
            this.btnDown.Name = "btnDown";
            this.btnDown.Size = new System.Drawing.Size(100, 50);
            this.btnDown.TabIndex = 6;
            this.btnDown.Tag = "D";
            this.btnDown.Text = "DOWN";
            this.btnDown.UseVisualStyleBackColor = false;
            this.btnDown.Click += new System.EventHandler(this.btnCalAngle_Click);
            // 
            // grpCD
            // 
            this.grpCD.Controls.Add(this.btnCD0);
            this.grpCD.Controls.Add(this.btnCD1);
            this.grpCD.Controls.Add(this.btnCD2);
            this.grpCD.Controls.Add(this.btnCD3);
            this.grpCD.Controls.Add(this.btnCD4);
            this.grpCD.Controls.Add(this.btnCD5);
            this.grpCD.Controls.Add(this.btnCD6);
            this.grpCD.Controls.Add(this.btnCD7);
            this.grpCD.Controls.Add(this.btnCD8);
            this.grpCD.Controls.Add(this.btnCD9);
            this.grpCD.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.grpCD.ForeColor = System.Drawing.Color.White;
            this.grpCD.Location = new System.Drawing.Point(16, 318);
            this.grpCD.Name = "grpCD";
            this.grpCD.Size = new System.Drawing.Size(500, 200);
            this.grpCD.TabIndex = 1;
            this.grpCD.TabStop = false;
            this.grpCD.Text = "광도 캘리브레이션 (CD)";
            // 
            // btnCD0
            // 
            this.btnCD0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.btnCD0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCD0.ForeColor = System.Drawing.Color.White;
            this.btnCD0.Location = new System.Drawing.Point(15, 35);
            this.btnCD0.Name = "btnCD0";
            this.btnCD0.Size = new System.Drawing.Size(85, 45);
            this.btnCD0.TabIndex = 0;
            this.btnCD0.Tag = 0;
            this.btnCD0.Text = "CD0";
            this.btnCD0.UseVisualStyleBackColor = false;
            this.btnCD0.Click += new System.EventHandler(this.btnCalCD_Click);
            // 
            // btnCD1
            // 
            this.btnCD1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.btnCD1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCD1.ForeColor = System.Drawing.Color.White;
            this.btnCD1.Location = new System.Drawing.Point(110, 35);
            this.btnCD1.Name = "btnCD1";
            this.btnCD1.Size = new System.Drawing.Size(85, 45);
            this.btnCD1.TabIndex = 1;
            this.btnCD1.Tag = 1;
            this.btnCD1.Text = "CD1";
            this.btnCD1.UseVisualStyleBackColor = false;
            this.btnCD1.Click += new System.EventHandler(this.btnCalCD_Click);
            // 
            // btnCD2
            // 
            this.btnCD2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.btnCD2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCD2.ForeColor = System.Drawing.Color.White;
            this.btnCD2.Location = new System.Drawing.Point(205, 35);
            this.btnCD2.Name = "btnCD2";
            this.btnCD2.Size = new System.Drawing.Size(85, 45);
            this.btnCD2.TabIndex = 2;
            this.btnCD2.Tag = 2;
            this.btnCD2.Text = "CD2";
            this.btnCD2.UseVisualStyleBackColor = false;
            this.btnCD2.Click += new System.EventHandler(this.btnCalCD_Click);
            // 
            // btnCD3
            // 
            this.btnCD3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.btnCD3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCD3.ForeColor = System.Drawing.Color.White;
            this.btnCD3.Location = new System.Drawing.Point(300, 35);
            this.btnCD3.Name = "btnCD3";
            this.btnCD3.Size = new System.Drawing.Size(85, 45);
            this.btnCD3.TabIndex = 3;
            this.btnCD3.Tag = 3;
            this.btnCD3.Text = "CD3";
            this.btnCD3.UseVisualStyleBackColor = false;
            this.btnCD3.Click += new System.EventHandler(this.btnCalCD_Click);
            // 
            // btnCD4
            // 
            this.btnCD4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.btnCD4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCD4.ForeColor = System.Drawing.Color.White;
            this.btnCD4.Location = new System.Drawing.Point(395, 35);
            this.btnCD4.Name = "btnCD4";
            this.btnCD4.Size = new System.Drawing.Size(85, 45);
            this.btnCD4.TabIndex = 4;
            this.btnCD4.Tag = 4;
            this.btnCD4.Text = "CD4";
            this.btnCD4.UseVisualStyleBackColor = false;
            this.btnCD4.Click += new System.EventHandler(this.btnCalCD_Click);
            // 
            // btnCD5
            // 
            this.btnCD5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.btnCD5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCD5.ForeColor = System.Drawing.Color.White;
            this.btnCD5.Location = new System.Drawing.Point(15, 90);
            this.btnCD5.Name = "btnCD5";
            this.btnCD5.Size = new System.Drawing.Size(85, 45);
            this.btnCD5.TabIndex = 5;
            this.btnCD5.Tag = 5;
            this.btnCD5.Text = "CD5";
            this.btnCD5.UseVisualStyleBackColor = false;
            this.btnCD5.Click += new System.EventHandler(this.btnCalCD_Click);
            // 
            // btnCD6
            // 
            this.btnCD6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.btnCD6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCD6.ForeColor = System.Drawing.Color.White;
            this.btnCD6.Location = new System.Drawing.Point(110, 90);
            this.btnCD6.Name = "btnCD6";
            this.btnCD6.Size = new System.Drawing.Size(85, 45);
            this.btnCD6.TabIndex = 6;
            this.btnCD6.Tag = 6;
            this.btnCD6.Text = "CD6";
            this.btnCD6.UseVisualStyleBackColor = false;
            this.btnCD6.Click += new System.EventHandler(this.btnCalCD_Click);
            // 
            // btnCD7
            // 
            this.btnCD7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.btnCD7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCD7.ForeColor = System.Drawing.Color.White;
            this.btnCD7.Location = new System.Drawing.Point(205, 90);
            this.btnCD7.Name = "btnCD7";
            this.btnCD7.Size = new System.Drawing.Size(85, 45);
            this.btnCD7.TabIndex = 7;
            this.btnCD7.Tag = 7;
            this.btnCD7.Text = "CD7";
            this.btnCD7.UseVisualStyleBackColor = false;
            this.btnCD7.Click += new System.EventHandler(this.btnCalCD_Click);
            // 
            // btnCD8
            // 
            this.btnCD8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.btnCD8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCD8.ForeColor = System.Drawing.Color.White;
            this.btnCD8.Location = new System.Drawing.Point(300, 90);
            this.btnCD8.Name = "btnCD8";
            this.btnCD8.Size = new System.Drawing.Size(85, 45);
            this.btnCD8.TabIndex = 8;
            this.btnCD8.Tag = 8;
            this.btnCD8.Text = "CD8";
            this.btnCD8.UseVisualStyleBackColor = false;
            this.btnCD8.Click += new System.EventHandler(this.btnCalCD_Click);
            // 
            // btnCD9
            // 
            this.btnCD9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.btnCD9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCD9.ForeColor = System.Drawing.Color.White;
            this.btnCD9.Location = new System.Drawing.Point(395, 90);
            this.btnCD9.Name = "btnCD9";
            this.btnCD9.Size = new System.Drawing.Size(85, 45);
            this.btnCD9.TabIndex = 9;
            this.btnCD9.Tag = 9;
            this.btnCD9.Text = "CD9";
            this.btnCD9.UseVisualStyleBackColor = false;
            this.btnCD9.Click += new System.EventHandler(this.btnCalCD_Click);
            // 
            // Frm_Config
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(1720, 1041);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.Name = "Frm_Config";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.tabControl.ResumeLayout(false);
            this.tabModel.ResumeLayout(false);
            this.grpModelParam.ResumeLayout(false);
            this.grpModelParam.PerformLayout();
            this.tabCalibration.ResumeLayout(false);
            this.grpAngle.ResumeLayout(false);
            this.grpCD.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabModel;
        private System.Windows.Forms.TabPage tabCalibration;

        private System.Windows.Forms.ListBox lstModels;
        private System.Windows.Forms.GroupBox grpModelParam;
        private System.Windows.Forms.Label lblModelName;
        private System.Windows.Forms.TextBox txtModelName;
        private System.Windows.Forms.Label lblMeasureType;
        private System.Windows.Forms.ComboBox cboMeasureType;
        private System.Windows.Forms.Label lblSidePriority;
        private System.Windows.Forms.ComboBox cboSidePriority;
        private System.Windows.Forms.Label lblBeamPriority;
        private System.Windows.Forms.ComboBox cboBeamPriority;
        private System.Windows.Forms.Label lblExposure;
        private System.Windows.Forms.TextBox txtExposure;
        private System.Windows.Forms.Label lblHandle;
        private System.Windows.Forms.ComboBox cboHandle;
        private System.Windows.Forms.Label lblCutoffAlg;
        private System.Windows.Forms.ComboBox cboCutoffAlg;
        private System.Windows.Forms.Button btnModelSave;
        private System.Windows.Forms.Button btnModelAdd;
        private System.Windows.Forms.Button btnModelDelete;

        private System.Windows.Forms.GroupBox grpAngle;
        private System.Windows.Forms.Label lblCalBeam;
        private System.Windows.Forms.ComboBox cboCalBeam;
        private System.Windows.Forms.Button btnZero;
        private System.Windows.Forms.Button btnLeft;
        private System.Windows.Forms.Button btnRight;
        private System.Windows.Forms.Button btnUp;
        private System.Windows.Forms.Button btnDown;
        private System.Windows.Forms.GroupBox grpCD;
        private System.Windows.Forms.Button btnCD0;
        private System.Windows.Forms.Button btnCD1;
        private System.Windows.Forms.Button btnCD2;
        private System.Windows.Forms.Button btnCD3;
        private System.Windows.Forms.Button btnCD4;
        private System.Windows.Forms.Button btnCD5;
        private System.Windows.Forms.Button btnCD6;
        private System.Windows.Forms.Button btnCD7;
        private System.Windows.Forms.Button btnCD8;
        private System.Windows.Forms.Button btnCD9;
    }
}
