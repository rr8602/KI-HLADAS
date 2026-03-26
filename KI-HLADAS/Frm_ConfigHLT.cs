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
        private int _toastSeq;
        private TaskCompletionSource<bool> _confirmTcs;

        public Frm_ConfigHLT()
        {
            InitializeComponent();
            this.Controls.Add(_toastLabel);
            this.Controls.Add(_confirmPanel);
            WireToastAndConfirmEvents();
        }

        private void WireToastAndConfirmEvents()
        {
            _toastLabel.Click += (s, e) => _toastLabel.Visible = false;
            _confirmYes.Click += (s, e) => { _confirmPanel.Visible = false; _confirmTcs?.TrySetResult(true); };
            _confirmNo.Click += (s, e) => { _confirmPanel.Visible = false; _confirmTcs?.TrySetResult(false); };
        }

        #region 알림 표시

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

        private Task<bool> ShowConfirmAsync(string msg)
        {
            _confirmTcs = new TaskCompletionSource<bool>();
            _confirmMsg.Text = msg;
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
            if (DesignMode) return;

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
            cboBeamPriority.SelectedIndex = _config.BeamPriority == "1" ? 1 : 0;
            int dt = 0;
            int.TryParse(_config.DisplayType ?? "0", out dt);
            cboDisplayType.SelectedIndex = Math.Min(dt, 1);
            txtModelNM.Text = _config.ModelNM ?? "";
            txtAlignCamID.Text = _config.InCamID ?? "1";
            txtMeasureCamID.Text = _config.OutCamID ?? "2";
            txtOffsetXL.Text = _config.OffsetXL.ToString();
            txtOffsetYL.Text = _config.OffsetYL.ToString();
            txtOffsetXR.Text = _config.OffsetXR.ToString();
            txtOffsetYR.Text = _config.OffsetYR.ToString();
            txtDBPath.Text = _config.DBPath ?? "";
            cboItemCount.SelectedIndex = _config.ItemCount == "1" ? 1 : 0;
        }

        private void btnSaveConfig_Click(object sender, EventArgs e)
        {
            try
            {
                if (_config == null) return;
                _config.IP = txtIP.Text;
                _config.Port = txtPort.Text;
                _config.Priority = cboPriority.SelectedIndex.ToString();
                _config.BeamPriority = cboBeamPriority.SelectedIndex.ToString();
                _config.DisplayType = cboDisplayType.SelectedIndex.ToString();
                _config.ModelNM = txtModelNM.Text;
                _config.InCamID = txtAlignCamID.Text;
                _config.OutCamID = txtMeasureCamID.Text;
                int oxl, oyl, oxr, oyr;
                int.TryParse(txtOffsetXL.Text, out oxl); _config.OffsetXL = oxl;
                int.TryParse(txtOffsetYL.Text, out oyl); _config.OffsetYL = oyl;
                int.TryParse(txtOffsetXR.Text, out oxr); _config.OffsetXR = oxr;
                int.TryParse(txtOffsetYR.Text, out oyr); _config.OffsetYR = oyr;
                _config.DBPath = txtDBPath.Text;
                _config.ItemCount = cboItemCount.SelectedIndex.ToString();
                _config.Save();
                ShowToast("설정이 저장되었습니다.");
            }
            catch (Exception ex)
            {
                ShowToast("저장 실패: " + ex.Message);
            }
        }

        #endregion

        #region 모델 파라미터 (tbl_Model + tbl_StdData 통합 관리)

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
            string modelName = lstModelParams.SelectedItem.ToString();
            try
            {
                var data = _database.FindModelParam(modelName);
                if (data != null) DisplayModelParam(data);
            }
            catch { }
            try
            {
                var std = _database.FindStdData(modelName);
                if (std != null) DisplayMdlStdData(std);
            }
            catch { }
        }

        private void DisplayMdlStdData(StandardData d)
        {
            txtMdlH_CD_1DS.Text = d.HighCD1DS.ToString();
            txtMdlH_CD_2DS.Text = d.HighCD2DS.ToString();
            txtMdlH_AN_L_U.Text = d.HighLeftUp.ToString();
            txtMdlH_AN_L_D.Text = d.HighLeftDown.ToString();
            txtMdlH_AN_L_L.Text = d.HighLeftLeft.ToString();
            txtMdlH_AN_L_R.Text = d.HighLeftRight.ToString();
            txtMdlH_AN_R_U.Text = d.HighRightUp.ToString();
            txtMdlH_AN_R_D.Text = d.HighRightDown.ToString();
            txtMdlH_AN_R_L.Text = d.HighRightLeft.ToString();
            txtMdlH_AN_R_R.Text = d.HighRightRight.ToString();
            txtMdlL_CD_MAX.Text = d.LowCDMax.ToString();
            txtMdlL_CD_MIN.Text = d.LowCDMin.ToString();
            txtMdlL_AN_L_U.Text = d.LowAngleLU.ToString();
            txtMdlL_AN_L_D.Text = d.LowAngleLD.ToString();
            txtMdlL_AN_H_U.Text = d.LowAngleHU.ToString();
            txtMdlL_AN_H_D.Text = d.LowAngleHD.ToString();
        }

        private StandardData CollectMdlStdData()
        {
            var d = new StandardData();
            d.ModelName = txtMdlModelNM.Text;
            int v;
            int.TryParse(txtMdlH_CD_1DS.Text, out v); d.HighCD1DS = v;
            int.TryParse(txtMdlH_CD_2DS.Text, out v); d.HighCD2DS = v;
            int.TryParse(txtMdlH_AN_L_U.Text, out v); d.HighLeftUp = v;
            int.TryParse(txtMdlH_AN_L_D.Text, out v); d.HighLeftDown = v;
            int.TryParse(txtMdlH_AN_L_L.Text, out v); d.HighLeftLeft = v;
            int.TryParse(txtMdlH_AN_L_R.Text, out v); d.HighLeftRight = v;
            int.TryParse(txtMdlH_AN_R_U.Text, out v); d.HighRightUp = v;
            int.TryParse(txtMdlH_AN_R_D.Text, out v); d.HighRightDown = v;
            int.TryParse(txtMdlH_AN_R_L.Text, out v); d.HighRightLeft = v;
            int.TryParse(txtMdlH_AN_R_R.Text, out v); d.HighRightRight = v;
            int.TryParse(txtMdlL_CD_MAX.Text, out v); d.LowCDMax = v;
            int.TryParse(txtMdlL_CD_MIN.Text, out v); d.LowCDMin = v;
            int.TryParse(txtMdlL_AN_L_U.Text, out v); d.LowAngleLU = v;
            int.TryParse(txtMdlL_AN_L_D.Text, out v); d.LowAngleLD = v;
            int.TryParse(txtMdlL_AN_H_U.Text, out v); d.LowAngleHU = v;
            int.TryParse(txtMdlL_AN_H_D.Text, out v); d.LowAngleHD = v;
            return d;
        }

        private void DisplayModelParam(ModelParamData d)
        {
            txtMdlModelNM.Text = d.ModelNM;
            cboMdlAlignMethod.Text = d.A_ALGORI;
            cboMdlMeasureType.Text = d.C_ALGORI;
            cboMdlHandlePos.Text = d.E_HDLPOS;
        }

        private ModelParamData CollectModelParam()
        {
            var d = new ModelParamData();
            d.ModelNM = txtMdlModelNM.Text;
            d.A_ALGORI = cboMdlAlignMethod.Text;
            d.C_ALGORI = cboMdlMeasureType.Text;
            d.E_HDLPOS = cboMdlHandlePos.Text;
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
                _database.SaveStdData(CollectMdlStdData());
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
                _database.SaveStdData(CollectMdlStdData());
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
                _database.DeleteStdData(model);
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
