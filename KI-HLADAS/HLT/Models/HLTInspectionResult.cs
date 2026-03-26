using System;

namespace KI_HLADAS.HLT.Models
{
    /// <summary>
    /// 한쪽 빔(HIGH 또는 LOW)의 좌/우 검사 결과
    /// DB 테이블 tbl_HLTHigh / tbl_HLT_Low 컬럼과 1:1 매칭
    /// </summary>
    public class HLTInspectionResult
    {
        public string JSNO { get; set; } = "";
        public string C_NO { get; set; } = "";
        public string KIND { get; set; } = "";
        public string TYPE { get; set; } = "";

        // 좌측 측정값
        public string L_CD { get; set; } = "";
        public string L_UD { get; set; } = "";
        public string L_LR { get; set; } = "";

        // 우측 측정값
        public string R_CD { get; set; } = "";
        public string R_UD { get; set; } = "";
        public string R_LR { get; set; } = "";

        // 좌측 판정
        public string L_CD_PAN { get; set; } = "";
        public string L_UD_PAN { get; set; } = "";
        public string L_LR_PAN { get; set; } = "";

        // 우측 판정
        public string R_CD_PAN { get; set; } = "";
        public string R_UD_PAN { get; set; } = "";
        public string R_LR_PAN { get; set; } = "";

        // 종합 판정
        public string TOTALPAN { get; set; } = "";

        // 높이
        public string HEIGHT_L { get; set; } = "";
        public string HEIGHT_R { get; set; } = "";

        // 서버 전송 여부
        public string SEND { get; set; } = "N";

        // 검사 일시
        public string TEST_DATE { get; set; } = "";

        /// <summary>
        /// 6항목 전부 OK인지 확인하여 TOTALPAN 계산
        /// </summary>
        public void CalcTotalPan()
        {
            if (L_CD_PAN == "OK" && L_UD_PAN == "OK" && L_LR_PAN == "OK" &&
                R_CD_PAN == "OK" && R_UD_PAN == "OK" && R_LR_PAN == "OK")
            {
                TOTALPAN = "OK";
            }
            else
            {
                TOTALPAN = "NG";
            }
        }
    }

    public enum InspectionStep
    {
        N00 = 0,
        N01 = 1,
        N02 = 2,
        N03 = 3,
        N04 = 4
    }

    /// <summary>
    /// 빔 측정 순서: HighFirst=상향 먼저, LowFirst=하향 먼저
    /// </summary>
    public enum BeamPriority
    {
        HighFirst = 0,
        LowFirst = 1
    }

    /// <summary>
    /// 측 우선순위: LeftFirst=좌측 먼저, RightFirst=우측 먼저
    /// </summary>
    public enum SidePriority
    {
        LeftFirst = 0,
        RightFirst = 1
    }

    public enum ViewState
    {
        Main,
        Align,
        Measure,
        Result
    }
}
