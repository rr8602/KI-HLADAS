using System.Collections.Generic;
using OpenCvSharp;
using HLT.Framework.Core;

namespace HLT.Framework.Models
{
    /// <summary>빔 이미지 분석 결과</summary>
    public class AnalysisResult
    {
        /// <summary>최대 밝기 좌표 (픽셀)</summary>
        public OpenCvSharp.Point HotPoint { get; set; }
        /// <summary>최대 밝기 값</summary>
        public int HotPointValue { get; set; }
        /// <summary>검출된 커트라인 목록</summary>
        public List<LineSegment> CutoffLines { get; set; } = new List<LineSegment>();
        /// <summary>커트라인 교차점 목록</summary>
        public List<Point2f> CrossPoints { get; set; } = new List<Point2f>();
        /// <summary>최종 측정 기준점 (커트라인 교차점 또는 HotPoint)</summary>
        public Point2f MeasurementPoint { get; set; }
        /// <summary>실제 사용된 커트라인 알고리즘</summary>
        public CutoffAlgorithm UsedAlgorithm { get; set; }
        /// <summary>이전값 사용 여부</summary>
        public bool UsedPreviousValue { get; set; }
        /// <summary>분석 성공 여부</summary>
        public bool IsValid { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    /// <summary>직선 방정식 (Ax + By + C = 0) 및 양 끝점</summary>
    public class LineSegment
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }
        /// <summary>직선 좌측 끝점</summary>
        public OpenCvSharp.Point Left { get; set; }
        /// <summary>직선 우측 끝점</summary>
        public OpenCvSharp.Point Right { get; set; }
        /// <summary>RANSAC 인라이어 수</summary>
        public int InlierCount { get; set; }
        /// <summary>인라이어 평균 거리</summary>
        public double AverageDistance { get; set; }
    }
}
