using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KI_HLADAS
{
    public partial class AdminModel : Form
    {
        GlobalClass _GV = GlobalClass.Instance;
        public String ModelName = "";
        public AdminModel()
        {
            InitializeComponent();
        }

        private void AdminModel_Load(object sender, EventArgs e)
        {
            editModelName.Text = ModelName;
            SetData();
        }
        private void SetData()
        {

            List<DB_DATA> dbData = _GV.DBController.GetModelData(ModelName);
            if (dbData == null || dbData.Count == 0) return;

            DB_DATA data = dbData[0];

            comADMAlgHotPoint.SelectedItem = data.Get("ADM_ALG_HOT_POINT");
            comADMAlgCutOff.SelectedItem = data.Get("ADM_ALG_CUT_OFF");


            editADMOffsetLX.Text = data.Get("ADM_OFFSET_LX");
            editADMOffsetRX.Text = data.Get("ADM_OFFSET_RX");
            editADMOffsetLY.Text = data.Get("ADM_OFFSET_LY");
            editADMOffsetRY.Text = data.Get("ADM_OFFSET_RY");


            editADMAlignExposureL.Text = data.Get("ADM_ALIGN_EXPOSURE_L");
            editADMAlignExposureR.Text = data.Get("ADM_ALIGN_EXPOSURE_R");

            editADMAlignMarginX.Text = data.Get("ADM_ALIGN_MARGIN_X");
            editADMAlignMarginY.Text = data.Get("ADM_ALIGN_MARGIN_Y");

            comADMAlignAlgL.SelectedItem = data.Get("ADM_ALIGN_ALG_L");
            comADMAlignAlgR.SelectedItem = data.Get("ADM_ALIGN_ALG_R");
        }

        private void BTN_SAVE_Click(object sender, EventArgs e)
        {
            SaveModelData();
        }

        private void SaveModelData()
        {
            if (String.IsNullOrWhiteSpace(ModelName))
            {
                MessageBox.Show("모델명을 입력하세요");
                return;
            }
            List<DB_DATA> dbData = _GV.DBController.GetModelData(ModelName);
            if (dbData == null || dbData.Count == 0)
            {
                MessageBox.Show("모델정보가 존재하지 않습니다.");
                return;
            }
            else
            {

                DB_DATA viewData = GetModelData();
                DB_DATA newData = dbData[0];
                newData.Set("N_ID", null);
                newData.Set("MODEL_NAME", ModelName);

                newData.Set("ADM_ALG_HOT_POINT", viewData.Get("ADM_ALG_HOT_POINT"));
                newData.Set("ADM_ALG_CUT_OFF", viewData.Get("ADM_ALG_CUT_OFF"));

                newData.Set("ADM_OFFSET_LX", viewData.Get("ADM_OFFSET_LX"));
                newData.Set("ADM_OFFSET_RX", viewData.Get("ADM_OFFSET_RX"));
                newData.Set("ADM_OFFSET_LY", viewData.Get("ADM_OFFSET_LY"));
                newData.Set("ADM_OFFSET_RY", viewData.Get("ADM_OFFSET_RY"));


                newData.Set("ADM_ALIGN_EXPOSURE_L", viewData.Get("ADM_ALIGN_EXPOSURE_L"));
                newData.Set("ADM_ALIGN_EXPOSURE_R", viewData.Get("ADM_ALIGN_EXPOSURE_R"));

                newData.Set("ADM_ALIGN_MARGIN_X", viewData.Get("ADM_ALIGN_MARGIN_X"));
                newData.Set("ADM_ALIGN_MARGIN_Y", viewData.Get("ADM_ALIGN_MARGIN_Y"));

                newData.Set("ADM_ALIGN_ALG_L", viewData.Get("ADM_ALIGN_ALG_L"));
                newData.Set("ADM_ALIGN_ALG_R", viewData.Get("ADM_ALIGN_ALG_R"));


                newData.Set("CREATE_DATE", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                newData.Set("IS_USE", "Y");

                int nRc = _GV.DBController.InsertCarModel(newData, ModelName);
                if (nRc == 0)
                {
                    GWA.STM ("저장되었습니다.");
                }
                else
                {
                    GWA.STM("실패.");
                }
            }

        }

        private DB_DATA GetModelData()
        {
            DB_DATA dbData = null;
            _GV.DBController.GetColumnNameData("CAR_MODEL", out dbData);

            dbData.Set("ADM_ALG_HOT_POINT", comADMAlgHotPoint.SelectedItem.ToString());
            dbData.Set("ADM_ALG_CUT_OFF", comADMAlgCutOff.SelectedItem.ToString());
            

            dbData.Set("ADM_OFFSET_LX", editADMOffsetLX.Text);
            dbData.Set("ADM_OFFSET_RX", editADMOffsetRX.Text);
            dbData.Set("ADM_OFFSET_LY", editADMOffsetLY.Text);
            dbData.Set("ADM_OFFSET_RY", editADMOffsetRY.Text);


            dbData.Set("ADM_ALIGN_EXPOSURE_L", editADMAlignExposureL.Text);
            dbData.Set("ADM_ALIGN_EXPOSURE_R", editADMAlignExposureR.Text);

            dbData.Set("ADM_ALIGN_MARGIN_X", editADMAlignMarginX.Text);
            dbData.Set("ADM_ALIGN_MARGIN_Y", editADMAlignMarginY.Text);


            dbData.Set("ADM_ALIGN_ALG_L", comADMAlignAlgL.SelectedItem.ToString());
            dbData.Set("ADM_ALIGN_ALG_R", comADMAlignAlgR.SelectedItem.ToString());

            return dbData;
        }

        private void BTN_CLOSE_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}