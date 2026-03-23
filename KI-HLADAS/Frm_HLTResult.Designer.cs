namespace KI_HLADAS
{
    partial class Frm_HLTResult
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
            // ============================================================
            // 컨트롤 생성
            // ============================================================
            this.lblHighHeader = new System.Windows.Forms.Label();
            this.lblHighColItem = new System.Windows.Forms.Label();
            this.lblHighColLeft = new System.Windows.Forms.Label();
            this.lblHighColRight = new System.Windows.Forms.Label();
            this.lblHighItemCD = new System.Windows.Forms.Label();
            this.lblHighItemUD = new System.Windows.Forms.Label();
            this.lblHighItemLR = new System.Windows.Forms.Label();
            this.lblHighLCD = new System.Windows.Forms.Label();
            this.lblHighLUD = new System.Windows.Forms.Label();
            this.lblHighLLR = new System.Windows.Forms.Label();
            this.lblHighRCD = new System.Windows.Forms.Label();
            this.lblHighRUD = new System.Windows.Forms.Label();
            this.lblHighRLR = new System.Windows.Forms.Label();

            this.lblLowHeader = new System.Windows.Forms.Label();
            this.lblLowColItem = new System.Windows.Forms.Label();
            this.lblLowColLeft = new System.Windows.Forms.Label();
            this.lblLowColRight = new System.Windows.Forms.Label();
            this.lblLowItemCD = new System.Windows.Forms.Label();
            this.lblLowItemUD = new System.Windows.Forms.Label();
            this.lblLowItemLR = new System.Windows.Forms.Label();
            this.lblLowLCD = new System.Windows.Forms.Label();
            this.lblLowLUD = new System.Windows.Forms.Label();
            this.lblLowLLR = new System.Windows.Forms.Label();
            this.lblLowRCD = new System.Windows.Forms.Label();
            this.lblLowRUD = new System.Windows.Forms.Label();
            this.lblLowRLR = new System.Windows.Forms.Label();

            this.lblTotalResult = new System.Windows.Forms.Label();
            this.lstInfo = new System.Windows.Forms.ListBox();

            this.SuspendLayout();

            // ============================================================
            // 공통 스타일 (초기 위치/크기는 Resize에서 재계산)
            // ============================================================
            System.Drawing.Color bgDark = System.Drawing.Color.FromArgb(30, 30, 33);
            System.Drawing.Color bgSection = System.Drawing.Color.FromArgb(50, 50, 55);
            System.Drawing.Color bgHeader = System.Drawing.Color.FromArgb(40, 40, 44);
            System.Drawing.Color bgCell = System.Drawing.Color.FromArgb(25, 25, 28);
            System.Drawing.Font fontSection = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            System.Drawing.Font fontHeader = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            System.Drawing.Font fontItem = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            System.Drawing.Font fontValue = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            System.Drawing.Font fontTotal = new System.Drawing.Font("맑은 고딕", 32F, System.Drawing.FontStyle.Bold);
            System.Drawing.Font fontInfo = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);

            // --- HIGH 섹션 헤더 ---
            this.lblHighHeader.Font = fontSection;
            this.lblHighHeader.ForeColor = System.Drawing.Color.Yellow;
            this.lblHighHeader.BackColor = bgSection;
            this.lblHighHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHighHeader.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblHighHeader.Text = "상향등 (HIGH)";
            this.lblHighHeader.Name = "lblHighHeader";

            // --- HIGH 열 헤더 ---
            this.lblHighColItem.Font = fontHeader; this.lblHighColItem.ForeColor = System.Drawing.Color.LightGray;
            this.lblHighColItem.BackColor = bgHeader; this.lblHighColItem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighColItem.Text = "항목"; this.lblHighColItem.Name = "lblHighColItem";
            this.lblHighColLeft.Font = fontHeader; this.lblHighColLeft.ForeColor = System.Drawing.Color.White;
            this.lblHighColLeft.BackColor = bgHeader; this.lblHighColLeft.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighColLeft.Text = "◀ 좌측"; this.lblHighColLeft.Name = "lblHighColLeft";
            this.lblHighColRight.Font = fontHeader; this.lblHighColRight.ForeColor = System.Drawing.Color.White;
            this.lblHighColRight.BackColor = bgHeader; this.lblHighColRight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighColRight.Text = "우측 ▶"; this.lblHighColRight.Name = "lblHighColRight";

            // --- HIGH 데이터 행 항목 라벨 ---
            this.lblHighItemCD.Font = fontItem; this.lblHighItemCD.ForeColor = System.Drawing.Color.LightGray;
            this.lblHighItemCD.BackColor = bgDark; this.lblHighItemCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighItemCD.Text = "광도 (CD)"; this.lblHighItemCD.Name = "lblHighItemCD";
            this.lblHighItemUD.Font = fontItem; this.lblHighItemUD.ForeColor = System.Drawing.Color.LightGray;
            this.lblHighItemUD.BackColor = bgDark; this.lblHighItemUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighItemUD.Text = "상하 (UD)"; this.lblHighItemUD.Name = "lblHighItemUD";
            this.lblHighItemLR.Font = fontItem; this.lblHighItemLR.ForeColor = System.Drawing.Color.LightGray;
            this.lblHighItemLR.BackColor = bgDark; this.lblHighItemLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighItemLR.Text = "좌우 (LR)"; this.lblHighItemLR.Name = "lblHighItemLR";

            // --- HIGH 데이터 값 ---
            this.lblHighLCD.Font = fontValue; this.lblHighLCD.ForeColor = System.Drawing.Color.White;
            this.lblHighLCD.BackColor = bgCell; this.lblHighLCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighLCD.Text = "-"; this.lblHighLCD.Name = "lblHighLCD";
            this.lblHighLUD.Font = fontValue; this.lblHighLUD.ForeColor = System.Drawing.Color.White;
            this.lblHighLUD.BackColor = bgCell; this.lblHighLUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighLUD.Text = "-"; this.lblHighLUD.Name = "lblHighLUD";
            this.lblHighLLR.Font = fontValue; this.lblHighLLR.ForeColor = System.Drawing.Color.White;
            this.lblHighLLR.BackColor = bgCell; this.lblHighLLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighLLR.Text = "-"; this.lblHighLLR.Name = "lblHighLLR";
            this.lblHighRCD.Font = fontValue; this.lblHighRCD.ForeColor = System.Drawing.Color.White;
            this.lblHighRCD.BackColor = bgCell; this.lblHighRCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighRCD.Text = "-"; this.lblHighRCD.Name = "lblHighRCD";
            this.lblHighRUD.Font = fontValue; this.lblHighRUD.ForeColor = System.Drawing.Color.White;
            this.lblHighRUD.BackColor = bgCell; this.lblHighRUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighRUD.Text = "-"; this.lblHighRUD.Name = "lblHighRUD";
            this.lblHighRLR.Font = fontValue; this.lblHighRLR.ForeColor = System.Drawing.Color.White;
            this.lblHighRLR.BackColor = bgCell; this.lblHighRLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHighRLR.Text = "-"; this.lblHighRLR.Name = "lblHighRLR";

            // --- LOW 섹션 헤더 ---
            this.lblLowHeader.Font = fontSection;
            this.lblLowHeader.ForeColor = System.Drawing.Color.Cyan;
            this.lblLowHeader.BackColor = bgSection;
            this.lblLowHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLowHeader.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblLowHeader.Text = "하향등 (LOW)";
            this.lblLowHeader.Name = "lblLowHeader";

            // --- LOW 열 헤더 ---
            this.lblLowColItem.Font = fontHeader; this.lblLowColItem.ForeColor = System.Drawing.Color.LightGray;
            this.lblLowColItem.BackColor = bgHeader; this.lblLowColItem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowColItem.Text = "항목"; this.lblLowColItem.Name = "lblLowColItem";
            this.lblLowColLeft.Font = fontHeader; this.lblLowColLeft.ForeColor = System.Drawing.Color.White;
            this.lblLowColLeft.BackColor = bgHeader; this.lblLowColLeft.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowColLeft.Text = "◀ 좌측"; this.lblLowColLeft.Name = "lblLowColLeft";
            this.lblLowColRight.Font = fontHeader; this.lblLowColRight.ForeColor = System.Drawing.Color.White;
            this.lblLowColRight.BackColor = bgHeader; this.lblLowColRight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowColRight.Text = "우측 ▶"; this.lblLowColRight.Name = "lblLowColRight";

            // --- LOW 데이터 행 항목 라벨 ---
            this.lblLowItemCD.Font = fontItem; this.lblLowItemCD.ForeColor = System.Drawing.Color.LightGray;
            this.lblLowItemCD.BackColor = bgDark; this.lblLowItemCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowItemCD.Text = "광도 (CD)"; this.lblLowItemCD.Name = "lblLowItemCD";
            this.lblLowItemUD.Font = fontItem; this.lblLowItemUD.ForeColor = System.Drawing.Color.LightGray;
            this.lblLowItemUD.BackColor = bgDark; this.lblLowItemUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowItemUD.Text = "상하 (UD)"; this.lblLowItemUD.Name = "lblLowItemUD";
            this.lblLowItemLR.Font = fontItem; this.lblLowItemLR.ForeColor = System.Drawing.Color.LightGray;
            this.lblLowItemLR.BackColor = bgDark; this.lblLowItemLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowItemLR.Text = "좌우 (LR)"; this.lblLowItemLR.Name = "lblLowItemLR";

            // --- LOW 데이터 값 ---
            this.lblLowLCD.Font = fontValue; this.lblLowLCD.ForeColor = System.Drawing.Color.White;
            this.lblLowLCD.BackColor = bgCell; this.lblLowLCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowLCD.Text = "-"; this.lblLowLCD.Name = "lblLowLCD";
            this.lblLowLUD.Font = fontValue; this.lblLowLUD.ForeColor = System.Drawing.Color.White;
            this.lblLowLUD.BackColor = bgCell; this.lblLowLUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowLUD.Text = "-"; this.lblLowLUD.Name = "lblLowLUD";
            this.lblLowLLR.Font = fontValue; this.lblLowLLR.ForeColor = System.Drawing.Color.White;
            this.lblLowLLR.BackColor = bgCell; this.lblLowLLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowLLR.Text = "-"; this.lblLowLLR.Name = "lblLowLLR";
            this.lblLowRCD.Font = fontValue; this.lblLowRCD.ForeColor = System.Drawing.Color.White;
            this.lblLowRCD.BackColor = bgCell; this.lblLowRCD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowRCD.Text = "-"; this.lblLowRCD.Name = "lblLowRCD";
            this.lblLowRUD.Font = fontValue; this.lblLowRUD.ForeColor = System.Drawing.Color.White;
            this.lblLowRUD.BackColor = bgCell; this.lblLowRUD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowRUD.Text = "-"; this.lblLowRUD.Name = "lblLowRUD";
            this.lblLowRLR.Font = fontValue; this.lblLowRLR.ForeColor = System.Drawing.Color.White;
            this.lblLowRLR.BackColor = bgCell; this.lblLowRLR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowRLR.Text = "-"; this.lblLowRLR.Name = "lblLowRLR";

            // --- 종합 판정 ---
            this.lblTotalResult.Text = "종합 판정: -";
            this.lblTotalResult.Font = fontTotal;
            this.lblTotalResult.ForeColor = System.Drawing.Color.Gray;
            this.lblTotalResult.BackColor = bgSection;
            this.lblTotalResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTotalResult.Name = "lblTotalResult";

            // --- 오류 목록 ---
            this.lstInfo.Font = fontInfo;
            this.lstInfo.BackColor = bgDark;
            this.lstInfo.ForeColor = System.Drawing.Color.FromArgb(249, 6, 6);
            this.lstInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstInfo.Name = "lstInfo";

            // --- MAIN 버튼 (결과 폼 내부) ---
            this.btnMain = new System.Windows.Forms.Button();
            this.btnMain.Text = "MAIN";
            this.btnMain.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnMain.ForeColor = System.Drawing.Color.White;
            this.btnMain.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnMain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMain.FlatAppearance.BorderSize = 0;
            this.btnMain.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMain.Name = "btnMain";
            this.btnMain.Click += new System.EventHandler(this.btnMain_Click);

            // ============================================================
            // Frm_HLTResult
            // ============================================================
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.ForeColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;

            // HIGH
            this.Controls.Add(this.lblHighHeader);
            this.Controls.Add(this.lblHighColItem);
            this.Controls.Add(this.lblHighColLeft);
            this.Controls.Add(this.lblHighColRight);
            this.Controls.Add(this.lblHighItemCD);
            this.Controls.Add(this.lblHighLCD);
            this.Controls.Add(this.lblHighRCD);
            this.Controls.Add(this.lblHighItemUD);
            this.Controls.Add(this.lblHighLUD);
            this.Controls.Add(this.lblHighRUD);
            this.Controls.Add(this.lblHighItemLR);
            this.Controls.Add(this.lblHighLLR);
            this.Controls.Add(this.lblHighRLR);

            // LOW
            this.Controls.Add(this.lblLowHeader);
            this.Controls.Add(this.lblLowColItem);
            this.Controls.Add(this.lblLowColLeft);
            this.Controls.Add(this.lblLowColRight);
            this.Controls.Add(this.lblLowItemCD);
            this.Controls.Add(this.lblLowLCD);
            this.Controls.Add(this.lblLowRCD);
            this.Controls.Add(this.lblLowItemUD);
            this.Controls.Add(this.lblLowLUD);
            this.Controls.Add(this.lblLowRUD);
            this.Controls.Add(this.lblLowItemLR);
            this.Controls.Add(this.lblLowLLR);
            this.Controls.Add(this.lblLowRLR);

            this.Controls.Add(this.lblTotalResult);
            this.Controls.Add(this.lstInfo);
            this.Controls.Add(this.btnMain);
            this.Name = "Frm_HLTResult";
            this.Text = "HLT Result";
            this.Resize += new System.EventHandler(this.Frm_HLTResult_Resize);
            this.ResumeLayout(false);
        }

        #endregion

        // HIGH 섹션
        private System.Windows.Forms.Label lblHighHeader;
        private System.Windows.Forms.Label lblHighColItem;
        private System.Windows.Forms.Label lblHighColLeft;
        private System.Windows.Forms.Label lblHighColRight;
        private System.Windows.Forms.Label lblHighItemCD;
        private System.Windows.Forms.Label lblHighItemUD;
        private System.Windows.Forms.Label lblHighItemLR;
        private System.Windows.Forms.Label lblHighLCD;
        private System.Windows.Forms.Label lblHighLUD;
        private System.Windows.Forms.Label lblHighLLR;
        private System.Windows.Forms.Label lblHighRCD;
        private System.Windows.Forms.Label lblHighRUD;
        private System.Windows.Forms.Label lblHighRLR;

        // LOW 섹션
        private System.Windows.Forms.Label lblLowHeader;
        private System.Windows.Forms.Label lblLowColItem;
        private System.Windows.Forms.Label lblLowColLeft;
        private System.Windows.Forms.Label lblLowColRight;
        private System.Windows.Forms.Label lblLowItemCD;
        private System.Windows.Forms.Label lblLowItemUD;
        private System.Windows.Forms.Label lblLowItemLR;
        private System.Windows.Forms.Label lblLowLCD;
        private System.Windows.Forms.Label lblLowLUD;
        private System.Windows.Forms.Label lblLowLLR;
        private System.Windows.Forms.Label lblLowRCD;
        private System.Windows.Forms.Label lblLowRUD;
        private System.Windows.Forms.Label lblLowRLR;

        // 종합 판정 + 오류 + 버튼
        private System.Windows.Forms.Label lblTotalResult;
        private System.Windows.Forms.ListBox lstInfo;
        private System.Windows.Forms.Button btnMain;
    }
}
