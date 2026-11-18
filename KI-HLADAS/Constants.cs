namespace KI_HLADAS
{
    static class Constants
    {
        #region View Layout — Frm_MainFrame, Frm_Config, Frm_Worker
        public const int SubViewWidth = 1850 - 100;
        public const int SubViewHeight = 950 - 40;
        public const int WorkerViewWidth = 1920;
        public const int WorkerViewHeight = 1040;
        #endregion

        #region Windows Messages — GWA.cs
        public const int WM_COPYDATA = 0x4A;
        public const int WM_USER = 0x0400;
        public const int COPY_MSG_DATA = WM_USER + 101;
        #endregion

        #region Sequence Steps — TestThread
        public const int STEP_WAIT = 0;

        public const int STEP_START_CYCLE = 100;
        public const int STEP_ENTER_CAR_CHECK = 101;
        public const int STEP_CENTERING_RUN = 102;
        public const int STEP_CENTERING_CHECK = 103;

        public const int STEP_OBD_CONNECT = 104;
        public const int STEP_OBD_CONNECT_CHECK = 105;

        public const int STEP_HLT_MOVE = 200;
        public const int STEP_HLT_MOVE_CHECK = 201;
        public const int STEP_HLT_MOVE_ALIGN = 202;
        public const int STEP_HLT_MOVE_ALIGN_MOVE = 203;
        public const int STEP_HLT_MOVE_ALIGN_MOVE_CHECK = 204;
        public const int STEP_HLT_MOVE_ALIGN_CHECK = 205;

        public const int STEP_HLT_MEASURE = 210;
        public const int STEP_HLT_MEASURE_CHECK = 211;
        public const int STEP_HLT_CHECK_NEXT_TEST = 212;
        public const int STEP_HLT_BEAM_SWITCH_WAIT = 220;

        public const int STEP_HLT_FINISH = 213;
        public const int STEP_SAVE_DATA = 214;

        public const int STEP_HLT_HOME_MOVE = 215;
        public const int STEP_HLT_HOME_MOVE_CHECK = 216;

        public const int STEP_ADAS_START_CYCLE = 300;
        public const int STEP_ADAS_THREAD_RUN = 301;
        public const int STEP_ADAS_WAIT_END_EOL = 302;
        public const int STEP_ADAS_MOVE_CHECK = 303;
        public const int STEP_ADAS_HOME_MOVE = 304;
        public const int STEP_ADAS_HOME_MOVE_CHECK = 305;

        public const int STEP_END_CYCLE = 900;

        public const int STEP_OBD_DISCONNECT = 901;
        public const int STEP_OBD_DISCONNECT_CHECK = 902;

        public const int STEP_CENTERING_BACK = 903;
        public const int STEP_CENTERING_BACK_CHECK = 904;

        public const int STEP_EXIT_CAR_CHECK = 905;

        public const int STEP_STOPPING = 910;
        public const int STEP_STOPPING_CHECK = 911;
        #endregion
    }
}
