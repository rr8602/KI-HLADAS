using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using OpenCvSharp;
using HLT.Framework.Core;
using HLT.Framework.Helpers;
using HLT.Framework.Models;

namespace HLT.Framework.ImageProcessing
{
    /// <summary>헤드램프 영상에서 HotPoint, Cutoff 선, 교차점을 검출하고 측정점을 산출하는 분석기</summary>
    public class HeadlampAnalyzer : IAnalyzer, IDisposable
    {
        private const int RANSAC_MIN_SAMPLES = 6;

        private Mat _currentImage;
        private Mat _grayImage;
        private bool _disposed;

        private int _ransacTryCount = 200;
        private double _ransacTolerance = 3.0;

        // Moving Average - Hot Point
        private int _hpAvgWindowLen = 5;
        private int _hpAvgSampleNum = 0;
        private double _hpThAvg = 30.0;
        private Point2f _avgHotPos;

        // Moving Average - Cross Point
        private int _cpAvgWindowLen = 5;
        private int _cpAvgSampleNum = 0;
        private double _cpThAvg = 30.0;
        private Point2f _avgCrossPoint;

        // Moving Average - Cutoff Lines
        private int _lineAvgWindowLen = 5;
        private int[] _lineAvgSampleNum = new int[2];
        private double _lineThAvg = 20.0;
        private LineSegment[] _avgLines = new LineSegment[2];

        private ModelParameter _currentModelParameter;

        // Previous value
        private Point2f _previousMeasurementPoint;
        private int _previousValueFailCount = 0;
        private bool _hasPreviousValue = false;

        // Auto offset (Combined algorithm)
        private int _autoOffsetX = 0;
        private int _autoOffsetY = 0;
        private bool _autoOffsetCalculated = false;
        private int _autoOffsetFrameCount = 0;
        private const int AUTO_OFFSET_MIN_FRAMES = 5;

        // Lock filter
        private const float LOCK_THRESHOLD = 15f;
        private const int LOCK_CONFIRM_FRAMES = 5;
        private Point2f _lockedPoint = new Point2f(0, 0);
        private bool _pointLocked = false;
        private int _lockBreakCount = 0;
        private Point2f _lockCandidate = new Point2f(0, 0);

        public int ImageWidth { get { return _currentImage != null ? _currentImage.Width : 0; } }
        public int ImageHeight { get { return _currentImage != null ? _currentImage.Height : 0; } }

        #region IAnalyzer

        /// <summary>분석할 Bitmap 이미지를 설정하고 Grayscale로 변환</summary>
        public void SetImage(Bitmap image)
        {
            if (_disposed) return;

            if (_currentImage != null) _currentImage.Dispose();
            if (_grayImage != null) _grayImage.Dispose();

            _currentImage = BitmapMatConverter.ToMat(image);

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

        /// <summary>모델 파라미터 적용 — RANSAC, 필터 설정 일괄 갱신</summary>
        public void SetModelParameter(ModelParameter param)
        {
            _currentModelParameter = param;

            _ransacTryCount = param.RansacTryCount > 0 ? param.RansacTryCount : 200;
            _ransacTolerance = param.RansacTolerance > 0 ? param.RansacTolerance : 3.0;

            SetHotPointFilterParams(param.HotPointFilterCount, param.HotPointThreshold);
            SetCrossPointFilterParams(param.CutoffLineFilterCount, param.CutoffLineThreshold);
            SetLineFilterParams(param.CutoffLineFilterCount, param.CutoffLineThreshold);

            ResetFilters();
        }

        /// <summary>하향등 분석 — HotPoint/Cutoff/교차점 검출 후 선택된 알고리즘으로 측정점 산출</summary>
        public AnalysisResult AnalyzeLowBeam(LampPosition position, CutoffAlgorithm? algorithm = null)
        {
            var result = new AnalysisResult();

            if (_grayImage == null)
            {
                result.IsValid = false;
                result.Message = "Image not loaded";
                return result;
            }

            CutoffAlgorithm algoToUse = algorithm.HasValue
                ? algorithm.Value
                : (_currentModelParameter != null ? _currentModelParameter.CutoffAlgorithmType : CutoffAlgorithm.None);

            try
            {
                var hp = FindHotPoint();
                result.HotPoint = ApplyHotPointFilter(hp.position);
                result.HotPointValue = hp.value;

                double tolerance = _ransacTolerance;
                var cutoffLines = FindCutoffLines(tolerance, 2);
                result.CutoffLines = new List<LineSegment>();
                for (int i = 0; i < cutoffLines.Count && i < 2; i++)
                {
                    var filteredLine = ApplyLineFilter(cutoffLines[i], i);
                    result.CutoffLines.Add(filteredLine);
                }

                if (result.CutoffLines.Count >= 2)
                {
                    var crossPoint = FindCrossPoint(result.CutoffLines[0], result.CutoffLines[1]);
                    if (crossPoint.X != 0 || crossPoint.Y != 0)
                    {
                        result.CrossPoints.Add(ApplyCrossPointFilter(crossPoint));
                    }
                }

                switch (algoToUse)
                {
                    case CutoffAlgorithm.None:
                        result = CalculateAlgoNone(result, position);
                        break;
                    case CutoffAlgorithm.Edge:
                        result = CalculateAlgoEdge(result, position);
                        break;
                    case CutoffAlgorithm.Fog:
                        result = CalculateAlgoFog(result, position);
                        break;
                    case CutoffAlgorithm.Combined:
                        result = CalculateAlgoCombined(result, position);
                        break;
                    default:
                        result = CalculateAlgoNone(result, position);
                        break;
                }

                result.UsedAlgorithm = algoToUse;
                result = HandlePreviousValue(result);
            }
            catch (Exception ex)
            {
                result.IsValid = false;
                result.Message = string.Format("Analysis error: {0}", ex.Message);
            }

            return result;
        }

        /// <summary>상향등 분석 — HotPoint 기반으로 측정점 산출</summary>
        public AnalysisResult AnalyzeHighBeam(LampPosition position)
        {
            var result = new AnalysisResult();

            if (_grayImage == null)
            {
                result.IsValid = false;
                result.Message = "Image not loaded";
                return result;
            }

            try
            {
                var hp = FindHotPoint();
                result.HotPoint = ApplyHotPointFilter(hp.position);
                result.HotPointValue = hp.value;

                result.MeasurementPoint = ApplyLock(new Point2f(result.HotPoint.X, result.HotPoint.Y));
                result.IsValid = hp.value > 0;
                result.UsedAlgorithm = CutoffAlgorithm.None;
            }
            catch (Exception ex)
            {
                result.IsValid = false;
                result.Message = string.Format("Analysis error: {0}", ex.Message);
            }

            return result;
        }

        public void Reset()
        {
            ResetFilters();
        }

        #endregion

        #region Filter Parameters

        /// <summary>HotPoint 이동평균 필터 파라미터 설정</summary>
        public void SetHotPointFilterParams(int windowLen, double threshold)
        {
            _hpAvgWindowLen = windowLen;
            _hpThAvg = threshold;
            _hpAvgSampleNum = 0;
        }

        /// <summary>교차점 이동평균 필터 파라미터 설정</summary>
        public void SetCrossPointFilterParams(int windowLen, double threshold)
        {
            _cpAvgWindowLen = windowLen;
            _cpThAvg = threshold;
            _cpAvgSampleNum = 0;
        }

        /// <summary>Cutoff 라인 이동평균 필터 파라미터 설정</summary>
        public void SetLineFilterParams(int windowLen, double threshold)
        {
            _lineAvgWindowLen = windowLen;
            _lineThAvg = threshold;
            _lineAvgSampleNum[0] = 0;
            _lineAvgSampleNum[1] = 0;
            _avgLines[0] = null;
            _avgLines[1] = null;
        }

        /// <summary>모든 필터 상태 초기화 (이동평균, Lock, AutoOffset 포함)</summary>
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

            _pointLocked = false;
            _lockBreakCount = 0;
        }

        /// <summary>Lock 필터만 초기화 — 위치 고정 해제</summary>
        public void ResetLock()
        {
            _pointLocked = false;
            _lockBreakCount = 0;
        }

        #endregion

        #region Detection Methods

        /// <summary>5x5 BoxFilter 합산으로 가장 밝은 영역의 중심 검출</summary>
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

            // 5x5 BoxFilter (normalize:false) - sum filter for robust HotPoint
            Mat sumMat = new Mat();
            Cv2.BoxFilter(
                searchArea,
                sumMat,
                MatType.CV_32F,
                new OpenCvSharp.Size(5, 5),
                normalize: false
            );

            double maxVal;
            OpenCvSharp.Point maxLoc;
            Cv2.MinMaxLoc(sumMat, out _, out maxVal, out _, out maxLoc);

            var hotPoint = new OpenCvSharp.Point(maxLoc.X + offsetX, maxLoc.Y + offsetY);

            sumMat.Dispose();

            if (margin > 0 && searchArea != _grayImage)
                searchArea.Dispose();

            return (hotPoint, (int)maxVal);
        }

        /// <summary>Sobel Y 필터로 수평 에지 포인트 검출</summary>
        public List<OpenCvSharp.Point> FindHorizontalEdges(int threshold = 30)
        {
            if (_grayImage == null)
                return new List<OpenCvSharp.Point>();

            var edges = new List<OpenCvSharp.Point>();

            using (var sobelY = new Mat())
            using (var absSobel = new Mat())
            {
                Cv2.Sobel(_grayImage, sobelY, MatType.CV_16S, 0, 1, 3);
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

            return edges;
        }

        /// <summary>RANSAC 알고리즘으로 수평 Cutoff 선 검출 (최대 maxLines개)</summary>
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

                for (int iter = 0; iter < _ransacTryCount; iter++)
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

        /// <summary>최소자승법으로 inlier 포인트들에 직선 피팅 (ax + by + c = 0)</summary>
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

        /// <summary>두 Cutoff 선의 교차점 좌표 계산 (이미지 범위 밖이면 (0,0) 반환)</summary>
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

        #endregion

        #region Moving Average Filters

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

        #endregion

        #region Lock Filter

        /// <summary>프레임 간 미세 떨림 무시 — 연속 N프레임 이상 벗어나야 위치 갱신</summary>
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

        #endregion

        #region Cutoff Algorithms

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
            if (_currentModelParameter == null) return 0;
            return lampPosition == LampPosition.Left ?
                _currentModelParameter.OffsetLeftX : _currentModelParameter.OffsetRightX;
        }

        private int GetOffsetY(LampPosition lampPosition)
        {
            if (_currentModelParameter == null) return 0;
            return lampPosition == LampPosition.Left ?
                _currentModelParameter.OffsetLeftY : _currentModelParameter.OffsetRightY;
        }

        #endregion

        #region Previous Value

        /// <summary>분석 실패 시 이전 측정값으로 대체 (최대 횟수 제한)</summary>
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
                bool usePrev = _currentModelParameter != null ? _currentModelParameter.UsePreviousValue : true;
                int maxCount = _currentModelParameter != null ? _currentModelParameter.PreviousValueMaxCount : 10;

                _previousValueFailCount++;

                if (usePrev && _previousValueFailCount <= maxCount)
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

        #endregion

        public void Dispose()
        {
            if (_disposed) return;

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
