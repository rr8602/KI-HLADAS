using System;
using System.Windows.Forms;
using HLT.Framework.Core;
using HLT.Framework.Data;
using HLT.Framework.Helpers;
using HLT.Framework.Models;

namespace KI_HLADAS.Sample.Forms
{
    public partial class Frm_Config : Form
    {
        private readonly HLTDatabase _database;
        private readonly HLTDataManager _dataManager;

        public Frm_Config(HLTDatabase database, HLTDataManager dataManager)
        {
            InitializeComponent();
            _database = database;
            _dataManager = dataManager;
            LoadModelList();
        }

        #region Model Tab

        private void LoadModelList()
        {
            lstModels.Items.Clear();
            try
            {
                if (_database != null)
                {
                    var models = _database.GetModelList();
                    foreach (var m in models)
                        lstModels.Items.Add(m);
                }

                if (_dataManager != null)
                {
                    foreach (var m in _dataManager.ModelNames)
                    {
                        if (!lstModels.Items.Contains(m))
                            lstModels.Items.Add(m);
                    }
                }
            }
            catch { }

            if (lstModels.Items.Count == 0)
                lstModels.Items.Add("DEFAULT");
        }

        private void lstModels_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstModels.SelectedItem == null) return;
            string modelName = lstModels.SelectedItem.ToString();
            DisplayModelParam(modelName);
        }

        private void DisplayModelParam(string modelName)
        {
            ModelParameter param = null;

            if (_dataManager != null)
                param = _dataManager.GetModelParameter(modelName);
            if (param == null && _database != null)
                param = _database.LoadModelParameter(modelName);
            if (param == null)
                param = ModelParameter.CreateDefault();

            txtModelName.Text = param.ModelName;
            txtExposure.Text = param.ExposureTime.ToString("F2");
            cboHandle.SelectedIndex = (param.HandlePosition == HandlePosition.Left) ? 0 : 1;
            cboCutoffAlg.SelectedIndex = (int)param.CutoffAlgorithmType;
        }

        private ModelParameter CollectModelParam()
        {
            var param = new ModelParameter();
            param.ModelName = txtModelName.Text.Trim();

            double exp;
            if (double.TryParse(txtExposure.Text, out exp))
                param.ExposureTime = exp;

            param.HandlePosition = (cboHandle.SelectedIndex == 0)
                ? HandlePosition.Left : HandlePosition.Right;
            param.CutoffAlgorithmType = (CutoffAlgorithm)cboCutoffAlg.SelectedIndex;
            return param;
        }

        private void btnModelAdd_Click(object sender, EventArgs e)
        {
            var param = CollectModelParam();
            if (string.IsNullOrEmpty(param.ModelName))
            {
                MessageBox.Show("모델명을 입력하세요.", "경고",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_dataManager != null)
                _dataManager.SaveModelParameter(param);
            if (_database != null)
            {
                _database.SaveModelParameter(param);
                _database.SaveStandardData(StandardData.CreateDefault());
            }

            LoadModelList();
            MessageBox.Show("모델 추가 완료: " + param.ModelName, "알림",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnModelSave_Click(object sender, EventArgs e)
        {
            var param = CollectModelParam();
            if (string.IsNullOrEmpty(param.ModelName))
            {
                MessageBox.Show("모델명을 입력하세요.", "경고",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_dataManager != null)
                _dataManager.SaveModelParameter(param);
            if (_database != null)
                _database.SaveModelParameter(param);

            MessageBox.Show("모델 저장 완료: " + param.ModelName, "알림",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnModelDelete_Click(object sender, EventArgs e)
        {
            if (lstModels.SelectedItem == null) return;
            string modelName = lstModels.SelectedItem.ToString();

            var result = MessageBox.Show(
                string.Format("'{0}' 모델을 삭제하시겠습니까?", modelName),
                "확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            // TODO: DB/DataManager에서 모델 삭제 구현
            LoadModelList();
        }

        #endregion

        #region Calibration Tab

        private void btnCalAngle_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;

            bool isHigh = (cboCalBeam.SelectedIndex == 0);
            string direction = btn.Tag as string ?? "ZERO";
            string beam = isHigh ? "상향등" : "하향등";

            // TODO: 현재 HotPoint 좌표로 캘리브레이션 데이터 설정
            MessageBox.Show(
                string.Format("{0} - {1} 캘리브레이션 포인트 설정", beam, direction),
                "캘리브레이션", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SetupCDButton(Button btn, int x, int y, int index)
        {
            btn.Location = new System.Drawing.Point(x, y);
            btn.Size = new System.Drawing.Size(85, 45);
            btn.BackColor = System.Drawing.Color.FromArgb(60, 60, 80);
            btn.FlatStyle = FlatStyle.Flat;
            btn.ForeColor = System.Drawing.Color.White;
            btn.Text = "CD" + index;
            btn.Tag = index;
            btn.Click += btnCalCD_Click;
        }

        private void btnCalCD_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn == null || btn.Tag == null) return;

            int cdIndex = (int)btn.Tag;
            bool isHigh = (cboCalBeam.SelectedIndex == 0);
            string beam = isHigh ? "상향등" : "하향등";

            // TODO: 현재 HotPoint 값으로 CD 캘리브레이션 설정
            MessageBox.Show(
                string.Format("{0} - CD{1} 캘리브레이션 포인트 설정", beam, cdIndex),
                "캘리브레이션", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion
    }
}
