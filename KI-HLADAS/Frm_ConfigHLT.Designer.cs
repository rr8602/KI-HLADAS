namespace KI_HLADAS
{
    partial class Frm_ConfigHLT
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabConfig = new System.Windows.Forms.TabPage();
            this.tabStdData = new System.Windows.Forms.TabPage();
            this.tabModelParam = new System.Windows.Forms.TabPage();
            this.lblIP = new System.Windows.Forms.Label();
            this.txtIP = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.lblPriority = new System.Windows.Forms.Label();
            this.cboPriority = new System.Windows.Forms.ComboBox();
            this.lblModelNMConfig = new System.Windows.Forms.Label();
            this.txtModelNM = new System.Windows.Forms.TextBox();
            this.lblDisplayType = new System.Windows.Forms.Label();
            this.cboDisplayType = new System.Windows.Forms.ComboBox();
            this.btnSaveConfig = new System.Windows.Forms.Button();
            this.lstStdModels = new System.Windows.Forms.ListBox();
            this.txtStdModelNM = new System.Windows.Forms.TextBox();
            this.lblStdModelNM = new System.Windows.Forms.Label();
            this.grpHighCD = new System.Windows.Forms.GroupBox();
            this.txtH_CD_1DS = new System.Windows.Forms.TextBox();
            this.txtH_CD_2DS = new System.Windows.Forms.TextBox();
            this.txtH_CD_4DS = new System.Windows.Forms.TextBox();
            this.grpHighAngle = new System.Windows.Forms.GroupBox();
            this.txtH_AN_L_U = new System.Windows.Forms.TextBox();
            this.txtH_AN_L_D = new System.Windows.Forms.TextBox();
            this.txtH_AN_L_L = new System.Windows.Forms.TextBox();
            this.txtH_AN_L_R = new System.Windows.Forms.TextBox();
            this.txtH_AN_R_U = new System.Windows.Forms.TextBox();
            this.txtH_AN_R_D = new System.Windows.Forms.TextBox();
            this.txtH_AN_R_L = new System.Windows.Forms.TextBox();
            this.txtH_AN_R_R = new System.Windows.Forms.TextBox();
            this.grpLowCD = new System.Windows.Forms.GroupBox();
            this.txtL_CD_MAX = new System.Windows.Forms.TextBox();
            this.txtL_CD_MIN = new System.Windows.Forms.TextBox();
            this.grpLowAngle = new System.Windows.Forms.GroupBox();
            this.txtL_AN_L_U = new System.Windows.Forms.TextBox();
            this.txtL_AN_L_D = new System.Windows.Forms.TextBox();
            this.txtL_AN_H_U = new System.Windows.Forms.TextBox();
            this.txtL_AN_H_D = new System.Windows.Forms.TextBox();
            this.btnStdAdd = new System.Windows.Forms.Button();
            this.btnStdEdit = new System.Windows.Forms.Button();
            this.btnStdDel = new System.Windows.Forms.Button();
            this.lstModelParams = new System.Windows.Forms.ListBox();
            this.txtMdlModelNM = new System.Windows.Forms.TextBox();
            this.lblMdlModelNM = new System.Windows.Forms.Label();
            this.txtA_HP_CNT = new System.Windows.Forms.TextBox();
            this.txtA_HP_THE = new System.Windows.Forms.TextBox();
            this.txtM_HP_CNT = new System.Windows.Forms.TextBox();
            this.txtM_HP_THE = new System.Windows.Forms.TextBox();
            this.txtM_CL_CNT = new System.Windows.Forms.TextBox();
            this.txtM_CL_THE = new System.Windows.Forms.TextBox();
            this.txtM_OFF_XL = new System.Windows.Forms.TextBox();
            this.txtM_OFF_YL = new System.Windows.Forms.TextBox();
            this.txtM_OFF_XR = new System.Windows.Forms.TextBox();
            this.txtM_OFF_YR = new System.Windows.Forms.TextBox();
            this.txtM_EXPOSU = new System.Windows.Forms.TextBox();
            this.txtA_EXPOSU = new System.Windows.Forms.TextBox();
            this.btnMdlAdd = new System.Windows.Forms.Button();
            this.btnMdlEdit = new System.Windows.Forms.Button();
            this.btnMdlDel = new System.Windows.Forms.Button();
            this.lblMdlAHPCNT = new System.Windows.Forms.Label();
            this.lblMdlAHPTHE = new System.Windows.Forms.Label();
            this.lblMdlMHPCNT = new System.Windows.Forms.Label();
            this.lblMdlMHPTHE = new System.Windows.Forms.Label();
            this.lblMdlMCLCNT = new System.Windows.Forms.Label();
            this.lblMdlMCLTHE = new System.Windows.Forms.Label();
            this.lblMdlMOFFXL = new System.Windows.Forms.Label();
            this.lblMdlMOFFYL = new System.Windows.Forms.Label();
            this.lblMdlMOFFXR = new System.Windows.Forms.Label();
            this.lblMdlMOFFYR = new System.Windows.Forms.Label();
            this.lblMdlMEXPOSU = new System.Windows.Forms.Label();
            this.lblMdlAEXPOSU = new System.Windows.Forms.Label();
            this.tabMain.SuspendLayout();
            this.tabConfig.SuspendLayout();
            this.tabStdData.SuspendLayout();
            this.tabModelParam.SuspendLayout();
            this.SuspendLayout();
            //
            // tabMain
            //
            this.tabMain.Controls.Add(this.tabConfig);
            this.tabMain.Controls.Add(this.tabStdData);
            this.tabMain.Controls.Add(this.tabModelParam);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.tabMain.Location = new System.Drawing.Point(0, 0);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(900, 700);
            this.tabMain.TabIndex = 0;
            //
            // tabConfig
            //
            this.tabConfig.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.tabConfig.Name = "tabConfig";
            this.tabConfig.Padding = new System.Windows.Forms.Padding(10);
            this.tabConfig.Text = "기본 설정";
            //
            // tabStdData
            //
            this.tabStdData.AutoScroll = true;
            this.tabStdData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.tabStdData.Name = "tabStdData";
            this.tabStdData.Padding = new System.Windows.Forms.Padding(10);
            this.tabStdData.Text = "판정 기준";
            //
            // tabModelParam
            //
            this.tabModelParam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.tabModelParam.Name = "tabModelParam";
            this.tabModelParam.Padding = new System.Windows.Forms.Padding(10);
            this.tabModelParam.Text = "모델 파라미터";
            //
            // Frm_ConfigHLT
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.ClientSize = new System.Drawing.Size(900, 700);
            this.Controls.Add(this.tabMain);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Frm_ConfigHLT";
            this.Text = "HLT Config";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Frm_ConfigHLT_FormClosing);
            this.Load += new System.EventHandler(this.Frm_ConfigHLT_Load);
            this.tabMain.ResumeLayout(false);
            this.tabConfig.ResumeLayout(false);
            this.tabStdData.ResumeLayout(false);
            this.tabModelParam.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        /// <summary>
        /// 상세 UI 레이아웃 (Designer에서 분리 — 커스텀 헬퍼 메서드 사용)
        /// </summary>
        private void InitializeUI()
        {
            System.Drawing.Font lblFont = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            System.Drawing.Font txtFont = new System.Drawing.Font("맑은 고딕", 10F);

            // ========== Config 탭 내부 ==========
            int cY = 20;

            SetupLabel(this.lblIP, "서버 IP:", 20, cY, 100, 25, lblFont, this.tabConfig);
            SetupTextBox(this.txtIP, 130, cY, 200, txtFont, this.tabConfig);
            cY += 40;
            SetupLabel(this.lblPort, "서버 Port:", 20, cY, 100, 25, lblFont, this.tabConfig);
            SetupTextBox(this.txtPort, 130, cY, 100, txtFont, this.tabConfig);
            cY += 40;
            SetupLabel(this.lblPriority, "측정 우선순위:", 20, cY, 120, 25, lblFont, this.tabConfig);
            this.cboPriority.Location = new System.Drawing.Point(150, cY);
            this.cboPriority.Size = new System.Drawing.Size(150, 28);
            this.cboPriority.Font = txtFont;
            this.cboPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPriority.Items.AddRange(new object[] { "좌측 우선 (0)", "우측 우선 (1)" });
            this.cboPriority.SelectedIndex = 0;
            this.cboPriority.Name = "cboPriority";
            this.tabConfig.Controls.Add(this.cboPriority);
            cY += 40;
            SetupLabel(this.lblDisplayType, "표시 단위:", 20, cY, 120, 25, lblFont, this.tabConfig);
            this.cboDisplayType.Location = new System.Drawing.Point(150, cY);
            this.cboDisplayType.Size = new System.Drawing.Size(150, 28);
            this.cboDisplayType.Font = txtFont;
            this.cboDisplayType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDisplayType.Items.AddRange(new object[] { "도분 (°')", "cm" });
            this.cboDisplayType.SelectedIndex = 0;
            this.cboDisplayType.Name = "cboDisplayType";
            this.tabConfig.Controls.Add(this.cboDisplayType);
            cY += 40;
            SetupLabel(this.lblModelNMConfig, "기본 모델:", 20, cY, 120, 25, lblFont, this.tabConfig);
            SetupTextBox(this.txtModelNM, 150, cY, 150, txtFont, this.tabConfig);
            cY += 50;
            this.btnSaveConfig.Text = "설정 저장";
            this.btnSaveConfig.Location = new System.Drawing.Point(20, cY);
            this.btnSaveConfig.Size = new System.Drawing.Size(150, 40);
            this.btnSaveConfig.Font = lblFont;
            this.btnSaveConfig.ForeColor = System.Drawing.Color.White;
            this.btnSaveConfig.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnSaveConfig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveConfig.FlatAppearance.BorderSize = 0;
            this.btnSaveConfig.Name = "btnSaveConfig";
            this.btnSaveConfig.Click += new System.EventHandler(this.btnSaveConfig_Click);
            this.tabConfig.Controls.Add(this.btnSaveConfig);

            // ========== StdData 탭 내부 ==========
            this.lstStdModels.Location = new System.Drawing.Point(10, 10);
            this.lstStdModels.Size = new System.Drawing.Size(150, 300);
            this.lstStdModels.Font = txtFont;
            this.lstStdModels.BackColor = System.Drawing.Color.FromArgb(30, 30, 33);
            this.lstStdModels.ForeColor = System.Drawing.Color.White;
            this.lstStdModels.Name = "lstStdModels";
            this.lstStdModels.SelectedIndexChanged += new System.EventHandler(this.lstStdModels_SelectedIndexChanged);
            this.tabStdData.Controls.Add(this.lstStdModels);

            int sX = 180, sY = 10;
            SetupLabel(this.lblStdModelNM, "모델명:", sX, sY, 60, 25, lblFont, this.tabStdData);
            SetupTextBox(this.txtStdModelNM, sX + 65, sY, 150, txtFont, this.tabStdData);
            sY += 35;

            // HIGH CD
            this.grpHighCD.Text = "HIGH CD";
            this.grpHighCD.Location = new System.Drawing.Point(sX, sY);
            this.grpHighCD.Size = new System.Drawing.Size(350, 60);
            this.grpHighCD.ForeColor = System.Drawing.Color.Yellow;
            this.grpHighCD.Font = lblFont;
            this.grpHighCD.Name = "grpHighCD";
            this.tabStdData.Controls.Add(this.grpHighCD);
            SetupTextBoxInGroup(this.txtH_CD_1DS, 10, 25, 100, "1DS", this.grpHighCD);
            SetupTextBoxInGroup(this.txtH_CD_2DS, 120, 25, 100, "2DS", this.grpHighCD);
            SetupTextBoxInGroup(this.txtH_CD_4DS, 230, 25, 100, "4DS", this.grpHighCD);
            sY += 70;

            // HIGH Angle
            this.grpHighAngle.Text = "HIGH Angle (좌 U/D/L/R | 우 U/D/L/R)";
            this.grpHighAngle.Location = new System.Drawing.Point(sX, sY);
            this.grpHighAngle.Size = new System.Drawing.Size(520, 60);
            this.grpHighAngle.ForeColor = System.Drawing.Color.Yellow;
            this.grpHighAngle.Font = lblFont;
            this.grpHighAngle.Name = "grpHighAngle";
            this.tabStdData.Controls.Add(this.grpHighAngle);
            SetupTextBoxInGroup(this.txtH_AN_L_U, 10, 25, 55, "", this.grpHighAngle);
            SetupTextBoxInGroup(this.txtH_AN_L_D, 70, 25, 55, "", this.grpHighAngle);
            SetupTextBoxInGroup(this.txtH_AN_L_L, 130, 25, 55, "", this.grpHighAngle);
            SetupTextBoxInGroup(this.txtH_AN_L_R, 190, 25, 55, "", this.grpHighAngle);
            SetupTextBoxInGroup(this.txtH_AN_R_U, 270, 25, 55, "", this.grpHighAngle);
            SetupTextBoxInGroup(this.txtH_AN_R_D, 330, 25, 55, "", this.grpHighAngle);
            SetupTextBoxInGroup(this.txtH_AN_R_L, 390, 25, 55, "", this.grpHighAngle);
            SetupTextBoxInGroup(this.txtH_AN_R_R, 450, 25, 55, "", this.grpHighAngle);
            sY += 70;

            // LOW CD
            this.grpLowCD.Text = "LOW CD (MIN / MAX)";
            this.grpLowCD.Location = new System.Drawing.Point(sX, sY);
            this.grpLowCD.Size = new System.Drawing.Size(250, 60);
            this.grpLowCD.ForeColor = System.Drawing.Color.Cyan;
            this.grpLowCD.Font = lblFont;
            this.grpLowCD.Name = "grpLowCD";
            this.tabStdData.Controls.Add(this.grpLowCD);
            SetupTextBoxInGroup(this.txtL_CD_MIN, 10, 25, 100, "", this.grpLowCD);
            SetupTextBoxInGroup(this.txtL_CD_MAX, 120, 25, 100, "", this.grpLowCD);
            sY += 70;

            // LOW Angle
            this.grpLowAngle.Text = "LOW Angle (L_U/D | H_U/D)";
            this.grpLowAngle.Location = new System.Drawing.Point(sX, sY);
            this.grpLowAngle.Size = new System.Drawing.Size(300, 60);
            this.grpLowAngle.ForeColor = System.Drawing.Color.Cyan;
            this.grpLowAngle.Font = lblFont;
            this.grpLowAngle.Name = "grpLowAngle";
            this.tabStdData.Controls.Add(this.grpLowAngle);
            SetupTextBoxInGroup(this.txtL_AN_L_U, 10, 25, 60, "", this.grpLowAngle);
            SetupTextBoxInGroup(this.txtL_AN_L_D, 75, 25, 60, "", this.grpLowAngle);
            SetupTextBoxInGroup(this.txtL_AN_H_U, 155, 25, 60, "", this.grpLowAngle);
            SetupTextBoxInGroup(this.txtL_AN_H_D, 220, 25, 60, "", this.grpLowAngle);
            sY += 75;

            // StdData 버튼
            SetupButton(this.btnStdAdd, "추가", sX, sY, this.tabStdData, new System.EventHandler(this.btnStdAdd_Click));
            SetupButton(this.btnStdEdit, "수정", sX + 110, sY, this.tabStdData, new System.EventHandler(this.btnStdEdit_Click));
            SetupButton(this.btnStdDel, "삭제", sX + 220, sY, this.tabStdData, new System.EventHandler(this.btnStdDel_Click));
            this.btnStdDel.BackColor = System.Drawing.Color.FromArgb(180, 40, 40);

            // ========== ModelParam 탭 내부 ==========
            this.lstModelParams.Location = new System.Drawing.Point(10, 10);
            this.lstModelParams.Size = new System.Drawing.Size(150, 300);
            this.lstModelParams.Font = txtFont;
            this.lstModelParams.BackColor = System.Drawing.Color.FromArgb(30, 30, 33);
            this.lstModelParams.ForeColor = System.Drawing.Color.White;
            this.lstModelParams.Name = "lstModelParams";
            this.lstModelParams.SelectedIndexChanged += new System.EventHandler(this.lstModelParams_SelectedIndexChanged);
            this.tabModelParam.Controls.Add(this.lstModelParams);

            int mX = 180, mY = 10;
            SetupLabel(this.lblMdlModelNM, "모델명:", mX, mY, 60, 25, lblFont, this.tabModelParam);
            SetupTextBox(this.txtMdlModelNM, mX + 65, mY, 150, txtFont, this.tabModelParam);
            mY += 35;

            SetupLabelAndText("정대 HP Count:", this.lblMdlAHPCNT, this.txtA_HP_CNT, mX, ref mY, lblFont, txtFont, this.tabModelParam);
            SetupLabelAndText("정대 HP Threshold:", this.lblMdlAHPTHE, this.txtA_HP_THE, mX, ref mY, lblFont, txtFont, this.tabModelParam);
            SetupLabelAndText("측정 HP Count:", this.lblMdlMHPCNT, this.txtM_HP_CNT, mX, ref mY, lblFont, txtFont, this.tabModelParam);
            SetupLabelAndText("측정 HP Threshold:", this.lblMdlMHPTHE, this.txtM_HP_THE, mX, ref mY, lblFont, txtFont, this.tabModelParam);
            SetupLabelAndText("Cutoff Count:", this.lblMdlMCLCNT, this.txtM_CL_CNT, mX, ref mY, lblFont, txtFont, this.tabModelParam);
            SetupLabelAndText("Cutoff Threshold:", this.lblMdlMCLTHE, this.txtM_CL_THE, mX, ref mY, lblFont, txtFont, this.tabModelParam);
            SetupLabelAndText("Offset XL:", this.lblMdlMOFFXL, this.txtM_OFF_XL, mX, ref mY, lblFont, txtFont, this.tabModelParam);
            SetupLabelAndText("Offset YL:", this.lblMdlMOFFYL, this.txtM_OFF_YL, mX, ref mY, lblFont, txtFont, this.tabModelParam);
            SetupLabelAndText("Offset XR:", this.lblMdlMOFFXR, this.txtM_OFF_XR, mX, ref mY, lblFont, txtFont, this.tabModelParam);
            SetupLabelAndText("Offset YR:", this.lblMdlMOFFYR, this.txtM_OFF_YR, mX, ref mY, lblFont, txtFont, this.tabModelParam);
            SetupLabelAndText("측정 Exposure:", this.lblMdlMEXPOSU, this.txtM_EXPOSU, mX, ref mY, lblFont, txtFont, this.tabModelParam);
            SetupLabelAndText("정대 Exposure:", this.lblMdlAEXPOSU, this.txtA_EXPOSU, mX, ref mY, lblFont, txtFont, this.tabModelParam);
            mY += 10;

            SetupButton(this.btnMdlAdd, "추가", mX, mY, this.tabModelParam, new System.EventHandler(this.btnMdlAdd_Click));
            SetupButton(this.btnMdlEdit, "수정", mX + 110, mY, this.tabModelParam, new System.EventHandler(this.btnMdlEdit_Click));
            SetupButton(this.btnMdlDel, "삭제", mX + 220, mY, this.tabModelParam, new System.EventHandler(this.btnMdlDel_Click));
            this.btnMdlDel.BackColor = System.Drawing.Color.FromArgb(180, 40, 40);
        }

        // UI 헬퍼
        private void SetupLabel(System.Windows.Forms.Label lbl, string text, int x, int y, int w, int h,
            System.Drawing.Font font, System.Windows.Forms.Control parent)
        {
            lbl.Text = text;
            lbl.Location = new System.Drawing.Point(x, y);
            lbl.Size = new System.Drawing.Size(w, h);
            lbl.Font = font;
            lbl.ForeColor = System.Drawing.Color.White;
            parent.Controls.Add(lbl);
        }

        private void SetupTextBox(System.Windows.Forms.TextBox txt, int x, int y, int w,
            System.Drawing.Font font, System.Windows.Forms.Control parent)
        {
            txt.Location = new System.Drawing.Point(x, y);
            txt.Size = new System.Drawing.Size(w, 28);
            txt.Font = font;
            txt.BackColor = System.Drawing.Color.FromArgb(30, 30, 33);
            txt.ForeColor = System.Drawing.Color.White;
            parent.Controls.Add(txt);
        }

        private void SetupTextBoxInGroup(System.Windows.Forms.TextBox txt, int x, int y, int w,
            string name, System.Windows.Forms.GroupBox grp)
        {
            txt.Location = new System.Drawing.Point(x, y);
            txt.Size = new System.Drawing.Size(w, 25);
            txt.Font = new System.Drawing.Font("맑은 고딕", 9F);
            txt.BackColor = System.Drawing.Color.FromArgb(30, 30, 33);
            txt.ForeColor = System.Drawing.Color.White;
            txt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            grp.Controls.Add(txt);
        }

        private void SetupButton(System.Windows.Forms.Button btn, string text, int x, int y,
            System.Windows.Forms.Control parent, System.EventHandler handler)
        {
            btn.Text = text;
            btn.Location = new System.Drawing.Point(x, y);
            btn.Size = new System.Drawing.Size(100, 35);
            btn.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            btn.ForeColor = System.Drawing.Color.White;
            btn.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += handler;
            parent.Controls.Add(btn);
        }

        private void SetupLabelAndText(string labelText, System.Windows.Forms.Label lbl,
            System.Windows.Forms.TextBox txt, int x, ref int y,
            System.Drawing.Font lblFont, System.Drawing.Font txtFont, System.Windows.Forms.Control parent)
        {
            lbl.Text = labelText;
            lbl.Location = new System.Drawing.Point(x, y + 3);
            lbl.Size = new System.Drawing.Size(150, 25);
            lbl.Font = lblFont;
            lbl.ForeColor = System.Drawing.Color.White;
            parent.Controls.Add(lbl);

            txt.Location = new System.Drawing.Point(x + 155, y);
            txt.Size = new System.Drawing.Size(100, 28);
            txt.Font = txtFont;
            txt.BackColor = System.Drawing.Color.FromArgb(30, 30, 33);
            txt.ForeColor = System.Drawing.Color.White;
            parent.Controls.Add(txt);
            y += 33;
        }

        // TabControl
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabConfig;
        private System.Windows.Forms.TabPage tabStdData;
        private System.Windows.Forms.TabPage tabModelParam;

        // Config 탭
        private System.Windows.Forms.Label lblIP;
        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label lblPriority;
        private System.Windows.Forms.ComboBox cboPriority;
        private System.Windows.Forms.Label lblModelNMConfig;
        private System.Windows.Forms.TextBox txtModelNM;
        private System.Windows.Forms.Label lblDisplayType;
        private System.Windows.Forms.ComboBox cboDisplayType;
        private System.Windows.Forms.Button btnSaveConfig;

        // StdData 탭
        private System.Windows.Forms.ListBox lstStdModels;
        private System.Windows.Forms.TextBox txtStdModelNM;
        private System.Windows.Forms.Label lblStdModelNM;
        private System.Windows.Forms.GroupBox grpHighCD;
        private System.Windows.Forms.TextBox txtH_CD_1DS;
        private System.Windows.Forms.TextBox txtH_CD_2DS;
        private System.Windows.Forms.TextBox txtH_CD_4DS;
        private System.Windows.Forms.GroupBox grpHighAngle;
        private System.Windows.Forms.TextBox txtH_AN_L_U;
        private System.Windows.Forms.TextBox txtH_AN_L_D;
        private System.Windows.Forms.TextBox txtH_AN_L_L;
        private System.Windows.Forms.TextBox txtH_AN_L_R;
        private System.Windows.Forms.TextBox txtH_AN_R_U;
        private System.Windows.Forms.TextBox txtH_AN_R_D;
        private System.Windows.Forms.TextBox txtH_AN_R_L;
        private System.Windows.Forms.TextBox txtH_AN_R_R;
        private System.Windows.Forms.GroupBox grpLowCD;
        private System.Windows.Forms.TextBox txtL_CD_MAX;
        private System.Windows.Forms.TextBox txtL_CD_MIN;
        private System.Windows.Forms.GroupBox grpLowAngle;
        private System.Windows.Forms.TextBox txtL_AN_L_U;
        private System.Windows.Forms.TextBox txtL_AN_L_D;
        private System.Windows.Forms.TextBox txtL_AN_H_U;
        private System.Windows.Forms.TextBox txtL_AN_H_D;
        private System.Windows.Forms.Button btnStdAdd;
        private System.Windows.Forms.Button btnStdEdit;
        private System.Windows.Forms.Button btnStdDel;

        // ModelParam 탭
        private System.Windows.Forms.ListBox lstModelParams;
        private System.Windows.Forms.TextBox txtMdlModelNM;
        private System.Windows.Forms.Label lblMdlModelNM;
        private System.Windows.Forms.TextBox txtA_HP_CNT;
        private System.Windows.Forms.TextBox txtA_HP_THE;
        private System.Windows.Forms.TextBox txtM_HP_CNT;
        private System.Windows.Forms.TextBox txtM_HP_THE;
        private System.Windows.Forms.TextBox txtM_CL_CNT;
        private System.Windows.Forms.TextBox txtM_CL_THE;
        private System.Windows.Forms.TextBox txtM_OFF_XL;
        private System.Windows.Forms.TextBox txtM_OFF_YL;
        private System.Windows.Forms.TextBox txtM_OFF_XR;
        private System.Windows.Forms.TextBox txtM_OFF_YR;
        private System.Windows.Forms.TextBox txtM_EXPOSU;
        private System.Windows.Forms.TextBox txtA_EXPOSU;
        private System.Windows.Forms.Button btnMdlAdd;
        private System.Windows.Forms.Button btnMdlEdit;
        private System.Windows.Forms.Button btnMdlDel;

        // ModelParam 탭 라벨 (기존 SetupLabelAndText에서 동적 생성 → 필드로 분리)
        private System.Windows.Forms.Label lblMdlAHPCNT;
        private System.Windows.Forms.Label lblMdlAHPTHE;
        private System.Windows.Forms.Label lblMdlMHPCNT;
        private System.Windows.Forms.Label lblMdlMHPTHE;
        private System.Windows.Forms.Label lblMdlMCLCNT;
        private System.Windows.Forms.Label lblMdlMCLTHE;
        private System.Windows.Forms.Label lblMdlMOFFXL;
        private System.Windows.Forms.Label lblMdlMOFFYL;
        private System.Windows.Forms.Label lblMdlMOFFXR;
        private System.Windows.Forms.Label lblMdlMOFFYR;
        private System.Windows.Forms.Label lblMdlMEXPOSU;
        private System.Windows.Forms.Label lblMdlAEXPOSU;
    }
}
