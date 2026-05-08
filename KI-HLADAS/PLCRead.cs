
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;


namespace KI_HLADAS
{
    public class PLCRead : _XGTController
    {


        GlobalClass _GV;
        public PLCRead(GlobalClass GV)
        {
            this._GV = GV;
        }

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

        // ===== MW2: 조작반 스위치/버튼 =====
        public bool IsAutoMode() { return this.GetBit(2, 0); }              //자동 모드 SS
        public bool IsOperateReady() { return this.GetBit(2, 2); }          //운전 준비 PBL
        public bool IsOperateStop() { return this.GetBit(2, 3); }           //운전 정지 PB
        public bool IsErrorFree() { return this.GetBit(2, 4); }             //이상 해제 PB
        public bool IsEmergencyStop() { return this.GetBit(2, 5); }         //비상 정지
        public bool IsLampTest() { return this.GetBit(2, 6); }              //램프 테스트 PB
        public bool IsBuzzerStop() { return this.GetBit(2, 7); }            //부저 정지 PB
        public bool IsHLTManual() { return this.GetBit(2, 10); }            //HLT 수동 모드 SS
        public bool IsADASManual() { return this.GetBit(2, 11); }           //ADAS 수동 모드 SS
        public bool IsManualMotorHighSpeed() { return this.GetBit(2, 12); } //수동 모터 속도 - 고속 SS

        // ===== MW3: 수동 조작/센터링 =====
        public bool IsManualLeft() { return this.GetBit(3, 0); }            //수동 좌 SPB
        public bool IsManualRight() { return this.GetBit(3, 1); }           //수동 우 SPB
        public bool IsManualUp() { return this.GetBit(3, 2); }              //수동 상승 SPB
        public bool IsManualDown() { return this.GetBit(3, 3); }            //수동 하강 SPB
        public bool IsManualForward() { return this.GetBit(3, 4); }         //수동 전진 SPB
        public bool IsManualBackward() { return this.GetBit(3, 5); }        //수동 후진 SPB
        public bool IsHLTHomePosition() { return this.GetBit(3, 6); }       //HLT 홈포지션 PB
        public bool IsADASHomePosition() { return this.GetBit(3, 7); }      //ADAS 홈포지션 PB
        public bool IsFrontAxleFrontCenteringManual() { return this.GetBit(3, 8); }  //전륜_전 센터링 수동모드 SS
        public bool IsFrontAxleRearCenteringManual() { return this.GetBit(3, 9); }   //전륜_후 센터링 수동모드 SS
        public bool IsCenteringBarReturn() { return this.GetBit(3, 10); }   //센터링 바 복귀 SPB
        public bool IsCenteringBarExtend() { return this.GetBit(3, 11); }   //센터링 바 확장 SPB
        public bool IsEQLock() { return this.GetBit(3, 12); }               //이퀄라이저 잠김 SPB
        public bool IsEQFree() { return this.GetBit(3, 13); }               //이퀄라이저 풀림 SPB

        // ===== MW4: 차량감지/서보 알람/레디 =====
        public bool IsDetectVehicle() { return this.GetBit(4, 0); }         //차량 감지 PHS
        public bool IsObjectVehicle() { return this.GetBit(4, 1); }         //장애물 감지 PHS
        public bool IsHLTLRServoAlarm() { return this.GetBit(4, 2); }       //HLT 좌/우 SERVO ALARM
        public bool IsHLTUDServoAlarm() { return this.GetBit(4, 3); }       //HLT 상/하 SERVO ALARM
        public bool IsHLTFBServoAlarm() { return this.GetBit(4, 4); }       //HLT 전/후 SERVO ALARM
        public bool IsADASLRServoAlarm() { return this.GetBit(4, 5); }      //ADAS 좌/우 SERVO ALARM
        public bool IsADASFBServoAlarm() { return this.GetBit(4, 6); }      //ADAS 전/후 SERVO ALARM
        public bool IsADASUDServoAlarm() { return this.GetBit(4, 7); }      //ADAS 상/하 SERVO ALARM
        public bool IsHLTLRServoReady() { return this.GetBit(4, 8); }       //HLT 좌/우 SERVO READY
        public bool IsHLTUDServoReady() { return this.GetBit(4, 9); }       //HLT 상/하 SERVO READY
        public bool IsHLTFBServoReady() { return this.GetBit(4, 10); }      //HLT 전/후 SERVO READY
        public bool IsADASLRServoReady() { return this.GetBit(4, 11); }     //ADAS 좌/우 SERVO READY
        public bool IsADASFBServoReady() { return this.GetBit(4, 12); }     //ADAS 전/후 SERVO READY
        public bool IsADASUDServoReady() { return this.GetBit(4, 13); }     //ADAS 상/하 SERVO READY
        public bool IsLowAirPressure() { return this.GetBit(4, 15); }       //공기압 부족

        // ===== MW5: HLT 원점/리밋 L/S =====
        public bool IsHLTLRZero() { return this.GetBit(5, 0); }             //HLT 좌/우 원점 L/S
        public bool IsHLTLRMin() { return this.GetBit(5, 1); }              //HLT 좌/우 MIN L/S
        public bool IsHLTLRMax() { return this.GetBit(5, 2); }              //HLT 좌/우 MAX L/S
        public bool IsHLTUDZero() { return this.GetBit(5, 4); }             //HLT 상/하 원점 L/S
        public bool IsHLTUDMin() { return this.GetBit(5, 5); }              //HLT 상/하 MIN L/S
        public bool IsHLTUDMax() { return this.GetBit(5, 6); }              //HLT 상/하 MAX L/S
        public bool IsHLTFBZero() { return this.GetBit(5, 8); }             //HLT 전/후 원점 L/S
        public bool IsHLTFBMin() { return this.GetBit(5, 9); }              //HLT 전/후 MIN L/S
        public bool IsHLTFBMax() { return this.GetBit(5, 10); }             //HLT 전/후 MAX L/S

        // ===== MW6: ADAS 원점/리밋 L/S + 후륜우 EQ =====
        public bool IsADASLRZero() { return this.GetBit(6, 0); }            //ADAS 좌/우 원점 L/S
        public bool IsADASLRMin() { return this.GetBit(6, 1); }             //ADAS 좌/우 MIN L/S
        public bool IsADASLRMax() { return this.GetBit(6, 2); }             //ADAS 좌/우 MAX L/S
        public bool IsADASFBZero() { return this.GetBit(6, 4); }            //ADAS 전/후 원점 L/S
        public bool IsADASFBMin() { return this.GetBit(6, 5); }             //ADAS 전/후 MIN L/S
        public bool IsADASFBMax() { return this.GetBit(6, 6); }             //ADAS 전/후 MAX L/S
        public bool IsADASUDZero() { return this.GetBit(6, 8); }            //ADAS 상/하 원점 L/S
        public bool IsADASUDMin() { return this.GetBit(6, 9); }             //ADAS 상/하 MIN L/S
        public bool IsADASUDMax() { return this.GetBit(6, 10); }            //ADAS 상/하 MAX L/S
        public bool IsRearREQCylinderLock() { return this.GetBit(6, 14); }  //후륜우 이퀄라이저 잠김 L/S
        public bool IsRearREQCylinderFree() { return this.GetBit(6, 15); }  //후륜우 이퀄라이저 풀림 L/S

        // ===== MW7: 센터링 실린더 원위치 + 이퀄라이저 L/S =====
        public bool IsFrontFLCenteringCylinderZero() { return this.GetBit(7, 0); }   //전륜_전-좌 센터링 실린더 원위치 L/S
        public bool IsFrontFRCenteringCylinderZero() { return this.GetBit(7, 1); }   //전륜_전-우 센터링 실린더 원위치 L/S
        public bool IsFrontRLCenteringCylinderZero() { return this.GetBit(7, 2); }   //전륜_후-좌 센터링 실린더 원위치 L/S
        public bool IsFrontRRCenteringCylinderZero() { return this.GetBit(7, 3); }   //전륜_후-우 센터링 실린더 원위치 L/S
        public bool IsRearLCenteringCylinderZero() { return this.GetBit(7, 4); }     //후륜-좌 센터링 실린더 원위치 L/S
        public bool IsRearRCenteringCylinderZero() { return this.GetBit(7, 5); }     //후륜-우 센터링 실린더 원위치 L/S
        public bool IsFrontFLEQCylinderLock() { return this.GetBit(7, 6); }          //전륜_전좌 이퀄라이저 잠김 L/S
        public bool IsFrontFLEQCylinderFree() { return this.GetBit(7, 7); }          //전륜_전좌 이퀄라이저 풀림 L/S
        public bool IsFrontRLEQCylinderLock() { return this.GetBit(7, 8); }          //전륜_후좌 이퀄라이저 잠김 L/S
        public bool IsFrontRLEQCylinderFree() { return this.GetBit(7, 9); }          //전륜_후좌 이퀄라이저 풀림 L/S
        public bool IsRearLEQCylinderLock() { return this.GetBit(7, 10); }           //후륜좌 이퀄라이저 잠김 L/S
        public bool IsRearLEQCylinderFree() { return this.GetBit(7, 11); }           //후륜좌 이퀄라이저 풀림 L/S
        public bool IsFrontFREQCylinderLock() { return this.GetBit(7, 12); }         //전륜_전우 이퀄라이저 잠김 L/S
        public bool IsFrontFREQCylinderFree() { return this.GetBit(7, 13); }         //전륜_전우 이퀄라이저 풀림 L/S
        public bool IsFrontRREQCylinderLock() { return this.GetBit(7, 14); }         //전륜_후우 이퀄라이저 잠김 L/S
        public bool IsFrontRREQCylinderFree() { return this.GetBit(7, 15); }         //전륜_후우 이퀄라이저 풀림 L/S

        // ===== MW8: LP (HLT) =====
        public bool IsPLCRunLP() { return this.GetBit(8, 0); }              //PLC RUN LP
        public bool IsOperateReadyLP() { return this.GetBit(8, 1); }        //운전 준비 LP
        public bool IsAutoModeLP() { return this.GetBit(8, 2); }            //자동 모드 LP
        public bool IsLowAirPressureLP() { return this.GetBit(8, 4); }      //공기압 부족 LP
        public bool IsEmergencyStopLP() { return this.GetBit(8, 5); }       //비상정지 LP
        public bool IsHLTManualLP() { return this.GetBit(8, 6); }           //HLT 수동 모드 LP
        public bool IsHLTLeftMaxLP() { return this.GetBit(8, 7); }          //HLT 좌측 최대 LP
        public bool IsHLTUpMaxLP() { return this.GetBit(8, 8); }            //HLT 상승 최대 LP
        public bool IsHLTForwardMaxLP() { return this.GetBit(8, 9); }       //HLT 전진 최대 LP
        public bool IsHLTLRServoAlarmLP() { return this.GetBit(8, 10); }    //HLT 좌/우 서보 알람 LP
        public bool IsHLTFBServoAlarmLP() { return this.GetBit(8, 11); }    //HLT 전/후 서보 알람 LP
        public bool IsHLTHomePositionLP() { return this.GetBit(8, 12); }    //HLT 홈포지션 LP
        public bool IsHLTRightMaxLP() { return this.GetBit(8, 13); }        //HLT 우측 최대 LP
        public bool IsHLTDownMaxLP() { return this.GetBit(8, 14); }         //HLT 하강 최대 LP
        public bool IsHLTBackwardMaxLP() { return this.GetBit(8, 15); }     //HLT 후진 최대 LP

        // ===== MW9: LP (ADAS) =====
        public bool IsHLTUDServoAlarmLP() { return this.GetBit(9, 0); }     //HLT 상/하 서보 알람 LP
        public bool IsADASManualLP() { return this.GetBit(9, 2); }          //ADAS 수동 모드 LP
        public bool IsADASLeftMaxLP() { return this.GetBit(9, 3); }         //ADAS 좌측 최대 LP
        public bool IsADASForwardMaxLP() { return this.GetBit(9, 4); }      //ADAS 전진 최대 LP
        public bool IsADASUpMaxLP() { return this.GetBit(9, 5); }           //ADAS 상승 최대 LP
        public bool IsADASLRServoAlarmLP() { return this.GetBit(9, 6); }    //ADAS 좌/우 서보 알람 LP
        public bool IsADASUDServoAlarmLP() { return this.GetBit(9, 7); }    //ADAS 상/하 서보 알람 LP
        public bool IsADASHomePositionLP() { return this.GetBit(9, 8); }    //ADAS 홈포지션 LP
        public bool IsADASRightMaxLP() { return this.GetBit(9, 9); }        //ADAS 우측 최대 LP
        public bool IsADASBackwardMaxLP() { return this.GetBit(9, 10); }    //ADAS 후진 최대 LP
        public bool IsADASDownMaxLP() { return this.GetBit(9, 11); }        //ADAS 하강 최대 LP
        public bool IsADASFBServoAlarmLP() { return this.GetBit(9, 12); }   //ADAS 전/후 서보 알람 LP
        public bool IsFrontFrontCenteringBarZeroLP() { return this.GetBit(9, 14); }   //전륜_전 센터링 바 원위치 LP
        public bool IsFrontFrontCenteringBarExtendLP() { return this.GetBit(9, 15); } //전륜_전 센터링 바 확장 LP

        // ===== MW10: LP (센터링/EQ) =====
        public bool IsFrontRearCenteringBarZeroLP() { return this.GetBit(10, 0); }    //전륜_후 센터링 바 원위치 LP
        public bool IsFrontRearCenteringBarExtendLP() { return this.GetBit(10, 1); }  //전륜_후 센터링 바 확장 LP
        public bool IsRearCenteringBarZeroLP() { return this.GetBit(10, 2); }         //후륜 센터링 바 원위치 LP
        public bool IsRearCenteringBarExtendLP() { return this.GetBit(10, 3); }       //후륜 센터링 바 확장 LP
        public bool IsFrontFrontEQLockLP() { return this.GetBit(10, 4); }             //전륜_전 이퀄라이저 잠김 LP
        public bool IsFrontFrontEQFreeLP() { return this.GetBit(10, 5); }             //전륜_전 이퀄라이저 풀림 LP
        public bool IsFrontRearEQLockLP() { return this.GetBit(10, 6); }              //전륜_후 이퀄라이저 잠김 LP
        public bool IsFrontRearEQFreeLP() { return this.GetBit(10, 7); }              //전륜_후 이퀄라이저 풀림 LP
        public bool IsRearEQLockLP() { return this.GetBit(10, 8); }                   //후륜 이퀄라이저 잠김 LP
        public bool IsRearEQFreeLP() { return this.GetBit(10, 9); }                   //후륜 이퀄라이저 풀림 LP
        public bool IsHLTLaserOn() { return this.GetBit(10, 14); }                    //HLT 레이저 ON
        public bool IsHLTLedOn() { return this.GetBit(10, 15); }                      //HLT LED ON

        // ===== MW11: 경광등 =====
        public bool IsTrafficLightGreen() { return this.GetBit(11, 0); }              //제어반 경광등 - 녹 (자동)
        public bool IsTrafficLightYellow() { return this.GetBit(11, 1); }             //제어반 경광등 - 황 (수동)
        public bool IsTrafficLightRed() { return this.GetBit(11, 2); }                //제어반 경광등 - 적 (에러)
        public bool IsTrafficMelody1() { return this.GetBit(11, 3); }                 //멜로디1 (예비)
        public bool IsTrafficMelody2() { return this.GetBit(11, 4); }                 //멜로디2 (서보 에러)
        public bool IsTrafficMelody3() { return this.GetBit(11, 5); }                 //멜로디3 (비상정지)
        public bool IsTrafficMelody4() { return this.GetBit(11, 6); }                 //멜로디4 (예비)
        public bool IsTrafficMelody5() { return this.GetBit(11, 7); }                 //멜로디5 (예비)
        public bool IsHLTTrafficLightYellow() { return this.GetBit(11, 8); }          //HLT 본체 경광등 - 황 (이동중)
        public bool IsHLTTrafficMelody() { return this.GetBit(11, 9); }               //HLT 본체 경광등 - 멜로디 (이동중)
        public bool IsADASTrafficLightYellow() { return this.GetBit(11, 12); }        //ADAS 본체 경광등 - 황 (이동중)
        public bool IsADASTrafficMelody() { return this.GetBit(11, 13); }             //ADAS 본체 경광등 - 멜로디 (이동중)

        // ===== MW12: 서보 브레이크 + 센터링/EQ SOL =====
        public bool IsHLTLRServoBrakeOff() { return this.GetBit(12, 0); }             //HLT 좌/우 서보모터 브레이크 OFF
        public bool IsHLTUDServoBrakeOff() { return this.GetBit(12, 1); }             //HLT 상/하 서보모터 브레이크 OFF
        public bool IsHLTFBServoBrakeOff() { return this.GetBit(12, 2); }             //HLT 전/후 서보모터 브레이크 OFF
        public bool IsADASLRServoBrakeOff() { return this.GetBit(12, 3); }            //ADAS 좌/우 서보모터 브레이크 OFF
        public bool IsADASFBServoBrakeOff() { return this.GetBit(12, 4); }            //ADAS 전/후 서보모터 브레이크 OFF
        public bool IsADASUDServoBrakeOff() { return this.GetBit(12, 5); }            //ADAS 상/하 서보모터 브레이크 OFF
        public bool IsFrontFCenteringExtendSOL() { return this.GetBit(12, 12); }      //전륜_전 센터링 실린더 확장 SOL
        public bool IsFrontFCenteringZeroSOL() { return this.GetBit(12, 13); }        //전륜_전 센터링 실린더 원위치 SOL
        public bool IsFrontFLEQCylinderLockSOL() { return this.GetBit(12, 14); }     //전륜_전-좌 이퀄라이저 잠김 SOL
        public bool IsFrontFEQCylinderFreeSOL() { return this.GetBit(12, 15); }       //전륜_전 이퀄라이저 풀림 SOL

        // ===== MW13: 센터링/EQ SOL (계속) =====
        public bool IsFrontRCenteringExtendSOL() { return this.GetBit(13, 0); }       //전륜_후 센터링 실린더 확장 SOL
        public bool IsFrontRCenteringZeroSOL() { return this.GetBit(13, 1); }         //전륜_후 센터링 원위치 SOL
        public bool IsFrontRLEQCylinderLockSOL() { return this.GetBit(13, 2); }      //전륜_후-좌 이퀄라이저 잠김 SOL
        public bool IsFrontRLEQCylinderFreeSOL() { return this.GetBit(13, 3); }      //전륜_후-좌 이퀄라이저 풀림 SOL
        public bool IsFrontFREQCylinderLockSOL() { return this.GetBit(13, 4); }      //전륜_전-우 이퀄라이저 잠김 SOL
        public bool IsFrontFREQCylinderFreeSOL() { return this.GetBit(13, 5); }      //전륜_전-우 이퀄라이저 풀림 SOL
        public bool IsFrontRREQCylinderLockSOL() { return this.GetBit(13, 6); }      //전륜_후-우 이퀄라이저 잠김 SOL
        public bool IsFrontRREQCylinderFreeSOL() { return this.GetBit(13, 7); }      //전륜_후-우 이퀄라이저 풀림 SOL
        public bool IsRearCenteringExtendSOL() { return this.GetBit(13, 8); }         //후륜 센터링 실린더 확장 SOL
        public bool IsRearCenteringZeroSOL() { return this.GetBit(13, 9); }           //후륜 센터링 원위치 SOL
        public bool IsRearLEQCylinderFreeSOL() { return this.GetBit(13, 10); }       //후륜-좌 이퀄라이저 풀림 SOL
        public bool IsRearLEQCylinderLockSOL() { return this.GetBit(13, 11); }       //후륜-좌 이퀄라이저 잠김 SOL
        public bool IsRearREQCylinderLockSOL() { return this.GetBit(13, 12); }       //후륜-우 이퀄라이저 잠김 SOL
        public bool IsRearREQCylinderFreeSOL() { return this.GetBit(13, 13); }       //후륜-우 이퀄라이저 풀림 SOL



        public bool Is1XReady() { return this.GetBit(100, 0); }             //
        public bool Is1XRun() { return this.GetBit(100, 1); }             //
        public bool Is1XNotZeroPoint() { return this.GetBit(100, 2); }             //
        public bool Is1XServoError() { return this.GetBit(100, 3); }             //
        public bool Is1XInPosition() { return this.GetBit(100, 4); }             //
        public bool Is1XHighLimit() { return this.GetBit(100, 5); }             //
        public bool Is1XLowLimit() { return this.GetBit(100, 6); }             //
        public bool Is1XMachineZeroPosition() { return this.GetBit(100, 7); }             //
        public bool Is1XZeroPosition() { return this.GetBit(100, 8); }             //
        public bool Is1XMoveEnd() { return this.GetBit(100, 9); }             //



        public bool Is2ZReady() { return this.GetBit(102, 0); }             //
        public bool Is2ZRun() { return this.GetBit(102, 1); }             //
        public bool Is2ZNotZeroPoint() { return this.GetBit(102, 2); }             //
        public bool Is2ZServoError() { return this.GetBit(102, 3); }             //
        public bool Is2ZInPosition() { return this.GetBit(102, 4); }             //1
        public bool Is2ZHighLimit() { return this.GetBit(102, 5); }             //
        public bool Is2ZLowLimit() { return this.GetBit(102, 6); }             //
        public bool Is2ZMachineZeroPosition() { return this.GetBit(102, 7); }             //
        public bool Is2ZZeroPosition() { return this.GetBit(102, 8); }             //
        public bool Is2ZMoveEnd() { return this.GetBit(102, 9); }             //





        public bool Is3YReady() { return this.GetBit(104, 0); }             //
        public bool Is3YRun() { return this.GetBit(104, 1); }             //
        public bool Is3YNotZeroPoint() { return this.GetBit(104, 2); }             //
        public bool Is3YServoError() { return this.GetBit(104, 3); }             //
        public bool Is3YInPosition() { return this.GetBit(104, 4); }             //
        public bool Is3YHighLimit() { return this.GetBit(104, 5); }             //
        public bool Is3YLowLimit() { return this.GetBit(104, 6); }             //
        public bool Is3YMachineZeroPosition() { return this.GetBit(104, 7); }             //
        public bool Is3YZeroPosition() { return this.GetBit(104, 8); }             //
        public bool Is3YMoveEnd() { return this.GetBit(104, 9); }             //



        public bool IsHLTXInPosition() { return this.GetBit(100, 4); }
        public bool IsHLTZInPosition() { return this.GetBit(102, 4); }
        public bool IsHLTYInPosition() { return this.GetBit(104, 4); }
        public bool IsADASXInPosition() { return this.GetBit(106, 4); }
        public bool IsADASZInPosition() { return this.GetBit(108, 4); }
        public bool IsADASYInPosition() { return this.GetBit(110, 4); }

        // 서보 에러 (MW100~111) — bit3 = 서보에러
        public bool IsHLTXServoError() { return this.GetBit(100, 3); }
        public bool IsHLTZServoError() { return this.GetBit(102, 3); }
        public bool IsHLTYServoError() { return this.GetBit(104, 3); }
        public bool IsADASXServoError() { return this.GetBit(106, 3); }
        public bool IsADASZServoError() { return this.GetBit(108, 3); }
        public bool IsADASYServoError() { return this.GetBit(110, 3); }


        public bool Is4XReady() { return this.GetBit(106, 0); }             //
        public bool Is4XRun() { return this.GetBit(106, 1); }             //
        public bool Is4XNotZeroPoint() { return this.GetBit(106, 2); }             //
        public bool Is4XServoError() { return this.GetBit(106, 3); }             //
        public bool Is4XInPosition() { return this.GetBit(106, 4); }             //
        public bool Is4XHighLimit() { return this.GetBit(106, 5); }             //
        public bool Is4XLowLimit() { return this.GetBit(106, 6); }             //
        public bool Is4XMachineZeroPosition() { return this.GetBit(106, 7); }             //
        public bool Is4XZeroPosition() { return this.GetBit(106, 8); }             //
        public bool Is4XMoveEnd() { return this.GetBit(106, 9); }             //





        public bool Is5ZReady() { return this.GetBit(108, 0); }             //
        public bool Is5ZRun() { return this.GetBit(108, 1); }             //
        public bool Is5ZNotZeroPoint() { return this.GetBit(108, 2); }             //
        public bool Is5ZServoError() { return this.GetBit(108, 3); }             //
        public bool Is5ZInPosition() { return this.GetBit(108, 4); }             //
        public bool Is5ZHighLimit() { return this.GetBit(108, 5); }             //
        public bool Is5ZLowLimit() { return this.GetBit(108, 6); }             //
        public bool Is5ZMachineZeroPosition() { return this.GetBit(108, 7); }             //
        public bool Is5ZZeroPosition() { return this.GetBit(108, 8); }             //
        public bool Is5ZMoveEnd() { return this.GetBit(108, 9); }             //



        public bool Is6YReady() { return this.GetBit(110, 0); }             //
        public bool Is6YRun() { return this.GetBit(110, 1); }             //
        public bool Is6YNotZeroPoint() { return this.GetBit(110, 2); }             //
        public bool Is6YServoError() { return this.GetBit(110, 3); }             //
        public bool Is6YInPosition() { return this.GetBit(110, 4); }             //
        public bool Is6YHighLimit() { return this.GetBit(110, 5); }             //
        public bool Is6YLowLimit() { return this.GetBit(110, 6); }             //
        public bool Is6YMachineZeroPosition() { return this.GetBit(110, 7); }             //
        public bool Is6YZeroPosition() { return this.GetBit(110, 8); }             //
        public bool Is6YMoveEnd() { return this.GetBit(110, 9); }             //

        // ===== MW112: 서보 기동/위치 도착 =====
        public bool IsHLTServoStartComplete() { return this.GetBit(112, 0); }   //HLT 서보 기동 완료
        public bool IsADASServoStartComplete() { return this.GetBit(112, 1); }  //ADAS 서보 기동 완료
        public bool IsHLTXServoArrived() { return this.GetBit(112, 2); }        //HLT X 서보 위치 도착
        public bool IsHLTZServoArrived() { return this.GetBit(112, 3); }        //HLT Z 서보 위치 도착
        public bool IsHLTYServoArrived() { return this.GetBit(112, 4); }        //HLT Y 서보 위치 도착
        public bool IsADASXServoArrived() { return this.GetBit(112, 5); }       //ADAS X 서보 위치 도착
        public bool IsADASZServoArrived() { return this.GetBit(112, 6); }       //ADAS Z 서보 위치 도착
        public bool IsADASYServoArrived() { return this.GetBit(112, 7); }       //ADAS Y 서보 위치 도착

        // ===== MW114~115: 서보 알람 =====
        public bool IsEmergencySwitchAlarm() { return this.GetBit(114, 0); }        //비상 스위치 눌림 알람
        public bool IsServo1ErrorAlarm() { return this.GetBit(114, 1); }            //서보 1축 에러 알람
        public bool IsServo2ErrorAlarm() { return this.GetBit(114, 2); }            //서보 2축 에러 알람
        public bool IsServo3ErrorAlarm() { return this.GetBit(114, 3); }            //서보 3축 에러 알람
        public bool IsServo4ErrorAlarm() { return this.GetBit(114, 4); }            //서보 4축 에러 알람
        public bool IsServo5ErrorAlarm() { return this.GetBit(114, 5); }            //서보 5축 에러 알람
        public bool IsServo6ErrorAlarm() { return this.GetBit(114, 6); }            //서보 6축 에러 알람
        public bool IsServo1LoadLimitAlarm() { return this.GetBit(114, 7); }        //서보 1축 부하 제한 알람
        public bool IsServo2LoadLimitAlarm() { return this.GetBit(114, 8); }        //서보 2축 부하 제한 알람
        public bool IsServo3LoadLimitAlarm() { return this.GetBit(114, 9); }        //서보 3축 부하 제한 알람
        public bool IsServo4LoadLimitAlarm() { return this.GetBit(114, 10); }       //서보 4축 부하 제한 알람
        public bool IsServo5LoadLimitAlarm() { return this.GetBit(114, 11); }       //서보 5축 부하 제한 알람
        public bool IsServo6LoadLimitAlarm() { return this.GetBit(114, 12); }       //서보 6축 부하 제한 알람
        public bool IsServo1InterferenceAlarm() { return this.GetBit(114, 13); }    //서보 1축 간섭위치 알람
        public bool IsServo2InterferenceAlarm() { return this.GetBit(114, 14); }    //서보 2축 간섭위치 알람
        public bool IsServo3InterferenceAlarm() { return this.GetBit(114, 15); }    //서보 3축 간섭위치 알람
        public bool IsServo4InterferenceAlarm() { return this.GetBit(115, 0); }     //서보 4축 간섭위치 알람
        public bool IsServo5InterferenceAlarm() { return this.GetBit(115, 1); }     //서보 5축 간섭위치 알람
        public bool IsServo6InterferenceAlarm() { return this.GetBit(115, 2); }     //서보 6축 간섭위치 알람
        public bool IsObstacleAlarmIn() { return this.GetBit(115, 3); }              //진입 장애물 감지 알람
        public bool IsObstacleAlarmOut() { return this.GetBit(115, 4); }              //퇴출 장애물 감지 알람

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



        public short Get4XPos() { return this.GetRawData(50); }
        public short Get4XSpeed() { return this.GetRawData(52); }
        public short Get4XTorque() { return this.GetRawData(54); }
        public short Get4XErrorCode() { return this.GetRawData(56); }
        public short Get4XCommonErr() { return this.GetRawData(58); }


        public short Get5ZPos() { return this.GetRawData(60); }
        public short Get5ZSpeed() { return this.GetRawData(62); }
        public short Get5ZTorque() { return this.GetRawData(64); }
        public short Get5ZErrorCode() { return this.GetRawData(66); }
        public short Get5ZCommonErr() { return this.GetRawData(68); }


        public short Get6YPos() { return this.GetRawData(70); }
        public short Get6YSpeed() { return this.GetRawData(72); }
        public short Get6YTorque() { return this.GetRawData(74); }
        public short Get6YErrorCode() { return this.GetRawData(76); }
        public short Get6YCommonErr() { return this.GetRawData(78); }




        public short Get1XSpeedOut() { return this.GetRawData(520); }
        public short Get1XPosOut() { return this.GetRawData(522); }


        public short Get2ZSpeedOut() { return this.GetRawData(524); }
        public short Get2ZPosOut() { return this.GetRawData(526); }



        public short Get3YSpeedOut() { return this.GetRawData(528); }
        public short Get3YPosOut() { return this.GetRawData(530); }



        public short Get4XSpeedOut() { return this.GetRawData(532); }
        public short Get4XPosOut() { return this.GetRawData(534); }



        public short Get5ZSpeedOut() { return this.GetRawData(536); }
        public short Get5ZPosOut() { return this.GetRawData(538); }



        public short Get6YSpeedOut() { return this.GetRawData(540); }
        public short Get6YPosOut() { return this.GetRawData(542); }
       
        










        public void SetWatchDoc(bool bOn) {
            short val = SetBit(500, 0, bOn);
            WriteDirect(500, val);
        }
        public void SetPCError(bool bOn) { Write(500, SetBit(500, 1, bOn)); }
        public void SetAlarmReset(bool bOn) { Write(500, SetBit(500, 2, bOn)); }
        public void SetBuzzerReset(bool bOn) { Write(500, SetBit(500, 3, bOn)); }
        public void SetAccMode(bool bOn) { Write(500, SetBit(500, 4, bOn)); }
        public void SetLaserOn(bool bOn) { Write(500, SetBit(500, 5, bOn)); }

        public void SetAllStop(bool bOn) { Write(502, SetBit(502, 0, bOn)); }
        public void SetAllStart(bool bOn) { Write(502, SetBit(502, 1, bOn)); }
        public void SetAutoHLTStart(bool bOn) { Write(502, SetBit(502, 2, bOn)); }
        public void SetAutoADAStart(bool bOn) { Write(502, SetBit(502, 3, bOn)); }
        public void SetAutoHLTEnd(bool bOn) { Write(502, SetBit(502, 4, bOn)); }
        public void SetAutoADAEnd(bool bOn) { Write(502, SetBit(502, 5, bOn)); }
        public void SetManualHLTStart(bool bOn) { Write(502, SetBit(502, 8, bOn)); }
        public void SetManualADASStart(bool bOn) { Write(502, SetBit(502, 9, bOn)); }
        public void SetManualHLTAxleXMove(bool bOn) { Write(502, SetBit(502, 10, bOn)); }
        public void SetManualHLTAxleZMove(bool bOn) { Write(502, SetBit(502, 11, bOn)); }
        public void SetManualHLTAxleYMove(bool bOn) { Write(502, SetBit(502, 12, bOn)); }
        public void SetManualADASAxleXMove(bool bOn) { Write(502, SetBit(502, 13, bOn)); }
        public void SetManualADASAxleZMove(bool bOn) { Write(502, SetBit(502, 14, bOn)); }
        public void SetManualADASAxleYMove(bool bOn) { Write(502, SetBit(502, 15, bOn)); }

        public void SetCenteringAll_RUN(bool bOn) { Write(503, SetBit(503, 0, bOn)); }
        public void SetCenteringAll_RETURN(bool bOn) { Write(503, SetBit(503, 1, bOn)); }
        public void SetCenteringFF_RUN(bool bOn) { Write(503, SetBit(503, 2, bOn)); }
        public void SetCenteringFF_RETURN(bool bOn) { Write(503, SetBit(503, 3, bOn)); }
        public void SetCenteringFR_RUN(bool bOn) { Write(503, SetBit(503, 4, bOn)); }
        public void SetCenteringFR_RETURN(bool bOn) { Write(503, SetBit(503, 5, bOn)); }
        public void SetCenteringRear_RUN(bool bOn) { Write(503, SetBit(503, 6, bOn)); }
        public void SetCenteringRear_RETURN(bool bOn) { Write(503, SetBit(503, 7, bOn)); }
        public void SetEQ_Free(bool bOn) { Write(503, SetBit(503, 8, bOn)); }
        public void SetEQ_Lock(bool bOn) { Write(503, SetBit(503, 9, bOn)); }




        public void SetManual1XPlusMove(bool bOn) { Write(504, SetBit(504, 0, bOn)); }
        public void SetManual1XMinusMove(bool bOn) { Write(504, SetBit(504, 1, bOn)); }
        public void SetManual1XZero(bool bOn) { Write(504, SetBit(504, 2, bOn)); }
        public void SetManual1XPosition(bool bOn) { Write(504, SetBit(504, 3, bOn)); }
        public void SetManual2ZPlusMove(bool bOn) { Write(506, SetBit(506, 0, bOn)); }
        public void SetManual2ZMinusMove(bool bOn) { Write(506, SetBit(506, 1, bOn)); }
        public void SetManual2ZZero(bool bOn) { Write(506, SetBit(506, 2, bOn)); }
        public void SetManual2ZPosition(bool bOn) { Write(506, SetBit(506, 3, bOn)); }
        public void SetManual3YPlusMove(bool bOn) { Write(508, SetBit(508, 0, bOn)); }
        public void SetManual3YMinusMove(bool bOn) { Write(508, SetBit(508, 1, bOn)); }
        public void SetManual3YZero(bool bOn) { Write(508, SetBit(508, 2, bOn)); }
        public void SetManual3YPosition(bool bOn) { Write(508, SetBit(508, 3, bOn)); }
        public void SetManual4XPlusMove(bool bOn) { Write(510, SetBit(510, 0, bOn)); }
        public void SetManual4XMinusMove(bool bOn) { Write(510, SetBit(510, 1, bOn)); }
        public void SetManual4XZero(bool bOn) { Write(510, SetBit(510, 2, bOn)); }
        public void SetManual4XPosition(bool bOn) { Write(510, SetBit(510, 3, bOn)); }
        public void SetManual5ZPlusMove(bool bOn) { Write(512, SetBit(512, 0, bOn)); }
        public void SetManual5ZMinusMove(bool bOn) { Write(512, SetBit(512, 1, bOn)); }
        public void SetManual5ZZero(bool bOn) { Write(512, SetBit(512, 2, bOn)); }
        public void SetManual5ZPosition(bool bOn) { Write(512, SetBit(512, 3, bOn)); }
        public void SetManual6YPlusMove(bool bOn) { Write(514, SetBit(514, 0, bOn)); }
        public void SetManual6YMinusMove(bool bOn) { Write(514, SetBit(514, 1, bOn)); }
        public void SetManual6YZero(bool bOn) { Write(514, SetBit(514, 2, bOn)); }
        public void SetManual6YPosition(bool bOn) { Write(514, SetBit(514, 3, bOn)); }

        
        public bool IsOutWatchDoc() { return this.GetBit(500, 0);  }
        public bool IsOutPCError() { return this.GetBit(500, 1);  }
        public bool IsOutAlarmReset() { return this.GetBit(500, 2);  }
        public bool IsOutBuzzerReset() { return this.GetBit(500, 3);  }



            
        public void SetZero()
        {
            SetBit(500, 0, false); Write(500, GetRawData(514));
            SetBit(501, 0, false); Write(501, GetRawData(514));
            SetBit(502, 0, false); Write(502, GetRawData(514));

        }






        public bool IsOutAllStop() { return this.GetWriteBit(502, 0); }
        public bool IsOutAllStart() { return this.GetWriteBit(502, 1); }
        public bool IsOutAutoHLTStart() { return this.GetWriteBit(502, 2); }
        public bool IsOutAutoADASStart() { return this.GetWriteBit(502, 3); }
        public bool IsOutAutoHLTEnd() { return this.GetWriteBit(502, 4); }
        public bool IsOutAutoADASEnd() { return this.GetWriteBit(502, 5); }
        public bool IsOutCenteringAll_RUN() { return this.GetWriteBit(503, 0); }
        public bool IsOutCenteringAll_RETURN() { return this.GetWriteBit(503, 1); }
        public bool IsOutEQFree() { return this.GetWriteBit(503, 8); }
        public bool IsOutEQLock() { return this.GetWriteBit(503, 9); }







        public bool IsOutManualHLTStart() { return this.GetWriteBit(502, 8); }
        public bool IsOutManualADASStart() { return this.GetWriteBit(502, 9); }
        public bool IsOutManualHLTAxleXMove() { return this.GetWriteBit(502, 10); }
        public bool IsOutManualHLTAxleZMove() { return this.GetWriteBit(502, 11); }
        public bool IsOutManualHLTAxleYMove() { return this.GetWriteBit(502, 12); }
        public bool IsOutManualADASAxleXMove() { return this.GetWriteBit(502, 13); }
        public bool IsOutManualADASAxleZMove() { return this.GetWriteBit(502, 14); }
        public bool IsOutManualADASAxleYMove() { return this.GetWriteBit(502, 15); }




        public bool IsOutManual1XPlusMove() { return this.GetWriteBit(504, 0); }
        public bool IsOutManual1XMinusMove() { return this.GetWriteBit(504, 1); }
        public bool IsOutManual1XZero() { return this.GetWriteBit(504, 2); }
        public bool IsOutManual1XPosition() { return this.GetWriteBit(504, 3); }
        public bool IsOutManual2ZPlusMove() { return this.GetWriteBit(506, 0); }
        public bool IsOutManual2ZMinusMove() { return this.GetWriteBit(506, 1); }
        public bool IsOutManual2ZZero() { return this.GetWriteBit(506, 2); }
        public bool IsOutManual2ZPosition() { return this.GetWriteBit(506, 3); }
        public bool IsOutManual3YPlusMove() { return this.GetWriteBit(508, 0); }
        public bool IsOutManual3YMinusMove() { return this.GetWriteBit(508, 1); }
        public bool IsOutManual3YZero() { return this.GetWriteBit(508, 2); }
        public bool IsOutManual3YPosition() { return this.GetWriteBit(508, 3); }
        public bool IsOutManual4XPlusMove() { return this.GetWriteBit(510, 0); }
        public bool IsOutManual4XMinusMove() { return this.GetWriteBit(510, 1); }
        public bool IsOutManual4XZero() { return this.GetWriteBit(510, 2); }
        public bool IsOutManual4XPosition() { return this.GetWriteBit(510, 3); }
        public bool IsOutManual5ZPlusMove() { return this.GetWriteBit(512, 0); }
        public bool IsOutManual5ZMinusMove() { return this.GetWriteBit(512, 1); }
        public bool IsOutManual5ZZero() { return this.GetWriteBit(512, 2); }
        public bool IsOutManual5ZPosition() { return this.GetWriteBit(512, 3); }
        public bool IsOutManual6YPlusMove() { return this.GetWriteBit(514, 0); }
        public bool IsOutManual6YMinusMove() { return this.GetWriteBit(514, 1); }
        public bool IsOutManual6YZero() { return this.GetWriteBit(514, 2); }
        public bool IsOutManual6YPosition() { return this.GetWriteBit(514, 3); }

        public void SetSpeed(AxleType type, short nSpeed)
        {
            //상한 250, 하한 10
            if (type == AxleType.HLT_LR)
            {
                if (nSpeed >= _GV.iniSetting.HLT_LR_SPEED_MAX) nSpeed = 150;
                else if (nSpeed <= 10) nSpeed = 10;
                Set1XSpeed(nSpeed);
            }
            else if (type == AxleType.HLT_UD)
            {
                if (nSpeed >= _GV.iniSetting.HLT_UD_SPEED_MAX) nSpeed = 400;
                else if (nSpeed <= 40) nSpeed = 50;
                Set2ZSpeed(nSpeed);

            }
            else if (type == AxleType.HLT_FR)
            {
                if (nSpeed >= _GV.iniSetting.HLT_FR_SPEED_MAX) nSpeed = 400;
                else if (nSpeed <= 100) nSpeed = 100;
                Set3YSpeed(nSpeed);

            }
            else if (type == AxleType.ADAS_LR)
            {
                if (nSpeed >= _GV.iniSetting.ADAS_LR_SPEED_MAX) nSpeed = 150;
                else if (nSpeed <= 10) nSpeed = 10;
                Set4XSpeed(nSpeed);

            }
            else if (type == AxleType.ADAS_UD)
            {
                if (nSpeed >= _GV.iniSetting.ADAS_UD_SPEED_MAX) nSpeed = 150;
                else if (nSpeed <= 10) nSpeed = 10;
                Set5ZSpeed(nSpeed);

            }
            else if (type == AxleType.ADAS_FR)
            {
                if (nSpeed > _GV.iniSetting.ADAS_FR_SPEED_MAX) nSpeed = 150;
                else if (nSpeed <= 10) nSpeed = 10;
                Set6YSpeed(nSpeed);
            }
        }

        public void SetPosition(AxleType type, short nPosition)
        {
            if (nPosition < 0) nPosition = 0;

            if (type == AxleType.HLT_LR)
            {
                if (nPosition > _GV.iniSetting.HLT_LR_MAX)
                    nPosition = (short)_GV.iniSetting.HLT_LR_MAX;

                Set1XPosition(nPosition);
            }
            else if (type == AxleType.HLT_FR)
            {
                if (nPosition > _GV.iniSetting.HLT_FR_MAX)
                    nPosition = (short)_GV.iniSetting.HLT_FR_MAX;

                Set3YPosition(nPosition);
            }
            else if (type == AxleType.HLT_UD)
            {
                if (nPosition > _GV.iniSetting.HLT_UD_MAX)
                    nPosition = (short)_GV.iniSetting.HLT_UD_MAX;

                Set2ZPosition(nPosition);
            }
            else if (type == AxleType.ADAS_LR)
            {
                if (nPosition > _GV.iniSetting.HLT_UD_MAX)
                    nPosition = (short)_GV.iniSetting.ADAS_LR_MAX;

                Set4XPosition(nPosition);
            }

            else if (type == AxleType.ADAS_FR)
            {
                if (nPosition > _GV.iniSetting.ADAS_FR_MAX)
                    nPosition = (short)_GV.iniSetting.ADAS_FR_MAX;

                Set6YPosition(nPosition);
            }
            else if (type == AxleType.ADAS_UD)
            {
                if (nPosition > _GV.iniSetting.ADAS_UD_MAX)
                    nPosition = (short)_GV.iniSetting.ADAS_UD_MAX;

                Set5ZPosition(nPosition);
            }
        }


        private void Set1XSpeed(short nSpeed) { Write(520, (short)nSpeed); }
        private void Set1XPosition(short nPosition) {  Write(522, (short)nPosition); }

        private void Set2ZSpeed(short nSpeed) { Write(524, (short)nSpeed); }
        private void Set2ZPosition(short nPosition) { Write(526, (short)nPosition); }


        private void Set3YSpeed(short nSpeed) { Write(528, (short)nSpeed); }
        private void Set3YPosition(short nPosition) { Write(530, (short)nPosition); }

        private void Set4XSpeed(short nSpeed) { Write(532, (short)nSpeed); }
        private void Set4XPosition(short nPosition) { Write(534, (short)nPosition); }

        private void Set5ZSpeed(short nSpeed) { Write(536, (short)nSpeed); }
        private void Set5ZPosition(short nPosition) { Write(538, (short)nPosition); }


        private void Set6YSpeed(short nSpeed) { Write(540, (short)nSpeed); }
        private void Set6YPosition(short nPosition) { Write(542, (short)nPosition); }

    }
}