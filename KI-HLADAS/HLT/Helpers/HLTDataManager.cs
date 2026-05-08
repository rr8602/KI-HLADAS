using System;
using System.IO;
using KI_HLADAS.HLT.Models;

namespace KI_HLADAS.HLT.Helpers
{
    /// <summary>
    /// 캘리브레이션 데이터 관리 (Calibration.ini)
    /// 모델 파라미터/판정 기준은 DB(HLTDatabase)에서 관리
    /// </summary>
    public class HLTDataManager
    {
        private readonly string _dataPath;
        private CalibrationData _calibration;

        public CalibrationData Calibration
        {
            get { return _calibration; }
        }

        public HLTDataManager(string dataPath = null)
        {
            _dataPath = dataPath ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            _calibration = CalibrationData.CreateDefault();

            if (!Directory.Exists(_dataPath))
            {
                Directory.CreateDirectory(_dataPath);
            }
        }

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
    }
}
