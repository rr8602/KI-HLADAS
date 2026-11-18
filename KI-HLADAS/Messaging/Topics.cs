namespace KI_HLADAS.Messaging
{
    public static class Topics
    {
        public const string Notice = "Notice";
        public const string LoadingTimeout = "System.LoadingTimeout";

        public static class Test
        {
            public const string Reg = "Test.Reg";
            public const string BenchMsg = "Test.Msg";
            public const string ProcessMsg = "Test.ProcessMsg";
            public const string ModelMsg = "Test.ModelMsg";
            public const string DirMsg = "Test.DirMsg";
            public const string Progress = "Test.Progress";
        }

        public static class HLT
        {
            public const string Msg = "HLT.Message";
            public const string Result = "HLT.Result";
            public const string CameraMirrorFrame = "HLT.CameraMirrorFrame";
            public const string CandelaValue = "HLT.CandelaValue";
            public const string CalibrationFrame = "HLT.CalibrationFrame";
            public const string CalibrationActive = "HLT.CalibrationActive";
        }

        public static class ADAS
        {
            public const string Camera = "ADAS.Camera";
            public const string Radar = "ADAS.Radar";
            public const string TogglePosition = "ADAS.TogglePosition";
        }

        public static class DS
        {
            public const string EquipmentReady = "DS.EquipmentReady";
        }
    }
}
