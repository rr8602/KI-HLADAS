using System;
using System.Collections.Generic;
using System.IO;
using HLT.Framework.Core;
using HLT.Framework.Models;

namespace HLT.Framework.Helpers
{
    /// <summary>INI 기반 모델 파라미터·기준값·캘리브레이션 관리자</summary>
    public class HLTDataManager
    {
        private readonly string _dataPath;
        private Dictionary<string, ModelParameter> _modelParameters;
        private Dictionary<string, StandardData> _standardDataList;
        private CalibrationData _calibration;

        public List<string> ModelNames
        {
            get { return new List<string>(_modelParameters.Keys); }
        }

        public CalibrationData Calibration
        {
            get { return _calibration; }
        }

        public HLTDataManager(string dataPath = null)
        {
            _dataPath = dataPath ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            _modelParameters = new Dictionary<string, ModelParameter>();
            _standardDataList = new Dictionary<string, StandardData>();
            _calibration = CalibrationData.CreateDefault();

            if (!Directory.Exists(_dataPath))
            {
                Directory.CreateDirectory(_dataPath);
            }
        }

        #region ModelParameter (INI)

        /// <summary>ModelParameters.ini에서 모든 모델 파라미터 로드</summary>
        public void LoadAllModelParameters()
        {
            string filePath = Path.Combine(_dataPath, "ModelParameters.ini");

            if (File.Exists(filePath))
            {
                try
                {
                    _modelParameters.Clear();
                    int count = IniFileHelper.ReadInt("MODELS", "COUNT", filePath, 0);

                    for (int i = 0; i < count; i++)
                    {
                        string modelName = IniFileHelper.ReadString("MODELS", "MODEL" + i, filePath, "");
                        if (string.IsNullOrEmpty(modelName)) continue;

                        var param = LoadModelParameterFromIni(modelName, filePath);
                        _modelParameters[modelName] = param;
                    }

                    if (_modelParameters.Count == 0)
                    {
                        CreateDefaultModelParameters();
                        SaveAllModelParameters();
                    }
                }
                catch (Exception)
                {
                    CreateDefaultModelParameters();
                }
            }
            else
            {
                CreateDefaultModelParameters();
                SaveAllModelParameters();
            }
        }

        private ModelParameter LoadModelParameterFromIni(string section, string filePath)
        {
            var p = new ModelParameter();
            p.ModelName = section;
            p.HotPointFilterCount = IniFileHelper.ReadInt(section, "HOT_COUNT", filePath, 50);
            p.HotPointThreshold = IniFileHelper.ReadInt(section, "HOT_TH", filePath, 30);
            p.HotPointAlgorithm = (KernelType)IniFileHelper.ReadInt(section, "HOT_ALGORITHM", filePath, 1);
            p.CutoffLineFilterCount = IniFileHelper.ReadInt(section, "CUT_COUNT", filePath, 50);
            p.CutoffLineThreshold = IniFileHelper.ReadInt(section, "CUT_TH", filePath, 30);
            p.CutoffLineAlgorithm = (KernelType)IniFileHelper.ReadInt(section, "CUT_ALGORITHM", filePath, 1);
            p.CutoffAlgorithmType = (CutoffAlgorithm)IniFileHelper.ReadInt(section, "CUT_TYPE", filePath, 1);
            p.UsePreviousValue = IniFileHelper.ReadInt(section, "USE_BEFORE", filePath, 1) == 1;
            p.PreviousValueMaxCount = IniFileHelper.ReadInt(section, "BEFORE_COUNT", filePath, 10);
            p.OffsetLeftX = IniFileHelper.ReadInt(section, "OFFSET_XL", filePath, 0);
            p.OffsetLeftY = IniFileHelper.ReadInt(section, "OFFSET_YL", filePath, 0);
            p.OffsetRightX = IniFileHelper.ReadInt(section, "OFFSET_XR", filePath, 0);
            p.OffsetRightY = IniFileHelper.ReadInt(section, "OFFSET_YR", filePath, 0);
            p.ExposureTime = IniFileHelper.ReadDouble(section, "EXPOSURE", filePath, 10.0);
            p.HandlePosition = (HandlePosition)IniFileHelper.ReadInt(section, "HANDLE_POS", filePath, 0);
            p.RansacTryCount = IniFileHelper.ReadInt(section, "RANSAC_TRY", filePath, 200);
            p.RansacTolerance = IniFileHelper.ReadDouble(section, "RANSAC_TOL", filePath, 3.0);
            p.RoiX = IniFileHelper.ReadInt(section, "ROI_X", filePath, 0);
            p.RoiY = IniFileHelper.ReadInt(section, "ROI_Y", filePath, 0);
            p.RoiWidth = IniFileHelper.ReadInt(section, "ROI_W", filePath, 0);
            p.RoiHeight = IniFileHelper.ReadInt(section, "ROI_H", filePath, 0);
            return p;
        }

        private void SaveModelParameterToIni(ModelParameter p, string filePath)
        {
            string s = p.ModelName;
            IniFileHelper.WriteInt(s, "HOT_COUNT", p.HotPointFilterCount, filePath);
            IniFileHelper.WriteInt(s, "HOT_TH", p.HotPointThreshold, filePath);
            IniFileHelper.WriteInt(s, "HOT_ALGORITHM", (int)p.HotPointAlgorithm, filePath);
            IniFileHelper.WriteInt(s, "CUT_COUNT", p.CutoffLineFilterCount, filePath);
            IniFileHelper.WriteInt(s, "CUT_TH", p.CutoffLineThreshold, filePath);
            IniFileHelper.WriteInt(s, "CUT_ALGORITHM", (int)p.CutoffLineAlgorithm, filePath);
            IniFileHelper.WriteInt(s, "CUT_TYPE", (int)p.CutoffAlgorithmType, filePath);
            IniFileHelper.WriteInt(s, "USE_BEFORE", p.UsePreviousValue ? 1 : 0, filePath);
            IniFileHelper.WriteInt(s, "BEFORE_COUNT", p.PreviousValueMaxCount, filePath);
            IniFileHelper.WriteInt(s, "OFFSET_XL", p.OffsetLeftX, filePath);
            IniFileHelper.WriteInt(s, "OFFSET_YL", p.OffsetLeftY, filePath);
            IniFileHelper.WriteInt(s, "OFFSET_XR", p.OffsetRightX, filePath);
            IniFileHelper.WriteInt(s, "OFFSET_YR", p.OffsetRightY, filePath);
            IniFileHelper.WriteDouble(s, "EXPOSURE", p.ExposureTime, filePath);
            IniFileHelper.WriteInt(s, "HANDLE_POS", (int)p.HandlePosition, filePath);
            IniFileHelper.WriteInt(s, "RANSAC_TRY", p.RansacTryCount, filePath);
            IniFileHelper.WriteDouble(s, "RANSAC_TOL", p.RansacTolerance, filePath);
            IniFileHelper.WriteInt(s, "ROI_X", p.RoiX, filePath);
            IniFileHelper.WriteInt(s, "ROI_Y", p.RoiY, filePath);
            IniFileHelper.WriteInt(s, "ROI_W", p.RoiWidth, filePath);
            IniFileHelper.WriteInt(s, "ROI_H", p.RoiHeight, filePath);
        }

        /// <summary>모델명으로 파라미터 조회 (없으면 DEFAULT 반환)</summary>
        public ModelParameter GetModelParameter(string modelName)
        {
            ModelParameter param;
            if (_modelParameters.TryGetValue(modelName, out param))
                return param;

            ModelParameter defaultParam;
            if (_modelParameters.TryGetValue("DEFAULT", out defaultParam))
                return defaultParam;

            return ModelParameter.CreateDefault();
        }

        /// <summary>단일 모델 파라미터 저장 후 전체 INI 파일 갱신</summary>
        public void SaveModelParameter(ModelParameter param)
        {
            _modelParameters[param.ModelName] = param;
            SaveAllModelParameters();
        }

        /// <summary>전체 모델 파라미터를 INI 파일에 일괄 저장</summary>
        public void SaveAllModelParameters()
        {
            string filePath = Path.Combine(_dataPath, "ModelParameters.ini");

            var list = new List<string>(_modelParameters.Keys);
            IniFileHelper.WriteInt("MODELS", "COUNT", list.Count, filePath);
            for (int i = 0; i < list.Count; i++)
            {
                IniFileHelper.WriteString("MODELS", "MODEL" + i, list[i], filePath);
            }

            foreach (var kvp in _modelParameters)
            {
                SaveModelParameterToIni(kvp.Value, filePath);
            }
        }

        private void CreateDefaultModelParameters()
        {
            _modelParameters.Clear();
            _modelParameters["DEFAULT"] = ModelParameter.CreateDefault();
        }

        #endregion

        #region StandardData (INI)

        /// <summary>StandardData.ini에서 모든 기준값 로드</summary>
        public void LoadAllStandardData()
        {
            string filePath = Path.Combine(_dataPath, "StandardData.ini");

            if (File.Exists(filePath))
            {
                try
                {
                    _standardDataList.Clear();
                    int count = IniFileHelper.ReadInt("MODELS", "COUNT", filePath, 0);

                    for (int i = 0; i < count; i++)
                    {
                        string modelName = IniFileHelper.ReadString("MODELS", "MODEL" + i, filePath, "");
                        if (string.IsNullOrEmpty(modelName)) continue;

                        var std = LoadStandardDataFromIni(modelName, filePath);
                        _standardDataList[modelName] = std;
                    }

                    if (_standardDataList.Count == 0)
                    {
                        CreateDefaultStandardData();
                        SaveAllStandardData();
                    }
                }
                catch (Exception)
                {
                    CreateDefaultStandardData();
                }
            }
            else
            {
                CreateDefaultStandardData();
                SaveAllStandardData();
            }
        }

        private StandardData LoadStandardDataFromIni(string section, string filePath)
        {
            var s = new StandardData();
            s.ModelName = section;

            s.HighCD1DS = IniFileHelper.ReadInt(section, "HIGH_1DS", filePath, 15000);
            s.HighCD2DS = IniFileHelper.ReadInt(section, "HIGH_2DS", filePath, 15000);
            s.HighCD4DS = IniFileHelper.ReadInt(section, "HIGH_4DS", filePath, 12000);
            s.HighLeftUp = IniFileHelper.ReadInt(section, "HIGH_LEFT_U", filePath, 30);
            s.HighLeftDown = IniFileHelper.ReadInt(section, "HIGH_LEFT_D", filePath, 30);
            s.HighLeftLeft = IniFileHelper.ReadInt(section, "HIGH_LEFT_L", filePath, 60);
            s.HighLeftRight = IniFileHelper.ReadInt(section, "HIGH_LEFT_R", filePath, 60);
            s.HighRightUp = IniFileHelper.ReadInt(section, "HIGH_RIGHT_U", filePath, 30);
            s.HighRightDown = IniFileHelper.ReadInt(section, "HIGH_RIGHT_D", filePath, 30);
            s.HighRightLeft = IniFileHelper.ReadInt(section, "HIGH_RIGHT_L", filePath, 60);
            s.HighRightRight = IniFileHelper.ReadInt(section, "HIGH_RIGHT_R", filePath, 60);

            s.LowCDMax = IniFileHelper.ReadInt(section, "LOW_MAX", filePath, 40000);
            s.LowCDMin = IniFileHelper.ReadInt(section, "LOW_MIN", filePath, 10000);
            s.LowHorizontalMin = IniFileHelper.ReadInt(section, "LOW_HORI_MIN", filePath, -60);
            s.LowHorizontalMax = IniFileHelper.ReadInt(section, "LOW_HORI_MAX", filePath, 60);
            s.LowCutoffMin = IniFileHelper.ReadInt(section, "LOW_CUTOFF_MIN", filePath, -30);
            s.LowCutoffMax = IniFileHelper.ReadInt(section, "LOW_CUTOFF_MAX", filePath, 30);

            return s;
        }

        private void SaveStandardDataToIni(StandardData s, string filePath)
        {
            string sec = s.ModelName;

            IniFileHelper.WriteInt(sec, "HIGH_1DS", s.HighCD1DS, filePath);
            IniFileHelper.WriteInt(sec, "HIGH_2DS", s.HighCD2DS, filePath);
            IniFileHelper.WriteInt(sec, "HIGH_4DS", s.HighCD4DS, filePath);
            IniFileHelper.WriteInt(sec, "HIGH_LEFT_U", s.HighLeftUp, filePath);
            IniFileHelper.WriteInt(sec, "HIGH_LEFT_D", s.HighLeftDown, filePath);
            IniFileHelper.WriteInt(sec, "HIGH_LEFT_L", s.HighLeftLeft, filePath);
            IniFileHelper.WriteInt(sec, "HIGH_LEFT_R", s.HighLeftRight, filePath);
            IniFileHelper.WriteInt(sec, "HIGH_RIGHT_U", s.HighRightUp, filePath);
            IniFileHelper.WriteInt(sec, "HIGH_RIGHT_D", s.HighRightDown, filePath);
            IniFileHelper.WriteInt(sec, "HIGH_RIGHT_L", s.HighRightLeft, filePath);
            IniFileHelper.WriteInt(sec, "HIGH_RIGHT_R", s.HighRightRight, filePath);

            IniFileHelper.WriteInt(sec, "LOW_MAX", s.LowCDMax, filePath);
            IniFileHelper.WriteInt(sec, "LOW_MIN", s.LowCDMin, filePath);
            IniFileHelper.WriteInt(sec, "LOW_HORI_MIN", s.LowHorizontalMin, filePath);
            IniFileHelper.WriteInt(sec, "LOW_HORI_MAX", s.LowHorizontalMax, filePath);
            IniFileHelper.WriteInt(sec, "LOW_CUTOFF_MIN", s.LowCutoffMin, filePath);
            IniFileHelper.WriteInt(sec, "LOW_CUTOFF_MAX", s.LowCutoffMax, filePath);
        }

        /// <summary>모델명으로 기준값 조회 (없으면 DEFAULT 반환)</summary>
        public StandardData GetStandardData(string modelName)
        {
            StandardData std;
            if (_standardDataList.TryGetValue(modelName, out std))
                return std;

            StandardData defaultStd;
            if (_standardDataList.TryGetValue("DEFAULT", out defaultStd))
                return defaultStd;

            return StandardData.CreateDefault();
        }

        /// <summary>단일 기준값 저장 후 전체 INI 파일 갱신</summary>
        public void SaveStandardData(StandardData std)
        {
            _standardDataList[std.ModelName] = std;
            SaveAllStandardData();
        }

        /// <summary>전체 기준값을 INI 파일에 일괄 저장</summary>
        public void SaveAllStandardData()
        {
            string filePath = Path.Combine(_dataPath, "StandardData.ini");

            var list = new List<string>(_standardDataList.Keys);
            IniFileHelper.WriteInt("MODELS", "COUNT", list.Count, filePath);
            for (int i = 0; i < list.Count; i++)
            {
                IniFileHelper.WriteString("MODELS", "MODEL" + i, list[i], filePath);
            }

            foreach (var kvp in _standardDataList)
            {
                SaveStandardDataToIni(kvp.Value, filePath);
            }
        }

        private void CreateDefaultStandardData()
        {
            _standardDataList.Clear();
            _standardDataList["DEFAULT"] = StandardData.CreateDefault();
        }

        #endregion

        #region Calibration

        /// <summary>Calibration.ini에서 캘리브레이션 데이터 로드</summary>
        public void LoadCalibration()
        {
            string filePath = Path.Combine(_dataPath, "Calibration.ini");

            try
            {
                _calibration = CalibrationData.LoadFromIni(filePath);
            }
            catch (Exception)
            {
                _calibration = CalibrationData.CreateDefault();
            }
        }

        #endregion

        /// <summary>모델 파라미터 + 기준값 + 캘리브레이션 전체 로드</summary>
        public void LoadAll()
        {
            LoadAllModelParameters();
            LoadAllStandardData();
            LoadCalibration();
        }
    }
}
