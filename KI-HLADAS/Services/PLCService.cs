using System;
using KI_HLADAS.PLC;

namespace KI_HLADAS.Services
{
    /// <summary>
    /// PLC 제어 통합 서비스 — 상태, 서보, 센터링/이퀄라이저
    /// </summary>
    public class PLCService
    {
        private readonly PLCRead _read;
        private readonly PLCWrite _write;

        public PLCService(PLCRead read, PLCWrite write)
        {
            _read = read;
            _write = write;
        }

        #region 상태/제어

        public bool IsConnected => _read.IsConnected;

        public bool IsVehicleDetected() => _read.IsDetectVehicle();

        public bool IsAutoMode() => _read.IsAutoMode();

        public bool IsEmergencyStop() => _read.IsEmergencyStop();

        public void SetWatchdog(bool on) => _write.SetWatchDoc(on);

        public void SetAutoHLTStart(bool on) => _write.SetAutoHLTStart(on);

        public void SetAutoADASStart(bool on) => _write.SetAutoADAStart(on);

        public void SetLaser(bool on) => _write.SetLaserOn(on);

        public void SetAllPLCOff(bool on) => _write.SetAllPLCOff(on);

        public void ClearOutputs()
        {
            _write.SetAllPLCOff(false);
            _write.SetZero();
            _write.SetAutoHLTStart(false);
            _write.SetAutoADAStart(false);
        }

        #endregion

        #region 서보

        // ── HLT 서보 ──

        public bool IsHLTServoNotHome()
        {
            return _read.Is1XNotZeroPoint() || _read.Is2ZNotZeroPoint() || _read.Is3YNotZeroPoint();
        }

        public bool IsHLTServoHome()
        {
            return _read.Is1XZeroPosition() && _read.Is2ZZeroPosition() && _read.Is3YZeroPosition();
        }

        public (short x, short y, short z) GetHLTServoPosition()
        {
            return (_read.Get1XPos(), _read.Get3YPos(), _read.Get2ZPos());
        }

        public void SetHLTServoSpeed(short lr, short ud, short fr)
        {
            _write.SetSpeed(AxleType.HLT_LR, lr);
            _write.SetSpeed(AxleType.HLT_UD, ud);
            _write.SetSpeed(AxleType.HLT_FR, fr);
        }

        public void SetHLTServoPosition(AxleType axle, short position)
        {
            _write.SetPosition(axle, position);
        }

        public void MoveHLTServo(short x, short z, short y)
        {
            _write.SetPosition(AxleType.HLT_LR, x);
            _write.SetPosition(AxleType.HLT_UD, z);
            _write.SetPosition(AxleType.HLT_FR, y);
        }

        public void MoveHLTToHome()
        {
            SetHLTServoSpeed(250, 400, 400);
            MoveHLTServo(0, 0, 0);
        }

        public void FlushHLT()
        {
            _write.FlushAndTrigger(502, 2);
        }

        // ── ADAS 서보 ──

        public bool IsADASServoNotHome()
        {
            return _read.Is4XNotZeroPoint() && _read.Is5ZNotZeroPoint() && _read.Is6YNotZeroPoint();
        }

        public bool IsADASServoHome()
        {
            return _read.Is4XZeroPosition() && _read.Is5ZZeroPosition() && _read.Is6YZeroPosition();
        }

        public bool IsADASInPosition()
        {
            return _read.IsADASXInPosition() && _read.IsADASZInPosition() && _read.IsADASYInPosition();
        }

        public void SetADASServoSpeed(short lr, short ud, short fr)
        {
            _write.SetSpeed(AxleType.ADAS_LR, lr);
            _write.SetSpeed(AxleType.ADAS_UD, ud);
            _write.SetSpeed(AxleType.ADAS_FR, fr);
        }

        public void MoveADASServo(short x, short z, short y)
        {
            _write.SetPosition(AxleType.ADAS_LR, x);
            _write.SetPosition(AxleType.ADAS_UD, z);
            _write.SetPosition(AxleType.ADAS_FR, y);
        }

        public void MoveADASToHome()
        {
            MoveADASServo(0, 0, 0);
        }

        public void ReturnADASToZero()
        {
            _write.SetManual4XZero(true);
            _write.SetManual5ZZero(true);
            _write.SetManual6YZero(true);
        }

        public void FlushADAS()
        {
            _write.FlushAndTrigger(502, 3);
        }

        // ── 공통 ──

        public void MoveAllToHome()
        {
            MoveHLTToHome();
            SetADASServoSpeed(250, 400, 400);
            MoveADASToHome();
        }

        public bool IsAllAxesHome()
        {
            return _read.IsFrontFrontCenteringBarZeroLP()
                && _read.IsFrontRearCenteringBarZeroLP()
                && _read.IsRearCenteringBarZeroLP()
                && _read.IsFrontFrontEQLockLP()
                && _read.IsFrontRearEQLockLP()
                && _read.IsRearEQLockLP()
                && IsHLTServoHome()
                && IsADASServoHome();
        }

        #endregion

        #region 센터링/이퀄라이저

        public void StartCentering()
        {
            _write.SetEQ_Lock(false);
            System.Threading.Thread.Sleep(300);
            _write.SetEQ_Free(true);
            System.Threading.Thread.Sleep(300);
            _write.SetCenteringAll_RUN(true);
        }

        public void RetryCentering()
        {
            _write.SetEQ_Lock(false);
            _write.SetEQ_Free(true);
            _write.SetCenteringAll_RUN(true);
        }

        public bool IsCenteringComplete()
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

        public void FinishCentering()
        {
            _write.SetCenteringAll_RUN(false);
        }

        public void ReturnCentering()
        {
            _write.SetEQ_Free(false);
            _write.SetEQ_Lock(true);
            _write.SetCenteringAll_RETURN(true);
        }

        public bool IsCenteringBackComplete()
        {
            bool centeringZero = _read.IsFrontRearCenteringBarZeroLP()
                              && _read.IsFrontFrontCenteringBarZeroLP()
                              && _read.IsRearCenteringBarZeroLP();

            bool eqLocked = _read.IsFrontFLEQCylinderLock()
                         && _read.IsFrontRLEQCylinderLock()
                         && _read.IsFrontFREQCylinderLock()
                         && _read.IsFrontRREQCylinderLock()
                         && _read.IsRearLEQCylinderLock()
                         && _read.IsRearREQCylinderLock();

            return centeringZero && eqLocked && _write.IsOutEQLock();
        }

        public void StopCenteringReturn()
        {
            _write.SetCenteringAll_RETURN(false);
        }

        public void RetryCenteringBack()
        {
            _write.SetEQ_Free(false);
            _write.SetEQ_Lock(true);
            _write.SetCenteringAll_RETURN(true);
        }

        public bool IsHLTHomeWithCentering()
        {
            return IsHLTServoHome()
                && _read.IsFrontRearCenteringBarZeroLP()
                && _read.IsRearCenteringBarZeroLP()
                && _read.IsFrontFrontEQLockLP()
                && _read.IsFrontRearEQLockLP()
                && _read.IsRearEQLockLP();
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

        #endregion
    }
}
