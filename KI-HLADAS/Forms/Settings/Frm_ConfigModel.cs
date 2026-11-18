using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using KI_HLADAS.HLT;
using KI_HLADAS.Models;
using KI_HLADAS.Services;

namespace KI_HLADAS
{
    public partial class Frm_ConfigModel : Form
    {
        private readonly HLTController _hlt;
        private ModelService Svc => _hlt.ModelService;

        public Frm_ConfigModel()
            : this(Program.Services.GetService<HLTController>()) { }

        public Frm_ConfigModel(HLTController hlt)
        {
            InitializeComponent();
            _hlt = hlt;
            clbSequence.MouseDown += clbSequence_MouseDown;
        }

        private void clbSequence_MouseDown(object sender, MouseEventArgs e)
        {
            int index = clbSequence.IndexFromPoint(e.Location);
            if (index < 0) return;
            if (e.X <= SystemInformation.MenuCheckSize.Width + 4)
                clbSequence.SetItemChecked(index, !clbSequence.GetItemChecked(index));
        }

        private static readonly string[] DefaultSequenceItems = { "상향 우", "상향 좌", "하향 우", "하향 좌" };
        private static readonly Dictionary<string, string> SeqDisplayToCode = new Dictionary<string, string>
        {
            { "상향 우", "HR" }, { "상향 좌", "HL" }, { "하향 우", "LR" }, { "하향 좌", "LL" }
        };
        private static readonly Dictionary<string, string> SeqCodeToDisplay = new Dictionary<string, string>
        {
            { "HR", "상향 우" }, { "HL", "상향 좌" }, { "LR", "하향 우" }, { "LL", "하향 좌" }
        };

        private void Frm_ConfigModel_Load(object sender, EventArgs e)
        {
            InitSequenceList();
            SetModelList();
        }

        #region 모델 목록/선택

        private void SetModelList(string selectModel = null)
        {
            listBox1.Items.Clear();
            var names = Svc.GetModelNames();
            foreach (var name in names)
                listBox1.Items.Add(name);

            if (selectModel != null)
            {
                int idx = listBox1.Items.IndexOf(selectModel);
                if (idx >= 0) listBox1.SelectedIndex = idx;
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null) return;
            LoadModelToUI(listBox1.SelectedItem.ToString());
        }

        #endregion

        #region 저장/수정/삭제

        private void BTN_CAM_SAVE_Click(object sender, EventArgs e)
        {
            SaveModelData(editModelName.Text);
        }

        private void BTN_CAM_SAVE_Click_1(object sender, EventArgs e)
        {
            var dr = MessageBox.Show("추가 하시겠습니까?", "확인",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr != DialogResult.Yes) return;
            SaveModelData(editModelName.Text);
        }

        private void SaveModelData(string modelName)
        {
            if (string.IsNullOrWhiteSpace(modelName))
            {
                MessageBox.Show("모델명을 입력하세요");
                return;
            }

            if (Svc.Exists(modelName))
            {
                var dr = MessageBox.Show("같은 모델이 존재합니다. 덮어 씌우겠습니까?",
                    "확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr != DialogResult.Yes) return;
            }

            var data = ReadUIToModelData(modelName);
            Svc.SaveFull(data);
            GWA.STM("저장되었습니다.");
            SetModelList(modelName);
        }

        private void BTN_MODIFY_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("모델을 선택하세요");
                return;
            }

            var dr = MessageBox.Show("변경 하시겠습니까?", "확인",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr != DialogResult.Yes) return;

            string modelName = editModelName.Text;
            if (string.IsNullOrWhiteSpace(modelName))
            {
                MessageBox.Show("모델명을 입력하세요");
                return;
            }

            string keyModelName = listBox1.SelectedItem.ToString();

            // 기존 모델 로드 (Algorithm 등 UI에 없는 필드 보존)
            var existing = Svc.Load(keyModelName);
            var data = ReadUIToModelData(modelName, existing);

            // 이름이 바뀌었으면 기존 삭제 → 신규 생성
            if (keyModelName != modelName)
                Svc.DeleteByName(keyModelName);

            Svc.SaveFull(data);
            _hlt?.LoadModel(modelName);
            GWA.STM("저장되었습니다.");
            SetModelList(modelName);
        }

        private void BTN_DELETE_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null) return;

            var dr = MessageBox.Show("삭제 하시겠습니까?", "확인",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr != DialogResult.Yes) return;

            Svc.DeleteByName(listBox1.SelectedItem.ToString());
            SetModelList();
        }

        #endregion

        #region UI ↔ ModelData 매핑

        private void LoadModelToUI(string modelName)
        {
            editModelName.Text = modelName;
            var model = Svc.Load(modelName);
            if (!model.HasModel) return;

            comModelHandlePos.SelectedIndex = model.Meta.HandlePos;
            LoadSequenceFromString(model.Meta.TestSequence);

            // 서보 좌표
            editModelHighHorDistance.Text = model.Servo.HighHorDist.ToString();
            editModelHighVerDistance.Text = model.Servo.HighVerDist.ToString();
            editModelHighDepDistance.Text = model.Servo.HighDepDist.ToString();
            editModelLowHorDistance.Text = model.Servo.LowHorDist.ToString();
            editModelLowVerDistance.Text = model.Servo.LowVerDist.ToString();
            editModelLowDepDistance.Text = model.Servo.LowDepDist.ToString();
            editADASHorDistance.Text = model.Servo.AebsHorDist.ToString();
            editADASVerDistance.Text = model.Servo.AebsVerDist.ToString();
            editADASDepDistance.Text = model.Servo.AebsNearDist.ToString();
            editADASFarDistance.Text = model.Servo.AebsFarDist.ToString();
            editLDWSHorDistance.Text = model.Servo.LdwsHorDist.ToString();
            editLDWSDepDistance.Text = model.Servo.LdwsDepDist.ToString();

            // 판정 기준 — LOW
            var ll = model.GetJudgment(false, true);
            var lr = model.GetJudgment(false, false);
            editSTDLowCDHigh.Text = ll.CdHigh.ToString();
            editSTDLowCDLow.Text = ll.CdLow.ToString();
            editSTDLowLeftLampHighLimit.Text = ll.HighLimit.ToString();
            editSTDLowLeftLampLowLimit.Text = ll.LowLimit.ToString();
            editSTDLowLeftLampLeftLimit.Text = ll.LeftLimit.ToString();
            editSTDLowLeftLampRightLimit.Text = ll.RightLimit.ToString();
            editSTDLowRightLampHighLimit.Text = lr.HighLimit.ToString();
            editSTDLowRightLampLowLimit.Text = lr.LowLimit.ToString();
            editSTDLowRightLampLeftLimit.Text = lr.LeftLimit.ToString();
            editSTDLowRightLampRightLimit.Text = lr.RightLimit.ToString();

            // 판정 기준 — HIGH
            var hl = model.GetJudgment(true, true);
            var hr = model.GetJudgment(true, false);
            editSTDHighCDHigh.Text = hl.CdHigh.ToString();
            editSTDHighCDLow.Text = hl.CdLow.ToString();
            editSTDHighLeftLampHighLimit.Text = hl.HighLimit.ToString();
            editSTDHighLeftLampLowLimit.Text = hl.LowLimit.ToString();
            editSTDHighLeftLampLeftLimit.Text = hl.LeftLimit.ToString();
            editSTDHighLeftLampRightLimit.Text = hl.RightLimit.ToString();
            editSTDHighRightLampHighLimit.Text = hr.HighLimit.ToString();
            editSTDHighRightLampLowLimit.Text = hr.LowLimit.ToString();
            editSTDHighRightLampLeftLimit.Text = hr.LeftLimit.ToString();
            editSTDHighRightLampRightLimit.Text = hr.RightLimit.ToString();
        }

        /// <summary>UI 필드 → ModelData 변환. existing이 있으면 UI에 없는 필드(Algorithm 등) 보존</summary>
        private ModelData ReadUIToModelData(string modelName, ModelData existing = null)
        {
            var data = existing ?? new ModelData();

            data.Meta.ModelName = modelName;
            data.Meta.HandlePos = comModelHandlePos.SelectedIndex;
            data.Meta.TestSequence = BuildSequenceString();
            if (string.IsNullOrEmpty(data.Meta.CreateDate))
                data.Meta.CreateDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            ReadServoFromUI(data.Servo);
            ReadJudgmentFromUI(data);

            return data;
        }

        private void ReadServoFromUI(ServoPosition s)
        {
            int.TryParse(editModelHighHorDistance.Text, out int v); s.HighHorDist = v;
            int.TryParse(editModelHighVerDistance.Text, out v); s.HighVerDist = v;
            int.TryParse(editModelHighDepDistance.Text, out v); s.HighDepDist = v;
            int.TryParse(editModelLowHorDistance.Text, out v); s.LowHorDist = v;
            int.TryParse(editModelLowVerDistance.Text, out v); s.LowVerDist = v;
            int.TryParse(editModelLowDepDistance.Text, out v); s.LowDepDist = v;
            int.TryParse(editADASHorDistance.Text, out v); s.AebsHorDist = v;
            int.TryParse(editADASVerDistance.Text, out v); s.AebsVerDist = v;
            int.TryParse(editADASDepDistance.Text, out v); s.AebsNearDist = v;
            int.TryParse(editADASFarDistance.Text, out v); s.AebsFarDist = v;
            int.TryParse(editLDWSHorDistance.Text, out v); s.LdwsHorDist = v;
            int.TryParse(editLDWSDepDistance.Text, out v); s.LdwsDepDist = v;
        }

        private void ReadJudgmentFromUI(ModelData data)
        {
            int v;
            var ll = data.GetJudgment(false, true);
            var lr = data.GetJudgment(false, false);
            int.TryParse(editSTDLowCDHigh.Text, out v); ll.CdHigh = v; lr.CdHigh = v;
            int.TryParse(editSTDLowCDLow.Text, out v); ll.CdLow = v; lr.CdLow = v;
            int.TryParse(editSTDLowLeftLampHighLimit.Text, out v); ll.HighLimit = v;
            int.TryParse(editSTDLowLeftLampLowLimit.Text, out v); ll.LowLimit = v;
            int.TryParse(editSTDLowLeftLampLeftLimit.Text, out v); ll.LeftLimit = v;
            int.TryParse(editSTDLowLeftLampRightLimit.Text, out v); ll.RightLimit = v;
            int.TryParse(editSTDLowRightLampHighLimit.Text, out v); lr.HighLimit = v;
            int.TryParse(editSTDLowRightLampLowLimit.Text, out v); lr.LowLimit = v;
            int.TryParse(editSTDLowRightLampLeftLimit.Text, out v); lr.LeftLimit = v;
            int.TryParse(editSTDLowRightLampRightLimit.Text, out v); lr.RightLimit = v;

            var hl = data.GetJudgment(true, true);
            var hr = data.GetJudgment(true, false);
            int.TryParse(editSTDHighCDHigh.Text, out v); hl.CdHigh = v; hr.CdHigh = v;
            int.TryParse(editSTDHighCDLow.Text, out v); hl.CdLow = v; hr.CdLow = v;
            int.TryParse(editSTDHighLeftLampHighLimit.Text, out v); hl.HighLimit = v;
            int.TryParse(editSTDHighLeftLampLowLimit.Text, out v); hl.LowLimit = v;
            int.TryParse(editSTDHighLeftLampLeftLimit.Text, out v); hl.LeftLimit = v;
            int.TryParse(editSTDHighLeftLampRightLimit.Text, out v); hl.RightLimit = v;
            int.TryParse(editSTDHighRightLampHighLimit.Text, out v); hr.HighLimit = v;
            int.TryParse(editSTDHighRightLampLowLimit.Text, out v); hr.LowLimit = v;
            int.TryParse(editSTDHighRightLampLeftLimit.Text, out v); hr.LeftLimit = v;
            int.TryParse(editSTDHighRightLampRightLimit.Text, out v); hr.RightLimit = v;
        }

        #endregion

        #region 검사 순서 UI

        private void InitSequenceList()
        {
            clbSequence.Items.Clear();
            foreach (var item in DefaultSequenceItems)
                clbSequence.Items.Add(item, true);
        }

        private void LoadSequenceFromString(string seq)
        {
            if (string.IsNullOrWhiteSpace(seq))
            {
                InitSequenceList();
                return;
            }

            string[] codes = seq.Split(',');
            var ordered = new List<string>();
            var checkedSet = new HashSet<string>();

            foreach (string code in codes)
            {
                string trimmed = code.Trim();
                string display;
                if (SeqCodeToDisplay.TryGetValue(trimmed, out display))
                {
                    ordered.Add(display);
                    checkedSet.Add(display);
                }
            }

            foreach (var item in DefaultSequenceItems)
            {
                if (!ordered.Contains(item))
                    ordered.Add(item);
            }

            clbSequence.Items.Clear();
            foreach (var item in ordered)
                clbSequence.Items.Add(item, checkedSet.Contains(item));
        }

        private string BuildSequenceString()
        {
            var codes = new List<string>();
            for (int i = 0; i < clbSequence.Items.Count; i++)
            {
                if (clbSequence.GetItemChecked(i))
                {
                    string display = clbSequence.Items[i].ToString();
                    string code;
                    if (SeqDisplayToCode.TryGetValue(display, out code))
                        codes.Add(code);
                }
            }
            return string.Join(",", codes);
        }

        private void btnSeqUp_Click(object sender, EventArgs e) { MoveSequenceItem(-1); }
        private void btnSeqDown_Click(object sender, EventArgs e) { MoveSequenceItem(1); }

        private void MoveSequenceItem(int direction)
        {
            int idx = clbSequence.SelectedIndex;
            if (idx < 0) return;

            int newIdx = idx + direction;
            if (newIdx < 0 || newIdx >= clbSequence.Items.Count) return;

            string item = clbSequence.Items[idx].ToString();
            bool isChecked = clbSequence.GetItemChecked(idx);

            clbSequence.Items.RemoveAt(idx);
            clbSequence.Items.Insert(newIdx, item);
            clbSequence.SetItemChecked(newIdx, isChecked);
            clbSequence.SelectedIndex = newIdx;
        }

        #endregion
    }
}
