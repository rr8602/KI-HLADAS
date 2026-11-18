using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using KI_HLADAS.HLT;
using KI_HLADAS.Models;

namespace KI_HLADAS
{
    public partial class Frm_RunTarget : Form
    {
        private readonly HLTController _hlt;
        private readonly TestThread _testThread;
        private bool _isLeft;

        public Frm_RunTarget()
            : this(Program.Services.GetService<HLTController>(),
                   Program.Services.GetService<TestThread>()) { }

        public Frm_RunTarget(HLTController hlt, TestThread testThread)
        {
            InitializeComponent();
            _hlt = hlt;
            _testThread = testThread;
        }

        private void Frm_RunTarget_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            var model = _hlt.CurrentModel;
            _isLeft = (_hlt.CurrentSide == LampSide.Left);

            lblModel.Text   = model.Meta.ModelName;
            lblLamp.Text    = _isLeft ? "좌  하향등" : "우  하향등";
            lblLamp.ForeColor = _isLeft
                ? Color.FromArgb(30, 144, 255)
                : Color.FromArgb(255, 140, 0);

            // 현재 측정값 (DB 단위: cm × 10 = int)
            int udDb = (int)(_testThread.LastMeasureUD * 10);
            int lrDb = (int)(_testThread.LastMeasureLR * 10);

            lblMeasure.Text = string.Format("상하: {0:F1}   /   좌우: {1:F1}",
                _testThread.LastMeasureUD, _testThread.LastMeasureLR);

            // 기존 STD 한계값 → 허용오차 계산
            int tolUD, tolLR;
            CalcTolerance(model, _isLeft, out tolUD, out tolLR);

            lblTolerance.Text = string.Format("상하 ±{0:F1}   /   좌우 ±{1:F1}",
                tolUD / 10.0, tolLR / 10.0);

            // 새 한계값 = 측정값 ± 허용오차
            txt_U.Text = (udDb + tolUD).ToString();
            txt_D.Text = (udDb - tolUD).ToString();
            txt_L.Text = (lrDb - tolLR).ToString();
            txt_R.Text = (lrDb + tolLR).ToString();
        }

        private void CalcTolerance(ModelData model, bool isLeft, out int tolUD, out int tolLR)
        {
            var spec = model.GetJudgment(false, isLeft);

            tolUD = Math.Abs(spec.HighLimit - spec.LowLimit) / 2;
            tolLR = Math.Abs(spec.RightLimit - spec.LeftLimit) / 2;

            // 기존 STD가 없으면 기본 허용오차 적용
            if (tolUD == 0) tolUD = 150;  // ±15.0cm
            if (tolLR == 0) tolLR = 300;  // ±30.0cm
        }

        private void btn_Apply_Click(object sender, EventArgs e)
        {
            if (txt_pw.Text != "1234")
            {
                MessageBox.Show("비밀번호가 틀렸습니다.", "오류",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_pw.Focus();
                return;
            }

            int u, d, l, r;
            if (!int.TryParse(txt_U.Text, out u) ||
                !int.TryParse(txt_D.Text, out d) ||
                !int.TryParse(txt_L.Text, out l) ||
                !int.TryParse(txt_R.Text, out r))
            {
                MessageBox.Show("한계값은 정수만 입력하세요.", "오류",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                string.Format("기준값을 적용하시겠습니까?\n\n상: {0}  하: {1}  좌: {2}  우: {3}", u, d, l, r),
                "런타겟 적용",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            ApplyRunTarget(u, d, l, r);
        }

        private void ApplyRunTarget(int u, int d, int l, int r)
        {
            string modelName = _hlt.CurrentModel.Meta.ModelName;
            bool ok = _hlt.SetRunTarget(modelName, _isLeft, u, d, l, r);
            if (ok)
            {
                MessageBox.Show("적용되었습니다.", "완료",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("저장에 실패했습니다.", "오류",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
