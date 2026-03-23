using System;
using System.Collections.Generic;
using System.IO;
using KI_HLADAS.HLT.Models;

namespace KI_HLADAS.HLT.Helpers
{
    /// <summary>
    /// 파라미터, 캘리브레이션, 판정 기준 데이터 관리
    /// JSON 대신 INI 파일로 저장/로드
    /// </summary>
    public class HLTDataManager
    {
        private readonly string _dataPath;
        private Dictionary<string, ModelParameter> _modelParameters;
        private Dictionary<string, StandardData> _standardDataList;
        private CalibrationData _calibration;

        /// <summary>
        /// 로드된 모델 목록
        /// </summary>
        public List<string> ModelNames
        {
            get { return new List<string>(_modelParameters.Keys); }
        }

        /// <summary>
        /// 현재 캘리브레이션 데이터
        /// </summary>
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

            // 데이터 폴더 생성
            if (!Directory.Exists(_dataPath))
            {
                Directory.CreateDirectory(_dataPath);
            }
        }

        #region 모델 파라미터 (INI — ModelParameters.ini)

        /// <summary>
        /// 모든 모델 파라미터 로드 (INI)
        /// 섹션 구조: [MODELS] COUNT, MODEL0, MODEL1, ...
        ///            [모델명] HOT_COUNT, HOT_TH, ...
        /// </summary>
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

        /// <summary>
        /// INI 섹션에서 ModelParameter 로드
        /// </summary>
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

        /// <summary>
        /// ModelParameter를 INI 섹션에 저장
        /// </summary>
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

        /// <summary>
        /// 특정 모델 파라미터 조회
        /// </summary>
        public ModelParameter GetModelParameter(string modelName)
        {
            ModelParameter param;
            if (_modelParameters.TryGetValue(modelName, out param))
            {
                return param;
            }

            ModelParameter defaultParam;
            if (_modelParameters.TryGetValue("DEFAULT", out defaultParam))
            {
                return defaultParam;
            }

            return ModelParameter.CreateDefault();
        }

        /// <summary>
        /// 모델 파라미터 저장 (단일 모델)
        /// </summary>
        public void SaveModelParameter(ModelParameter param)
        {
            _modelParameters[param.ModelName] = param;
            SaveAllModelParameters();
        }

        /// <summary>
        /// 모든 모델 파라미터 저장 (INI)
        /// </summary>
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

            var sample1 = ModelParameter.CreateDefault();
            sample1.ModelName = "MODEL_A_LHD";
            sample1.HandlePosition = HandlePosition.Left;
            _modelParameters[sample1.ModelName] = sample1;

            var sample2 = ModelParameter.CreateDefault();
            sample2.ModelName = "MODEL_A_RHD";
            sample2.HandlePosition = HandlePosition.Right;
            _modelParameters[sample2.ModelName] = sample2;
        }

        #endregion

        #region 판정 기준 (INI — StandardData.ini)

        /// <summary>
        /// 모든 판정 기준 로드 (INI)
        /// </summary>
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

        /// <summary>
        /// INI 섹션에서 StandardData 로드
        /// </summary>
        private StandardData LoadStandardDataFromIni(string section, string filePath)
        {
            var s = new StandardData();
            s.ModelName = section;

            // High Beam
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

            // Low Beam
            s.LowCDMax = IniFileHelper.ReadInt(section, "LOW_MAX", filePath, 40000);
            s.LowCDMin = IniFileHelper.ReadInt(section, "LOW_MIN", filePath, 10000);
            s.LowHorizontalMin = IniFileHelper.ReadInt(section, "LOW_HORI_MIN", filePath, -60);
            s.LowHorizontalMax = IniFileHelper.ReadInt(section, "LOW_HORI_MAX", filePath, 60);
            s.LowCutoffMin = IniFileHelper.ReadInt(section, "LOW_CUTOFF_MIN", filePath, -30);
            s.LowCutoffMax = IniFileHelper.ReadInt(section, "LOW_CUTOFF_MAX", filePath, 30);
            s.LowAngleLU = IniFileHelper.ReadInt(section, "LOW_AN_L_U", filePath, 0);
            s.LowAngleLD = IniFileHelper.ReadInt(section, "LOW_AN_L_D", filePath, 0);
            s.LowAngleHU = IniFileHelper.ReadInt(section, "LOW_AN_H_U", filePath, 0);
            s.LowAngleHD = IniFileHelper.ReadInt(section, "LOW_AN_H_D", filePath, 0);

            // Height ranges
            s.LowHeightMin1 = IniFileHelper.ReadInt(section, "LOW_HEIGHT_MIN1", filePath, 0);
            s.LowHeightMax1 = IniFileHelper.ReadInt(section, "LOW_HEIGHT_MAX1", filePath, 100);
            s.LowHeightMin2 = IniFileHelper.ReadInt(section, "LOW_HEIGHT_MIN2", filePath, 0);
            s.LowHeightMax2 = IniFileHelper.ReadInt(section, "LOW_HEIGHT_MAX2", filePath, 100);
            s.LowHeightMin3 = IniFileHelper.ReadInt(section, "LOW_HEIGHT_MIN3", filePath, 0);
            s.LowHeightMax3 = IniFileHelper.ReadInt(section, "LOW_HEIGHT_MAX3", filePath, 100);

            // Range
            s.LowRangeMin1 = IniFileHelper.ReadDouble(section, "LOW_RANGE_MIN1", filePath, -30);
            s.LowRangeMax1 = IniFileHelper.ReadDouble(section, "LOW_RANGE_MAX1", filePath, 30);
            s.LowRangeMin2 = IniFileHelper.ReadDouble(section, "LOW_RANGE_MIN2", filePath, -30);
            s.LowRangeMax2 = IniFileHelper.ReadDouble(section, "LOW_RANGE_MAX2", filePath, 30);
            s.LowRangeMin3 = IniFileHelper.ReadDouble(section, "LOW_RANGE_MIN3", filePath, -30);
            s.LowRangeMax3 = IniFileHelper.ReadDouble(section, "LOW_RANGE_MAX3", filePath, 30);

            // Manual
            s.ManualLeftUp = IniFileHelper.ReadInt(section, "MANUAL_LEFT_U", filePath, 30);
            s.ManualLeftDown = IniFileHelper.ReadInt(section, "MANUAL_LEFT_D", filePath, 30);
            s.ManualLeftLeft = IniFileHelper.ReadInt(section, "MANUAL_LEFT_L", filePath, 60);
            s.ManualLeftRight = IniFileHelper.ReadInt(section, "MANUAL_LEFT_R", filePath, 60);
            s.ManualRightUp = IniFileHelper.ReadInt(section, "MANUAL_RIGHT_U", filePath, 30);
            s.ManualRightDown = IniFileHelper.ReadInt(section, "MANUAL_RIGHT_D", filePath, 30);
            s.ManualRightLeft = IniFileHelper.ReadInt(section, "MANUAL_RIGHT_L", filePath, 60);
            s.ManualRightRight = IniFileHelper.ReadInt(section, "MANUAL_RIGHT_R", filePath, 60);

            return s;
        }

        /// <summary>
        /// StandardData를 INI 섹션에 저장
        /// </summary>
        private void SaveStandardDataToIni(StandardData s, string filePath)
        {
            string sec = s.ModelName;

            // High Beam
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

            // Low Beam
            IniFileHelper.WriteInt(sec, "LOW_MAX", s.LowCDMax, filePath);
            IniFileHelper.WriteInt(sec, "LOW_MIN", s.LowCDMin, filePath);
            IniFileHelper.WriteInt(sec, "LOW_HORI_MIN", s.LowHorizontalMin, filePath);
            IniFileHelper.WriteInt(sec, "LOW_HORI_MAX", s.LowHorizontalMax, filePath);
            IniFileHelper.WriteInt(sec, "LOW_CUTOFF_MIN", s.LowCutoffMin, filePath);
            IniFileHelper.WriteInt(sec, "LOW_CUTOFF_MAX", s.LowCutoffMax, filePath);
            IniFileHelper.WriteInt(sec, "LOW_AN_L_U", s.LowAngleLU, filePath);
            IniFileHelper.WriteInt(sec, "LOW_AN_L_D", s.LowAngleLD, filePath);
            IniFileHelper.WriteInt(sec, "LOW_AN_H_U", s.LowAngleHU, filePath);
            IniFileHelper.WriteInt(sec, "LOW_AN_H_D", s.LowAngleHD, filePath);

            // Height ranges
            IniFileHelper.WriteInt(sec, "LOW_HEIGHT_MIN1", s.LowHeightMin1, filePath);
            IniFileHelper.WriteInt(sec, "LOW_HEIGHT_MAX1", s.LowHeightMax1, filePath);
            IniFileHelper.WriteInt(sec, "LOW_HEIGHT_MIN2", s.LowHeightMin2, filePath);
            IniFileHelper.WriteInt(sec, "LOW_HEIGHT_MAX2", s.LowHeightMax2, filePath);
            IniFileHelper.WriteInt(sec, "LOW_HEIGHT_MIN3", s.LowHeightMin3, filePath);
            IniFileHelper.WriteInt(sec, "LOW_HEIGHT_MAX3", s.LowHeightMax3, filePath);

            // Range
            IniFileHelper.WriteDouble(sec, "LOW_RANGE_MIN1", s.LowRangeMin1, filePath);
            IniFileHelper.WriteDouble(sec, "LOW_RANGE_MAX1", s.LowRangeMax1, filePath);
            IniFileHelper.WriteDouble(sec, "LOW_RANGE_MIN2", s.LowRangeMin2, filePath);
            IniFileHelper.WriteDouble(sec, "LOW_RANGE_MAX2", s.LowRangeMax2, filePath);
            IniFileHelper.WriteDouble(sec, "LOW_RANGE_MIN3", s.LowRangeMin3, filePath);
            IniFileHelper.WriteDouble(sec, "LOW_RANGE_MAX3", s.LowRangeMax3, filePath);

            // Manual
            IniFileHelper.WriteInt(sec, "MANUAL_LEFT_U", s.ManualLeftUp, filePath);
            IniFileHelper.WriteInt(sec, "MANUAL_LEFT_D", s.ManualLeftDown, filePath);
            IniFileHelper.WriteInt(sec, "MANUAL_LEFT_L", s.ManualLeftLeft, filePath);
            IniFileHelper.WriteInt(sec, "MANUAL_LEFT_R", s.ManualLeftRight, filePath);
            IniFileHelper.WriteInt(sec, "MANUAL_RIGHT_U", s.ManualRightUp, filePath);
            IniFileHelper.WriteInt(sec, "MANUAL_RIGHT_D", s.ManualRightDown, filePath);
            IniFileHelper.WriteInt(sec, "MANUAL_RIGHT_L", s.ManualRightLeft, filePath);
            IniFileHelper.WriteInt(sec, "MANUAL_RIGHT_R", s.ManualRightRight, filePath);
        }

        /// <summary>
        /// 특정 모델의 판정 기준 조회
        /// </summary>
        public StandardData GetStandardData(string modelName)
        {
            StandardData std;
            if (_standardDataList.TryGetValue(modelName, out std))
            {
                return std;
            }

            StandardData defaultStd;
            if (_standardDataList.TryGetValue("DEFAULT", out defaultStd))
            {
                return defaultStd;
            }

            return StandardData.CreateDefault();
        }

        /// <summary>
        /// 판정 기준 저장
        /// </summary>
        public void SaveStandardData(StandardData std)
        {
            _standardDataList[std.ModelName] = std;
            SaveAllStandardData();
        }

        /// <summary>
        /// 모든 판정 기준 저장 (INI)
        /// </summary>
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

            var sample1 = StandardData.CreateDefault();
            sample1.ModelName = "MODEL_A_LHD";
            _standardDataList[sample1.ModelName] = sample1;

            var sample2 = StandardData.CreateDefault();
            sample2.ModelName = "MODEL_A_RHD";
            _standardDataList[sample2.ModelName] = sample2;
        }

        #endregion

        #region 캘리브레이션

        /// <summary>
        /// 캘리브레이션 데이터 로드 (HIGH/LOW 모두 Calibration.ini 하나에서)
        /// </summary>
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

        #region 전체 로드

        /// <summary>
        /// 모든 데이터 로드
        /// </summary>
        public void LoadAll()
        {
            LoadAllModelParameters();
            LoadAllStandardData();
            LoadCalibration();
        }

        #endregion
    }
}
