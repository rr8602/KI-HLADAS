
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace KI_HLADAS
{
    public class PLCRead : _XGTController
    {

        public int Create(String strIP)
        {

            this.Start(strIP);
            return 0;
        }

        public int Release()
        {
            this.Stop();
            return 0;
        }

        public bool IsAutoMode() { return this.GetBit(2, 0); }          //자동모드 SS
        public bool IsOperateReady() { return this.GetBit(2, 2); }      //운전준비 PBL
        public bool IsOperateStop() { return this.GetBit(2, 3); }       //운전 정지 PB
        public bool IsErrorFree() { return this.GetBit(2, 4); }         //이상 해제 PB
        public bool IsEmergencyStop() { return this.GetBit(2, 5); }     //비상 정지
        public bool IsLampTest() { return this.GetBit(2, 6); }          //램프테스트
        public bool IsBuzzerStop() { return this.GetBit(2, 7); }        //부저정지


        public bool IsHLTManual() { return this.GetBit(2, 10); }        //HLT 수동 모드
        public bool IsADASManual() { return this.GetBit(2, 11); }       //ADAS 수동모드
        public bool IsManualMotorHighSpeed() { return this.GetBit(2, 12); } //수동 모터 속도 - 고속
        public bool IsManualLeft() { return this.GetBit(3, 0); }            //수동 좌 SPB
        public bool IsManualRight() { return this.GetBit(3, 1); }           //수동 우 SPB
        public bool IsManualUp() { return this.GetBit(3, 2); }              //수동 상승 SPB
        public bool IsManualDown() { return this.GetBit(3, 3); }            //수동 하강 SPB
        public bool IsManualForward() { return this.GetBit(3, 4); }         //수동 전진 SPB
        public bool IsManualBackward() { return this.GetBit(3, 5); }        //수동 후진 SPB
        public bool IsHLTHomePosition() { return this.GetBit(3, 6); }       //HLT 홈포지션 PB
        public bool IsADASHomePosition() { return this.GetBit(3, 7); }      //ADAS 홈포지션 PB
        public bool IsFrontAxleFrontCenteringManual() { return this.GetBit(3, 8); } //전륜 전 센터링 수동모드 SS
        public bool IsFrontAxleRearCenteringManual() { return this.GetBit(3, 9); }  //전륜 후 센터링 수동모드 SS

        public bool IsCenteringBarReturn() { return this.GetBit(3, 10); }       //센터링 바 복귀 SPB
        public bool IsCenteringBarExtend() { return this.GetBit(3, 11); }       //센터링 바 확장 SPB

        public bool IsEQLock() { return this.GetBit(3, 12); }                   //이퀄라이저 잠김 SPB
        public bool IsEQFree() { return this.GetBit(3, 13); }                   //이퀄라이저 풀림 SPB



        public bool IsDetectVehicle() { return this.GetBit(4, 0); }             //차량 감지 PHS
        public bool IsObjectVehicle() { return this.GetBit(4, 1); }             //장애물 감지 PHS

        public bool IsHLTLRServoAlarm() { return this.GetBit(4, 2); }             //HLT 좌/우 SERVO DRIVER ALARM
        public bool IsHLTUDServoAlarm() { return this.GetBit(4, 3); }             //HLT 상/하 SERVO DRIVER ALARM
        public bool IsHLTFBServoAlarm() { return this.GetBit(4, 4); }             //HLT 전/후 SERVO DRIVER ALARM

        public bool IsADASLRServoAlarm() { return this.GetBit(4, 5); }             //ADAS 좌/우 SERVO DRIVER ALARM
        public bool IsADASUDServoAlarm() { return this.GetBit(4, 6); }             //ADAS 상/하 SERVO DRIVER ALARM
        public bool IsADASFBServoAlarm() { return this.GetBit(4, 7); }             //ADAS 전/후 SERVO DRIVER ALARM


        public bool IsHLTLRServoReady() { return this.GetBit(4, 8); }             //HLT 좌/우 SERVO DRIVER READY
        public bool IsHLTUDServoReady() { return this.GetBit(4, 9); }             //HLT 상/하 SERVO DRIVER READY
        public bool IsHLTFBServoReady() { return this.GetBit(4, 10); }             //HLT 전/후 SERVO DRIVER READY

        public bool IsADASLRServoReady() { return this.GetBit(4, 11); }             //ADAS 좌/우 SERVO DRIVER READY
        public bool IsADASUDServoReady() { return this.GetBit(4, 12); }             //ADAS 상/하 SERVO DRIVER READY
        public bool IsADASFBServoReady() { return this.GetBit(4, 13); }             //ADAS 전/후 SERVO DRIVER READY


        public bool IsLowAirPressure() { return this.GetBit(4, 15); }             //공기압 부족

        public bool IsHLTLRZero() { return this.GetBit(5, 0); }            //HLT 좌/우 원점 LS
        public bool IsHLTLRMin() { return this.GetBit(5, 1); }             //HLT 좌/우 MIN LS
        public bool IsHLTLRMax() { return this.GetBit(5, 2); }             //HLT 좌/우 MAX LS

        public bool IsHLTUDZero() { return this.GetBit(5, 4); }            //HLT 상/하 원점 LS
        public bool IsHLTUDMin() { return this.GetBit(5, 5); }             //HLT 상/하 MIN LS
        public bool IsHLTUDMax() { return this.GetBit(5, 6); }             //HLT 상/하 MAX LS

        public bool IsHLTFBZero() { return this.GetBit(5, 8); }            //HLT 전/후 원점 LS
        public bool IsHLTFBMin() { return this.GetBit(5, 9); }             //HLT 전/후 MIN LS
        public bool IsHLTFBMax() { return this.GetBit(5, 10); }             //HLT 전/후 MAX LS




        public bool IsADASLRZero() { return this.GetBit(6, 0); }            //ADAs 좌/우 원점 LS
        public bool IsADASLRMin() { return this.GetBit(6, 1); }             //ADAs 좌/우 MIN LS
        public bool IsADASLRMax() { return this.GetBit(6, 2); }             //ADAs 좌/우 MAX LS
        public bool IsADASUDZero() { return this.GetBit(6, 4); }            //ADAs 상/하 원점 LS
        public bool IsADASUDMin() { return this.GetBit(6, 5); }             //ADAs 상/하 MIN LS
        public bool IsADASUDMax() { return this.GetBit(6, 6); }             //ADAs 상/하 MAX LS
        public bool IsADASFBZero() { return this.GetBit(6, 8); }            //ADAs 전/후 원점 LS
        public bool IsADASFBMin() { return this.GetBit(6, 9); }             //ADAs 전/후 MIN LS
        public bool IsADASFBMax() { return this.GetBit(6, 10); }             //ADAs 전/후 MAX LS


        public bool IsFrontFLCenteringCylinderZero() { return this.GetBit(7, 0); }             //전륜_전-좌 센터링 실린더 원위치 L/S
        public bool IsFrontFRCenteringCylinderZero() { return this.GetBit(7, 1); }             //전륜_전-우 센터링 실린더 원위치 L/S
        public bool IsFrontRLCenteringCylinderZero() { return this.GetBit(7, 2); }             //전륜_후-좌 센터링 실린더 원위치 L/S
        public bool IsFrontRRCenteringCylinderZero() { return this.GetBit(7, 3); }             //전륜_후-우 센터링 실린더 원위치 L/S


        public bool IsRearLCenteringCylinderZero() { return this.GetBit(7, 4); }             //후륜_좌 센터링 실린더 원위치 L/S
        public bool IsRearRCenteringCylinderZero() { return this.GetBit(7, 5); }             //후륜_우 센터링 실린더 원위치 L/S


        public bool IsFrontFrontEQCylinderLock() { return this.GetBit(7, 6); }             //전륜_전 이퀄라이저 실린더 잠김 L/S
        public bool IsFrontFrontEQCylinderFree() { return this.GetBit(7, 7); }             //전륜_전 이퀄라이저 실린더 풀림 L/S

        public bool IsFrontRearEQCylinderLock() { return this.GetBit(7, 8); }             //전륜_후 이퀄라이저 실린더 잠김 L/S
        public bool IsFrontRearEQCylinderFree() { return this.GetBit(7, 9); }             //전륜_후 이퀄라이저 실린더 풀림 L/S

        public bool IsRearEQCylinderLock() { return this.GetBit(7, 10); }             //후륜 이퀄라이저 실린더 잠김 L/S
        public bool IsRearEQCylinderFree() { return this.GetBit(7, 11); }             //후륜 이퀄라이저 실린더 풀림 L/S


        public bool IsPLCRunLP() { return this.GetBit(8, 0); }             //PLC Run LP
        public bool IsOperateReadyLP() { return this.GetBit(8, 1); }       //운전 준비 LP
        public bool IsAutoModeLP() { return this.GetBit(8, 2); }           //자동 모드 LP
        public bool IsLowAirPressureLP() { return this.GetBit(8, 4); }             //공기압 부족

        public bool IsEmergencyStopLP() { return this.GetBit(8, 5); }     //비상 정지 LP

        public bool IsHLTManualLP() { return this.GetBit(8, 6); }        //HLT 수동 모드 LP
        public bool IsHLTHomePositionLP() { return this.GetBit(8, 7); }       //HLT 홈포지션 LP
        public bool IsHLTLeftMaxLP() { return this.GetBit(8, 8); }       //HLT 좌측 최대 LP
        public bool IsHLTRightMaxLP() { return this.GetBit(8, 9); }       //HLT 우측 최대 LP
        public bool IsHLTUpMaxLP() { return this.GetBit(8, 10); }       //HLT 상승 최대 LP
        public bool IsHLTDownMaxLP() { return this.GetBit(8, 11); }       //HLT 하강 최대 LP
        public bool IsHLTForwardMaxLP() { return this.GetBit(8, 12); }       //HLT 전진 최대 LP
        public bool IsHLTBackwardMaxLP() { return this.GetBit(8, 13); }       //HLT 후진 최대 LP

        public bool IsHLTLRServoAlarmLP() { return this.GetBit(8, 14); }             //HLT 좌/우 SERVO DRIVER ALARM LP
        public bool IsHLTUDServoAlarmLP() { return this.GetBit(8, 15); }             //HLT 상/하 SERVO DRIVER ALARM LP
        public bool IsHLTFBServoAlarmLP() { return this.GetBit(9, 0); }             //HLT 전/후 SERVO DRIVER ALARM LP



        public bool IsADASManualLP() { return this.GetBit(9, 2); }        //ADAS 수동 모드 LP
        public bool IsADASHomePositionLP() { return this.GetBit(9, 3); }       //ADAS 홈포지션 LP
        public bool IsADASLeftMaxLP() { return this.GetBit(9, 4); }       //ADAS 좌측 최대 LP
        public bool IsADASRightMaxLP() { return this.GetBit(9, 5); }       //ADAS 우측 최대 LP
        public bool IsADASForwardMaxLP() { return this.GetBit(9, 6); }       //ADAS 전진 최대 LP
        public bool IsADASBackwardMaxLP() { return this.GetBit(9, 7); }       //ADAS 후진 최대 LP
        public bool IsADASUpMaxLP() { return this.GetBit(9, 8); }       //ADAS 상승 최대 LP
        public bool IsADASDownMaxLP() { return this.GetBit(9, 9); }       //ADAS 하강 최대 LP
        public bool IsADASLRServoAlarmLP() { return this.GetBit(9, 10); }             //ADAS 좌/우 SERVO DRIVER ALARM LP
        public bool IsADASFBServoAlarmLP() { return this.GetBit(9, 11); }             //ADAS 전/후 SERVO DRIVER ALARM LP
        public bool IsADASUDServoAlarmLP() { return this.GetBit(9, 12); }             //ADAS 상/하 SERVO DRIVER ALARM LP

        public bool IsFrontFrontCenteringBarZeroLP() { return this.GetBit(9, 14); }             //전륜_전 센터링 바 원위치 LP
        public bool IsFrontFrontCenteringBarExtendLP() { return this.GetBit(9, 15); }             //전륜_전 센터링 바 확장 LP
        public bool IsFrontRearCenteringBarZeroLP() { return this.GetBit(10, 0); }             //전륜_후 센터링 바 원위치 LP
        public bool IsFrontRearCenteringBarExtendLP() { return this.GetBit(10, 1); }             //전륜_후 센터링 바 확장 LP

        public bool IsRearCenteringBarZeroLP() { return this.GetBit(10, 2); }             //후륜 센터링 바 원위치 LP
        public bool IsRearCenteringBarExtendLP() { return this.GetBit(10, 3); }             //후륜 센터링 바 확장 LP


        public bool IsFrontFrontEQLockLP() { return this.GetBit(10, 4); }             //전륜_전 이퀄라이저 잠김 LP
        public bool IsFrontFrontEQFreeLP() { return this.GetBit(10, 5); }             //전륜_전 이퀄라이저 풀림 LP
        public bool IsFrontRearEQLockLP() { return this.GetBit(10, 6); }             //전륜_후 이퀄라이저 잠김 LP
        public bool IsFrontRearEQFreeLP() { return this.GetBit(10, 7); }             //전륜_후 이퀄라이저 풀림 LP

        public bool IsRearEQLockLP() { return this.GetBit(10, 8); }             //후륜 이퀄라이저 잠김 LP
        public bool IsRearEQFreeLP() { return this.GetBit(10, 9); }             //후륜 이퀄라이저 풀림 LP



        public bool IsTrafficLightGreen() { return this.GetBit(11, 0); }             //경광등 녹색(자동)
        public bool IsTrafficLightYellow() { return this.GetBit(11, 1); }             //경광등 황색(수동)
        public bool IsTrafficLightRed() { return this.GetBit(11, 2); }             //경광등 적색(에러)

        public bool IsTrafficMelody1() { return this.GetBit(11, 3); }             //멜로디 1 (예비)
        public bool IsTrafficMelody2() { return this.GetBit(11, 4); }             //멜로디 2 (서보 에러)
        public bool IsTrafficMelody3() { return this.GetBit(11, 5); }             //멜로디 3 (비상 정지)
        public bool IsTrafficMelody4() { return this.GetBit(11, 6); }             //멜로디 4 (예비)
        public bool IsTrafficMelody5() { return this.GetBit(11, 7); }             //멜로디 5 (예비)

        public bool IsHLTTrafficLightYellow() { return this.GetBit(11, 8); }             //HLT 본체 경광등 - 황 (이동중)
        public bool IsHLTTrafficMelody() { return this.GetBit(11, 9); }             //HLT 본체 경광등 - 멜로디 (이동중)


        public bool IsADASTrafficLightYellow() { return this.GetBit(11, 12); }        //ADAS 본체 경광등 - 황 (이동중)
        public bool IsADASTrafficMelody() { return this.GetBit(11, 13); }             //ADAS 본체 경광등 - 멜로디 (이동중)


        public bool IsHLTLRServoBrakeOff() { return this.GetBit(12, 0); }             //HLT 좌/우 서보모터 브레이크 OFF
        public bool IsHLTUDServoBrakeOff() { return this.GetBit(12, 1); }             //HLT 상/하 서보모터 브레이크 OFF
        public bool IsHLTFBServoBrakeOff() { return this.GetBit(12, 2); }             //HLT 전/후 서보모터 브레이크 OFF

        public bool IsAFASLRServoBrakeOff() { return this.GetBit(12, 3); }             //ADAS 좌/우 서보모터 브레이크 OFF
        public bool IsAFASFBServoBrakeOff() { return this.GetBit(12, 4); }             //ADAS 전/후 서보모터 브레이크 OFF
        public bool IsAFASUDServoBrakeOff() { return this.GetBit(12, 5); }             //ADAS 상/하 서보모터 브레이크 OFF






        public bool IsFrontFLCenteringCylinderZeroSOL() { return this.GetBit(12, 12); }             //전륜_전-좌 센터링 실린더 원위치 SOL
        public bool IsFrontFLCenteringCylinderExtendSOL() { return this.GetBit(12, 13); }             //전륜_전-좌 센터링 실린더 확장 SOL



        public bool IsFrontFRCenteringCylinderZeroSOL() { return this.GetBit(12, 14); }             //전륜_전-우 센터링 실린더 원위치 SOL
        public bool IsFrontFRCenteringCylinderExtendSOL() { return this.GetBit(12, 15); }             //전륜_전-우 센터링 실린더 확장 SOL



        public bool IsFrontRLCenteringCylinderZeroSOL() { return this.GetBit(13, 0); }             //전륜_후-좌 센터링 실린더 원위치 SOL
        public bool IsFrontRLCenteringCylinderExtendSOL() { return this.GetBit(13, 1); }             //전륜_후-좌 센터링 실린더 확장 SOL

        public bool IsFrontRRCenteringCylinderZeroSOL() { return this.GetBit(13, 2); }             //전륜_후-우 센터링 실린더 원위치 SOL
        public bool IsFrontRRCenteringCylinderExtendSOL() { return this.GetBit(13, 3); }             //전륜_후-우 센터링 실린더 확장 SOL



        public bool IsFrontFrontEQCylinderLockSOL() { return this.GetBit(13, 4); }             //전륜_전 이퀄라이저 실린더 잠김 SOL
        public bool IsFrontFrontEQCylinderFreeSOL() { return this.GetBit(13, 5); }             //전륜_전 이퀄라이저 실린더 풀림 SOL

        public bool IsFrontRearEQCylinderLockSOL() { return this.GetBit(13, 6); }             //전륜_후 이퀄라이저 실린더 잠김 SOL
        public bool IsFrontRearEQCylinderFreeSOL() { return this.GetBit(13, 7); }             //전륜_후 이퀄라이저 실린더 풀림 SOL


        public bool IsRearLCenteringCylinderZeroSOL() { return this.GetBit(13, 8); }             //후륜_좌 센터링 실린더 원위치 SOL
        public bool IsRearLCenteringCylinderExtendSOL() { return this.GetBit(13, 9); }             //후륜_좌 센터링 실린더 확장 SOL
        public bool IsRearRCenteringCylinderZeroSOL() { return this.GetBit(13, 10); }             //후륜_우 센터링 실린더 원위치 SOL
        public bool IsRearRCenteringCylinderExtendSOL() { return this.GetBit(13, 11); }             //후륜_우 센터링 실린더 확장 SOL


        public bool IsRearEQCylinderLockSOL() { return this.GetBit(13, 12); }             //후륜 이퀄라이저 실린더 잠김 SOL
        public bool IsRearEQCylinderFreeSOL() { return this.GetBit(13, 13); }             //후륜 이퀄라이저 실린더 풀림 SOL








        public short GetHLTXPosition() { return this.GetRawData(20); }
        public short GetHLTYPosition() { return this.GetRawData(40); }
        public short GetHLTZPosition() { return this.GetRawData(30); }








        public short Get1XPos() { return this.GetRawData(20); }
        public short Get1XSpeed() { return this.GetRawData(22); }
        public short Get1XTorque() { return this.GetRawData(24); }
        public short Get1XErrorCode() { return this.GetRawData(26); }
        public short Get1XCommonErr() { return this.GetRawData(28); }


        public short Get2ZPos() { return this.GetRawData(30); }
        public short Get2ZSpeed() { return this.GetRawData(32); }
        public short Get2ZTorque() { return this.GetRawData(34); }
        public short Get2ZErrorCode() { return this.GetRawData(36); }
        public short Get2ZCommonErr() { return this.GetRawData(38); }


        public short Get3YPos() { return this.GetRawData(40); }
        public short Get3YSpeed() { return this.GetRawData(42); }
        public short Get3YTorque() { return this.GetRawData(44); }
        public short Get3YErrorCode() { return this.GetRawData(46); }
        public short Get3YCommonErr() { return this.GetRawData(48); }



        public short Get4XPos() { return this.GetRawData(20); }
        public short Get4XSpeed() { return this.GetRawData(22); }
        public short Get4XTorque() { return this.GetRawData(24); }
        public short Get4XErrorCode() { return this.GetRawData(26); }
        public short Get4XCommonErr() { return this.GetRawData(28); }


        public short Get5ZPos() { return this.GetRawData(30); }
        public short Get5ZSpeed() { return this.GetRawData(32); }
        public short Get5ZTorque() { return this.GetRawData(34); }
        public short Get5ZErrorCode() { return this.GetRawData(36); }
        public short Get5ZCommonErr() { return this.GetRawData(38); }


        public short Get6YPos() { return this.GetRawData(40); }
        public short Get6YSpeed() { return this.GetRawData(42); }
        public short Get6YTorque() { return this.GetRawData(44); }
        public short Get6YErrorCode() { return this.GetRawData(46); }
        public short Get6YCommonErr() { return this.GetRawData(48); }
















        public void SetWatchDoc(bool bOn)        {            SetBit(500, 0, bOn);        }
        public void SetPCError(bool bOn)        { SetBit(500, 1, bOn); }
        public void SetAlarmReset(bool bOn) { SetBit(500, 2, bOn); }
        public void SetBuzzerReset(bool bOn) { SetBit(500, 3, bOn); }

        public void SetAllStop(bool bOn) { SetBit(502, 0, bOn); }
        public void SetAutoHLTAxleAllMove(bool bOn) { SetBit(502, 1, bOn); }
        public void SetAutoADASAxleAllMove(bool bOn) { SetBit(502, 2, bOn); }
        public void SetAutoHLTAxleXMove(bool bOn) { SetBit(502, 3, bOn); }
        public void SetAutoHLTAxleZMove(bool bOn) { SetBit(502, 4, bOn); }
        public void SetAutoHLTAxleYMove(bool bOn) { SetBit(502, 5, bOn); }

        public void SetAutoADASAxleXMove(bool bOn) { SetBit(502, 6, bOn); }
        public void SetAutoADASAxleZMove(bool bOn) { SetBit(502, 7, bOn); }
        public void SetAutoADASAxleYMove(bool bOn) { SetBit(502, 8, bOn); }


        public void SetManual1XPlusMove(bool bOn) { SetBit(504, 0, bOn); }
        public void SetManual1XMinusMove(bool bOn) { SetBit(504, 1, bOn); }
        public void SetManual1XZero(bool bOn) { SetBit(504, 2, bOn); }
        public void SetManual1XPosition(bool bOn) { SetBit(504, 3, bOn); }


        public void SetManual2ZPlusMove(bool bOn) { SetBit(506, 0, bOn); }
        public void SetManual2ZMinusMove(bool bOn) { SetBit(506, 1, bOn); }
        public void SetManual2ZZero(bool bOn) { SetBit(506, 2, bOn); }
        public void SetManual2ZPosition(bool bOn) { SetBit(506, 3, bOn); }


        public void SetManual3YPlusMove(bool bOn) { SetBit(508, 0, bOn); }
        public void SetManual3YMinusMove(bool bOn) { SetBit(508, 1, bOn); }
        public void SetManual3YZero(bool bOn) { SetBit(508, 2, bOn); }
        public void SetManual3YPosition(bool bOn) { SetBit(508, 3, bOn); }


        public void SetManual4XPlusMove(bool bOn) { SetBit(510, 0, bOn); }
        public void SetManual4XMinusMove(bool bOn) { SetBit(510, 1, bOn); }
        public void SetManual4XZero(bool bOn) { SetBit(510, 2, bOn); }
        public void SetManual4XPosition(bool bOn) { SetBit(510, 3, bOn); }

        
        public void SetManual5ZPlusMove(bool bOn) { SetBit(512, 0, bOn); }
        public void SetManual5ZMinusMove(bool bOn) { SetBit(512, 1, bOn); }
        public void SetManual5ZZero(bool bOn) { SetBit(512, 2, bOn); }
        public void SetManual5ZPosition(bool bOn) { SetBit(512, 3, bOn); }


        public void SetManual6YPlusMove(bool bOn) { SetBit(514, 0, bOn); }
        public void SetManual6YMinusMove(bool bOn) { SetBit(514, 1, bOn); }
        public void SetManual6YZero(bool bOn) { SetBit(514, 2, bOn); }
        public void SetManual6YPosition(bool bOn) { SetBit(514, 3, bOn); }



        public void Set1XSpeed(short bSpeed) { SetRawData(260, bSpeed); }
        public void Set1XPosition(short bPosition) { SetRawData(261, bPosition); }

        public void Set2ZSpeed(short bSpeed) { SetRawData(262, bSpeed); }
        public void Set2ZPosition(short bPosition) { SetRawData(263, bPosition); }


        public void Set3YSpeed(short bSpeed) { SetRawData(264, bSpeed); }
        public void Set3YPosition(short bPosition) { SetRawData(265, bPosition); }

        public void Set4XSpeed(short bSpeed) { SetRawData(266, bSpeed); }
        public void Set4XPosition(short bPosition) { SetRawData(267, bPosition); }

        public void Set5ZSpeed(short bSpeed) { SetRawData(268, bSpeed); }
        public void Set5ZPosition(short bPosition) { SetRawData(269, bPosition); }


        public void Set6YSpeed(short bSpeed) { SetRawData(270, bSpeed); }
        public void Set6YPosition(short bPosition) { SetRawData(271, bPosition); }

    }
}