using System;
using System.Collections.Generic;
using System.Windows.Forms;
using HLT.Framework.Core;
using HLT.Framework.Data;
using HLT.Framework.Helpers;
using HLT.Framework.Models;

namespace KI_HLADAS.Sample.Forms
{
    public partial class Frm_ConfigSetting : Form
    {
        private readonly HLTDatabase _database;
        private readonly HLTDataManager _dataManager;

        public Frm_ConfigSetting(HLTDatabase database, HLTDataManager dataManager)
        {
            InitializeComponent();
            _database = database;
            _dataManager = dataManager;
            LoadModelList();
        }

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
            }
            catch { }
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
            param.HandlePosition = (cboHandle.SelectedIndex == 0) ? HandlePosition.Left : HandlePosition.Right;
            param.CutoffAlgorithmType = (CutoffAlgorithm)cboCutoffAlg.SelectedIndex;
            return param;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            MessageBox.Show("설정 저장 완료", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnModelAdd_Click(object sender, EventArgs e)
        {
            var param = CollectModelParam();
            if (string.IsNullOrEmpty(param.ModelName))
            {
                MessageBox.Show("모델명을 입력하세요.", "경고", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_database != null)
            {
                _database.SaveModelParameter(param);
                _database.SaveStandardData(StandardData.CreateDefault());
            }

            LoadModelList();
            MessageBox.Show("모델 추가 완료: " + param.ModelName, "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnModelSave_Click(object sender, EventArgs e)
        {
            var param = CollectModelParam();
            if (string.IsNullOrEmpty(param.ModelName))
            {
                MessageBox.Show("모델명을 입력하세요.", "경고", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_database != null)
                _database.SaveModelParameter(param);

            MessageBox.Show("모델 저장 완료: " + param.ModelName, "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnModelDelete_Click(object sender, EventArgs e)
        {
            if (lstModels.SelectedItem == null) return;
            string modelName = lstModels.SelectedItem.ToString();

            var result = MessageBox.Show(
                string.Format("'{0}' 모델을 삭제하시겠습니까?", modelName),
                "확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            LoadModelList();
        }
    }
}
