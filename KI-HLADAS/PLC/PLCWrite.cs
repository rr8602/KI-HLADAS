using KI_HLADAS.Config;

namespace KI_HLADAS.PLC
{
    /// <summary>
    /// PLC 출력 제어 (MW500~542) — PC → PLC
    /// _XGTController 인스턴스를 공유하여 Write 전용 래핑
    /// </summary>
    public class PLCWrite
    {
        private readonly _XGTController _plc;
        private readonly AppConfig _ini;

        public PLCWrite(_XGTController plc, AppConfig ini)
        {
            _plc = plc;
            _ini = ini;
        }

        #region MW500: 워치독/에러/리셋/레이저

        public void SetWatchDoc(bool bOn)
        {
            short val = _plc.SetBit(500, 0, bOn);
            _plc.WriteDirect(500, val);
        }

        public void SetPCError(bool bOn) { _plc.Write(500, _plc.SetBit(500, 1, bOn)); }
        public void SetAlarmReset(bool bOn) { _plc.Write(500, _plc.SetBit(500, 2, bOn)); }
        public void SetBuzzerReset(bool bOn) { _plc.Write(500, _plc.SetBit(500, 3, bOn)); }
        public void SetAccMode(bool bOn) { _plc.Write(500, _plc.SetBit(500, 4, bOn)); }
        public void SetLaserOn(bool bOn) { _plc.Write(500, _plc.SetBit(500, 5, bOn)); }

        #endregion

        #region MW502: 자동/수동 시작/종료

        public void SetAllStop(bool bOn) { _plc.Write(502, _plc.SetBit(502, 0, bOn)); }
        public void SetAllStart(bool bOn) { _plc.Write(502, _plc.SetBit(502, 1, bOn)); }
        public void SetAutoHLTStart(bool bOn) { _plc.Write(502, _plc.SetBit(502, 2, bOn)); }
        public void SetAutoADAStart(bool bOn) { _plc.Write(502, _plc.SetBit(502, 3, bOn)); }
        public void SetAutoHLTEnd(bool bOn) { _plc.Write(502, _plc.SetBit(502, 4, bOn)); }
        public void SetAutoADAEnd(bool bOn) { _plc.Write(502, _plc.SetBit(502, 5, bOn)); }
        public void SetManualHLTStart(bool bOn) { _plc.Write(502, _plc.SetBit(502, 8, bOn)); }
        public void SetManualADASStart(bool bOn) { _plc.Write(502, _plc.SetBit(502, 9, bOn)); }
        public void SetManualHLTAxleXMove(bool bOn) { _plc.Write(502, _plc.SetBit(502, 10, bOn)); }
        public void SetManualHLTAxleZMove(bool bOn) { _plc.Write(502, _plc.SetBit(502, 11, bOn)); }
        public void SetManualHLTAxleYMove(bool bOn) { _plc.Write(502, _plc.SetBit(502, 12, bOn)); }
        public void SetManualADASAxleXMove(bool bOn) { _plc.Write(502, _plc.SetBit(502, 13, bOn)); }
        public void SetManualADASAxleZMove(bool bOn) { _plc.Write(502, _plc.SetBit(502, 14, bOn)); }
        public void SetManualADASAxleYMove(bool bOn) { _plc.Write(502, _plc.SetBit(502, 15, bOn)); }

        #endregion

        #region MW503: 센터링/이퀄라이저

        public void SetCenteringAll_RUN(bool bOn) { _plc.Write(503, _plc.SetBit(503, 0, bOn)); }
        public void SetCenteringAll_RETURN(bool bOn) { _plc.Write(503, _plc.SetBit(503, 1, bOn)); }
        public void SetCenteringFF_RUN(bool bOn) { _plc.Write(503, _plc.SetBit(503, 2, bOn)); }
        public void SetCenteringFF_RETURN(bool bOn) { _plc.Write(503, _plc.SetBit(503, 3, bOn)); }
        public void SetCenteringFR_RUN(bool bOn) { _plc.Write(503, _plc.SetBit(503, 4, bOn)); }
        public void SetCenteringFR_RETURN(bool bOn) { _plc.Write(503, _plc.SetBit(503, 5, bOn)); }
        public void SetCenteringRear_RUN(bool bOn) { _plc.Write(503, _plc.SetBit(503, 6, bOn)); }
        public void SetCenteringRear_RETURN(bool bOn) { _plc.Write(503, _plc.SetBit(503, 7, bOn)); }
        public void SetEQ_Free(bool bOn) { _plc.Write(503, _plc.SetBit(503, 8, bOn)); }
        public void SetEQ_Lock(bool bOn) { _plc.Write(503, _plc.SetBit(503, 9, bOn)); }

        #endregion

        #region MW504~514: 축별 수동 JOG/원점/위치

        public void SetManual1XPlusMove(bool bOn) { _plc.Write(504, _plc.SetBit(504, 0, bOn)); }
        public void SetManual1XMinusMove(bool bOn) { _plc.Write(504, _plc.SetBit(504, 1, bOn)); }
        public void SetManual1XZero(bool bOn) { _plc.Write(504, _plc.SetBit(504, 2, bOn)); }
        public void SetManual1XPosition(bool bOn) { _plc.Write(504, _plc.SetBit(504, 3, bOn)); }
        public void SetManual2ZPlusMove(bool bOn) { _plc.Write(506, _plc.SetBit(506, 0, bOn)); }
        public void SetManual2ZMinusMove(bool bOn) { _plc.Write(506, _plc.SetBit(506, 1, bOn)); }
        public void SetManual2ZZero(bool bOn) { _plc.Write(506, _plc.SetBit(506, 2, bOn)); }
        public void SetManual2ZPosition(bool bOn) { _plc.Write(506, _plc.SetBit(506, 3, bOn)); }
        public void SetManual3YPlusMove(bool bOn) { _plc.Write(508, _plc.SetBit(508, 0, bOn)); }
        public void SetManual3YMinusMove(bool bOn) { _plc.Write(508, _plc.SetBit(508, 1, bOn)); }
        public void SetManual3YZero(bool bOn) { _plc.Write(508, _plc.SetBit(508, 2, bOn)); }
        public void SetManual3YPosition(bool bOn) { _plc.Write(508, _plc.SetBit(508, 3, bOn)); }
        public void SetManual4XPlusMove(bool bOn) { _plc.Write(510, _plc.SetBit(510, 0, bOn)); }
        public void SetManual4XMinusMove(bool bOn) { _plc.Write(510, _plc.SetBit(510, 1, bOn)); }
        public void SetManual4XZero(bool bOn) { _plc.Write(510, _plc.SetBit(510, 2, bOn)); }
        public void SetManual4XPosition(bool bOn) { _plc.Write(510, _plc.SetBit(510, 3, bOn)); }
        public void SetManual5ZPlusMove(bool bOn) { _plc.Write(512, _plc.SetBit(512, 0, bOn)); }
        public void SetManual5ZMinusMove(bool bOn) { _plc.Write(512, _plc.SetBit(512, 1, bOn)); }
        public void SetManual5ZZero(bool bOn) { _plc.Write(512, _plc.SetBit(512, 2, bOn)); }
        public void SetManual5ZPosition(bool bOn) { _plc.Write(512, _plc.SetBit(512, 3, bOn)); }
        public void SetManual6YPlusMove(bool bOn) { _plc.Write(514, _plc.SetBit(514, 0, bOn)); }
        public void SetManual6YMinusMove(bool bOn) { _plc.Write(514, _plc.SetBit(514, 1, bOn)); }
        public void SetManual6YZero(bool bOn) { _plc.Write(514, _plc.SetBit(514, 2, bOn)); }
        public void SetManual6YPosition(bool bOn) { _plc.Write(514, _plc.SetBit(514, 3, bOn)); }

        #endregion

        #region 출력 상태 읽기 (MW500~514 Write Buffer)

        public bool IsOutWatchDoc() { return _plc.GetWriteBit(500, 0); }
        public bool IsOutPCError() { return _plc.GetWriteBit(500, 1); }
        public bool IsOutAlarmReset() { return _plc.GetWriteBit(500, 2); }
        public bool IsOutBuzzerReset() { return _plc.GetWriteBit(500, 3); }

        public bool IsOutAllStop() { return _plc.GetWriteBit(502, 0); }
        public bool IsOutAllStart() { return _plc.GetWriteBit(502, 1); }
        public bool IsOutAutoHLTStart() { return _plc.GetWriteBit(502, 2); }
        public bool IsOutAutoADASStart() { return _plc.GetWriteBit(502, 3); }
        public bool IsOutAutoHLTEnd() { return _plc.GetWriteBit(502, 4); }
        public bool IsOutAutoADASEnd() { return _plc.GetWriteBit(502, 5); }
        public bool IsOutManualHLTStart() { return _plc.GetWriteBit(502, 8); }
        public bool IsOutManualADASStart() { return _plc.GetWriteBit(502, 9); }
        public bool IsOutManualHLTAxleXMove() { return _plc.GetWriteBit(502, 10); }
        public bool IsOutManualHLTAxleZMove() { return _plc.GetWriteBit(502, 11); }
        public bool IsOutManualHLTAxleYMove() { return _plc.GetWriteBit(502, 12); }
        public bool IsOutManualADASAxleXMove() { return _plc.GetWriteBit(502, 13); }
        public bool IsOutManualADASAxleZMove() { return _plc.GetWriteBit(502, 14); }
        public bool IsOutManualADASAxleYMove() { return _plc.GetWriteBit(502, 15); }

        public bool IsOutCenteringAll_RUN() { return _plc.GetWriteBit(503, 0); }
        public bool IsOutCenteringAll_RETURN() { return _plc.GetWriteBit(503, 1); }
        public bool IsOutEQFree() { return _plc.GetWriteBit(503, 8); }
        public bool IsOutEQLock() { return _plc.GetWriteBit(503, 9); }

        public bool IsOutManual1XPlusMove() { return _plc.GetWriteBit(504, 0); }
        public bool IsOutManual1XMinusMove() { return _plc.GetWriteBit(504, 1); }
        public bool IsOutManual1XZero() { return _plc.GetWriteBit(504, 2); }
        public bool IsOutManual1XPosition() { return _plc.GetWriteBit(504, 3); }
        public bool IsOutManual2ZPlusMove() { return _plc.GetWriteBit(506, 0); }
        public bool IsOutManual2ZMinusMove() { return _plc.GetWriteBit(506, 1); }
        public bool IsOutManual2ZZero() { return _plc.GetWriteBit(506, 2); }
        public bool IsOutManual2ZPosition() { return _plc.GetWriteBit(506, 3); }
        public bool IsOutManual3YPlusMove() { return _plc.GetWriteBit(508, 0); }
        public bool IsOutManual3YMinusMove() { return _plc.GetWriteBit(508, 1); }
        public bool IsOutManual3YZero() { return _plc.GetWriteBit(508, 2); }
        public bool IsOutManual3YPosition() { return _plc.GetWriteBit(508, 3); }
        public bool IsOutManual4XPlusMove() { return _plc.GetWriteBit(510, 0); }
        public bool IsOutManual4XMinusMove() { return _plc.GetWriteBit(510, 1); }
        public bool IsOutManual4XZero() { return _plc.GetWriteBit(510, 2); }
        public bool IsOutManual4XPosition() { return _plc.GetWriteBit(510, 3); }
        public bool IsOutManual5ZPlusMove() { return _plc.GetWriteBit(512, 0); }
        public bool IsOutManual5ZMinusMove() { return _plc.GetWriteBit(512, 1); }
        public bool IsOutManual5ZZero() { return _plc.GetWriteBit(512, 2); }
        public bool IsOutManual5ZPosition() { return _plc.GetWriteBit(512, 3); }
        public bool IsOutManual6YPlusMove() { return _plc.GetWriteBit(514, 0); }
        public bool IsOutManual6YMinusMove() { return _plc.GetWriteBit(514, 1); }
        public bool IsOutManual6YZero() { return _plc.GetWriteBit(514, 2); }
        public bool IsOutManual6YPosition() { return _plc.GetWriteBit(514, 3); }

        #endregion

        #region MW520~542: 서보 속도/위치 출력 (쓰기 + 읽기)

        public short Get1XSpeedOut() { return _plc.GetRawData(520); }
        public short Get1XPosOut() { return _plc.GetRawData(522); }
        public short Get2ZSpeedOut() { return _plc.GetRawData(524); }
        public short Get2ZPosOut() { return _plc.GetRawData(526); }
        public short Get3YSpeedOut() { return _plc.GetRawData(528); }
        public short Get3YPosOut() { return _plc.GetRawData(530); }
        public short Get4XSpeedOut() { return _plc.GetRawData(532); }
        public short Get4XPosOut() { return _plc.GetRawData(534); }
        public short Get5ZSpeedOut() { return _plc.GetRawData(536); }
        public short Get5ZPosOut() { return _plc.GetRawData(538); }
        public short Get6YSpeedOut() { return _plc.GetRawData(540); }
        public short Get6YPosOut() { return _plc.GetRawData(542); }

        #endregion

        #region 고수준 제어 — 속도/위치 (리밋 적용)

        public void SetSpeed(AxleType type, short nSpeed)
        {
            switch (type)
            {
                case AxleType.HLT_LR:  nSpeed = ClampSpeed(nSpeed, _ini.HLT_LR_SPEED_MAX, 150, 10);  _plc.Write(520, nSpeed); break;
                case AxleType.HLT_UD:  nSpeed = ClampSpeed(nSpeed, _ini.HLT_UD_SPEED_MAX, 400, 40);   _plc.Write(524, nSpeed); break;
                case AxleType.HLT_FR:  nSpeed = ClampSpeed(nSpeed, _ini.HLT_FR_SPEED_MAX, 400, 100);  _plc.Write(528, nSpeed); break;
                case AxleType.ADAS_LR: nSpeed = ClampSpeed(nSpeed, _ini.ADAS_LR_SPEED_MAX, 150, 10);  _plc.Write(532, nSpeed); break;
                case AxleType.ADAS_UD: nSpeed = ClampSpeed(nSpeed, _ini.ADAS_UD_SPEED_MAX, 150, 10);  _plc.Write(536, nSpeed); break;
                case AxleType.ADAS_FR: nSpeed = ClampSpeed(nSpeed, _ini.ADAS_FR_SPEED_MAX, 150, 10);  _plc.Write(540, nSpeed); break;
            }
        }

        public void SetPosition(AxleType type, short nPosition)
        {
            if (nPosition < 0) nPosition = 0;

            switch (type)
            {
                case AxleType.HLT_LR:  nPosition = ClampPos(nPosition, _ini.HLT_LR_MAX);  _plc.Write(522, nPosition); break;
                case AxleType.HLT_UD:  nPosition = ClampPos(nPosition, _ini.HLT_UD_MAX);   _plc.Write(526, nPosition); break;
                case AxleType.HLT_FR:  nPosition = ClampPos(nPosition, _ini.HLT_FR_MAX);   _plc.Write(530, nPosition); break;
                case AxleType.ADAS_LR: nPosition = ClampPos(nPosition, _ini.ADAS_LR_MAX);  _plc.Write(534, nPosition); break;
                case AxleType.ADAS_UD: nPosition = ClampPos(nPosition, _ini.ADAS_UD_MAX);   _plc.Write(538, nPosition); break;
                case AxleType.ADAS_FR: nPosition = ClampPos(nPosition, _ini.ADAS_FR_MAX);  _plc.Write(542, nPosition); break;
            }
        }

        public void FlushAndTrigger(int addr, int value)
        {
            _plc.FlushAndTrigger(addr, value);
        }

        #endregion

        #region 일괄 제어

        public void SetZero()
        {
            _plc.SetBit(500, 0, false); _plc.Write(500, _plc.GetRawData(514));
            _plc.SetBit(501, 0, false); _plc.Write(501, _plc.GetRawData(514));
            _plc.SetBit(502, 0, false); _plc.Write(502, _plc.GetRawData(514));
        }

        public void SetAllPLCOff(bool bOn)
        {
            SetAutoHLTStart(bOn);
            SetAutoADAStart(bOn);
            SetAutoHLTEnd(bOn);
            SetAutoADAEnd(bOn);
            SetManualHLTStart(bOn);
            SetManualADASStart(bOn);
            SetManualHLTAxleXMove(bOn);
            SetManualHLTAxleZMove(bOn);
            SetManualHLTAxleYMove(bOn);
            SetManualADASAxleXMove(bOn);
            SetManualADASAxleZMove(bOn);
            SetManualADASAxleYMove(bOn);
            SetCenteringAll_RUN(bOn);
            SetCenteringAll_RETURN(bOn);
            SetCenteringFF_RUN(bOn);
            SetCenteringFF_RETURN(bOn);
            SetCenteringFR_RUN(bOn);
            SetCenteringFR_RETURN(bOn);
            SetCenteringRear_RUN(bOn);
            SetCenteringRear_RETURN(bOn);
            SetEQ_Free(bOn);
            SetEQ_Lock(bOn);
        }

        #endregion

        #region 유틸

        private static short ClampSpeed(short speed, int max, int defaultMax, int min)
        {
            if (speed >= max) return (short)defaultMax;
            if (speed <= min) return (short)min;
            return speed;
        }

        private static short ClampPos(short pos, int max)
        {
            return pos > max ? (short)max : pos;
        }

        #endregion
    }
}
