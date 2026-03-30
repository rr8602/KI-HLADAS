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
    public partial class Frm_ConfigSetting : Form
    {
        GlobalClass _GV = GlobalClass.Instance;

        public Frm_ConfigSetting()
        {
            InitializeComponent();
        }
        private void Frm_ConfigSetting_Load(object sender, EventArgs e)
        {
            LoadSetting();
        }

        private void LoadSetting()
        {
            List<DB_DATA> rows = new List<DB_DATA>();
            rows = _GV.DBController.GetSettingData();

            if (rows == null || rows.Count < 1)
            {
                return;
            }
            DB_DATA dbData = rows[0];

            editPLCIP.Text = dbData.Get("PLC_IP");
            editPLCPort.Text = dbData.Get("PLC_PORT");
            editSecJudge.Text = dbData.Get("SEC_JUDGE");
            editSecDisplay.Text = dbData.Get("SEC_DISPLAY");
            comMeasureDirection.SelectedItem = dbData.Get("MEASURE_DIRECTION");
            comMeasureOrder.SelectedItem = dbData.Get("MEASURE_ORDER");
            comMeasureUnit.SelectedItem = dbData.Get("MEASURE_UNIT");
            editMeasureOKScope.Text = dbData.Get("MEASURE_OK_SCOPE");
            editDistanceVehicleCenter.Text = dbData.Get("DISTANCE_VEHICLE_CENTER");
            editDistanceSTDHeight.Text = dbData.Get("DISTANCE_STD_HEIGHT");
            editDistanceLRMaxLimit.Text = dbData.Get("DISTANCE_LR_MAX_LIMIT");
            editDistanceUDMaxLimit.Text = dbData.Get("DISTANCE_UD_MAX_LIMIT");
            editAutoHomeCount.Text = dbData.Get("AUTO_HOME_COUNT");

        }
        private void BTN_CAM_SAVE_Click(object sender, EventArgs e)
        {
            DB_DATA data;
            _GV.DBController.GetColumnNameData("APP_SETTING", out data);

            data.Set("PLC_IP", editPLCIP.Text);
            data.Set("PLC_PORT", editPLCPort.Text);
            data.Set("SEC_JUDGE", editSecJudge.Text);
            data.Set("SEC_DISPLAY", editSecDisplay.Text);
            data.Set("MEASURE_DIRECTION", comMeasureDirection.SelectedItem.ToString());
            data.Set("MEASURE_ORDER", comMeasureOrder.SelectedItem.ToString());
            data.Set("MEASURE_UNIT", comMeasureUnit.SelectedItem.ToString());
            data.Set("MEASURE_OK_SCOPE", editMeasureOKScope.Text);

            data.Set("DISTANCE_VEHICLE_CENTER", editDistanceVehicleCenter.Text);
            data.Set("DISTANCE_STD_HEIGHT", editDistanceSTDHeight.Text);
            data.Set("DISTANCE_LR_MAX_LIMIT", editDistanceLRMaxLimit.Text);
            data.Set("DISTANCE_UD_MAX_LIMIT", editDistanceUDMaxLimit.Text);
            data.Set("AUTO_HOME_COUNT", editAutoHomeCount.Text);


            data.Set("CREATE_DATE", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            data.Set("IS_USE", "Y");

            _GV.DBController.InsertSetting(data);

        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
        }


    }
}
