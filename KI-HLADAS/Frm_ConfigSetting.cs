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

            if(rows == null || rows.Count < 1)
            {
                return;
            }
            DB_DATA dbData = rows[0];
            editCam1IP.Text = dbData.Get("CAM1_IP");
            editCam2IP.Text = dbData.Get("CAM2_IP");

        }
        private void BTN_CAM_SAVE_Click(object sender, EventArgs e)
        {
            DB_DATA data;
            _GV.DBController.GetColumnNameData("APP_SETTING", out data);

            data.Set("CAM1_IP", editCam1IP.Text);
            data.Set("CAM2_IP", editCam2IP.Text);
            data.Set("CREATE_DATE", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            data.Set("IS_USE", "Y");

            _GV.DBController.InsertSetting(data);

        }


    }
}
