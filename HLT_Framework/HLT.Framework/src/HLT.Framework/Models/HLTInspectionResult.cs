namespace HLT.Framework.Models
{
    /// <summary>전조등 검사 최종 결과 — 서버 전송용</summary>
    public class HLTInspectionResult
    {
        /// <summary>접수번호</summary>
        public string JSNO { get; set; } = "";
        /// <summary>차대번호</summary>
        public string C_NO { get; set; } = "";
        /// <summary>차종 분류</summary>
        public string KIND { get; set; } = "";
        /// <summary>검사 유형</summary>
        public string TYPE { get; set; } = "";

        /// <summary>좌측 광도</summary>
        public string L_CD { get; set; } = "";
        /// <summary>좌측 상하 편차</summary>
        public string L_UD { get; set; } = "";
        /// <summary>좌측 좌우 편차</summary>
        public string L_LR { get; set; } = "";

        /// <summary>우측 광도</summary>
        public string R_CD { get; set; } = "";
        /// <summary>우측 상하 편차</summary>
        public string R_UD { get; set; } = "";
        /// <summary>우측 좌우 편차</summary>
        public string R_LR { get; set; } = "";

        /// <summary>좌측 광도 판정</summary>
        public string L_CD_PAN { get; set; } = "";
        /// <summary>좌측 상하 판정</summary>
        public string L_UD_PAN { get; set; } = "";
        /// <summary>좌측 좌우 판정</summary>
        public string L_LR_PAN { get; set; } = "";

        /// <summary>우측 광도 판정</summary>
        public string R_CD_PAN { get; set; } = "";
        /// <summary>우측 상하 판정</summary>
        public string R_UD_PAN { get; set; } = "";
        /// <summary>우측 좌우 판정</summary>
        public string R_LR_PAN { get; set; } = "";

        /// <summary>종합 판정 (OK/NG)</summary>
        public string TOTALPAN { get; set; } = "";

        /// <summary>좌측 헤드램프 높이</summary>
        public string HEIGHT_L { get; set; } = "";
        /// <summary>우측 헤드램프 높이</summary>
        public string HEIGHT_R { get; set; } = "";

        /// <summary>서버 전송 여부 (Y/N)</summary>
        public string SEND { get; set; } = "N";
        public string TEST_DATE { get; set; } = "";

        /// <summary>좌우 개별 판정으로 종합 판정 계산</summary>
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
}
