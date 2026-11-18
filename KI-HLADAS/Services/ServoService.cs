using System;
using KI_HLADAS.PLC;

namespace KI_HLADAS.Services
{
    /// <summary>
    /// 서보 이동/원점/알람 체크 — PLCRead/Write 래핑
    /// </summary>
    public class ServoService
    {
        private readonly PLCRead _read;
        private readonly PLCWrite _write;

        public ServoService(PLCRead read, PLCWrite write)
        {
            _read = read;
            _write = write;
        }

        public bool HasAlarm()
        {
            return _read.Is1XServoError() || _read.Is2ZServoError() || _read.Is3YServoError();
        }

        public bool IsAtHome()
        {
            return !_read.Is1XNotZeroPoint()
                && !_read.Is2ZNotZeroPoint()
                && !_read.Is3YNotZeroPoint();
        }

        public (short x, short y, short z) GetCurrentPosition()
        {
            return (_read.Get1XPos(), _read.Get3YPos(), _read.Get2ZPos());
        }

        public bool IsAtTarget(int targetX, int targetY, int targetZ, int tolerance = 3)
        {
            var (x, y, z) = GetCurrentPosition();
            return Math.Abs(targetX - x) <= tolerance
                && Math.Abs(targetY - y) <= tolerance
                && Math.Abs(targetZ - z) <= tolerance;
        }

        public void SetSpeed(AxleType axle, short speed)
        {
            _write.SetSpeed(axle, speed);
        }

        public void SetPosition(AxleType axle, short position)
        {
            _write.SetPosition(axle, position);
        }

        public void MoveToHome()
        {
            SetSpeed(AxleType.HLT_LR, 250);
            SetSpeed(AxleType.HLT_UD, 400);
            SetSpeed(AxleType.HLT_FR, 400);
            SetPosition(AxleType.HLT_LR, 0);
            SetPosition(AxleType.HLT_UD, 0);
            SetPosition(AxleType.HLT_FR, 0);

            SetSpeed(AxleType.ADAS_LR, 250);
            SetSpeed(AxleType.ADAS_UD, 400);
            SetSpeed(AxleType.ADAS_FR, 400);
            SetPosition(AxleType.ADAS_LR, 0);
            SetPosition(AxleType.ADAS_UD, 0);
            SetPosition(AxleType.ADAS_FR, 0);
        }

        public void FlushAndTrigger(int addr, int value)
        {
            _write.FlushAndTrigger(addr, value);
        }
    }
}
