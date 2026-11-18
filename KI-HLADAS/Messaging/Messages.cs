using KI_HLADAS.Models;

namespace KI_HLADAS.Messaging
{
    public class NoticeMessage
    {
        public string Top;
        public string Body;
        public string Bottom;
        public bool IsRed;
        public bool Show;
    }

    public class HltStatusMessage
    {
        public string Command;
        public string XPosCM;
        public string YPosCM;
        public string Status;
        public string BeamType;
        public string Candela;
        public string HAngle;
        public string VAngle;
        public string HotValue;
        public string PointAfterOffsetX;
        public string PointAfterOffsetY;
        public string PointBeforeOffsetX;
        public string PointBeforeOffsetY;
        public string CrossPtX;
        public string CrossPtY;
        public bool IsValid;
    }

    public class HltResultMessage
    {
        public bool Show;
        public HltResult Result;
    }

    public class RegData
    {
        public string VIN;
        public string MODEL;
    }
}
