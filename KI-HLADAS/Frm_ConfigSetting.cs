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
                // 기본값 설정
                comboBox1.SelectedIndex = 0; // 좌->우
                comboBox2.SelectedIndex = 0; // 상향->하향
                comboBox3.SelectedIndex = 0; // 4항목
                return;
            }
            DB_DATA dbData = rows[0];

            // 측정방향 (좌->우 = 0, 우->좌 = 1)
            string sideDir = dbData.Get("SIDE_PRIORITY");
            if (!string.IsNullOrEmpty(sideDir))
            {
                int idx;
                if (int.TryParse(sideDir, out idx) && idx >= 0 && idx < comboBox1.Items.Count)
                    comboBox1.SelectedIndex = idx;
                else
                    comboBox1.SelectedIndex = 0;
            }
            else
            {
                comboBox1.SelectedIndex = 0;
            }

            // 측정순서 (상향->하향 = 0, 하향->상향 = 1)
            string beamDir = dbData.Get("BEAM_PRIORITY");
            if (!string.IsNullOrEmpty(beamDir))
            {
                int idx;
                if (int.TryParse(beamDir, out idx) && idx >= 0 && idx < comboBox2.Items.Count)
                    comboBox2.SelectedIndex = idx;
                else
                    comboBox2.SelectedIndex = 0;
            }
            else
            {
                comboBox2.SelectedIndex = 0;
            }

            // 검사항목수 (4항목 = 0, 2항목 = 1)
            string itemCount = dbData.Get("ITEM_COUNT");
            if (!string.IsNullOrEmpty(itemCount))
            {
                int idx;
                if (int.TryParse(itemCount, out idx) && idx >= 0 && idx < comboBox3.Items.Count)
                    comboBox3.SelectedIndex = idx;
                else
                    comboBox3.SelectedIndex = 0;
            }
            else
            {
                comboBox3.SelectedIndex = 0;
            }

            // 카메라 ID
            string inCam = dbData.Get("INCAM_ID");
            if (!string.IsNullOrEmpty(inCam)) textBox1.Text = inCam;

            string outCam = dbData.Get("OUTCAM_ID");
            if (!string.IsNullOrEmpty(outCam)) textBox2.Text = outCam;

            // 서버 설정
            string ip = dbData.Get("IP");
            if (!string.IsNullOrEmpty(ip)) textBox4.Text = ip;

            string port = dbData.Get("PORT");
            if (!string.IsNullOrEmpty(port)) textBox5.Text = port;

            // 오프셋
            string oxL = dbData.Get("OFFSET_XL");
            if (!string.IsNullOrEmpty(oxL)) textBox6.Text = oxL;

            string oyL = dbData.Get("OFFSET_YL");
            if (!string.IsNullOrEmpty(oyL)) textBox8.Text = oyL;

            string oxR = dbData.Get("OFFSET_XR");
            if (!string.IsNullOrEmpty(oxR)) textBox3.Text = oxR;

            string oyR = dbData.Get("OFFSET_YR");
            if (!string.IsNullOrEmpty(oyR)) textBox9.Text = oyR;

            // DB 경로
            string dbPath = dbData.Get("DBPATH");
            if (!string.IsNullOrEmpty(dbPath)) textBox13.Text = dbPath;
        }

        private void BTN_CAM_SAVE_Click(object sender, EventArgs e)
        {
            DB_DATA data;
            _GV.DBController.GetColumnNameData("APP_SETTING", out data);

            // 측정 설정
            data.Set("SIDE_PRIORITY", comboBox1.SelectedIndex.ToString());
            data.Set("BEAM_PRIORITY", comboBox2.SelectedIndex.ToString());
            data.Set("ITEM_COUNT", comboBox3.SelectedIndex.ToString());

            // 카메라
            data.Set("INCAM_ID", textBox1.Text);
            data.Set("OUTCAM_ID", textBox2.Text);

            // 서버
            data.Set("IP", textBox4.Text);
            data.Set("PORT", textBox5.Text);

            // 오프셋
            data.Set("OFFSET_XL", textBox6.Text);
            data.Set("OFFSET_YL", textBox8.Text);
            data.Set("OFFSET_XR", textBox3.Text);
            data.Set("OFFSET_YR", textBox9.Text);

            // DB
            data.Set("DBPATH", textBox13.Text);

            data.Set("CREATE_DATE", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            data.Set("IS_USE", "Y");

            _GV.DBController.InsertSetting(data);

            // HLTConfig INI에도 Priority/BeamPriority 저장
            // (다음 검사 시작 시 Frm_HLTView가 읽어서 InspectionManager에 설정)
            try
            {
                string iniPath = System.IO.Path.Combine(Application.StartupPath, "Config.ini");
                var hltConfig = new KI_HLADAS.HLT.HLTConfig(iniPath);
                hltConfig.Load();
                hltConfig.Priority = comboBox1.SelectedIndex.ToString();
                hltConfig.BeamPriority = comboBox2.SelectedIndex.ToString();
                hltConfig.Save();
            }
            catch { }

            MessageBox.Show("설정이 저장되었습니다.", "저장", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}
