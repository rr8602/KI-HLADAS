using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using OpenCvSharp;
using KI_HLADAS.HLT.Helpers;
using KI_HLADAS.HLT.Models;

namespace KI_HLADAS.HLT.ImageProcessing
{
    public enum BeamType
    {
        LowBeam = 0,
        HighBeam = 1
    }

    public class AnalysisResult
    {
        public OpenCvSharp.Point HotPoint { get; set; }
        public int HotPointValue { get; set; }
        public List<LineSegment> CutoffLines { get; set; } = new List<LineSegment>();
        public List<Point2f> CrossPoints { get; set; } = new List<Point2f>();
        public Point2f MeasurementPoint { get; set; }
        public CutoffAlgorithm UsedAlgorithm { get; set; }
        public bool UsedPreviousValue { get; set; }
        public bool IsValid { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class LineSegment
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }
        public OpenCvSharp.Point Left { get; set; }
        public OpenCvSharp.Point Right { get; set; }
        public int InlierCount { get; set; }
        public double AverageDistance { get; set; }
    }

    public class HeadlampAnalyzer : IDisposable
    {
        private const int RANSAC_TRY_NUM = 200;
        private const int RANSAC_MIN_SAMPLES = 6;

        private Mat _currentImage;
        private Mat _grayImage;
        private bool _disposed;

        private int _hpAvgWindowLen = 5;
        private int _hpAvgSampleNum = 0;
        private double _hpThAvg = 30.0;
        private Point2f _avgHotPos;

        private int _cpAvgWindowLen = 5;
        private int _cpAvgSampleNum = 0;
        private double _cpThAvg = 30.0;
        private Point2f _avgCrossPoint;

        private int _lineAvgWindowLen = 5;
        private int[] _lineAvgSampleNum = new int[2];
        private double _lineThAvg = 20.0;
        private LineSegment[] _avgLines = new LineSegment[2];

        private ST_MODEL _currentModel;
        private bool _hasModel;

        private Point2f _previousMeasurementPoint;
        private int _previousValueFailCount = 0;
        private bool _hasPreviousValue = false;

        private int _autoOffsetX = 0;
        private int _autoOffsetY = 0;
        private bool _autoOffsetCalculated = false;
        private int _autoOffsetFrameCount = 0;
        private const int AUTO_OFFSET_MIN_FRAMES = 5;

        public int ImageWidth
        {
            get { return _currentImage != null ? _currentImage.Width : 0; }
        }

        public int ImageHeight
        {
            get { return _currentImage != null ? _currentImage.Height : 0; }
        }

        public void ApplyModelParameter(ST_MODEL model)
        {
            _currentModel = model;
            _hasModel = true;
            SetHotPointFilterParams(model.ADM_HP_FILTER_CNT, model.ADM_HP_THRESHOLD);
            SetCrossPointFilterParams(model.ADM_CL_FILTER_CNT, model.ADM_CL_THRESHOLD);
            SetLineFilterParams(model.ADM_CL_FILTER_CNT, model.ADM_CL_THRESHOLD);
            ResetFilters();
        }

        public void SetHotPointFilterParams(int windowLen, double threshold)
        {
            _hpAvgWindowLen = windowLen;
            _hpThAvg = threshold;
            _hpAvgSampleNum = 0;
        }

        public void SetCrossPointFilterParams(int windowLen, double threshold)
        {
            _cpAvgWindowLen = windowLen;
            _cpThAvg = threshold;
            _cpAvgSampleNum = 0;
        }

        public void SetLineFilterParams(int windowLen, double threshold)
        {
            _lineAvgWindowLen = windowLen;
            _lineThAvg = threshold;
            _lineAvgSampleNum[0] = 0;
            _lineAvgSampleNum[1] = 0;
            _avgLines[0] = null;
            _avgLines[1] = null;
        }

        public void ResetFilters()
        {
            _hpAvgSampleNum = 0;
            _cpAvgSampleNum = 0;
            _lineAvgSampleNum[0] = 0;
            _lineAvgSampleNum[1] = 0;
            _avgLines[0] = null;
            _avgLines[1] = null;
            _hasPreviousValue = false;
            _previousValueFailCount = 0;
            _autoOffsetCalculated = false;
            _autoOffsetFrameCount = 0;
            _autoOffsetX = 0;
            _autoOffsetY = 0;
        }

        public void SetImage(Bitmap bitmap)
        {
            if (_disposed) return;

            if (_currentImage != null)
                _currentImage.Dispose();
            if (_grayImage != null)
                _grayImage.Dispose();

            _currentImage = BitmapMatConverter.ToMat(bitmap);

            int channels = _currentImage.Channels();
            if (channels == 4)
            {
                _grayImage = new Mat();
                Cv2.CvtColor(_currentImage, _grayImage, ColorConversionCodes.BGRA2GRAY);
            }
            else if (channels == 3)
            {
                _grayImage = new Mat();
                Cv2.CvtColor(_currentImage, _grayImage, ColorConversionCodes.BGR2GRAY);
            }
            else
            {
                _grayImage = _currentImage.Clone();
            }
        }

        /*public (OpenCvSharp.Point position, int value) FindHotPoint(int margin = 0)
        {
            if (_grayImage == null)
                return (new OpenCvSharp.Point(0, 0), 0);

            Mat searchArea = _grayImage;
            int offsetX = 0, offsetY = 0;

            if (margin > 0)
            {
                int x = margin;
                int y = margin;
                int w = _grayImage.Width - 2 * margin;
                int h = _grayImage.Height - 2 * margin;

                if (w > 0 && h > 0)
                {
                    searchArea = new Mat(_grayImage, new Rect(x, y, w, h));
                    offsetX = x;
                    offsetY = y;
                }
            }

            // 원본에서 최대 밝기값 취득
            double originalMaxVal;
            Cv2.MinMaxLoc(searchArea, out double _, out originalMaxVal, out OpenCvSharp.Point _, out OpenCvSharp.Point _);

            // 블러 처리: 포화 영역에서 중심이 가장 밝아지도록 (위치용)
            Mat blurred = new Mat();
            Cv2.GaussianBlur(searchArea, blurred, new OpenCvSharp.Size(31, 31), 0);

            OpenCvSharp.Point maxLoc;
            Cv2.MinMaxLoc(blurred, out double _, out double _, out OpenCvSharp.Point _, out maxLoc);
            blurred.Dispose();

            var hotPoint = new OpenCvSharp.Point(maxLoc.X + offsetX, maxLoc.Y + offsetY);

            if (margin > 0 && searchArea != _grayImage)
                searchArea.Dispose();

            return (hotPoint, (int)originalMaxVal);
        }*/

        public (OpenCvSharp.Point position, int value) FindHotPoint(int margin = 0)
        {
            if (_grayImage == null)
                return (new OpenCvSharp.Point(0, 0), 0);

            Mat searchArea = _grayImage;
            int offsetX = 0, offsetY = 0;

            if (margin > 0)
            {
                int x = margin;
                int y = margin;
                int w = _grayImage.Width - 2 * margin;
                int h = _grayImage.Height - 2 * margin;

                if (w > 0 && h > 0)
                {
                    searchArea = new Mat(_grayImage, new Rect(x, y, w, h));
                    offsetX = x;
                    offsetY = y;
                }
            }

            // 🔥 5x5 합 필터
            Mat sumMat = new Mat();

            // 🔥 normalize = false 추가!
            Cv2.BoxFilter(
                searchArea,
                sumMat,
                MatType.CV_32F,
                new OpenCvSharp.Size(5, 5),
                normalize: false
            );

            // 최대값 위치 찾기
            double maxVal;
            OpenCvSharp.Point maxLoc;
            Cv2.MinMaxLoc(sumMat, out _, out maxVal, out _, out maxLoc);

            var hotPoint = new OpenCvSharp.Point(maxLoc.X + offsetX, maxLoc.Y + offsetY);

            sumMat.Dispose();

            if (margin > 0 && searchArea != _grayImage)
                searchArea.Dispose();

            // 원본 이미지에서 해당 위치의 실제 픽셀값 (0~255)
            //int originalPixelValue = (int)_grayImage.At<byte>(hotPoint.Y, hotPoint.X);

            return (hotPoint, (int)maxVal);
        }

        public List<OpenCvSharp.Point> FindHorizontalEdges(int threshold = 30)
        {
            if (_grayImage == null)
                return new List<OpenCvSharp.Point>();

            var edges = new List<OpenCvSharp.Point>();

            Mat sobelY = new Mat();
            try
            {
                Cv2.Sobel(_grayImage, sobelY, MatType.CV_16S, 0, 1, 3);

                Mat absSobel = new Mat();
                try
                {
                    Cv2.ConvertScaleAbs(sobelY, absSobel);

                    for (int y = 1; y < _grayImage.Height - 1; y++)
                    {
                        for (int x = 0; x < _grayImage.Width; x++)
                        {
                            byte val = absSobel.At<byte>(y, x);
                            if (val > threshold)
                            {
                                edges.Add(new OpenCvSharp.Point(x, y));
                            }
                        }
                    }
                }
                finally
                {
                    if (absSobel != null)
                        absSobel.Dispose();
                }
            }
            finally
            {
                if (sobelY != null)
                    sobelY.Dispose();
            }

            return edges;
        }

        public List<LineSegment> FindCutoffLines(double tolerance = 3.0, int maxLines = 2)
        {
            var lines = new List<LineSegment>();
            var edges = FindHorizontalEdges();

            if (edges.Count < RANSAC_MIN_SAMPLES)
                return lines;

            var remainingEdges = new List<OpenCvSharp.Point>(edges);
            var random = new Random();

            for (int lineIdx = 0; lineIdx < maxLines && remainingEdges.Count >= RANSAC_MIN_SAMPLES; lineIdx++)
            {
                LineSegment bestLine = null;
                int bestInlierCount = 0;

                for (int iter = 0; iter < RANSAC_TRY_NUM; iter++)
                {
                    int idx1 = random.Next(remainingEdges.Count);
                    int idx2 = random.Next(remainingEdges.Count);
                    if (idx1 == idx2) continue;

                    var p1 = remainingEdges[idx1];
                    var p2 = remainingEdges[idx2];

                    double a = p2.Y - p1.Y;
                    double b = p1.X - p2.X;
                    double c = p2.X * p1.Y - p1.X * p2.Y;
                    double norm = Math.Sqrt(a * a + b * b);

                    if (norm < 1e-6) continue;

                    a /= norm;
                    b /= norm;
                    c /= norm;

                    var inliers = new List<OpenCvSharp.Point>();
                    double totalDist = 0;

                    foreach (var pt in remainingEdges)
                    {
                        double dist = Math.Abs(a * pt.X + b * pt.Y + c);
                        if (dist < tolerance)
                        {
                            inliers.Add(pt);
                            totalDist += dist;
                        }
                    }

                    if (inliers.Count > bestInlierCount)
                    {
                        bestInlierCount = inliers.Count;
                        var refined = FitLineToPoints(inliers);

                        int minX = inliers.Min(p => p.X);
                        int maxX = inliers.Max(p => p.X);

                        bestLine = new LineSegment
                        {
                            A = refined.a,
                            B = refined.b,
                            C = refined.c,
                            Left = new OpenCvSharp.Point(minX,
                                (int)(-(refined.a * minX + refined.c) / refined.b)),
                            Right = new OpenCvSharp.Point(maxX,
                                (int)(-(refined.a * maxX + refined.c) / refined.b)),
                            InlierCount = inliers.Count,
                            AverageDistance = inliers.Count > 0 ? totalDist / inliers.Count : 0
                        };
                    }
                }

                if (bestLine != null && bestInlierCount >= RANSAC_MIN_SAMPLES)
                {
                    lines.Add(bestLine);
                    remainingEdges.RemoveAll(pt =>
                    {
                        double dist = Math.Abs(bestLine.A * pt.X + bestLine.B * pt.Y + bestLine.C);
                        return dist < tolerance * 2;
                    });
                }
            }

            return lines;
        }

        private (double a, double b, double c) FitLineToPoints(List<OpenCvSharp.Point> points)
        {
            if (points.Count < 2)
                return (0, 1, 0);

            double sumX = 0, sumY = 0, sumXY = 0, sumX2 = 0;
            int n = points.Count;

            foreach (var pt in points)
            {
                sumX += pt.X;
                sumY += pt.Y;
                sumXY += pt.X * pt.Y;
                sumX2 += pt.X * pt.X;
            }

            double denom = n * sumX2 - sumX * sumX;
            if (Math.Abs(denom) < 1e-6)
                return (1, 0, -sumX / n);

            double slope = (n * sumXY - sumX * sumY) / denom;
            double intercept = (sumY - slope * sumX) / n;

            double a = slope;
            double b = -1;
            double c = intercept;
            double normVal = Math.Sqrt(a * a + b * b);

            return (a / normVal, b / normVal, c / normVal);
        }

        public Point2f FindCrossPoint(LineSegment line1, LineSegment line2)
        {
            double denom = line1.A * line2.B - line2.A * line1.B;
            if (Math.Abs(denom) < 0.01)
                return new Point2f(0, 0);

            double x = (line1.B * line2.C - line2.B * line1.C) / denom;
            double y = (line2.A * line1.C - line1.A * line2.C) / denom;

            int marginVal = 200;
            if (_grayImage != null)
            {
                if (x < -marginVal || x > _grayImage.Width + marginVal ||
                    y < -marginVal || y > _grayImage.Height + marginVal)
                    return new Point2f(0, 0);
            }

            return new Point2f((float)x, (float)y);
        }

        private OpenCvSharp.Point ApplyHotPointFilter(OpenCvSharp.Point current)
        {
            if (_hpAvgWindowLen < 1 || _hpThAvg < 0.0)
                return current;

            if (_hpAvgSampleNum < _hpAvgWindowLen)
                _hpAvgSampleNum++;

            if (_hpAvgSampleNum == 1)
            {
                _avgHotPos = new Point2f(current.X, current.Y);
            }
            else
            {
                double dist = Math.Sqrt(
                    (_avgHotPos.X - current.X) * (_avgHotPos.X - current.X) +
                    (_avgHotPos.Y - current.Y) * (_avgHotPos.Y - current.Y));

                if (dist <= _hpThAvg)
                {
                    _avgHotPos.X = (float)((_avgHotPos.X * (_hpAvgSampleNum - 1) + current.X) / _hpAvgSampleNum);
                    _avgHotPos.Y = (float)((_avgHotPos.Y * (_hpAvgSampleNum - 1) + current.Y) / _hpAvgSampleNum);
                }
                else
                {
                    _avgHotPos = new Point2f(current.X, current.Y);
                    _hpAvgSampleNum = 1;
                }
            }

            return new OpenCvSharp.Point((int)_avgHotPos.X, (int)_avgHotPos.Y);
        }

        private Point2f ApplyCrossPointFilter(Point2f current)
        {
            if (_cpAvgWindowLen < 1 || _cpThAvg < 0.0)
                return current;

            if (_cpAvgSampleNum < _cpAvgWindowLen)
                _cpAvgSampleNum++;

            if (_cpAvgSampleNum == 1)
            {
                _avgCrossPoint = current;
            }
            else
            {
                double dist = Math.Sqrt(
                    (_avgCrossPoint.X - current.X) * (_avgCrossPoint.X - current.X) +
                    (_avgCrossPoint.Y - current.Y) * (_avgCrossPoint.Y - current.Y));

                if (dist <= _cpThAvg)
                {
                    _avgCrossPoint.X = (float)((_avgCrossPoint.X * (_cpAvgSampleNum - 1) + current.X) / _cpAvgSampleNum);
                    _avgCrossPoint.Y = (float)((_avgCrossPoint.Y * (_cpAvgSampleNum - 1) + current.Y) / _cpAvgSampleNum);
                }
                else
                {
                    _avgCrossPoint = current;
                    _cpAvgSampleNum = 1;
                }
            }

            return _avgCrossPoint;
        }

        private LineSegment ApplyLineFilter(LineSegment current, int lineIndex)
        {
            if (lineIndex < 0 || lineIndex >= 2)
                return current;

            if (_lineAvgWindowLen < 1 || _lineThAvg < 0.0)
                return current;

            if (_lineAvgSampleNum[lineIndex] < _lineAvgWindowLen)
                _lineAvgSampleNum[lineIndex]++;

            if (_lineAvgSampleNum[lineIndex] == 1 || _avgLines[lineIndex] == null)
            {
                _avgLines[lineIndex] = new LineSegment
                {
                    A = current.A,
                    B = current.B,
                    C = current.C,
                    Left = current.Left,
                    Right = current.Right,
                    InlierCount = current.InlierCount,
                    AverageDistance = current.AverageDistance
                };
            }
            else
            {
                var avg = _avgLines[lineIndex];
                double distLeft = Math.Sqrt(
                    (avg.Left.X - current.Left.X) * (avg.Left.X - current.Left.X) +
                    (avg.Left.Y - current.Left.Y) * (avg.Left.Y - current.Left.Y));
                double distRight = Math.Sqrt(
                    (avg.Right.X - current.Right.X) * (avg.Right.X - current.Right.X) +
                    (avg.Right.Y - current.Right.Y) * (avg.Right.Y - current.Right.Y));

                if (distLeft <= _lineThAvg && distRight <= _lineThAvg)
                {
                    int n = _lineAvgSampleNum[lineIndex];
                    avg.A = (avg.A * (n - 1) + current.A) / n;
                    avg.B = (avg.B * (n - 1) + current.B) / n;
                    avg.C = (avg.C * (n - 1) + current.C) / n;
                    avg.Left = new OpenCvSharp.Point(
                        (int)((avg.Left.X * (n - 1) + current.Left.X) / n),
                        (int)((avg.Left.Y * (n - 1) + current.Left.Y) / n));
                    avg.Right = new OpenCvSharp.Point(
                        (int)((avg.Right.X * (n - 1) + current.Right.X) / n),
                        (int)((avg.Right.Y * (n - 1) + current.Right.Y) / n));
                }
                else
                {
                    _avgLines[lineIndex] = new LineSegment
                    {
                        A = current.A,
                        B = current.B,
                        C = current.C,
                        Left = current.Left,
                        Right = current.Right,
                        InlierCount = current.InlierCount,
                        AverageDistance = current.AverageDistance
                    };
                    _lineAvgSampleNum[lineIndex] = 1;
                }
            }

            return _avgLines[lineIndex];
        }

        public AnalysisResult AnalyzeLowBeam(LampPosition lampPosition, CutoffAlgorithm? algorithm = null)
        {
            var result = new AnalysisResult();

            if (_grayImage == null)
            {
                result.IsValid = false;
                result.Message = "Image not loaded";
                return result;
            }

            CutoffAlgorithm useAlgorithm = algorithm.HasValue ? algorithm.Value :
                (_hasModel ? (CutoffAlgorithm)_currentModel.ADM_CUTOFF_TYPE : CutoffAlgorithm.None);

            var (hotPoint, hotPointValue) = FindHotPoint();
            result.HotPoint = ApplyHotPointFilter(hotPoint);
            result.HotPointValue = hotPointValue;

            var cutoffLines = FindCutoffLines();
            result.CutoffLines = cutoffLines;

            System.Diagnostics.Debug.WriteLine(string.Format(
                "[CutoffDebug] Algorithm={0}, CutoffLines={1}, HasModel={2}, ADM_CUTOFF_TYPE={3}, CrossPoints={4}, HotPoint=({5},{6})",
                useAlgorithm, cutoffLines.Count, _hasModel, _currentModel.ADM_CUTOFF_TYPE,
                result.CrossPoints.Count,
                result.HotPoint.X, result.HotPoint.Y));

            if (cutoffLines.Count >= 2)
            {
                var crossPoint = FindCrossPoint(cutoffLines[0], cutoffLines[1]);
                if (crossPoint.X != 0 || crossPoint.Y != 0)
                {
                    result.CrossPoints.Add(ApplyCrossPointFilter(crossPoint));
                }
            }

            switch (useAlgorithm)
            {
                case CutoffAlgorithm.None:
                    result = CalculateAlgoNone(result, lampPosition);
                    break;
                case CutoffAlgorithm.Edge:
                    result = CalculateAlgoEdge(result, lampPosition);
                    break;
                case CutoffAlgorithm.Fog:
                    result = CalculateAlgoFog(result, lampPosition);
                    break;
                case CutoffAlgorithm.Combined:
                    result = CalculateAlgoCombined(result, lampPosition);
                    break;
            }

            result.UsedAlgorithm = useAlgorithm;

            result = HandlePreviousValue(result);

            return result;
        }

        public AnalysisResult AnalyzeHighBeam()
        {
            var result = new AnalysisResult();

            if (_grayImage == null)
            {
                result.IsValid = false;
                result.Message = "Image not loaded";
                return result;
            }

            var (hotPoint, hotPointValue) = FindHotPoint();
            result.HotPoint = ApplyHotPointFilter(hotPoint);
            result.HotPointValue = hotPointValue;

            // High beam: 측정점 = Hot Point (ApplyLock으로 프레임 간 떨림 억제)
            result.MeasurementPoint = ApplyLock(new Point2f(result.HotPoint.X, result.HotPoint.Y));
            result.IsValid = hotPointValue > 0;
            result.UsedAlgorithm = CutoffAlgorithm.None;

            return result;
        }

        // 공통 Lock 필터 — 미세 떨림 무시, 연속 N프레임 변화만 반영
        private const float LOCK_THRESHOLD = 15f;
        private const int LOCK_CONFIRM_FRAMES = 5;
        private Point2f _lockedPoint = new Point2f(0, 0);
        private bool _pointLocked = false;
        private int _lockBreakCount = 0;
        private Point2f _lockCandidate = new Point2f(0, 0);

        private Point2f ApplyLock(Point2f raw)
        {
            if (!_pointLocked)
            {
                _lockedPoint = raw;
                _pointLocked = true;
                _lockBreakCount = 0;
                return _lockedPoint;
            }

            float dx = Math.Abs(raw.X - _lockedPoint.X);
            float dy = Math.Abs(raw.Y - _lockedPoint.Y);

            if (dx > LOCK_THRESHOLD || dy > LOCK_THRESHOLD)
            {
                _lockBreakCount++;
                _lockCandidate = raw;
                if (_lockBreakCount >= LOCK_CONFIRM_FRAMES)
                {
                    _lockedPoint = _lockCandidate;
                    _lockBreakCount = 0;
                }
            }
            else
            {
                _lockBreakCount = 0;
            }

            return _lockedPoint;
        }

        public void ResetLock()
        {
            _pointLocked = false;
            _lockBreakCount = 0;
        }

        private AnalysisResult CalculateAlgoNone(AnalysisResult result, LampPosition lampPosition)
        {
            int offsetX = GetOffsetX(lampPosition);
            int offsetY = GetOffsetY(lampPosition);

            Point2f raw = new Point2f(
                result.HotPoint.X + offsetX,
                result.HotPoint.Y + offsetY);

            result.MeasurementPoint = ApplyLock(raw);
            result.IsValid = result.HotPointValue > 0;
            result.Message = "Algorithm: None";

            return result;
        }

        private AnalysisResult CalculateAlgoEdge(AnalysisResult result, LampPosition lampPosition)
        {
            System.Diagnostics.Debug.WriteLine($"[EDGE] CutoffLines={result.CutoffLines.Count} CrossPoints={result.CrossPoints.Count} Locked={_pointLocked}");
            if (result.CutoffLines.Count >= 2 && result.CrossPoints.Count > 0)
            {
                result.MeasurementPoint = ApplyLock(result.CrossPoints[0]);
                result.IsValid = true;
                result.Message = "Algorithm: Edge";
            }
            else if (_pointLocked)
            {
                result.MeasurementPoint = _lockedPoint;
                result.IsValid = true;
                result.Message = "Algorithm: Edge (Locked)";
            }
            else
            {
                result = CalculateAlgoNone(result, lampPosition);
            }

            return result;
        }

        private AnalysisResult CalculateAlgoFog(AnalysisResult result, LampPosition lampPosition)
        {
            if (result.CutoffLines.Count > 0)
            {
                var line = result.CutoffLines[0];
                double y = -(line.A * result.HotPoint.X + line.C) / line.B;

                Point2f raw = new Point2f(result.HotPoint.X, (float)y);
                result.MeasurementPoint = ApplyLock(raw);
                result.IsValid = true;
                result.Message = "Algorithm: Fog";
            }
            else if (_pointLocked)
            {
                result.MeasurementPoint = _lockedPoint;
                result.IsValid = true;
                result.Message = "Algorithm: Fog (Locked)";
            }
            else
            {
                result.IsValid = false;
                result.Message = "No cutoff lines found for fog algorithm";
            }

            return result;
        }

        private AnalysisResult CalculateAlgoCombined(AnalysisResult result, LampPosition lampPosition)
        {
            if (!_autoOffsetCalculated)
            {
                _autoOffsetFrameCount++;

                if (_autoOffsetFrameCount >= AUTO_OFFSET_MIN_FRAMES)
                {
                    if (result.CutoffLines.Count > 0 && result.CrossPoints.Count > 0)
                    {
                        _autoOffsetX = (int)(result.CrossPoints[0].X - result.HotPoint.X);
                        _autoOffsetY = (int)(result.CrossPoints[0].Y - result.HotPoint.Y);
                        _autoOffsetCalculated = true;
                    }
                }
            }

            if (_autoOffsetCalculated)
            {
                Point2f raw = new Point2f(
                    result.HotPoint.X + _autoOffsetX,
                    result.HotPoint.Y + _autoOffsetY);
                result.MeasurementPoint = ApplyLock(raw);
                result.IsValid = true;
                result.Message = "Algorithm: Combined";
            }
            else
            {
                result = CalculateAlgoNone(result, lampPosition);
            }

            return result;
        }

        private int GetOffsetX(LampPosition lampPosition)
        {
            if (!_hasModel) return 0;
            return lampPosition == LampPosition.Left ?
                _currentModel.ADM_OFFSET_LX : _currentModel.ADM_OFFSET_RX;
        }

        private int GetOffsetY(LampPosition lampPosition)
        {
            if (!_hasModel) return 0;
            return lampPosition == LampPosition.Left ?
                _currentModel.ADM_OFFSET_LY : _currentModel.ADM_OFFSET_RY;
        }

        private AnalysisResult HandlePreviousValue(AnalysisResult currentResult)
        {
            if (!_hasPreviousValue)
            {
                _previousMeasurementPoint = currentResult.MeasurementPoint;
                _hasPreviousValue = true;
                _previousValueFailCount = 0;
                return currentResult;
            }

            if (currentResult.IsValid)
            {
                _previousMeasurementPoint = currentResult.MeasurementPoint;
                _previousValueFailCount = 0;
                currentResult.UsedPreviousValue = false;
            }
            else
            {
                _previousValueFailCount++;

                if (_previousValueFailCount <= 10)
                {
                    currentResult.MeasurementPoint = _previousMeasurementPoint;
                    currentResult.IsValid = true;
                    currentResult.UsedPreviousValue = true;
                    currentResult.Message = string.Format("Using previous value (fail count: {0})", _previousValueFailCount);
                }
                else
                {
                    currentResult.IsValid = false;
                    currentResult.Message = "Previous value limit exceeded";
                }
            }

            return currentResult;
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            if (_currentImage != null)
            {
                _currentImage.Dispose();
                _currentImage = null;
            }

            if (_grayImage != null)
            {
                _grayImage.Dispose();
                _grayImage = null;
            }

            _disposed = true;
            GC.SuppressFinalize(this);
        }

        ~HeadlampAnalyzer()
        {
            Dispose();
        }
    }
}
