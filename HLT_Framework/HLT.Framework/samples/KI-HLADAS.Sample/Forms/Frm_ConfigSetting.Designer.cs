namespace KI_HLADAS.Sample.Forms
{
    partial class Frm_ConfigSetting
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
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabSetting = new System.Windows.Forms.TabPage();
            this.tabModel = new System.Windows.Forms.TabPage();

            // tabSetting controls
            this.grpServer = new System.Windows.Forms.GroupBox();
            this.lblServerIP = new System.Windows.Forms.Label();
            this.txtServerIP = new System.Windows.Forms.TextBox();
            this.lblServerPort = new System.Windows.Forms.Label();
            this.txtServerPort = new System.Windows.Forms.TextBox();
            this.grpInspection = new System.Windows.Forms.GroupBox();
            this.lblDirection = new System.Windows.Forms.Label();
            this.cboDirection = new System.Windows.Forms.ComboBox();
            this.lblBeamOrder = new System.Windows.Forms.Label();
            this.cboBeamOrder = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();

            // tabModel controls
            this.lstModels = new System.Windows.Forms.ListBox();
            this.grpModelParam = new System.Windows.Forms.GroupBox();
            this.lblModelName = new System.Windows.Forms.Label();
            this.txtModelName = new System.Windows.Forms.TextBox();
            this.lblExposure = new System.Windows.Forms.Label();
            this.txtExposure = new System.Windows.Forms.TextBox();
            this.lblHandle = new System.Windows.Forms.Label();
            this.cboHandle = new System.Windows.Forms.ComboBox();
            this.lblCutoffAlg = new System.Windows.Forms.Label();
            this.cboCutoffAlg = new System.Windows.Forms.ComboBox();
            this.btnModelAdd = new System.Windows.Forms.Button();
            this.btnModelSave = new System.Windows.Forms.Button();
            this.btnModelDelete = new System.Windows.Forms.Button();

            this.tabControl.SuspendLayout();
            this.tabSetting.SuspendLayout();
            this.tabModel.SuspendLayout();
            this.grpServer.SuspendLayout();
            this.grpInspection.SuspendLayout();
            this.grpModelParam.SuspendLayout();
            this.SuspendLayout();

            // tabControl
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.tabControl.Controls.Add(this.tabSetting);
            this.tabControl.Controls.Add(this.tabModel);

            // tabSetting
            this.tabSetting.Text = "기본 설정";
            this.tabSetting.BackColor = System.Drawing.Color.FromArgb(45, 45, 45);
            this.tabSetting.Controls.Add(this.grpServer);
            this.tabSetting.Controls.Add(this.grpInspection);
            this.tabSetting.Controls.Add(this.btnSave);

            // grpServer
            this.grpServer.ForeColor = System.Drawing.Color.White;
            this.grpServer.Location = new System.Drawing.Point(10, 10);
            this.grpServer.Size = new System.Drawing.Size(560, 90);
            this.grpServer.Text = "서버 설정";
            this.grpServer.Controls.Add(this.lblServerIP);
            this.grpServer.Controls.Add(this.txtServerIP);
            this.grpServer.Controls.Add(this.lblServerPort);
            this.grpServer.Controls.Add(this.txtServerPort);

            this.lblServerIP.SetBounds(15, 30, 60, 22);
            this.lblServerIP.Text = "IP";
            this.txtServerIP.SetBounds(80, 28, 200, 26);
            this.txtServerIP.Text = "192.168.10.119";
            this.lblServerPort.SetBounds(300, 30, 50, 22);
            this.lblServerPort.Text = "Port";
            this.txtServerPort.SetBounds(355, 28, 80, 26);
            this.txtServerPort.Text = "50001";

            // grpInspection
            this.grpInspection.ForeColor = System.Drawing.Color.White;
            this.grpInspection.Location = new System.Drawing.Point(10, 110);
            this.grpInspection.Size = new System.Drawing.Size(560, 90);
            this.grpInspection.Text = "검사 설정";
            this.grpInspection.Controls.Add(this.lblDirection);
            this.grpInspection.Controls.Add(this.cboDirection);
            this.grpInspection.Controls.Add(this.lblBeamOrder);
            this.grpInspection.Controls.Add(this.cboBeamOrder);

            this.lblDirection.SetBounds(15, 35, 80, 22);
            this.lblDirection.Text = "측정 방향";
            this.cboDirection.SetBounds(100, 32, 120, 26);
            this.cboDirection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDirection.Items.AddRange(new object[] { "좌→우", "우→좌" });
            this.cboDirection.SelectedIndex = 0;
            this.lblBeamOrder.SetBounds(260, 35, 80, 22);
            this.lblBeamOrder.Text = "빔 순서";
            this.cboBeamOrder.SetBounds(345, 32, 120, 26);
            this.cboBeamOrder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBeamOrder.Items.AddRange(new object[] { "상향등 우선", "하향등 우선" });
            this.cboBeamOrder.SelectedIndex = 0;

            // btnSave
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(0, 100, 180);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(450, 220);
            this.btnSave.Size = new System.Drawing.Size(120, 35);
            this.btnSave.Text = "저장";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // tabModel
            this.tabModel.Text = "모델 파라미터";
            this.tabModel.BackColor = System.Drawing.Color.FromArgb(45, 45, 45);
            this.tabModel.Controls.Add(this.lstModels);
            this.tabModel.Controls.Add(this.grpModelParam);
            this.tabModel.Controls.Add(this.btnModelAdd);
            this.tabModel.Controls.Add(this.btnModelSave);
            this.tabModel.Controls.Add(this.btnModelDelete);

            // lstModels
            this.lstModels.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.lstModels.ForeColor = System.Drawing.Color.White;
            this.lstModels.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lstModels.Location = new System.Drawing.Point(10, 10);
            this.lstModels.Size = new System.Drawing.Size(160, 280);
            this.lstModels.SelectedIndexChanged += new System.EventHandler(this.lstModels_SelectedIndexChanged);

            // grpModelParam
            this.grpModelParam.ForeColor = System.Drawing.Color.White;
            this.grpModelParam.Location = new System.Drawing.Point(180, 10);
            this.grpModelParam.Size = new System.Drawing.Size(390, 280);
            this.grpModelParam.Text = "파라미터";
            this.grpModelParam.Controls.Add(this.lblModelName);
            this.grpModelParam.Controls.Add(this.txtModelName);
            this.grpModelParam.Controls.Add(this.lblExposure);
            this.grpModelParam.Controls.Add(this.txtExposure);
            this.grpModelParam.Controls.Add(this.lblHandle);
            this.grpModelParam.Controls.Add(this.cboHandle);
            this.grpModelParam.Controls.Add(this.lblCutoffAlg);
            this.grpModelParam.Controls.Add(this.cboCutoffAlg);

            this.lblModelName.SetBounds(15, 30, 80, 22);
            this.lblModelName.Text = "모델명";
            this.txtModelName.SetBounds(100, 28, 270, 26);
            this.lblExposure.SetBounds(15, 65, 80, 22);
            this.lblExposure.Text = "노출 시간";
            this.txtExposure.SetBounds(100, 63, 120, 26);
            this.lblHandle.SetBounds(15, 100, 80, 22);
            this.lblHandle.Text = "핸들 위치";
            this.cboHandle.SetBounds(100, 98, 120, 26);
            this.cboHandle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHandle.Items.AddRange(new object[] { "좌", "우" });
            this.cboHandle.SelectedIndex = 0;
            this.lblCutoffAlg.SetBounds(15, 135, 80, 22);
            this.lblCutoffAlg.Text = "컷오프";
            this.cboCutoffAlg.SetBounds(100, 133, 120, 26);
            this.cboCutoffAlg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCutoffAlg.Items.AddRange(new object[] { "None", "Edge", "Fog", "Combined" });
            this.cboCutoffAlg.SelectedIndex = 1;

            // buttons
            this.btnModelAdd.BackColor = System.Drawing.Color.FromArgb(0, 100, 0);
            this.btnModelAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModelAdd.ForeColor = System.Drawing.Color.White;
            this.btnModelAdd.Location = new System.Drawing.Point(180, 300);
            this.btnModelAdd.Size = new System.Drawing.Size(100, 32);
            this.btnModelAdd.Text = "추가";
            this.btnModelAdd.Click += new System.EventHandler(this.btnModelAdd_Click);

            this.btnModelSave.BackColor = System.Drawing.Color.FromArgb(0, 100, 180);
            this.btnModelSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModelSave.ForeColor = System.Drawing.Color.White;
            this.btnModelSave.Location = new System.Drawing.Point(290, 300);
            this.btnModelSave.Size = new System.Drawing.Size(100, 32);
            this.btnModelSave.Text = "저장";
            this.btnModelSave.Click += new System.EventHandler(this.btnModelSave_Click);

            this.btnModelDelete.BackColor = System.Drawing.Color.FromArgb(180, 0, 0);
            this.btnModelDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModelDelete.ForeColor = System.Drawing.Color.White;
            this.btnModelDelete.Location = new System.Drawing.Point(400, 300);
            this.btnModelDelete.Size = new System.Drawing.Size(100, 32);
            this.btnModelDelete.Text = "삭제";
            this.btnModelDelete.Click += new System.EventHandler(this.btnModelDelete_Click);

            // Frm_ConfigSetting
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.ClientSize = new System.Drawing.Size(600, 380);
            this.Controls.Add(this.tabControl);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "설정";
            this.tabControl.ResumeLayout(false);
            this.tabSetting.ResumeLayout(false);
            this.tabModel.ResumeLayout(false);
            this.grpServer.ResumeLayout(false);
            this.grpServer.PerformLayout();
            this.grpInspection.ResumeLayout(false);
            this.grpModelParam.ResumeLayout(false);
            this.grpModelParam.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabSetting;
        private System.Windows.Forms.TabPage tabModel;
        private System.Windows.Forms.GroupBox grpServer;
        private System.Windows.Forms.Label lblServerIP;
        private System.Windows.Forms.TextBox txtServerIP;
        private System.Windows.Forms.Label lblServerPort;
        private System.Windows.Forms.TextBox txtServerPort;
        private System.Windows.Forms.GroupBox grpInspection;
        private System.Windows.Forms.Label lblDirection;
        private System.Windows.Forms.ComboBox cboDirection;
        private System.Windows.Forms.Label lblBeamOrder;
        private System.Windows.Forms.ComboBox cboBeamOrder;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ListBox lstModels;
        private System.Windows.Forms.GroupBox grpModelParam;
        private System.Windows.Forms.Label lblModelName;
        private System.Windows.Forms.TextBox txtModelName;
        private System.Windows.Forms.Label lblExposure;
        private System.Windows.Forms.TextBox txtExposure;
        private System.Windows.Forms.Label lblHandle;
        private System.Windows.Forms.ComboBox cboHandle;
        private System.Windows.Forms.Label lblCutoffAlg;
        private System.Windows.Forms.ComboBox cboCutoffAlg;
        private System.Windows.Forms.Button btnModelAdd;
        private System.Windows.Forms.Button btnModelSave;
        private System.Windows.Forms.Button btnModelDelete;
    }
}
