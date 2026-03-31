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
	public partial class Frm_ConfigModel : Form
	{
        GlobalClass _GV = GlobalClass.Instance;
        public Frm_ConfigModel()
		{
			InitializeComponent();
		}

        private void Frm_ConfigModel_Load(object sender, EventArgs e)
        {
            SetModelList();
        }
        private void SetModelList()
        {
            listBox1.Items.Clear();

            List<DB_DATA> dbData = _GV.DBController.GetModelList();
            if (dbData == null || dbData.Count == 0) return;
            foreach (var result in dbData)
            {
                string strModel = result.Get("MODEL_NAME");
                listBox1.Items.Add(strModel);
            }
        }

        private void BTN_CAM_SAVE_Click(object sender, EventArgs e)
        {
            SaveModelData(editModelName.Text);
        }
        private void SaveModelData(String ModelName)
        {
            if (String.IsNullOrWhiteSpace(ModelName))
            {
                MessageBox.Show("모델명을 입력하세요");
                return;
            }
            List<DB_DATA> dbData = _GV.DBController.GetModelData(ModelName);
            if (dbData == null || dbData.Count == 0)
            {

                DB_DATA viewData = GetModelData();
                //DB_DATA newData = dbData[0];
                viewData.Set("MODEL_NAME", ModelName);
                viewData.Set("CREATE_DATE", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                viewData.Set("IS_USE", "Y");

                int nRc = _GV.DBController.InsertCarModel(viewData, ModelName);


                if (nRc == 0)
                {
                    GWA.STM("저장되었습니다.");
                }
                else
                {
                    GWA.STM("모델 저장 실패.");
                }
            }
            else
            {
                GWA.STM("같은 모델이 존재합니다.");
                return;
            }


            SetModelList();
        }

        private DB_DATA GetModelData()
        {
            DB_DATA dbData = null;
            _GV.DBController.GetColumnNameData("CAR_MODEL", out dbData);

            dbData.Set("MODEL_HANDLE_POS", comModelHandlePos.SelectedItem.ToString());
            dbData.Set("MODEL_ALIGN_METHOD", comModelAlignMethod.SelectedItem.ToString());
            dbData.Set("MODEL_MEASURE_TYPE", comModelMeasureType.SelectedItem.ToString());

            dbData.Set("MODEL_HIGH_HOR_DISTANCE", editModelHighHorDistance.Text);
            dbData.Set("MODEL_HIGH_VER_DISTANCE", editModelHighVerDistance.Text);
            dbData.Set("MODEL_HIGH_DEP_DISTANCE", editModelHighDepDistance.Text);
            dbData.Set("MODEL_LOW_HOR_DISTANCE", editModelLowHorDistance.Text);
            dbData.Set("MODEL_LOW_VER_DISTANCE", editModelLowVerDistance.Text);
            dbData.Set("MODEL_LOW_DEP_DISTANCE", editModelLowDepDistance.Text);




            dbData.Set("ADAS_HOR_DISTANCE", editADASHorDistance.Text);
            dbData.Set("ADAS_VER_DISTANCE", editADASVerDistance.Text);
            dbData.Set("ADAS_DEP_DISTANCE", editADASDepDistance.Text);



            dbData.Set("STD_LOW_CD_HIGH", editSTDLowCDHigh.Text);
            dbData.Set("STD_LOW_CD_LOW", editSTDLowCDLow.Text);
            dbData.Set("STD_LOW_LEFT_LAMP_HIGH_LIMIT", editSTDLowLeftLampHighLimit.Text);
            dbData.Set("STD_LOW_LEFT_LAMP_LOW_LIMIT", editSTDLowLeftLampLowLimit.Text);
            dbData.Set("STD_LOW_LEFT_LAMP_LEFT_LIMIT", editSTDLowLeftLampLeftLimit.Text);
            dbData.Set("STD_LOW_LEFT_LAMP_RIGHT_LIMIT", editSTDLowLeftLampRightLimit.Text);
            dbData.Set("STD_LOW_RIGHT_LAMP_HIGH_LIMIT", editSTDLowRightLampHighLimit.Text);
            dbData.Set("STD_LOW_RIGHT_LAMP_LOW_LIMIT", editSTDLowRightLampLowLimit.Text);
            dbData.Set("STD_LOW_RIGHT_LAMP_LEFT_LIMIT", editSTDLowRightLampLeftLimit.Text);
            dbData.Set("STD_LOW_RIGHT_LAMP_RIGHT_LIMIT", editSTDLowRightLampRightLimit.Text);

            dbData.Set("STD_HIGH_CD_HIGH", editSTDHighCDHigh.Text);
            dbData.Set("STD_HIGH_CD_LOW", editSTDHighCDLow.Text);
            dbData.Set("STD_HIGH_LEFT_LAMP_HIGH_LIMIT", editSTDHighLeftLampHighLimit.Text);
            dbData.Set("STD_HIGH_LEFT_LAMP_LOW_LIMIT", editSTDHighLeftLampLowLimit.Text);
            dbData.Set("STD_HIGH_LEFT_LAMP_LEFT_LIMIT", editSTDHighLeftLampLeftLimit.Text);
            dbData.Set("STD_HIGH_LEFT_LAMP_RIGHT_LIMIT", editSTDHighLeftLampRightLimit.Text);
            dbData.Set("STD_HIGH_RIGHT_LAMP_HIGH_LIMIT", editSTDHighRightLampHighLimit.Text);
            dbData.Set("STD_HIGH_RIGHT_LAMP_LOW_LIMIT", editSTDHighRightLampLowLimit.Text);
            dbData.Set("STD_HIGH_RIGHT_LAMP_LEFT_LIMIT", editSTDHighRightLampLeftLimit.Text);
            dbData.Set("STD_HIGH_RIGHT_LAMP_RIGHT_LIMIT", editSTDHighRightLampRightLimit.Text);

            return dbData;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                String ModelName = listBox1.SelectedItem.ToString();
                SetModelData(ModelName);
            }
            catch { }
        }
        private void SetModelData(String ModelName)
        {
            editModelName.Text = ModelName;
            List<DB_DATA> dbData = _GV.DBController.GetModelData(ModelName);
            if (dbData == null || dbData.Count == 0) return;

            DB_DATA data = dbData[0];

            GWA.STM(data.Get("MODEL_HANDLE_POS"));
            comModelHandlePos.SelectedItem = data.Get("MODEL_HANDLE_POS");
            comModelAlignMethod.SelectedItem = data.Get("MODEL_ALIGN_METHOD");
            comModelMeasureType.SelectedItem = data.Get("MODEL_MEASURE_TYPE");

            editModelHighHorDistance.Text = data.Get("MODEL_HIGH_HOR_DISTANCE");
            editModelHighVerDistance.Text = data.Get("MODEL_HIGH_VER_DISTANCE");
            editModelHighDepDistance.Text = data.Get("MODEL_HIGH_DEP_DISTANCE");

            editModelLowHorDistance.Text = data.Get("MODEL_LOW_HOR_DISTANCE");
            editModelLowVerDistance.Text = data.Get("MODEL_LOW_VER_DISTANCE");
            editModelLowDepDistance.Text = data.Get("MODEL_LOW_DEP_DISTANCE");


            editADASHorDistance.Text = data.Get("ADAS_HOR_DISTANCE");
            editADASVerDistance.Text = data.Get("ADAS_VER_DISTANCE");
            editADASDepDistance.Text = data.Get("ADAS_DEP_DISTANCE");





            editSTDLowCDHigh.Text = data.Get("STD_LOW_CD_HIGH");
            editSTDLowCDLow.Text = data.Get("STD_LOW_CD_LOW");
            editSTDLowLeftLampHighLimit.Text = data.Get("STD_LOW_LEFT_LAMP_HIGH_LIMIT");
            editSTDLowLeftLampLowLimit.Text = data.Get("STD_LOW_LEFT_LAMP_LOW_LIMIT");
            editSTDLowLeftLampLeftLimit.Text = data.Get("STD_LOW_LEFT_LAMP_LEFT_LIMIT");
            editSTDLowLeftLampRightLimit.Text = data.Get("STD_LOW_LEFT_LAMP_RIGHT_LIMIT");
            editSTDLowRightLampHighLimit.Text = data.Get("STD_LOW_RIGHT_LAMP_HIGH_LIMIT");
            editSTDLowRightLampLowLimit.Text = data.Get("STD_LOW_RIGHT_LAMP_LOW_LIMIT");
            editSTDLowRightLampLeftLimit.Text = data.Get("STD_LOW_RIGHT_LAMP_LEFT_LIMIT");
            editSTDLowRightLampRightLimit.Text = data.Get("STD_LOW_RIGHT_LAMP_RIGHT_LIMIT");


            editSTDHighCDHigh.Text = data.Get("STD_HIGH_CD_HIGH");
            editSTDHighCDLow.Text = data.Get("STD_HIGH_CD_LOW");
            editSTDHighLeftLampHighLimit.Text = data.Get("STD_HIGH_LEFT_LAMP_HIGH_LIMIT");
            editSTDHighLeftLampLowLimit.Text = data.Get("STD_HIGH_LEFT_LAMP_LOW_LIMIT");
            editSTDHighLeftLampLeftLimit.Text = data.Get("STD_HIGH_LEFT_LAMP_LEFT_LIMIT");
            editSTDHighLeftLampRightLimit.Text = data.Get("STD_HIGH_LEFT_LAMP_RIGHT_LIMIT");
            editSTDHighRightLampHighLimit.Text = data.Get("STD_HIGH_RIGHT_LAMP_HIGH_LIMIT");
            editSTDHighRightLampLowLimit.Text = data.Get("STD_HIGH_RIGHT_LAMP_LOW_LIMIT");
            editSTDHighRightLampLeftLimit.Text = data.Get("STD_HIGH_RIGHT_LAMP_LEFT_LIMIT");
            editSTDHighRightLampRightLimit.Text = data.Get("STD_HIGH_RIGHT_LAMP_RIGHT_LIMIT");


        }

        private void BTN_DETAIL_Click(object sender, EventArgs e)
        {
            AdminModel adminModel = new AdminModel();
            adminModel.ModelName = editModelName.Text;

            adminModel.Show();
        }

        private void BTN_MODIFY_Click(object sender, EventArgs e)
        {
            String keyModelName = listBox1.SelectedItem.ToString();

            String ModelName = editModelName.Text;
            if (String.IsNullOrWhiteSpace(ModelName))
            {
                MessageBox.Show("모델명을 입력하세요");
                return;
            }
            List<DB_DATA> dbData = _GV.DBController.GetModelData(keyModelName);
            if (dbData == null || dbData.Count == 0)
            {

                //기존 데이터가 없으면 신규 저장
                DB_DATA viewData = GetModelData();
                //DB_DATA newData = dbData[0];
                viewData.Set("MODEL_NAME", ModelName);

                viewData.Set("CREATE_DATE", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                viewData.Set("IS_USE", "Y");

                int nRc = _GV.DBController.InsertCarModel(viewData, ModelName);


                if (nRc == 0)
                {
                    GWA.STM("저장되었습니다.");
                }
                else
                {
                    GWA.STM("모델 저장 실패.");
                }
                SetModelList();
            }
            else
            {

                DB_DATA viewData = GetModelData();
                DB_DATA newData = dbData[0];
                newData.Set("N_ID", null);
                newData.Set("MODEL_NAME", ModelName);



                newData.Set("MODEL_HANDLE_POS", viewData.Get("MODEL_HANDLE_POS"));
                newData.Set("MODEL_ALIGN_METHOD", viewData.Get("MODEL_ALIGN_METHOD"));
                newData.Set("MODEL_MEASURE_TYPE", viewData.Get("MODEL_MEASURE_TYPE"));

                newData.Set("MODEL_HIGH_HOR_DISTANCE", viewData.Get("MODEL_HIGH_HOR_DISTANCE"));
                newData.Set("MODEL_HIGH_VER_DISTANCE", viewData.Get("MODEL_HIGH_VER_DISTANCE"));
                newData.Set("MODEL_HIGH_DEP_DISTANCE", viewData.Get("MODEL_HIGH_DEP_DISTANCE"));
                newData.Set("MODEL_LOW_HOR_DISTANCE", viewData.Get("MODEL_LOW_HOR_DISTANCE"));
                newData.Set("MODEL_LOW_VER_DISTANCE", viewData.Get("MODEL_LOW_VER_DISTANCE"));
                newData.Set("MODEL_LOW_DEP_DISTANCE", viewData.Get("MODEL_LOW_DEP_DISTANCE"));

                newData.Set("ADAS_HOR_DISTANCE", viewData.Get("ADAS_HOR_DISTANCE"));
                newData.Set("ADAS_VER_DISTANCE", viewData.Get("ADAS_VER_DISTANCE"));
                newData.Set("ADAS_DEP_DISTANCE", viewData.Get("ADAS_DEP_DISTANCE"));


                newData.Set("STD_LOW_CD_HIGH", viewData.Get("STD_LOW_CD_HIGH"));
                newData.Set("STD_LOW_CD_LOW", viewData.Get("STD_LOW_CD_LOW"));
                newData.Set("STD_LOW_LEFT_LAMP_HIGH_LIMIT", viewData.Get("STD_LOW_LEFT_LAMP_HIGH_LIMIT"));
                newData.Set("STD_LOW_LEFT_LAMP_LOW_LIMIT", viewData.Get("STD_LOW_LEFT_LAMP_LOW_LIMIT"));
                newData.Set("STD_LOW_LEFT_LAMP_LEFT_LIMIT", viewData.Get("STD_LOW_LEFT_LAMP_LEFT_LIMIT"));
                newData.Set("STD_LOW_LEFT_LAMP_RIGHT_LIMIT", viewData.Get("STD_LOW_LEFT_LAMP_RIGHT_LIMIT"));
                newData.Set("STD_LOW_RIGHT_LAMP_HIGH_LIMIT", viewData.Get("STD_LOW_RIGHT_LAMP_HIGH_LIMIT"));
                newData.Set("STD_LOW_RIGHT_LAMP_LOW_LIMIT", viewData.Get("STD_LOW_RIGHT_LAMP_LOW_LIMIT"));
                newData.Set("STD_LOW_RIGHT_LAMP_LEFT_LIMIT", viewData.Get("STD_LOW_RIGHT_LAMP_LEFT_LIMIT"));
                newData.Set("STD_LOW_RIGHT_LAMP_RIGHT_LIMIT", viewData.Get("STD_LOW_RIGHT_LAMP_RIGHT_LIMIT"));

                newData.Set("STD_HIGH_CD_HIGH", viewData.Get("STD_HIGH_CD_HIGH"));
                newData.Set("STD_HIGH_CD_LOW", viewData.Get("STD_HIGH_CD_LOW"));
                newData.Set("STD_HIGH_LEFT_LAMP_HIGH_LIMIT", viewData.Get("STD_HIGH_LEFT_LAMP_HIGH_LIMIT"));
                newData.Set("STD_HIGH_LEFT_LAMP_LOW_LIMIT", viewData.Get("STD_HIGH_LEFT_LAMP_LOW_LIMIT"));
                newData.Set("STD_HIGH_LEFT_LAMP_LEFT_LIMIT", viewData.Get("STD_HIGH_LEFT_LAMP_LEFT_LIMIT"));
                newData.Set("STD_HIGH_LEFT_LAMP_RIGHT_LIMIT", viewData.Get("STD_HIGH_LEFT_LAMP_RIGHT_LIMIT"));
                newData.Set("STD_HIGH_RIGHT_LAMP_HIGH_LIMIT", viewData.Get("STD_HIGH_RIGHT_LAMP_HIGH_LIMIT"));
                newData.Set("STD_HIGH_RIGHT_LAMP_LOW_LIMIT", viewData.Get("STD_HIGH_RIGHT_LAMP_LOW_LIMIT"));
                newData.Set("STD_HIGH_RIGHT_LAMP_LEFT_LIMIT", viewData.Get("STD_HIGH_RIGHT_LAMP_LEFT_LIMIT"));
                newData.Set("STD_HIGH_RIGHT_LAMP_RIGHT_LIMIT", viewData.Get("STD_HIGH_RIGHT_LAMP_RIGHT_LIMIT"));





                newData.Set("CREATE_DATE", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                newData.Set("IS_USE", "Y");

                int nRc = _GV.DBController.InsertCarModel(newData, keyModelName);


                if (nRc == 0)
                {
                    GWA.STM("저장되었습니다.");
                }
                else
                {
                    GWA.STM("저장 실패.");
                }

                SetModelList();

            }
        }

        private void BTN_DELETE_Click(object sender, EventArgs e)
        {
            String keyModelName = listBox1.SelectedItem.ToString();
            _GV.DBController.DeleteCarModel(keyModelName);
            SetModelList();


            //DialogResult result = MessageBox.Show(
            //        keyModelName + "을 삭제하시겠습니까?",
            //        "확인",
            //        MessageBoxButtons.YesNo,
            //        MessageBoxIcon.Question
            //    );

            //if (result == DialogResult.Yes)
            //{

            //}



        }

        private void comModelHandlePos_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


    }
}
