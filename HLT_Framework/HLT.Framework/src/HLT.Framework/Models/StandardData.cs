namespace HLT.Framework.Models
{
    /// <summary>차종별 판정 기준값</summary>
    public class StandardData
    {
        public string ModelName { get; set; }

        #region High Beam 판정 기준

        /// <summary>상향등 1등식 광도 기준 (cd)</summary>
        public int HighCD1DS { get; set; }
        /// <summary>상향등 2등식 광도 기준 (cd)</summary>
        public int HighCD2DS { get; set; }
        /// <summary>상향등 4등식 광도 기준 (cd)</summary>
        public int HighCD4DS { get; set; }

        public int HighLeftUp { get; set; }
        public int HighLeftDown { get; set; }
        public int HighLeftLeft { get; set; }
        public int HighLeftRight { get; set; }

        public int HighRightUp { get; set; }
        public int HighRightDown { get; set; }
        public int HighRightLeft { get; set; }
        public int HighRightRight { get; set; }

        #endregion

        #region Low Beam 판정 기준

        public int LowCDMax { get; set; }
        public int LowCDMin { get; set; }

        public int LowLeftUp { get; set; }
        public int LowLeftDown { get; set; }
        public int LowLeftLeft { get; set; }
        public int LowLeftRight { get; set; }

        public int LowRightUp { get; set; }
        public int LowRightDown { get; set; }
        public int LowRightLeft { get; set; }
        public int LowRightRight { get; set; }

        public int LowHorizontalMin { get; set; }
        public int LowHorizontalMax { get; set; }
        public int LowCutoffMin { get; set; }
        public int LowCutoffMax { get; set; }

        // 하위 호환용 alias
        public int LowAngleLU { get { return LowLeftUp; } set { LowLeftUp = value; } }
        public int LowAngleLD { get { return LowLeftDown; } set { LowLeftDown = value; } }
        public int LowAngleHU { get { return LowRightUp; } set { LowRightUp = value; } }
        public int LowAngleHD { get { return LowRightDown; } set { LowRightDown = value; } }

        public int LowHeightMin1 { get; set; }
        public int LowHeightMax1 { get; set; }
        public int LowHeightMin2 { get; set; }
        public int LowHeightMax2 { get; set; }
        public int LowHeightMin3 { get; set; }
        public int LowHeightMax3 { get; set; }
        public double LowRangeMin1 { get; set; }
        public double LowRangeMax1 { get; set; }
        public double LowRangeMin2 { get; set; }
        public double LowRangeMax2 { get; set; }
        public double LowRangeMin3 { get; set; }
        public double LowRangeMax3 { get; set; }

        #endregion

        #region 수동 검사 기준 (하위 호환용)

        public int ManualLeftUp { get; set; }
        public int ManualLeftDown { get; set; }
        public int ManualLeftLeft { get; set; }
        public int ManualLeftRight { get; set; }
        public int ManualRightUp { get; set; }
        public int ManualRightDown { get; set; }
        public int ManualRightLeft { get; set; }
        public int ManualRightRight { get; set; }

        #endregion

        public StandardData()
        {
            ModelName = "DEFAULT";
            HighCD1DS = 15000;
            HighCD2DS = 15000;
            HighCD4DS = 12000;
            HighLeftUp = 30;
            HighLeftDown = 30;
            HighLeftLeft = 60;
            HighLeftRight = 60;
            HighRightUp = 30;
            HighRightDown = 30;
            HighRightLeft = 60;
            HighRightRight = 60;
            LowCDMax = 40000;
            LowCDMin = 10000;
            LowHorizontalMin = -60;
            LowHorizontalMax = 60;
            LowCutoffMin = -30;
            LowCutoffMax = 30;
            LowHeightMax1 = 100;
            LowHeightMax2 = 100;
            LowHeightMax3 = 100;
            LowRangeMin1 = -30;
            LowRangeMax1 = 30;
            LowRangeMin2 = -30;
            LowRangeMax2 = 30;
            LowRangeMin3 = -30;
            LowRangeMax3 = 30;
            ManualLeftUp = 30;
            ManualLeftDown = 30;
            ManualLeftLeft = 60;
            ManualLeftRight = 60;
            ManualRightUp = 30;
            ManualRightDown = 30;
            ManualRightLeft = 60;
            ManualRightRight = 60;
        }

        /// <summary>기본값 기준 데이터 생성</summary>
        public static StandardData CreateDefault()
        {
            return new StandardData();
        }
    }
}
