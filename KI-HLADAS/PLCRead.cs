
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

        public bool IsAutoMode() { return this.GetBit(2, 0); }
        public bool IsOperateReady() { return this.GetBit(2, 2); }
        public bool IsOperateStop() { return this.GetBit(2, 3); }
        public bool IsErrorFree() { return this.GetBit(2, 4); }
        public bool IsEmergencyStop() { return this.GetBit(2, 5); }
        public bool IsLampTest() { return this.GetBit(2, 6); }
        public bool IsBuzzerStop() { return this.GetBit(2, 7); }


        public bool IsHLTManual() { return this.GetBit(2, 10); }
        public bool IsADASManual() { return this.GetBit(2, 11); }
        public bool IsManualMotorHighSpeed() { return this.GetBit(2, 12); }
        public bool IsManualLeft() { return this.GetBit(3, 0); }
        public bool IsManualRight() { return this.GetBit(3, 1); }
        public bool IsManualUp() { return this.GetBit(3, 2); }
        public bool IsManualDown() { return this.GetBit(3, 3); }
        public bool IsManualForward() { return this.GetBit(3, 4); }
        public bool IsManualBackward() { return this.GetBit(3, 5); }
        public bool IsHLTHomePosition() { return this.GetBit(3, 6); }
        public bool IsADASHomePosition() { return this.GetBit(3, 7); }
        public bool IsFrontAxleFrontCenteringManual() { return this.GetBit(3, 8); }
        public bool IsFrontAxleRearCenteringManual() { return this.GetBit(3, 9); }

        public bool IsCenteringBarReturn() { return this.GetBit(3, 10); }
        public bool IsCenteringBarExtend() { return this.GetBit(3, 11); }

        public bool IsEQLock() { return this.GetBit(3, 12); }
        public bool IsEQFree() { return this.GetBit(3, 13); }










        public short GetHLTXPosition()       {          return this.GetRawData(20);       }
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

    }
}
