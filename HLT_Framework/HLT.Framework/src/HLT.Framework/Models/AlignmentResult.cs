using OpenCvSharp;

namespace HLT.Framework.Models
{
    /// <summary>램프 중심점 검출 정보</summary>
    public class LampCenterInfo
    {
        public const int MAX_LAMP_NUM = 10;

        /// <summary>각 램프 영역 면적</summary>
        public int[] Area { get; } = new int[MAX_LAMP_NUM];
        /// <summary>각 램프 바운딩 박스</summary>
        public Rect[] BoundingRect { get; } = new Rect[MAX_LAMP_NUM];
        /// <summary>각 램프 중심 좌표</summary>
        public Point2f[] Center { get; } = new Point2f[MAX_LAMP_NUM];
        /// <summary>면적 기준 정렬 인덱스</summary>
        public int[] SizeOrder { get; } = new int[MAX_LAMP_NUM];
        /// <summary>전체 램프를 감싸는 바운딩 박스</summary>
        public Rect Boundary { get; set; }
        /// <summary>전체 램프의 무게중심</summary>
        public Point2f Centroid { get; set; }
        /// <summary>검출된 램프 수</summary>
        public int Count { get; set; }
        /// <summary>이동평균 중심 좌표</summary>
        public Point2f[] AvgCenter { get; } = new Point2f[MAX_LAMP_NUM + 2];
        /// <summary>이동평균 샘플 수</summary>
        public int[] AvgSampleNum { get; } = new int[MAX_LAMP_NUM + 2];
    }

    /// <summary>헤드램프 정렬 결과</summary>
    public class AlignmentResult
    {
        /// <summary>검출된 램프 수</summary>
        public int LampCount { get; set; }
        /// <summary>바운딩 박스 중심</summary>
        public Point2f BoundaryCenter { get; set; }
        /// <summary>무게중심</summary>
        public Point2f Centroid { get; set; }
        /// <summary>좌측 램프 중심</summary>
        public Point2f LeftLampCenter { get; set; }
        /// <summary>우측 램프 중심</summary>
        public Point2f RightLampCenter { get; set; }
        /// <summary>정렬 성공 여부</summary>
        public bool IsValid { get; set; }
        public string Message { get; set; } = string.Empty;
        /// <summary>이진화 처리된 이미지</summary>
        public Mat BinaryImage { get; set; }
    }
}
