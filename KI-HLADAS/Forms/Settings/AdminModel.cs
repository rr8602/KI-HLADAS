using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using KI_HLADAS.HLT;
using KI_HLADAS.Models;
using KI_HLADAS.Services;

namespace KI_HLADAS
{
    public partial class AdminModel : Form
    {
        private readonly HLTController _hlt;
        private ModelService Svc => _hlt.ModelService;
        public string ModelName = "";

        public AdminModel()
            : this(Program.Services.GetService<HLTController>()) { }

        public AdminModel(HLTController hlt)
        {
            InitializeComponent();
            _hlt = hlt;
        }

        private void AdminModel_Load(object sender, EventArgs e)
        {
            LoadModelList();
        }

        private void LoadModelList()
        {
            comModelSelect.SelectedIndexChanged -= comModelSelect_SelectedIndexChanged;
            comModelSelect.Items.Clear();

            var names = Svc.GetModelNames();
            foreach (var name in names)
                comModelSelect.Items.Add(name);

            if (!string.IsNullOrWhiteSpace(ModelName))
                comModelSelect.SelectedIndex = comModelSelect.Items.IndexOf(ModelName);
            else if (comModelSelect.Items.Count > 0)
                comModelSelect.SelectedIndex = 0;

            comModelSelect.SelectedIndexChanged += comModelSelect_SelectedIndexChanged;

            if (comModelSelect.SelectedIndex >= 0)
            {
                ModelName = comModelSelect.SelectedItem?.ToString() ?? "";
                SetData();
            }
        }

        private void comModelSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            ModelName = comModelSelect.SelectedItem?.ToString() ?? "";
            SetData();
        }

        private void SetData()
        {
            var model = Svc.Load(ModelName);
            if (!model.HasModel) return;

            var alg = model.Algorithm;

            if (alg.CutoffType >= 0 && alg.CutoffType < comADMAlgCutOff.Items.Count)
                comADMAlgCutOff.SelectedIndex = alg.CutoffType;
            else
                comADMAlgCutOff.SelectedIndex = 0;

            editADMExposure.Text = alg.Exposure.ToString();
            editADMHighExposure.Text = alg.HighExposure.ToString();
            editADMHPFilterCnt.Text = DefaultIfEmpty(alg.HpFilterCnt, 5);
            editADMHPThreshold.Text = DefaultIfEmpty(alg.HpThreshold, 30);
            editADMCLFilterCnt.Text = DefaultIfEmpty(alg.ClFilterCnt, 5);
            editADMCLThreshold.Text = DefaultIfEmpty(alg.ClThreshold, 30);
            editADMOffsetHighLX.Text = alg.OffsetHighLX.ToString();
            editADMOffsetHighRX.Text = alg.OffsetHighRX.ToString();
            editADMOffsetHighLY.Text = alg.OffsetHighLY.ToString();
            editADMOffsetHighRY.Text = alg.OffsetHighRY.ToString();
            editADMOffsetLowLX.Text = alg.OffsetLowLX.ToString();
            editADMOffsetLowRX.Text = alg.OffsetLowRX.ToString();
            editADMOffsetLowLY.Text = alg.OffsetLowLY.ToString();
            editADMOffsetLowRY.Text = alg.OffsetLowRY.ToString();

            editADMAlignExposureHigh.Text = alg.AlignExposureHigh.ToString();
            editADMAlignExposureLow.Text = alg.AlignExposureLow.ToString();
            editADMAlignMarginHighX.Text = alg.AlignMarginHighX.ToString();
            editADMAlignMarginHighY.Text = alg.AlignMarginHighY.ToString();
            editADMAlignMarginLowX.Text = alg.AlignMarginLowX.ToString();
            editADMAlignMarginLowY.Text = alg.AlignMarginLowY.ToString();

            if (alg.AlignMode >= 0 && alg.AlignMode < comADMAlignMode.Items.Count)
                comADMAlignMode.SelectedIndex = alg.AlignMode;
            else
                comADMAlignMode.SelectedIndex = 0;

            editADMHPMargin.Text = alg.HpMargin.ToString();
        }

        private void BTN_SAVE_Click(object sender, EventArgs e)
        {
            SaveModelData();
        }

        private void SaveModelData()
        {
            if (string.IsNullOrWhiteSpace(ModelName))
            {
                MessageBox.Show("모델을 선택하세요.");
                return;
            }

            var model = Svc.Load(ModelName);
            if (!model.HasModel)
            {
                MessageBox.Show("모델정보가 존재하지 않습니다.");
                return;
            }

            ReadAlgorithmFromUI(model.Algorithm);
            Svc.SaveFull(model);

            _hlt?.LoadModel(ModelName);
            GWA.STM("저장 되었습니다.");
            MessageBox.Show("저장 되었습니다.");
        }

        private void ReadAlgorithmFromUI(AlgorithmParam alg)
        {
            alg.CutoffType = comADMAlgCutOff.SelectedIndex;

            double dv;
            int iv;
            double.TryParse(editADMExposure.Text, out dv); alg.Exposure = dv;
            double.TryParse(editADMHighExposure.Text, out dv); alg.HighExposure = dv;
            int.TryParse(editADMHPFilterCnt.Text, out iv); alg.HpFilterCnt = iv;
            int.TryParse(editADMHPThreshold.Text, out iv); alg.HpThreshold = iv;
            int.TryParse(editADMCLFilterCnt.Text, out iv); alg.ClFilterCnt = iv;
            int.TryParse(editADMCLThreshold.Text, out iv); alg.ClThreshold = iv;
            int.TryParse(editADMOffsetHighLX.Text, out iv); alg.OffsetHighLX = iv;
            int.TryParse(editADMOffsetHighRX.Text, out iv); alg.OffsetHighRX = iv;
            int.TryParse(editADMOffsetHighLY.Text, out iv); alg.OffsetHighLY = iv;
            int.TryParse(editADMOffsetHighRY.Text, out iv); alg.OffsetHighRY = iv;
            int.TryParse(editADMOffsetLowLX.Text, out iv); alg.OffsetLowLX = iv;
            int.TryParse(editADMOffsetLowRX.Text, out iv); alg.OffsetLowRX = iv;
            int.TryParse(editADMOffsetLowLY.Text, out iv); alg.OffsetLowLY = iv;
            int.TryParse(editADMOffsetLowRY.Text, out iv); alg.OffsetLowRY = iv;

            double.TryParse(editADMAlignExposureHigh.Text, out dv); alg.AlignExposureHigh = dv;
            double.TryParse(editADMAlignExposureLow.Text, out dv); alg.AlignExposureLow = dv;
            int.TryParse(editADMAlignMarginHighX.Text, out iv); alg.AlignMarginHighX = iv;
            int.TryParse(editADMAlignMarginHighY.Text, out iv); alg.AlignMarginHighY = iv;
            int.TryParse(editADMAlignMarginLowX.Text, out iv); alg.AlignMarginLowX = iv;
            int.TryParse(editADMAlignMarginLowY.Text, out iv); alg.AlignMarginLowY = iv;
            alg.AlignMode = comADMAlignMode.SelectedIndex;

            int.TryParse(editADMHPMargin.Text, out iv); alg.HpMargin = iv;
        }

        private void BTN_CLOSE_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private string DefaultIfEmpty(int value, int defaultValue)
        {
            return value == 0 ? defaultValue.ToString() : value.ToString();
        }
    }
}
