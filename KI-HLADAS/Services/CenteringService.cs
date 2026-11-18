using KI_HLADAS.PLC;

namespace KI_HLADAS.Services
{
    /// <summary>
    /// 센터링/이퀄라이저 제어
    /// </summary>
    public class CenteringService
    {
        private readonly PLCRead _read;
        private readonly PLCWrite _write;

        public CenteringService(PLCRead read, PLCWrite write)
        {
            _read = read;
            _write = write;
        }

        public void Start()
        {
            _write.SetEQ_Lock(false);
            System.Threading.Thread.Sleep(300);
            _write.SetEQ_Free(true);
            System.Threading.Thread.Sleep(300);
            _write.SetCenteringAll_RUN(true);
        }

        public void Retry()
        {
            _write.SetEQ_Lock(false);
            _write.SetEQ_Free(true);
            _write.SetCenteringAll_RUN(true);
        }

        public bool IsComplete()
        {
            bool centering = _read.IsFrontFrontCenteringBarExtendLP()
                          && _read.IsFrontRearCenteringBarExtendLP()
                          && _read.IsRearCenteringBarExtendLP();

            bool eqFree = _read.IsFrontFLEQCylinderFree()
                       && _read.IsFrontRLEQCylinderFree()
                       && _read.IsFrontFREQCylinderFree()
                       && _read.IsFrontRREQCylinderFree()
                       && _read.IsRearLEQCylinderFree()
                       && _read.IsRearREQCylinderFree();

            return centering && eqFree && _write.IsOutEQFree();
        }

        public void Finish()
        {
            _write.SetCenteringAll_RUN(false);
        }

        public void Return()
        {
            _write.SetCenteringAll_RETURN(true);
            _write.SetEQ_Free(false);
            _write.SetEQ_Lock(true);
        }

        public void ResetAll()
        {
            _write.SetAutoHLTStart(false);
            _write.SetAutoADAStart(false);
            _write.SetLaserOn(false);
            _write.SetCenteringAll_RUN(false);
            _write.SetCenteringAll_RETURN(true);
            _write.SetEQ_Free(false);
            _write.SetEQ_Lock(true);
            _write.SetZero();
        }
    }
}
