namespace KI_HLADAS
{
    partial class Frm_RunTarget
    {
        private System.ComponentModel.IContainer components = null;

        // Info
        private System.Windows.Forms.Panel   panelInfo;
        private System.Windows.Forms.Label   lblModelCaption;
        private System.Windows.Forms.Label   lblModel;
        private System.Windows.Forms.Label   lblLampCaption;
        private System.Windows.Forms.Label   lblLamp;

        // Measure info
        private System.Windows.Forms.Panel   panelMeasure;
        private System.Windows.Forms.Label   lblMeasureCaption;
        private System.Windows.Forms.Label   lblMeasure;
        private System.Windows.Forms.Label   lblToleranceCaption;
        private System.Windows.Forms.Label   lblTolerance;

        // Compass
        private System.Windows.Forms.Panel   panelCompass;
        private System.Windows.Forms.Label   lblDirU;
        private System.Windows.Forms.Label   lblDirD;
        private System.Windows.Forms.Label   lblDirL;
        private System.Windows.Forms.Label   lblDirR;
        private System.Windows.Forms.TextBox txt_U;
        private System.Windows.Forms.TextBox txt_D;
        private System.Windows.Forms.TextBox txt_L;
        private System.Windows.Forms.TextBox txt_R;
        private System.Windows.Forms.Label   lblCenter;

        // Bottom
        private System.Windows.Forms.Panel   panelBottom;
        private System.Windows.Forms.Label   lblPassword;
        private System.Windows.Forms.TextBox txt_pw;
        private System.Windows.Forms.Button  btn_Apply;
        private System.Windows.Forms.Button  btn_Close;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelInfo          = new System.Windows.Forms.Panel();
            this.lblModelCaption    = new System.Windows.Forms.Label();
            this.lblModel           = new System.Windows.Forms.Label();
            this.lblLampCaption     = new System.Windows.Forms.Label();
            this.lblLamp            = new System.Windows.Forms.Label();
            this.panelMeasure       = new System.Windows.Forms.Panel();
            this.lblMeasureCaption  = new System.Windows.Forms.Label();
            this.lblMeasure         = new System.Windows.Forms.Label();
            this.lblToleranceCaption= new System.Windows.Forms.Label();
            this.lblTolerance       = new System.Windows.Forms.Label();
            this.panelCompass       = new System.Windows.Forms.Panel();
            this.lblDirU            = new System.Windows.Forms.Label();
            this.lblDirD            = new System.Windows.Forms.Label();
            this.lblDirL            = new System.Windows.Forms.Label();
            this.lblDirR            = new System.Windows.Forms.Label();
            this.txt_U              = new System.Windows.Forms.TextBox();
            this.txt_D              = new System.Windows.Forms.TextBox();
            this.txt_L              = new System.Windows.Forms.TextBox();
            this.txt_R              = new System.Windows.Forms.TextBox();
            this.lblCenter          = new System.Windows.Forms.Label();
            this.panelBottom        = new System.Windows.Forms.Panel();
            this.lblPassword        = new System.Windows.Forms.Label();
            this.txt_pw             = new System.Windows.Forms.TextBox();
            this.btn_Apply          = new System.Windows.Forms.Button();
            this.btn_Close          = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // ──────────────────────────────────────────
            // panelInfo
            // ──────────────────────────────────────────
            this.panelInfo.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.panelInfo.Location  = new System.Drawing.Point(10, 10);
            this.panelInfo.Size      = new System.Drawing.Size(460, 82);
            this.panelInfo.BorderStyle = System.Windows.Forms.BorderStyle.None;

            this.lblModelCaption.Text      = "모 델";
            this.lblModelCaption.ForeColor = System.Drawing.Color.FromArgb(160, 160, 160);
            this.lblModelCaption.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.lblModelCaption.Location  = new System.Drawing.Point(16, 10);
            this.lblModelCaption.Size      = new System.Drawing.Size(46, 18);

            this.lblModel.Text      = "";
            this.lblModel.ForeColor = System.Drawing.Color.White;
            this.lblModel.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblModel.Location  = new System.Drawing.Point(68, 6);
            this.lblModel.Size      = new System.Drawing.Size(376, 26);

            this.lblLampCaption.Text      = "램 프";
            this.lblLampCaption.ForeColor = System.Drawing.Color.FromArgb(160, 160, 160);
            this.lblLampCaption.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLampCaption.Location  = new System.Drawing.Point(16, 46);
            this.lblLampCaption.Size      = new System.Drawing.Size(46, 18);

            this.lblLamp.Text      = "";
            this.lblLamp.ForeColor = System.Drawing.Color.FromArgb(30, 144, 255);
            this.lblLamp.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblLamp.Location  = new System.Drawing.Point(68, 42);
            this.lblLamp.Size      = new System.Drawing.Size(376, 26);

            this.panelInfo.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblModelCaption, lblModel, lblLampCaption, lblLamp });

            // ──────────────────────────────────────────
            // panelMeasure
            // ──────────────────────────────────────────
            this.panelMeasure.BackColor = System.Drawing.Color.FromArgb(37, 37, 40);
            this.panelMeasure.Location  = new System.Drawing.Point(10, 102);
            this.panelMeasure.Size      = new System.Drawing.Size(460, 72);

            this.lblMeasureCaption.Text      = "현재 측정값";
            this.lblMeasureCaption.ForeColor = System.Drawing.Color.FromArgb(140, 140, 140);
            this.lblMeasureCaption.Font      = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMeasureCaption.Location  = new System.Drawing.Point(16, 8);
            this.lblMeasureCaption.Size      = new System.Drawing.Size(74, 16);

            this.lblMeasure.Text      = "—";
            this.lblMeasure.ForeColor = System.Drawing.Color.FromArgb(0, 200, 150);
            this.lblMeasure.Font      = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Bold);
            this.lblMeasure.Location  = new System.Drawing.Point(96, 4);
            this.lblMeasure.Size      = new System.Drawing.Size(356, 22);

            this.lblToleranceCaption.Text      = "허 용 범 위";
            this.lblToleranceCaption.ForeColor = System.Drawing.Color.FromArgb(140, 140, 140);
            this.lblToleranceCaption.Font      = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblToleranceCaption.Location  = new System.Drawing.Point(16, 38);
            this.lblToleranceCaption.Size      = new System.Drawing.Size(74, 16);

            this.lblTolerance.Text      = "—";
            this.lblTolerance.ForeColor = System.Drawing.Color.FromArgb(255, 200, 80);
            this.lblTolerance.Font      = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Bold);
            this.lblTolerance.Location  = new System.Drawing.Point(96, 34);
            this.lblTolerance.Size      = new System.Drawing.Size(356, 22);

            this.panelMeasure.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblMeasureCaption, lblMeasure, lblToleranceCaption, lblTolerance });

            // ──────────────────────────────────────────
            // panelCompass  (나침반 레이아웃)
            //   compass center: (230, 108) relative to panel
            // ──────────────────────────────────────────
            this.panelCompass.BackColor = System.Drawing.Color.FromArgb(28, 28, 30);
            this.panelCompass.Location  = new System.Drawing.Point(10, 184);
            this.panelCompass.Size      = new System.Drawing.Size(460, 220);
            this.panelCompass.Paint    += new System.Windows.Forms.PaintEventHandler(this.panelCompass_Paint);

            // 방향 레이블 스타일 헬퍼
            System.Drawing.Font dirFont = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            System.Drawing.Color dirColor = System.Drawing.Color.FromArgb(160, 160, 160);

            this.lblDirU.Text      = "상  ▲";
            this.lblDirU.ForeColor = dirColor;
            this.lblDirU.Font      = dirFont;
            this.lblDirU.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDirU.Location  = new System.Drawing.Point(165, 4);
            this.lblDirU.Size      = new System.Drawing.Size(130, 20);

            this.txt_U.Location  = new System.Drawing.Point(165, 26);
            this.txt_U.Size      = new System.Drawing.Size(130, 34);

            this.lblDirL.Text      = "◄  좌";
            this.lblDirL.ForeColor = dirColor;
            this.lblDirL.Font      = dirFont;
            this.lblDirL.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDirL.Location  = new System.Drawing.Point(4, 86);
            this.lblDirL.Size      = new System.Drawing.Size(70, 20);

            this.txt_L.Location  = new System.Drawing.Point(4, 108);
            this.txt_L.Size      = new System.Drawing.Size(130, 34);

            this.lblCenter.Text      = "✛";
            this.lblCenter.ForeColor = System.Drawing.Color.FromArgb(15, 108, 189);
            this.lblCenter.Font      = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblCenter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCenter.Location  = new System.Drawing.Point(181, 86);
            this.lblCenter.Size      = new System.Drawing.Size(98, 50);

            this.lblDirR.Text      = "우  ►";
            this.lblDirR.ForeColor = dirColor;
            this.lblDirR.Font      = dirFont;
            this.lblDirR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDirR.Location  = new System.Drawing.Point(386, 86);
            this.lblDirR.Size      = new System.Drawing.Size(70, 20);

            this.txt_R.Location  = new System.Drawing.Point(326, 108);
            this.txt_R.Size      = new System.Drawing.Size(130, 34);

            this.lblDirD.Text      = "▼  하";
            this.lblDirD.ForeColor = dirColor;
            this.lblDirD.Font      = dirFont;
            this.lblDirD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDirD.Location  = new System.Drawing.Point(165, 152);
            this.lblDirD.Size      = new System.Drawing.Size(130, 20);

            this.txt_D.Location  = new System.Drawing.Point(165, 174);
            this.txt_D.Size      = new System.Drawing.Size(130, 34);

            // 텍스트박스 공통 스타일
            System.Drawing.Font editFont = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);

            this.txt_U.BackColor   = System.Drawing.Color.FromArgb(20, 20, 22);
            this.txt_U.ForeColor   = System.Drawing.Color.White;
            this.txt_U.Font        = editFont;
            this.txt_U.TextAlign   = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_U.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.txt_D.BackColor   = System.Drawing.Color.FromArgb(20, 20, 22);
            this.txt_D.ForeColor   = System.Drawing.Color.White;
            this.txt_D.Font        = editFont;
            this.txt_D.TextAlign   = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_D.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.txt_L.BackColor   = System.Drawing.Color.FromArgb(20, 20, 22);
            this.txt_L.ForeColor   = System.Drawing.Color.White;
            this.txt_L.Font        = editFont;
            this.txt_L.TextAlign   = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_L.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.txt_R.BackColor   = System.Drawing.Color.FromArgb(20, 20, 22);
            this.txt_R.ForeColor   = System.Drawing.Color.White;
            this.txt_R.Font        = editFont;
            this.txt_R.TextAlign   = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_R.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.panelCompass.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblDirU, txt_U,
                lblDirL, txt_L,
                lblCenter,
                lblDirR, txt_R,
                lblDirD, txt_D });

            // ──────────────────────────────────────────
            // panelBottom
            // ──────────────────────────────────────────
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.panelBottom.Location  = new System.Drawing.Point(10, 414);
            this.panelBottom.Size      = new System.Drawing.Size(460, 64);

            this.lblPassword.Text      = "비밀번호";
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(160, 160, 160);
            this.lblPassword.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPassword.Location  = new System.Drawing.Point(12, 22);
            this.lblPassword.Size      = new System.Drawing.Size(56, 18);

            this.txt_pw.Location     = new System.Drawing.Point(74, 18);
            this.txt_pw.Size         = new System.Drawing.Size(120, 26);
            this.txt_pw.PasswordChar = '*';
            this.txt_pw.BackColor    = System.Drawing.Color.FromArgb(20, 20, 22);
            this.txt_pw.ForeColor    = System.Drawing.Color.White;
            this.txt_pw.Font         = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_pw.BorderStyle  = System.Windows.Forms.BorderStyle.FixedSingle;

            this.btn_Apply.Text      = "적  용";
            this.btn_Apply.Location  = new System.Drawing.Point(254, 14);
            this.btn_Apply.Size      = new System.Drawing.Size(90, 36);
            this.btn_Apply.Font      = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Apply.BackColor = System.Drawing.Color.FromArgb(15, 108, 189);
            this.btn_Apply.ForeColor = System.Drawing.Color.White;
            this.btn_Apply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Apply.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(10, 95, 168);
            this.btn_Apply.Click    += new System.EventHandler(this.btn_Apply_Click);

            this.btn_Close.Text      = "닫  기";
            this.btn_Close.Location  = new System.Drawing.Point(356, 14);
            this.btn_Close.Size      = new System.Drawing.Size(90, 36);
            this.btn_Close.Font      = new System.Drawing.Font("Segoe UI", 10F);
            this.btn_Close.BackColor = System.Drawing.Color.FromArgb(70, 70, 75);
            this.btn_Close.ForeColor = System.Drawing.Color.White;
            this.btn_Close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Close.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(90, 90, 95);
            this.btn_Close.Click    += new System.EventHandler(this.btn_Close_Click);

            this.panelBottom.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblPassword, txt_pw, btn_Apply, btn_Close });

            // ──────────────────────────────────────────
            // Form
            // ──────────────────────────────────────────
            this.ClientSize        = new System.Drawing.Size(480, 488);
            this.BackColor         = System.Drawing.Color.FromArgb(25, 25, 27);
            this.Text              = "런타겟";
            this.FormBorderStyle   = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition     = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.MaximizeBox       = false;
            this.MinimizeBox       = false;
            this.Font              = new System.Drawing.Font("Segoe UI", 9F);
            this.KeyPreview        = true;
            this.Name              = "Frm_RunTarget";
            this.Load             += new System.EventHandler(this.Frm_RunTarget_Load);

            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                panelInfo, panelMeasure, panelCompass, panelBottom });

            this.ResumeLayout(false);
        }

        private void panelCompass_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            // 십자선 가이드 (중심 230, 108)
            var g   = e.Graphics;
            var pen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(50, 50, 55), 1);
            g.DrawLine(pen, 230, 0, 230, 220);
            g.DrawLine(pen, 0, 108, 460, 108);
            pen.Dispose();
        }
    }
}
