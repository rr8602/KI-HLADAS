using System;
using System.Collections.Generic;
using KI_HLADAS.HLT.Models;

namespace KI_HLADAS.HLT
{
    /// <summary>
    /// SQLite DB 관리 (_SQLiteController 기반)
    /// CAR_MODEL: 모델 파라미터 + 판정 기준 통합
    /// APP_RESULT: 검사 결과 (BEAM_TYPE으로 HIGH/LOW 구분)
    /// </summary>
    public class HLTDatabase : _SQLiteController, IDisposable
    {
        private bool _disposed = false;

        public HLTDatabase(string dbFileName)
        {
            SetDBFile(dbFileName);
        }

        public void InitDB()
        {
        }

        #region 검사 결과 (APP_RESULT)

        /// <summary>
        /// 검사 결과 저장 → APP_RESULT (BEAM_TYPE으로 HIGH/LOW 구분)
        /// nHorL: 0=HIGH, 1=LOW
        /// </summary>
        public void InsertResult(HLTInspectionResult data, int nHorL)
        {
            string beamType = (nHorL == 0) ? "HIGH" : "LOW";

            string sql = string.Format(
                "INSERT INTO APP_RESULT (BEAM_TYPE, VIN, MODEL, TYPE, " +
                "L_CD, L_UD, L_LR, R_CD, R_UD, R_LR, " +
                "L_CD_PAN, L_UD_PAN, L_LR_PAN, R_CD_PAN, R_UD_PAN, R_LR_PAN, " +
                "TOTALPAN, HEIGHT_L, HEIGHT_R, SEND, TEST_DATE, " +
                "TEST_OK, CREATE_DATE, IS_USE) VALUES (" +
                "'{0}','{1}','{2}','{3}'," +
                "'{4}','{5}','{6}','{7}','{8}','{9}'," +
                "'{10}','{11}','{12}','{13}','{14}','{15}'," +
                "'{16}','{17}','{18}','{19}','{20}'," +
                "'{21}','{22}','Y')",
                Esc(beamType), Esc(data.VIN), Esc(data.MODEL), Esc(data.TYPE),
                Esc(data.L_CD), Esc(data.L_UD), Esc(data.L_LR),
                Esc(data.R_CD), Esc(data.R_UD), Esc(data.R_LR),
                Esc(data.L_CD_PAN), Esc(data.L_UD_PAN), Esc(data.L_LR_PAN),
                Esc(data.R_CD_PAN), Esc(data.R_UD_PAN), Esc(data.R_LR_PAN),
                Esc(data.TOTALPAN), Esc(data.HEIGHT_L), Esc(data.HEIGHT_R),
                Esc(data.SEND), Esc(data.TEST_DATE),
                Esc(data.TOTALPAN),
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            Exec(sql);
        }

        public void InsertCarInfo(string vin, string model, string step, string testDate)
        {
            // APP_RESULT에 통합 — 별도 테이블 불필요
        }

        /// <summary>
        /// VIN으로 결과 조회 (nHorL: 0=HIGH, 1=LOW)
        /// </summary>
        public HLTInspectionResult FindResultByVIN(string vin, int nHorL)
        {
            string beamType = (nHorL == 0) ? "HIGH" : "LOW";
            var result = new HLTInspectionResult();

            string sql = string.Format(
                "SELECT * FROM APP_RESULT WHERE VIN = '{0}' AND BEAM_TYPE = '{1}' ORDER BY N_ID DESC LIMIT 1",
                Esc(vin), beamType);

            List<DB_DATA> rows = LoadData(sql);
            if (rows != null && rows.Count > 0)
            {
                DB_DATA r = rows[0];
                result.VIN = r.Get("VIN") ?? "";
                result.MODEL = r.Get("MODEL") ?? "";
                result.TYPE = r.Get("TYPE") ?? "";
                result.L_CD = r.Get("L_CD") ?? "";
                result.L_UD = r.Get("L_UD") ?? "";
                result.L_LR = r.Get("L_LR") ?? "";
                result.R_CD = r.Get("R_CD") ?? "";
                result.R_UD = r.Get("R_UD") ?? "";
                result.R_LR = r.Get("R_LR") ?? "";
                result.L_CD_PAN = r.Get("L_CD_PAN") ?? "";
                result.L_UD_PAN = r.Get("L_UD_PAN") ?? "";
                result.L_LR_PAN = r.Get("L_LR_PAN") ?? "";
                result.R_CD_PAN = r.Get("R_CD_PAN") ?? "";
                result.R_UD_PAN = r.Get("R_UD_PAN") ?? "";
                result.R_LR_PAN = r.Get("R_LR_PAN") ?? "";
                result.TOTALPAN = r.Get("TOTALPAN") ?? "";
                result.HEIGHT_L = r.Get("HEIGHT_L") ?? "";
                result.HEIGHT_R = r.Get("HEIGHT_R") ?? "";
                result.SEND = r.Get("SEND") ?? "";
                result.TEST_DATE = r.Get("TEST_DATE") ?? "";
            }
            return result;
        }

        #endregion

        #region 판정 기준 (CAR_MODEL → StandardData)

        /// <summary>
        /// 모델명으로 판정 기준 조회 (CAR_MODEL 테이블의 STD_* 컬럼)
        /// </summary>
        public StandardData FindStdData(string modelNM)
        {
            var data = new StandardData();
            data.ModelName = modelNM;

            string sql = string.Format(
                "SELECT * FROM CAR_MODEL WHERE MODEL_NAME = '{0}' AND IS_USE = 'Y' LIMIT 1",
                Esc(modelNM));

            List<DB_DATA> rows = LoadData(sql);
            if (rows != null && rows.Count > 0)
            {
                DB_DATA r = rows[0];
                data.HighCD1DS = ToInt(r, "STD_HIGH_CD_HIGH");
                data.HighCD2DS = ToInt(r, "STD_HIGH_CD_LOW");
                data.HighCD4DS = 0;
                data.HighLeftUp = ToInt(r, "STD_HIGH_LEFT_LAMP_HIGH_LIMIT");
                data.HighLeftDown = ToInt(r, "STD_HIGH_LEFT_LAMP_LOW_LIMIT");
                data.HighLeftLeft = ToInt(r, "STD_HIGH_LEFT_LAMP_LEFT_LIMIT");
                data.HighLeftRight = ToInt(r, "STD_HIGH_LEFT_LAMP_RIGHT_LIMIT");
                data.HighRightUp = ToInt(r, "STD_HIGH_RIGHT_LAMP_HIGH_LIMIT");
                data.HighRightDown = ToInt(r, "STD_HIGH_RIGHT_LAMP_LOW_LIMIT");
                data.HighRightLeft = ToInt(r, "STD_HIGH_RIGHT_LAMP_LEFT_LIMIT");
                data.HighRightRight = ToInt(r, "STD_HIGH_RIGHT_LAMP_RIGHT_LIMIT");
                data.LowCDMax = ToInt(r, "STD_LOW_CD_HIGH");
                data.LowCDMin = ToInt(r, "STD_LOW_CD_LOW");
                data.LowAngleLU = ToInt(r, "STD_LOW_LEFT_LAMP_HIGH_LIMIT");
                data.LowAngleLD = ToInt(r, "STD_LOW_LEFT_LAMP_LOW_LIMIT");
                data.LowAngleHU = ToInt(r, "STD_LOW_LEFT_LAMP_LEFT_LIMIT");
                data.LowAngleHD = ToInt(r, "STD_LOW_LEFT_LAMP_RIGHT_LIMIT");
                data.ManualLeftUp = ToInt(r, "STD_LOW_RIGHT_LAMP_HIGH_LIMIT");
                data.ManualLeftDown = ToInt(r, "STD_LOW_RIGHT_LAMP_LOW_LIMIT");
                data.ManualLeftLeft = ToInt(r, "STD_LOW_RIGHT_LAMP_LEFT_LIMIT");
                data.ManualLeftRight = ToInt(r, "STD_LOW_RIGHT_LAMP_RIGHT_LIMIT");
                data.ManualRightUp = ToInt(r, "STD_LOW_RIGHT_LAMP_HIGH_LIMIT");
                data.ManualRightDown = ToInt(r, "STD_LOW_RIGHT_LAMP_LOW_LIMIT");
                data.ManualRightLeft = ToInt(r, "STD_LOW_RIGHT_LAMP_LEFT_LIMIT");
                data.ManualRightRight = ToInt(r, "STD_LOW_RIGHT_LAMP_RIGHT_LIMIT");
            }
            return data;
        }

        public List<string> GetStdModelList()
        {
            return GetModelList();
        }

        public void SaveStdData(StandardData d)
        {
            // CAR_MODEL 테이블에 통합 — Frm_ConfigModel에서 관리
        }

        public void DeleteStdData(string modelNM)
        {
            // CAR_MODEL 테이블에 통합 — Frm_ConfigModel에서 관리
        }

        #endregion

        #region 모델 파라미터 (CAR_MODEL → ModelParamData)

        public ModelParamData FindModelParam(string modelNM)
        {
            var data = new ModelParamData();
            data.ModelNM = modelNM;

            string sql = string.Format(
                "SELECT * FROM CAR_MODEL WHERE MODEL_NAME = '{0}' AND IS_USE = 'Y' LIMIT 1",
                Esc(modelNM));

            List<DB_DATA> rows = LoadData(sql);
            if (rows != null && rows.Count > 0)
            {
                DB_DATA r = rows[0];
                data.A_ALGORI = r.Get("ADM_ALG_HOT_POINT") ?? "";
                data.C_ALGORI = r.Get("ADM_ALG_CUT_OFF") ?? "";
                data.M_OFF_XL = r.Get("ADM_OFFSET_LX") ?? "0";
                data.M_OFF_XR = r.Get("ADM_OFFSET_RX") ?? "0";
                data.M_OFF_YL = r.Get("ADM_OFFSET_LY") ?? "0";
                data.M_OFF_YR = r.Get("ADM_OFFSET_RY") ?? "0";
                data.A_EXPOSU = r.Get("ADM_ALIGN_EXPOSURE_L") ?? "10";
                data.M_EXPOSU = r.Get("ADM_ALIGN_EXPOSURE_R") ?? "10";
                data.A_XMARJI = r.Get("ADM_ALIGN_MARGIN_X") ?? "40";
                data.A_YMARJI = r.Get("ADM_ALIGN_MARGIN_Y") ?? "40";
                data.E_HDLPOS = r.Get("MODEL_HANDLE_POS") ?? "0";
            }
            return data;
        }

        public List<string> GetModelParamList()
        {
            return GetModelList();
        }

        public void SaveModelParam(ModelParamData d)
        {
            // CAR_MODEL 테이블에 통합 — Frm_ConfigModel/AdminModel에서 관리
        }

        public void DeleteModelParam(string modelNM)
        {
            // CAR_MODEL 테이블에 통합 — Frm_ConfigModel/AdminModel에서 관리
        }

        #endregion

        #region 공통

        private List<string> GetModelList()
        {
            var list = new List<string>();
            string sql = "SELECT DISTINCT MODEL_NAME FROM CAR_MODEL WHERE IS_USE = 'Y'";
            List<DB_DATA> rows = LoadData(sql);
            if (rows != null)
            {
                foreach (var r in rows)
                {
                    string nm = r.Get("MODEL_NAME") ?? "";
                    if (!string.IsNullOrEmpty(nm))
                        list.Add(nm);
                }
            }
            return list;
        }

        private int ToInt(DB_DATA r, string col)
        {
            string val = r.Get(col) ?? "0";
            int result;
            return int.TryParse(val, out result) ? result : 0;
        }

        private string Esc(string val)
        {
            if (val == null) return "";
            return val.Replace("'", "''");
        }

        #endregion

        #region IDisposable

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
            }
        }

        #endregion
    }

    /// <summary>
    /// 모델 파라미터 데이터 (CAR_MODEL ADM_* 컬럼 매핑)
    /// </summary>
    public class ModelParamData
    {
        public string ModelNM { get; set; } = "";
        public string A_HP_CNT { get; set; } = "50";
        public string A_HP_THE { get; set; } = "30";
        public string A_BE_CNT { get; set; } = "20";
        public string A_ALGORI { get; set; } = "0";
        public string M_HP_CNT { get; set; } = "50";
        public string M_HP_THE { get; set; } = "30";
        public string M_CL_CNT { get; set; } = "50";
        public string M_CL_THE { get; set; } = "30";
        public string M_OFF_XL { get; set; } = "0";
        public string M_OFF_YL { get; set; } = "0";
        public string M_OFF_XR { get; set; } = "0";
        public string M_OFF_YR { get; set; } = "0";
        public string M_BE_CNT { get; set; } = "20";
        public string M_ALGORI { get; set; } = "0";
        public string C_ALGORI { get; set; } = "0";
        public string M_EXPOSU { get; set; } = "10";
        public string A_EXPOSU { get; set; } = "10";
        public string A_XMARJI { get; set; } = "40";
        public string A_YMARJI { get; set; } = "40";
        public string E_HDLPOS { get; set; } = "0";
    }
}
