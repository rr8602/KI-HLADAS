using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using KI_HLADAS.HLT;
using KI_HLADAS.HLT.Models;

namespace KI_HLADAS
{
    public partial class Frm_ConfigHLT : Form
    {
        private HLTDatabase _database;
        private HLTConfig _config;
        private Label _toastLabel;
        private int _toastSeq;

        // 확인 패널
        private Panel _confirmPanel;
        private Label _confirmMsg;
        private Button _confirmYes;
        private Button _confirmNo;
        private TaskCompletionSource<bool> _confirmTcs;

        public Frm_ConfigHLT()
        {
            InitializeComponent();
            InitializeUI();
            InitToast();
            InitConfirmPanel();
        }

        #region 알림 표시 (폼 내부 토스트 + 확인 패널)

        private void InitToast()
        {
            _toastLabel = new Label
            {
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(255, 80, 80),
                ForeColor = Color.White,
                Font = new Font("맑은 고딕", 10f, FontStyle.Bold),
                Visible = false,
                Height = 36,
                Padding = new Padding(10, 0, 10, 0)
            };
            _toastLabel.Click += (s, e) => _toastLabel.Visible = false;
            this.Controls.Add(_toastLabel);
            _toastLabel.BringToFront();
        }

        private void InitConfirmPanel()
        {
            _confirmPanel = new Panel
            {
                Size = new Size(350, 120),
                BackColor = Color.FromArgb(60, 60, 65),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };

            _confirmMsg = new Label
            {
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White,
                Font = new Font("맑은 고딕", 10f, FontStyle.Bold),
                Location = new Point(10, 10),
                Size = new Size(330, 50)
            };
            _confirmPanel.Controls.Add(_confirmMsg);

            _confirmYes = new Button
            {
                Text = "예",
                Size = new Size(100, 35),
                Location = new Point(60, 70),
                Font = new Font("맑은 고딕", 10f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(0, 122, 204),
                FlatStyle = FlatStyle.Flat
            };
            _confirmYes.FlatAppearance.BorderSize = 0;
            _confirmYes.Click += (s, e) => { _confirmPanel.Visible = false; _confirmTcs?.TrySetResult(true); };
            _confirmPanel.Controls.Add(_confirmYes);

            _confirmNo = new Button
            {
                Text = "아니오",
                Size = new Size(100, 35),
                Location = new Point(190, 70),
                Font = new Font("맑은 고딕", 10f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(180, 40, 40),
                FlatStyle = FlatStyle.Flat
            };
            _confirmNo.FlatAppearance.BorderSize = 0;
            _confirmNo.Click += (s, e) => { _confirmPanel.Visible = false; _confirmTcs?.TrySetResult(false); };
            _confirmPanel.Controls.Add(_confirmNo);

            this.Controls.Add(_confirmPanel);
            _confirmPanel.BringToFront();
        }

        private async void ShowToast(string msg)
        {
            int seq = ++_toastSeq;
            _toastLabel.Text = msg;
            using (var g = _toastLabel.CreateGraphics())
            {
                int w = (int)g.MeasureString(msg, _toastLabel.Font).Width + 40;
                _toastLabel.Width = Math.Max(200, Math.Min(w, this.ClientSize.Width - 20));
            }
            _toastLabel.Left = (this.ClientSize.Width - _toastLabel.Width) / 2;
            _toastLabel.Top = 10;
            _toastLabel.Visible = true;
            _toastLabel.BringToFront();
            await Task.Delay(2500);
            if (_toastSeq == seq) _toastLabel.Visible = false;
        }

        /// <summary>폼 내부에 확인 패널을 표시하고 예/아니오 결과를 반환</summary>
        private Task<bool> ShowConfirmAsync(string msg)
        {
            _confirmTcs = new TaskCompletionSource<bool>();
            _confirmMsg.Text = msg;
            // 폼 가운데 배치
            _confirmPanel.Left = (this.ClientSize.Width - _confirmPanel.Width) / 2;
            _confirmPanel.Top = (this.ClientSize.Height - _confirmPanel.Height) / 2;
            _confirmPanel.Visible = true;
            _confirmPanel.BringToFront();
            _confirmYes.Focus();
            return _confirmTcs.Task;
        }

        #endregion

        #region 초기화

        private void Frm_ConfigHLT_Load(object sender, EventArgs e)
        {
            try
            {
                string dbPath = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "..", "System", "Data.mdb");
                _database = new HLTDatabase(dbPath);
                _database.InitDB();
            }
            catch { }

            try
            {
                string iniPath = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "Config.ini");
                _config = new HLTConfig(iniPath);
                _config.Load();
                LoadConfigUI();
            }
            catch { }

            LoadStdModelList();
            LoadModelParamList();
        }

        #endregion

        #region Config.ini 설정

        private void LoadConfigUI()
        {
            if (_config == null) return;
            txtIP.Text = _config.IP ?? "";
            txtPort.Text = _config.Port ?? "";
            cboPriority.SelectedIndex = _config.Priority == "1" ? 1 : 0;
            int dt = 0;
            int.TryParse(_config.DisplayType ?? "0", out dt);
            cboDisplayType.SelectedIndex = Math.Min(dt, 1);
            txtModelNM.Text = _config.ModelNM ?? "";
        }

        private void btnSaveConfig_Click(object sender, EventArgs e)
        {
            try
            {
                if (_config == null) return;
                _config.IP = txtIP.Text;
                _config.Port = txtPort.Text;
                _config.Priority = cboPriority.SelectedIndex.ToString();
                _config.DisplayType = cboDisplayType.SelectedIndex.ToString();
                _config.ModelNM = txtModelNM.Text;
                _config.Save();
                ShowToast("설정이 저장되었습니다.");
            }
            catch (Exception ex)
            {
                ShowToast("저장 실패: " + ex.Message);
            }
        }

        #endregion

        #region 판정 기준 (tbl_StdData)

        private void LoadStdModelList()
        {
            lstStdModels.Items.Clear();
            if (_database == null) return;
            try
            {
                var models = _database.GetStdModelList();
                foreach (string m in models) lstStdModels.Items.Add(m);
            }
            catch { }
        }

        private void lstStdModels_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstStdModels.SelectedItem == null || _database == null) return;
            try
            {
                var data = _database.FindStdData(lstStdModels.SelectedItem.ToString());
                if (data != null) DisplayStdData(data);
            }
            catch { }
        }

        private void DisplayStdData(StandardData d)
        {
            txtStdModelNM.Text = d.ModelName;
            txtH_CD_1DS.Text = d.HighCD1DS.ToString();
            txtH_CD_2DS.Text = d.HighCD2DS.ToString();
            txtH_CD_4DS.Text = d.HighCD4DS.ToString();
            txtH_AN_L_U.Text = d.HighLeftUp.ToString();
            txtH_AN_L_D.Text = d.HighLeftDown.ToString();
            txtH_AN_L_L.Text = d.HighLeftLeft.ToString();
            txtH_AN_L_R.Text = d.HighLeftRight.ToString();
            txtH_AN_R_U.Text = d.HighRightUp.ToString();
            txtH_AN_R_D.Text = d.HighRightDown.ToString();
            txtH_AN_R_L.Text = d.HighRightLeft.ToString();
            txtH_AN_R_R.Text = d.HighRightRight.ToString();
            txtL_CD_MAX.Text = d.LowCDMax.ToString();
            txtL_CD_MIN.Text = d.LowCDMin.ToString();
            txtL_AN_L_U.Text = d.LowAngleLU.ToString();
            txtL_AN_L_D.Text = d.LowAngleLD.ToString();
            txtL_AN_H_U.Text = d.LowAngleHU.ToString();
            txtL_AN_H_D.Text = d.LowAngleHD.ToString();
        }

        private StandardData CollectStdData()
        {
            var d = new StandardData();
            d.ModelName = txtStdModelNM.Text;
            int.TryParse(txtH_CD_1DS.Text, out int v); d.HighCD1DS = v;
            int.TryParse(txtH_CD_2DS.Text, out v); d.HighCD2DS = v;
            int.TryParse(txtH_CD_4DS.Text, out v); d.HighCD4DS = v;
            int.TryParse(txtH_AN_L_U.Text, out v); d.HighLeftUp = v;
            int.TryParse(txtH_AN_L_D.Text, out v); d.HighLeftDown = v;
            int.TryParse(txtH_AN_L_L.Text, out v); d.HighLeftLeft = v;
            int.TryParse(txtH_AN_L_R.Text, out v); d.HighLeftRight = v;
            int.TryParse(txtH_AN_R_U.Text, out v); d.HighRightUp = v;
            int.TryParse(txtH_AN_R_D.Text, out v); d.HighRightDown = v;
            int.TryParse(txtH_AN_R_L.Text, out v); d.HighRightLeft = v;
            int.TryParse(txtH_AN_R_R.Text, out v); d.HighRightRight = v;
            int.TryParse(txtL_CD_MAX.Text, out v); d.LowCDMax = v;
            int.TryParse(txtL_CD_MIN.Text, out v); d.LowCDMin = v;
            int.TryParse(txtL_AN_L_U.Text, out v); d.LowAngleLU = v;
            int.TryParse(txtL_AN_L_D.Text, out v); d.LowAngleLD = v;
            int.TryParse(txtL_AN_H_U.Text, out v); d.LowAngleHU = v;
            int.TryParse(txtL_AN_H_D.Text, out v); d.LowAngleHD = v;
            return d;
        }

        private void btnStdAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtStdModelNM.Text))
                {
                    ShowToast("모델명을 입력하세요.");
                    return;
                }
                if (_database == null) { ShowToast("DB 초기화 실패"); return; }
                _database.SaveStdData(CollectStdData());
                LoadStdModelList();
            }
            catch (Exception ex) { ShowToast(ex.Message); }
        }

        private void btnStdEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtStdModelNM.Text))
                {
                    ShowToast("모델명을 입력하세요.");
                    return;
                }
                if (lstStdModels.SelectedItem == null) { ShowToast("수정할 항목을 선택하세요."); return; }
                if (_database == null) { ShowToast("DB 초기화 실패"); return; }
                _database.SaveStdData(CollectStdData());
                LoadStdModelList();
            }
            catch (Exception ex) { ShowToast(ex.Message); }
        }

        private async void btnStdDel_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstStdModels.SelectedItem == null) { ShowToast("삭제할 항목을 선택하세요."); return; }
                if (_database == null) { ShowToast("DB 초기화 실패"); return; }
                string model = lstStdModels.SelectedItem.ToString();
                if (!await ShowConfirmAsync(model + " 삭제하시겠습니까?")) return;
                _database.DeleteStdData(model);
                LoadStdModelList();
            }
            catch (Exception ex) { ShowToast(ex.Message); }
        }

        #endregion

        #region 모델 파라미터 (tbl_Model)

        private void LoadModelParamList()
        {
            lstModelParams.Items.Clear();
            if (_database == null) return;
            try
            {
                var models = _database.GetModelParamList();
                foreach (string m in models) lstModelParams.Items.Add(m);
            }
            catch { }
        }

        private void lstModelParams_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstModelParams.SelectedItem == null || _database == null) return;
            try
            {
                var data = _database.FindModelParam(lstModelParams.SelectedItem.ToString());
                if (data != null) DisplayModelParam(data);
            }
            catch { }
        }

        private void DisplayModelParam(ModelParamData d)
        {
            txtMdlModelNM.Text = d.ModelNM;
            txtA_HP_CNT.Text = d.A_HP_CNT;
            txtA_HP_THE.Text = d.A_HP_THE;
            txtM_HP_CNT.Text = d.M_HP_CNT;
            txtM_HP_THE.Text = d.M_HP_THE;
            txtM_CL_CNT.Text = d.M_CL_CNT;
            txtM_CL_THE.Text = d.M_CL_THE;
            txtM_OFF_XL.Text = d.M_OFF_XL;
            txtM_OFF_YL.Text = d.M_OFF_YL;
            txtM_OFF_XR.Text = d.M_OFF_XR;
            txtM_OFF_YR.Text = d.M_OFF_YR;
            txtM_EXPOSU.Text = d.M_EXPOSU;
            txtA_EXPOSU.Text = d.A_EXPOSU;
        }

        private ModelParamData CollectModelParam()
        {
            var d = new ModelParamData();
            d.ModelNM = txtMdlModelNM.Text;
            d.A_HP_CNT = txtA_HP_CNT.Text;
            d.A_HP_THE = txtA_HP_THE.Text;
            d.M_HP_CNT = txtM_HP_CNT.Text;
            d.M_HP_THE = txtM_HP_THE.Text;
            d.M_CL_CNT = txtM_CL_CNT.Text;
            d.M_CL_THE = txtM_CL_THE.Text;
            d.M_OFF_XL = txtM_OFF_XL.Text;
            d.M_OFF_YL = txtM_OFF_YL.Text;
            d.M_OFF_XR = txtM_OFF_XR.Text;
            d.M_OFF_YR = txtM_OFF_YR.Text;
            d.M_EXPOSU = txtM_EXPOSU.Text;
            d.A_EXPOSU = txtA_EXPOSU.Text;
            return d;
        }

        private void btnMdlAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMdlModelNM.Text))
                {
                    ShowToast("모델명을 입력하세요.");
                    return;
                }
                if (_database == null) { ShowToast("DB 초기화 실패"); return; }
                _database.SaveModelParam(CollectModelParam());
                LoadModelParamList();
            }
            catch (Exception ex) { ShowToast(ex.Message); }
        }

        private void btnMdlEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMdlModelNM.Text))
                {
                    ShowToast("모델명을 입력하세요.");
                    return;
                }
                if (lstModelParams.SelectedItem == null) { ShowToast("수정할 항목을 선택하세요."); return; }
                if (_database == null) { ShowToast("DB 초기화 실패"); return; }
                _database.SaveModelParam(CollectModelParam());
                LoadModelParamList();
            }
            catch (Exception ex) { ShowToast(ex.Message); }
        }

        private async void btnMdlDel_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstModelParams.SelectedItem == null) { ShowToast("삭제할 항목을 선택하세요."); return; }
                if (_database == null) { ShowToast("DB 초기화 실패"); return; }
                string model = lstModelParams.SelectedItem.ToString();
                if (!await ShowConfirmAsync(model + " 삭제하시겠습니까?")) return;
                _database.DeleteModelParam(model);
                LoadModelParamList();
            }
            catch (Exception ex) { ShowToast(ex.Message); }
        }

        #endregion

        private void Frm_ConfigHLT_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_database != null) { _database.Dispose(); _database = null; }
        }
    }
}
