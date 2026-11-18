namespace KI_HLADAS
{
    partial class AdminModel
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageAlign = new System.Windows.Forms.TabPage();
            this.labelAlignMode = new System.Windows.Forms.Label();
            this.comADMAlignMode = new System.Windows.Forms.ComboBox();
            this.grpAlignHigh = new System.Windows.Forms.GroupBox();
            this.labelAlignHighExp = new System.Windows.Forms.Label();
            this.editADMAlignExposureHigh = new System.Windows.Forms.TextBox();
            this.labelAlignHighMarginX = new System.Windows.Forms.Label();
            this.editADMAlignMarginHighX = new System.Windows.Forms.TextBox();
            this.labelAlignHighMarginY = new System.Windows.Forms.Label();
            this.editADMAlignMarginHighY = new System.Windows.Forms.TextBox();
            this.grpAlignLow = new System.Windows.Forms.GroupBox();
            this.labelAlignLowExp = new System.Windows.Forms.Label();
            this.editADMAlignExposureLow = new System.Windows.Forms.TextBox();
            this.labelAlignLowMarginX = new System.Windows.Forms.Label();
            this.editADMAlignMarginLowX = new System.Windows.Forms.TextBox();
            this.labelAlignLowMarginY = new System.Windows.Forms.Label();
            this.editADMAlignMarginLowY = new System.Windows.Forms.TextBox();
            this.tabPageMeasure = new System.Windows.Forms.TabPage();
            this.grpHighBeam = new System.Windows.Forms.GroupBox();
            this.labelHighExp = new System.Windows.Forms.Label();
            this.editADMHighExposure = new System.Windows.Forms.TextBox();
            this.labelHPWin = new System.Windows.Forms.Label();
            this.editADMHPFilterCnt = new System.Windows.Forms.TextBox();
            this.labelHPThr = new System.Windows.Forms.Label();
            this.editADMHPThreshold = new System.Windows.Forms.TextBox();
            this.grpHighOffset = new System.Windows.Forms.GroupBox();
            this.labelHighLX = new System.Windows.Forms.Label();
            this.editADMOffsetHighLX = new System.Windows.Forms.TextBox();
            this.labelHighRX = new System.Windows.Forms.Label();
            this.editADMOffsetHighRX = new System.Windows.Forms.TextBox();
            this.labelHighLY = new System.Windows.Forms.Label();
            this.editADMOffsetHighLY = new System.Windows.Forms.TextBox();
            this.labelHighRY = new System.Windows.Forms.Label();
            this.editADMOffsetHighRY = new System.Windows.Forms.TextBox();
            this.labelHPMargin = new System.Windows.Forms.Label();
            this.editADMHPMargin = new System.Windows.Forms.TextBox();
            this.grpLowBeam = new System.Windows.Forms.GroupBox();
            this.labelLowExp = new System.Windows.Forms.Label();
            this.editADMExposure = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.comADMAlgCutOff = new System.Windows.Forms.ComboBox();
            this.labelCLWin = new System.Windows.Forms.Label();
            this.editADMCLFilterCnt = new System.Windows.Forms.TextBox();
            this.labelCLThr = new System.Windows.Forms.Label();
            this.editADMCLThreshold = new System.Windows.Forms.TextBox();
            this.grpLowOffset = new System.Windows.Forms.GroupBox();
            this.labelLowLX = new System.Windows.Forms.Label();
            this.editADMOffsetLowLX = new System.Windows.Forms.TextBox();
            this.labelLowRX = new System.Windows.Forms.Label();
            this.editADMOffsetLowRX = new System.Windows.Forms.TextBox();
            this.labelLowLY = new System.Windows.Forms.Label();
            this.editADMOffsetLowLY = new System.Windows.Forms.TextBox();
            this.labelLowRY = new System.Windows.Forms.Label();
            this.editADMOffsetLowRY = new System.Windows.Forms.TextBox();
            this.comModelSelect = new System.Windows.Forms.ComboBox();
            this.BTN_SAVE = new System.Windows.Forms.Button();
            this.BTN_CLOSE = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPageAlign.SuspendLayout();
            this.grpAlignHigh.SuspendLayout();
            this.grpAlignLow.SuspendLayout();
            this.tabPageMeasure.SuspendLayout();
            this.grpHighBeam.SuspendLayout();
            this.grpHighOffset.SuspendLayout();
            this.grpLowBeam.SuspendLayout();
            this.grpLowOffset.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageAlign);
            this.tabControl1.Controls.Add(this.tabPageMeasure);
            this.tabControl1.Location = new System.Drawing.Point(12, 60);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(730, 480);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPageAlign
            // 
            this.tabPageAlign.Controls.Add(this.labelAlignMode);
            this.tabPageAlign.Controls.Add(this.comADMAlignMode);
            this.tabPageAlign.Controls.Add(this.grpAlignHigh);
            this.tabPageAlign.Controls.Add(this.grpAlignLow);
            this.tabPageAlign.Location = new System.Drawing.Point(4, 25);
            this.tabPageAlign.Name = "tabPageAlign";
            this.tabPageAlign.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageAlign.Size = new System.Drawing.Size(722, 451);
            this.tabPageAlign.TabIndex = 0;
            this.tabPageAlign.Text = "정대";
            this.tabPageAlign.UseVisualStyleBackColor = true;
            // 
            // labelAlignMode
            // 
            this.labelAlignMode.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.labelAlignMode.Location = new System.Drawing.Point(6, 10);
            this.labelAlignMode.Name = "labelAlignMode";
            this.labelAlignMode.Size = new System.Drawing.Size(90, 26);
            this.labelAlignMode.TabIndex = 10;
            this.labelAlignMode.Text = "정대 모드";
            this.labelAlignMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comADMAlignMode
            // 
            this.comADMAlignMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comADMAlignMode.Font = new System.Drawing.Font("Arial", 11F);
            this.comADMAlignMode.FormattingEnabled = true;
            this.comADMAlignMode.Items.AddRange(new object[] {
            "둘다 (좌우+상하)",
            "좌우만",
            "상하만",
            "안함 (측정만)"});
            this.comADMAlignMode.Location = new System.Drawing.Point(105, 10);
            this.comADMAlignMode.Name = "comADMAlignMode";
            this.comADMAlignMode.Size = new System.Drawing.Size(180, 25);
            this.comADMAlignMode.TabIndex = 11;
            // 
            // grpAlignHigh
            // 
            this.grpAlignHigh.Controls.Add(this.labelAlignHighExp);
            this.grpAlignHigh.Controls.Add(this.editADMAlignExposureHigh);
            this.grpAlignHigh.Controls.Add(this.labelAlignHighMarginX);
            this.grpAlignHigh.Controls.Add(this.editADMAlignMarginHighX);
            this.grpAlignHigh.Controls.Add(this.labelAlignHighMarginY);
            this.grpAlignHigh.Controls.Add(this.editADMAlignMarginHighY);
            this.grpAlignHigh.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.grpAlignHigh.Location = new System.Drawing.Point(6, 46);
            this.grpAlignHigh.Name = "grpAlignHigh";
            this.grpAlignHigh.Size = new System.Drawing.Size(352, 160);
            this.grpAlignHigh.TabIndex = 0;
            this.grpAlignHigh.TabStop = false;
            this.grpAlignHigh.Text = "상향등 (High Beam)";
            // 
            // labelAlignHighExp
            // 
            this.labelAlignHighExp.Font = new System.Drawing.Font("Arial", 11F);
            this.labelAlignHighExp.Location = new System.Drawing.Point(8, 32);
            this.labelAlignHighExp.Name = "labelAlignHighExp";
            this.labelAlignHighExp.Size = new System.Drawing.Size(90, 26);
            this.labelAlignHighExp.TabIndex = 0;
            this.labelAlignHighExp.Text = "Exposure";
            this.labelAlignHighExp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // editADMAlignExposureHigh
            // 
            this.editADMAlignExposureHigh.Font = new System.Drawing.Font("Arial", 12F);
            this.editADMAlignExposureHigh.Location = new System.Drawing.Point(105, 32);
            this.editADMAlignExposureHigh.Name = "editADMAlignExposureHigh";
            this.editADMAlignExposureHigh.Size = new System.Drawing.Size(120, 26);
            this.editADMAlignExposureHigh.TabIndex = 1;
            this.editADMAlignExposureHigh.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelAlignHighMarginX
            // 
            this.labelAlignHighMarginX.Font = new System.Drawing.Font("Arial", 11F);
            this.labelAlignHighMarginX.Location = new System.Drawing.Point(8, 72);
            this.labelAlignHighMarginX.Name = "labelAlignHighMarginX";
            this.labelAlignHighMarginX.Size = new System.Drawing.Size(90, 26);
            this.labelAlignHighMarginX.TabIndex = 2;
            this.labelAlignHighMarginX.Text = "Margin X";
            this.labelAlignHighMarginX.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // editADMAlignMarginHighX
            // 
            this.editADMAlignMarginHighX.Font = new System.Drawing.Font("Arial", 12F);
            this.editADMAlignMarginHighX.Location = new System.Drawing.Point(105, 72);
            this.editADMAlignMarginHighX.Name = "editADMAlignMarginHighX";
            this.editADMAlignMarginHighX.Size = new System.Drawing.Size(120, 26);
            this.editADMAlignMarginHighX.TabIndex = 3;
            this.editADMAlignMarginHighX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelAlignHighMarginY
            // 
            this.labelAlignHighMarginY.Font = new System.Drawing.Font("Arial", 11F);
            this.labelAlignHighMarginY.Location = new System.Drawing.Point(8, 112);
            this.labelAlignHighMarginY.Name = "labelAlignHighMarginY";
            this.labelAlignHighMarginY.Size = new System.Drawing.Size(90, 26);
            this.labelAlignHighMarginY.TabIndex = 4;
            this.labelAlignHighMarginY.Text = "Margin Y";
            this.labelAlignHighMarginY.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // editADMAlignMarginHighY
            // 
            this.editADMAlignMarginHighY.Font = new System.Drawing.Font("Arial", 12F);
            this.editADMAlignMarginHighY.Location = new System.Drawing.Point(105, 112);
            this.editADMAlignMarginHighY.Name = "editADMAlignMarginHighY";
            this.editADMAlignMarginHighY.Size = new System.Drawing.Size(120, 26);
            this.editADMAlignMarginHighY.TabIndex = 5;
            this.editADMAlignMarginHighY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // grpAlignLow
            // 
            this.grpAlignLow.Controls.Add(this.labelAlignLowExp);
            this.grpAlignLow.Controls.Add(this.editADMAlignExposureLow);
            this.grpAlignLow.Controls.Add(this.labelAlignLowMarginX);
            this.grpAlignLow.Controls.Add(this.editADMAlignMarginLowX);
            this.grpAlignLow.Controls.Add(this.labelAlignLowMarginY);
            this.grpAlignLow.Controls.Add(this.editADMAlignMarginLowY);
            this.grpAlignLow.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.grpAlignLow.Location = new System.Drawing.Point(366, 46);
            this.grpAlignLow.Name = "grpAlignLow";
            this.grpAlignLow.Size = new System.Drawing.Size(352, 160);
            this.grpAlignLow.TabIndex = 1;
            this.grpAlignLow.TabStop = false;
            this.grpAlignLow.Text = "하향등 (Low Beam)";
            // 
            // labelAlignLowExp
            // 
            this.labelAlignLowExp.Font = new System.Drawing.Font("Arial", 11F);
            this.labelAlignLowExp.Location = new System.Drawing.Point(8, 32);
            this.labelAlignLowExp.Name = "labelAlignLowExp";
            this.labelAlignLowExp.Size = new System.Drawing.Size(90, 26);
            this.labelAlignLowExp.TabIndex = 0;
            this.labelAlignLowExp.Text = "Exposure";
            this.labelAlignLowExp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // editADMAlignExposureLow
            // 
            this.editADMAlignExposureLow.Font = new System.Drawing.Font("Arial", 12F);
            this.editADMAlignExposureLow.Location = new System.Drawing.Point(105, 32);
            this.editADMAlignExposureLow.Name = "editADMAlignExposureLow";
            this.editADMAlignExposureLow.Size = new System.Drawing.Size(120, 26);
            this.editADMAlignExposureLow.TabIndex = 1;
            this.editADMAlignExposureLow.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelAlignLowMarginX
            // 
            this.labelAlignLowMarginX.Font = new System.Drawing.Font("Arial", 11F);
            this.labelAlignLowMarginX.Location = new System.Drawing.Point(8, 72);
            this.labelAlignLowMarginX.Name = "labelAlignLowMarginX";
            this.labelAlignLowMarginX.Size = new System.Drawing.Size(90, 26);
            this.labelAlignLowMarginX.TabIndex = 2;
            this.labelAlignLowMarginX.Text = "Margin X";
            this.labelAlignLowMarginX.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // editADMAlignMarginLowX
            // 
            this.editADMAlignMarginLowX.Font = new System.Drawing.Font("Arial", 12F);
            this.editADMAlignMarginLowX.Location = new System.Drawing.Point(105, 72);
            this.editADMAlignMarginLowX.Name = "editADMAlignMarginLowX";
            this.editADMAlignMarginLowX.Size = new System.Drawing.Size(120, 26);
            this.editADMAlignMarginLowX.TabIndex = 3;
            this.editADMAlignMarginLowX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelAlignLowMarginY
            // 
            this.labelAlignLowMarginY.Font = new System.Drawing.Font("Arial", 11F);
            this.labelAlignLowMarginY.Location = new System.Drawing.Point(8, 112);
            this.labelAlignLowMarginY.Name = "labelAlignLowMarginY";
            this.labelAlignLowMarginY.Size = new System.Drawing.Size(90, 26);
            this.labelAlignLowMarginY.TabIndex = 4;
            this.labelAlignLowMarginY.Text = "Margin Y";
            this.labelAlignLowMarginY.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // editADMAlignMarginLowY
            // 
            this.editADMAlignMarginLowY.Font = new System.Drawing.Font("Arial", 12F);
            this.editADMAlignMarginLowY.Location = new System.Drawing.Point(105, 112);
            this.editADMAlignMarginLowY.Name = "editADMAlignMarginLowY";
            this.editADMAlignMarginLowY.Size = new System.Drawing.Size(120, 26);
            this.editADMAlignMarginLowY.TabIndex = 5;
            this.editADMAlignMarginLowY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tabPageMeasure
            // 
            this.tabPageMeasure.Controls.Add(this.grpHighBeam);
            this.tabPageMeasure.Controls.Add(this.grpLowBeam);
            this.tabPageMeasure.Location = new System.Drawing.Point(4, 25);
            this.tabPageMeasure.Name = "tabPageMeasure";
            this.tabPageMeasure.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageMeasure.Size = new System.Drawing.Size(722, 451);
            this.tabPageMeasure.TabIndex = 1;
            this.tabPageMeasure.Text = "측정";
            this.tabPageMeasure.UseVisualStyleBackColor = true;
            // 
            // grpHighBeam
            // 
            this.grpHighBeam.Controls.Add(this.labelHighExp);
            this.grpHighBeam.Controls.Add(this.editADMHighExposure);
            this.grpHighBeam.Controls.Add(this.labelHPWin);
            this.grpHighBeam.Controls.Add(this.editADMHPFilterCnt);
            this.grpHighBeam.Controls.Add(this.labelHPThr);
            this.grpHighBeam.Controls.Add(this.editADMHPThreshold);
            this.grpHighBeam.Controls.Add(this.grpHighOffset);
            this.grpHighBeam.Controls.Add(this.labelHPMargin);
            this.grpHighBeam.Controls.Add(this.editADMHPMargin);
            this.grpHighBeam.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.grpHighBeam.Location = new System.Drawing.Point(6, 6);
            this.grpHighBeam.Name = "grpHighBeam";
            this.grpHighBeam.Size = new System.Drawing.Size(352, 435);
            this.grpHighBeam.TabIndex = 0;
            this.grpHighBeam.TabStop = false;
            this.grpHighBeam.Text = "상향등 (High Beam)";
            // 
            // labelHighExp
            // 
            this.labelHighExp.Font = new System.Drawing.Font("Arial", 11F);
            this.labelHighExp.Location = new System.Drawing.Point(8, 30);
            this.labelHighExp.Name = "labelHighExp";
            this.labelHighExp.Size = new System.Drawing.Size(90, 26);
            this.labelHighExp.TabIndex = 0;
            this.labelHighExp.Text = "Exposure";
            this.labelHighExp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // editADMHighExposure
            // 
            this.editADMHighExposure.Font = new System.Drawing.Font("Arial", 12F);
            this.editADMHighExposure.Location = new System.Drawing.Point(105, 30);
            this.editADMHighExposure.Name = "editADMHighExposure";
            this.editADMHighExposure.Size = new System.Drawing.Size(120, 26);
            this.editADMHighExposure.TabIndex = 1;
            this.editADMHighExposure.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelHPWin
            // 
            this.labelHPWin.Font = new System.Drawing.Font("Arial", 11F);
            this.labelHPWin.Location = new System.Drawing.Point(8, 68);
            this.labelHPWin.Name = "labelHPWin";
            this.labelHPWin.Size = new System.Drawing.Size(90, 26);
            this.labelHPWin.TabIndex = 2;
            this.labelHPWin.Text = "HP Window";
            this.labelHPWin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // editADMHPFilterCnt
            // 
            this.editADMHPFilterCnt.Font = new System.Drawing.Font("Arial", 12F);
            this.editADMHPFilterCnt.Location = new System.Drawing.Point(105, 68);
            this.editADMHPFilterCnt.Name = "editADMHPFilterCnt";
            this.editADMHPFilterCnt.Size = new System.Drawing.Size(120, 26);
            this.editADMHPFilterCnt.TabIndex = 3;
            this.editADMHPFilterCnt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelHPThr
            // 
            this.labelHPThr.Font = new System.Drawing.Font("Arial", 11F);
            this.labelHPThr.Location = new System.Drawing.Point(8, 106);
            this.labelHPThr.Name = "labelHPThr";
            this.labelHPThr.Size = new System.Drawing.Size(106, 26);
            this.labelHPThr.TabIndex = 4;
            this.labelHPThr.Text = "HP Threshold";
            this.labelHPThr.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // editADMHPThreshold
            // 
            this.editADMHPThreshold.Font = new System.Drawing.Font("Arial", 12F);
            this.editADMHPThreshold.Location = new System.Drawing.Point(105, 106);
            this.editADMHPThreshold.Name = "editADMHPThreshold";
            this.editADMHPThreshold.Size = new System.Drawing.Size(120, 26);
            this.editADMHPThreshold.TabIndex = 5;
            this.editADMHPThreshold.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // grpHighOffset
            // 
            this.grpHighOffset.Controls.Add(this.labelHighLX);
            this.grpHighOffset.Controls.Add(this.editADMOffsetHighLX);
            this.grpHighOffset.Controls.Add(this.labelHighRX);
            this.grpHighOffset.Controls.Add(this.editADMOffsetHighRX);
            this.grpHighOffset.Controls.Add(this.labelHighLY);
            this.grpHighOffset.Controls.Add(this.editADMOffsetHighLY);
            this.grpHighOffset.Controls.Add(this.labelHighRY);
            this.grpHighOffset.Controls.Add(this.editADMOffsetHighRY);
            this.grpHighOffset.Font = new System.Drawing.Font("Arial", 11F);
            this.grpHighOffset.Location = new System.Drawing.Point(8, 148);
            this.grpHighOffset.Name = "grpHighOffset";
            this.grpHighOffset.Size = new System.Drawing.Size(227, 100);
            this.grpHighOffset.TabIndex = 6;
            this.grpHighOffset.TabStop = false;
            this.grpHighOffset.Text = "Offset";
            // 
            // labelHighLX
            // 
            this.labelHighLX.Font = new System.Drawing.Font("Arial", 11F);
            this.labelHighLX.Location = new System.Drawing.Point(8, 20);
            this.labelHighLX.Name = "labelHighLX";
            this.labelHighLX.Size = new System.Drawing.Size(35, 24);
            this.labelHighLX.TabIndex = 0;
            this.labelHighLX.Text = "L-X";
            this.labelHighLX.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // editADMOffsetHighLX
            // 
            this.editADMOffsetHighLX.Font = new System.Drawing.Font("Arial", 11F);
            this.editADMOffsetHighLX.Location = new System.Drawing.Point(46, 20);
            this.editADMOffsetHighLX.Name = "editADMOffsetHighLX";
            this.editADMOffsetHighLX.Size = new System.Drawing.Size(60, 24);
            this.editADMOffsetHighLX.TabIndex = 1;
            this.editADMOffsetHighLX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelHighRX
            // 
            this.labelHighRX.Font = new System.Drawing.Font("Arial", 11F);
            this.labelHighRX.Location = new System.Drawing.Point(118, 20);
            this.labelHighRX.Name = "labelHighRX";
            this.labelHighRX.Size = new System.Drawing.Size(35, 24);
            this.labelHighRX.TabIndex = 2;
            this.labelHighRX.Text = "R-X";
            this.labelHighRX.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // editADMOffsetHighRX
            // 
            this.editADMOffsetHighRX.Font = new System.Drawing.Font("Arial", 11F);
            this.editADMOffsetHighRX.Location = new System.Drawing.Point(156, 20);
            this.editADMOffsetHighRX.Name = "editADMOffsetHighRX";
            this.editADMOffsetHighRX.Size = new System.Drawing.Size(60, 24);
            this.editADMOffsetHighRX.TabIndex = 3;
            this.editADMOffsetHighRX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelHighLY
            // 
            this.labelHighLY.Font = new System.Drawing.Font("Arial", 11F);
            this.labelHighLY.Location = new System.Drawing.Point(8, 56);
            this.labelHighLY.Name = "labelHighLY";
            this.labelHighLY.Size = new System.Drawing.Size(35, 24);
            this.labelHighLY.TabIndex = 4;
            this.labelHighLY.Text = "L-Y";
            this.labelHighLY.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // editADMOffsetHighLY
            // 
            this.editADMOffsetHighLY.Font = new System.Drawing.Font("Arial", 11F);
            this.editADMOffsetHighLY.Location = new System.Drawing.Point(46, 56);
            this.editADMOffsetHighLY.Name = "editADMOffsetHighLY";
            this.editADMOffsetHighLY.Size = new System.Drawing.Size(60, 24);
            this.editADMOffsetHighLY.TabIndex = 5;
            this.editADMOffsetHighLY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelHighRY
            // 
            this.labelHighRY.Font = new System.Drawing.Font("Arial", 11F);
            this.labelHighRY.Location = new System.Drawing.Point(118, 56);
            this.labelHighRY.Name = "labelHighRY";
            this.labelHighRY.Size = new System.Drawing.Size(35, 24);
            this.labelHighRY.TabIndex = 6;
            this.labelHighRY.Text = "R-Y";
            this.labelHighRY.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // editADMOffsetHighRY
            // 
            this.editADMOffsetHighRY.Font = new System.Drawing.Font("Arial", 11F);
            this.editADMOffsetHighRY.Location = new System.Drawing.Point(156, 56);
            this.editADMOffsetHighRY.Name = "editADMOffsetHighRY";
            this.editADMOffsetHighRY.Size = new System.Drawing.Size(60, 24);
            this.editADMOffsetHighRY.TabIndex = 7;
            this.editADMOffsetHighRY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelHPMargin
            // 
            this.labelHPMargin.Font = new System.Drawing.Font("Arial", 11F);
            this.labelHPMargin.Location = new System.Drawing.Point(8, 262);
            this.labelHPMargin.Name = "labelHPMargin";
            this.labelHPMargin.Size = new System.Drawing.Size(90, 26);
            this.labelHPMargin.TabIndex = 8;
            this.labelHPMargin.Text = "HP Margin";
            this.labelHPMargin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // editADMHPMargin
            // 
            this.editADMHPMargin.Font = new System.Drawing.Font("Arial", 12F);
            this.editADMHPMargin.Location = new System.Drawing.Point(105, 262);
            this.editADMHPMargin.Name = "editADMHPMargin";
            this.editADMHPMargin.Size = new System.Drawing.Size(120, 26);
            this.editADMHPMargin.TabIndex = 9;
            this.editADMHPMargin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // grpLowBeam
            // 
            this.grpLowBeam.Controls.Add(this.labelLowExp);
            this.grpLowBeam.Controls.Add(this.editADMExposure);
            this.grpLowBeam.Controls.Add(this.label2);
            this.grpLowBeam.Controls.Add(this.comADMAlgCutOff);
            this.grpLowBeam.Controls.Add(this.labelCLWin);
            this.grpLowBeam.Controls.Add(this.editADMCLFilterCnt);
            this.grpLowBeam.Controls.Add(this.labelCLThr);
            this.grpLowBeam.Controls.Add(this.editADMCLThreshold);
            this.grpLowBeam.Controls.Add(this.grpLowOffset);
            this.grpLowBeam.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.grpLowBeam.Location = new System.Drawing.Point(366, 6);
            this.grpLowBeam.Name = "grpLowBeam";
            this.grpLowBeam.Size = new System.Drawing.Size(352, 435);
            this.grpLowBeam.TabIndex = 1;
            this.grpLowBeam.TabStop = false;
            this.grpLowBeam.Text = "하향등 (Low Beam)";
            // 
            // labelLowExp
            // 
            this.labelLowExp.Font = new System.Drawing.Font("Arial", 11F);
            this.labelLowExp.Location = new System.Drawing.Point(8, 30);
            this.labelLowExp.Name = "labelLowExp";
            this.labelLowExp.Size = new System.Drawing.Size(90, 26);
            this.labelLowExp.TabIndex = 0;
            this.labelLowExp.Text = "Exposure";
            this.labelLowExp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // editADMExposure
            // 
            this.editADMExposure.Font = new System.Drawing.Font("Arial", 12F);
            this.editADMExposure.Location = new System.Drawing.Point(105, 30);
            this.editADMExposure.Name = "editADMExposure";
            this.editADMExposure.Size = new System.Drawing.Size(120, 26);
            this.editADMExposure.TabIndex = 1;
            this.editADMExposure.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Arial", 11F);
            this.label2.Location = new System.Drawing.Point(8, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 26);
            this.label2.TabIndex = 2;
            this.label2.Text = "CutOff Alg";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comADMAlgCutOff
            // 
            this.comADMAlgCutOff.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comADMAlgCutOff.Font = new System.Drawing.Font("Arial", 11F);
            this.comADMAlgCutOff.FormattingEnabled = true;
            this.comADMAlgCutOff.Items.AddRange(new object[] {
            "None",
            "Edge",
            "Fog",
            "Combined"});
            this.comADMAlgCutOff.Location = new System.Drawing.Point(105, 68);
            this.comADMAlgCutOff.Name = "comADMAlgCutOff";
            this.comADMAlgCutOff.Size = new System.Drawing.Size(120, 25);
            this.comADMAlgCutOff.TabIndex = 3;
            // 
            // labelCLWin
            // 
            this.labelCLWin.Font = new System.Drawing.Font("Arial", 11F);
            this.labelCLWin.Location = new System.Drawing.Point(8, 106);
            this.labelCLWin.Name = "labelCLWin";
            this.labelCLWin.Size = new System.Drawing.Size(90, 26);
            this.labelCLWin.TabIndex = 4;
            this.labelCLWin.Text = "CL Confirm";
            this.labelCLWin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // editADMCLFilterCnt
            // 
            this.editADMCLFilterCnt.Font = new System.Drawing.Font("Arial", 12F);
            this.editADMCLFilterCnt.Location = new System.Drawing.Point(105, 106);
            this.editADMCLFilterCnt.Name = "editADMCLFilterCnt";
            this.editADMCLFilterCnt.Size = new System.Drawing.Size(120, 26);
            this.editADMCLFilterCnt.TabIndex = 5;
            this.editADMCLFilterCnt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelCLThr
            // 
            this.labelCLThr.Font = new System.Drawing.Font("Arial", 11F);
            this.labelCLThr.Location = new System.Drawing.Point(8, 144);
            this.labelCLThr.Name = "labelCLThr";
            this.labelCLThr.Size = new System.Drawing.Size(106, 26);
            this.labelCLThr.TabIndex = 6;
            this.labelCLThr.Text = "CL Threshold";
            this.labelCLThr.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // editADMCLThreshold
            // 
            this.editADMCLThreshold.Font = new System.Drawing.Font("Arial", 12F);
            this.editADMCLThreshold.Location = new System.Drawing.Point(105, 144);
            this.editADMCLThreshold.Name = "editADMCLThreshold";
            this.editADMCLThreshold.Size = new System.Drawing.Size(120, 26);
            this.editADMCLThreshold.TabIndex = 7;
            this.editADMCLThreshold.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // grpLowOffset
            // 
            this.grpLowOffset.Controls.Add(this.labelLowLX);
            this.grpLowOffset.Controls.Add(this.editADMOffsetLowLX);
            this.grpLowOffset.Controls.Add(this.labelLowRX);
            this.grpLowOffset.Controls.Add(this.editADMOffsetLowRX);
            this.grpLowOffset.Controls.Add(this.labelLowLY);
            this.grpLowOffset.Controls.Add(this.editADMOffsetLowLY);
            this.grpLowOffset.Controls.Add(this.labelLowRY);
            this.grpLowOffset.Controls.Add(this.editADMOffsetLowRY);
            this.grpLowOffset.Font = new System.Drawing.Font("Arial", 11F);
            this.grpLowOffset.Location = new System.Drawing.Point(8, 185);
            this.grpLowOffset.Name = "grpLowOffset";
            this.grpLowOffset.Size = new System.Drawing.Size(227, 100);
            this.grpLowOffset.TabIndex = 8;
            this.grpLowOffset.TabStop = false;
            this.grpLowOffset.Text = "Offset";
            // 
            // labelLowLX
            // 
            this.labelLowLX.Font = new System.Drawing.Font("Arial", 11F);
            this.labelLowLX.Location = new System.Drawing.Point(8, 20);
            this.labelLowLX.Name = "labelLowLX";
            this.labelLowLX.Size = new System.Drawing.Size(35, 24);
            this.labelLowLX.TabIndex = 0;
            this.labelLowLX.Text = "L-X";
            this.labelLowLX.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // editADMOffsetLowLX
            // 
            this.editADMOffsetLowLX.Font = new System.Drawing.Font("Arial", 11F);
            this.editADMOffsetLowLX.Location = new System.Drawing.Point(46, 20);
            this.editADMOffsetLowLX.Name = "editADMOffsetLowLX";
            this.editADMOffsetLowLX.Size = new System.Drawing.Size(60, 24);
            this.editADMOffsetLowLX.TabIndex = 1;
            this.editADMOffsetLowLX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelLowRX
            // 
            this.labelLowRX.Font = new System.Drawing.Font("Arial", 11F);
            this.labelLowRX.Location = new System.Drawing.Point(118, 20);
            this.labelLowRX.Name = "labelLowRX";
            this.labelLowRX.Size = new System.Drawing.Size(35, 24);
            this.labelLowRX.TabIndex = 2;
            this.labelLowRX.Text = "R-X";
            this.labelLowRX.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // editADMOffsetLowRX
            // 
            this.editADMOffsetLowRX.Font = new System.Drawing.Font("Arial", 11F);
            this.editADMOffsetLowRX.Location = new System.Drawing.Point(156, 20);
            this.editADMOffsetLowRX.Name = "editADMOffsetLowRX";
            this.editADMOffsetLowRX.Size = new System.Drawing.Size(60, 24);
            this.editADMOffsetLowRX.TabIndex = 3;
            this.editADMOffsetLowRX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelLowLY
            // 
            this.labelLowLY.Font = new System.Drawing.Font("Arial", 11F);
            this.labelLowLY.Location = new System.Drawing.Point(8, 56);
            this.labelLowLY.Name = "labelLowLY";
            this.labelLowLY.Size = new System.Drawing.Size(35, 24);
            this.labelLowLY.TabIndex = 4;
            this.labelLowLY.Text = "L-Y";
            this.labelLowLY.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // editADMOffsetLowLY
            // 
            this.editADMOffsetLowLY.Font = new System.Drawing.Font("Arial", 11F);
            this.editADMOffsetLowLY.Location = new System.Drawing.Point(46, 56);
            this.editADMOffsetLowLY.Name = "editADMOffsetLowLY";
            this.editADMOffsetLowLY.Size = new System.Drawing.Size(60, 24);
            this.editADMOffsetLowLY.TabIndex = 5;
            this.editADMOffsetLowLY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelLowRY
            // 
            this.labelLowRY.Font = new System.Drawing.Font("Arial", 11F);
            this.labelLowRY.Location = new System.Drawing.Point(118, 56);
            this.labelLowRY.Name = "labelLowRY";
            this.labelLowRY.Size = new System.Drawing.Size(35, 24);
            this.labelLowRY.TabIndex = 6;
            this.labelLowRY.Text = "R-Y";
            this.labelLowRY.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // editADMOffsetLowRY
            // 
            this.editADMOffsetLowRY.Font = new System.Drawing.Font("Arial", 11F);
            this.editADMOffsetLowRY.Location = new System.Drawing.Point(156, 56);
            this.editADMOffsetLowRY.Name = "editADMOffsetLowRY";
            this.editADMOffsetLowRY.Size = new System.Drawing.Size(60, 24);
            this.editADMOffsetLowRY.TabIndex = 7;
            this.editADMOffsetLowRY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // comModelSelect
            // 
            this.comModelSelect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comModelSelect.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.comModelSelect.Location = new System.Drawing.Point(252, 18);
            this.comModelSelect.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.comModelSelect.Name = "comModelSelect";
            this.comModelSelect.Size = new System.Drawing.Size(250, 30);
            this.comModelSelect.TabIndex = 1;
            this.comModelSelect.SelectedIndexChanged += new System.EventHandler(this.comModelSelect_SelectedIndexChanged);
            // 
            // BTN_SAVE
            // 
            this.BTN_SAVE.Location = new System.Drawing.Point(280, 548);
            this.BTN_SAVE.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.BTN_SAVE.Name = "BTN_SAVE";
            this.BTN_SAVE.Size = new System.Drawing.Size(91, 41);
            this.BTN_SAVE.TabIndex = 10;
            this.BTN_SAVE.Text = "저장";
            this.BTN_SAVE.UseVisualStyleBackColor = true;
            this.BTN_SAVE.Click += new System.EventHandler(this.BTN_SAVE_Click);
            // 
            // BTN_CLOSE
            // 
            this.BTN_CLOSE.Location = new System.Drawing.Point(380, 548);
            this.BTN_CLOSE.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.BTN_CLOSE.Name = "BTN_CLOSE";
            this.BTN_CLOSE.Size = new System.Drawing.Size(91, 41);
            this.BTN_CLOSE.TabIndex = 11;
            this.BTN_CLOSE.Text = "닫기";
            this.BTN_CLOSE.UseVisualStyleBackColor = true;
            this.BTN_CLOSE.Click += new System.EventHandler(this.BTN_CLOSE_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(100, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(145, 34);
            this.label1.TabIndex = 0;
            this.label1.Text = "모델명 :";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // AdminModel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(754, 600);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comModelSelect);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.BTN_SAVE);
            this.Controls.Add(this.BTN_CLOSE);
            this.Font = new System.Drawing.Font("Arial", 9.75F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "AdminModel";
            this.Text = "모델 설정";
            this.Load += new System.EventHandler(this.AdminModel_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPageAlign.ResumeLayout(false);
            this.grpAlignHigh.ResumeLayout(false);
            this.grpAlignHigh.PerformLayout();
            this.grpAlignLow.ResumeLayout(false);
            this.grpAlignLow.PerformLayout();
            this.tabPageMeasure.ResumeLayout(false);
            this.grpHighBeam.ResumeLayout(false);
            this.grpHighBeam.PerformLayout();
            this.grpHighOffset.ResumeLayout(false);
            this.grpHighOffset.PerformLayout();
            this.grpLowBeam.ResumeLayout(false);
            this.grpLowBeam.PerformLayout();
            this.grpLowOffset.ResumeLayout(false);
            this.grpLowOffset.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageAlign;
        private System.Windows.Forms.TabPage tabPageMeasure;
        // 정대 탭 — 상향등
        private System.Windows.Forms.GroupBox grpAlignHigh;
        private System.Windows.Forms.Label labelAlignHighExp;
        private System.Windows.Forms.TextBox editADMAlignExposureHigh;
        private System.Windows.Forms.Label labelAlignHighMarginX;
        private System.Windows.Forms.TextBox editADMAlignMarginHighX;
        private System.Windows.Forms.Label labelAlignHighMarginY;
        private System.Windows.Forms.TextBox editADMAlignMarginHighY;
        // 정대 탭 — 하향등
        private System.Windows.Forms.GroupBox grpAlignLow;
        private System.Windows.Forms.Label labelAlignLowExp;
        private System.Windows.Forms.TextBox editADMAlignExposureLow;
        private System.Windows.Forms.Label labelAlignLowMarginX;
        private System.Windows.Forms.TextBox editADMAlignMarginLowX;
        private System.Windows.Forms.Label labelAlignLowMarginY;
        private System.Windows.Forms.TextBox editADMAlignMarginLowY;
        // 측정 탭 — 상향등
        private System.Windows.Forms.GroupBox grpHighBeam;
        private System.Windows.Forms.Label labelHighExp;
        private System.Windows.Forms.TextBox editADMHighExposure;
        private System.Windows.Forms.Label labelHPWin;
        private System.Windows.Forms.TextBox editADMHPFilterCnt;
        private System.Windows.Forms.Label labelHPThr;
        private System.Windows.Forms.TextBox editADMHPThreshold;
        private System.Windows.Forms.GroupBox grpHighOffset;
        private System.Windows.Forms.Label labelHighLX;
        private System.Windows.Forms.TextBox editADMOffsetHighLX;
        private System.Windows.Forms.Label labelHighRX;
        private System.Windows.Forms.TextBox editADMOffsetHighRX;
        private System.Windows.Forms.Label labelHighLY;
        private System.Windows.Forms.TextBox editADMOffsetHighLY;
        private System.Windows.Forms.Label labelHighRY;
        private System.Windows.Forms.TextBox editADMOffsetHighRY;
        private System.Windows.Forms.Label labelHPMargin;
        private System.Windows.Forms.TextBox editADMHPMargin;
        // 측정 탭 — 하향등
        private System.Windows.Forms.GroupBox grpLowBeam;
        private System.Windows.Forms.Label labelLowExp;
        private System.Windows.Forms.TextBox editADMExposure;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comADMAlgCutOff;
        private System.Windows.Forms.Label labelCLWin;
        private System.Windows.Forms.TextBox editADMCLFilterCnt;
        private System.Windows.Forms.Label labelCLThr;
        private System.Windows.Forms.TextBox editADMCLThreshold;
        private System.Windows.Forms.GroupBox grpLowOffset;
        private System.Windows.Forms.Label labelLowLX;
        private System.Windows.Forms.TextBox editADMOffsetLowLX;
        private System.Windows.Forms.Label labelLowRX;
        private System.Windows.Forms.TextBox editADMOffsetLowRX;
        private System.Windows.Forms.Label labelLowLY;
        private System.Windows.Forms.TextBox editADMOffsetLowLY;
        private System.Windows.Forms.Label labelLowRY;
        private System.Windows.Forms.TextBox editADMOffsetLowRY;
        // 정대 탭 — 모드
        private System.Windows.Forms.Label labelAlignMode;
        private System.Windows.Forms.ComboBox comADMAlignMode;
        // 공통
        private System.Windows.Forms.ComboBox comModelSelect;
        private System.Windows.Forms.Button BTN_SAVE;
        private System.Windows.Forms.Button BTN_CLOSE;
        private System.Windows.Forms.Label label1;
    }
}
