using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using OpenCvSharp;
using KI_HLADAS.HLT.Helpers;
using KI_HLADAS.HLT.Models;
using KI_HLADAS.Models;

namespace KI_HLADAS.HLT.ImageProcessing
{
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
        private readonly FileLog _log;

        public HeadlampAnalyzer(FileLog log)
        {
            _log = log;
        }

        private const int RANSAC_MIN_SAMPLES = 6;
        private const int _ransacTryNum = 200;

        private Mat _currentImage;
        private Mat _grayImage;
        private bool _disposed;

        // 빔별 Lock 파라미터 (AdminModel DB에서 로드)
        private int _highLockConfirmFrames = 5;
        private float _highLockThreshold = 30f;
        private int _lowLockConfirmFrames = 5;
        private float _lowLockThreshold = 30f;

        private ModelData _currentModel;
        private bool _hasModel;

        private Point2f _previousMeasurementPoint;
        private int _previousValueFailCount = 0;
        private bool _hasPreviousValue = false;

        private int _autoOffsetX = 0;
        private int _autoOffsetY = 0;
        private bool _autoOffsetCalculated = false;
        private int _autoOffsetFrameCount = 0;
        private const int AUTO_OFFSET_MIN_FRAMES = 5;

        // ROI 파라미터 (모델에서 로드)
        private int _hpMargin = 0;
        // [ColumnScan 비활성] 현장 테스트에서 컷오프 라인 미검출 — 알고리즘/파라미터 검증 필요
        // private int _csHMargin = 0;
        // private int _csVRange = 0;
        // private int _csEdgeGrad = 20;
        // private int _profileLogCount = 0;

        // 현재 분석 beam type (GetOffsetX/Y 분기용)
        private bool _isHighBeam = false;

        public bool LockEnabled { get; set; } = true;

        // [ColumnScan 비활성]
        // public bool UseColumnScan { get; set; } = true;

        public int ImageWidth
        {
            get { return _currentImage != null ? _currentImage.Width : 0; }
        }

        public int ImageHeight
        {
            get { return _currentImage != null ? _currentImage.Height : 0; }
        }

        public void ApplyModelParameter(ModelData model)
        {
            _currentModel = model;
            _hasModel = model != null && model.HasModel;
            if (model?.Algorithm == null) { ResetFilters(); return; }
            var alg = model.Algorithm;
            _highLockConfirmFrames = alg.HpFilterCnt > 0 ? alg.HpFilterCnt : 5;
            _highLockThreshold = alg.HpThreshold > 0 ? (float)alg.HpThreshold : 30f;
            _lowLockConfirmFrames = alg.ClFilterCnt > 0 ? alg.ClFilterCnt : 5;
            _lowLockThreshold = alg.ClThreshold > 0 ? (float)alg.ClThreshold : 30f;
            _hpMargin = alg.HpMargin;
            ResetFilters();
        }

        /// <summary>
        /// 빔 전환 시 호출 — 해당 빔의 Lock 파라미터를 ApplyLock에 적용
        /// </summary>
        public void ApplyBeamLockParams(bool isHighBeam)
        {
            if (isHighBeam)
            {
                LockConfirmFrames = _highLockConfirmFrames;
                LockThreshold = _highLockThreshold;
            }
            else
            {
                LockConfirmFrames = _lowLockConfirmFrames;
                LockThreshold = _lowLockThreshold;
            }
            ResetLock();
        }

        public void ResetFilters()
        {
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

        // 이미지에서 가장 밝은 점(헤드램프 중심) 위치와 밝기값 반환
        // 5×5 합 필터로 단일 픽셀 노이즈 무시, 가장 밝은 5×5 영역 중심을 Hot Point로 선택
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

            // 5x5 합 필터
            Mat sumMat = new Mat();

            // normalize = false 추가!
            Cv2.BoxFilter(
                searchArea,
                sumMat,
                MatType.CV_32F,
                new OpenCvSharp.Size(7, 7),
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

            return (hotPoint, (int)maxVal);
        }

        // ─── SearchLampCenter 방식 (테스트용) ───────────────────────────────
        // 되돌리려면 AnalyzeHighBeam()에서 FindHotPoint()로 교체하면 됨

        /// <summary>
        /// 현재 그레이 이미지의 최대 밝기 (0~255). Auto Exposure 제어 신호용.
        /// 검출 성공/실패와 무관하게 항상 측정 가능.
        /// </summary>
        public int GetMaxBrightness()
        {
            if (_grayImage == null) return 0;
            Cv2.MinMaxLoc(_grayImage, out _, out double max);
            return (int)max;
        }

        // 오케스트레이터: 마스킹 → 히스토그램 임계화 → Open → BoundaryCenter
        public (OpenCvSharp.Point position, int value) FindHotPointCpp()
        {
            if (_grayImage == null)
                return (new OpenCvSharp.Point(0, 0), 0);

            int margin = _hpMargin > 0 ? _hpMargin : 40;
            var masked = MaskMargin(_grayImage, margin);
            var binImg = ThresholdByHistogram(masked, 1.3);
            masked.Dispose();

            var sOpenK = Cv2.GetStructuringElement(MorphShapes.Rect, new OpenCvSharp.Size(5, 5));
            Cv2.MorphologyEx(binImg, binImg, MorphTypes.Open, sOpenK);
            sOpenK.Dispose();

            var (cx, cy) = CalcBoundaryCenter(binImg, 50, 225);
            binImg.Dispose();

            if (cx < 0) return (new OpenCvSharp.Point(0, 0), 0);

            using (var sumMat = new Mat())
            {
                Cv2.BoxFilter(_grayImage, sumMat, MatType.CV_32F,
                    new OpenCvSharp.Size(7, 7), normalize: false);
                int val = (int)sumMat.At<float>(cy, cx);
                return (new OpenCvSharp.Point(cx, cy), val);
            }
        }

        // 가장자리 margin px를 0으로 마스킹한 복사본 반환
        private Mat MaskMargin(Mat src, int margin)
        {
            var dst = src.Clone();
            int W = dst.Width, H = dst.Height;
            dst.RowRange(0, margin).SetTo(Scalar.Black);
            dst.RowRange(H - margin, H).SetTo(Scalar.Black);
            dst.ColRange(0, margin).SetTo(Scalar.Black);
            dst.ColRange(W - margin, W).SetTo(Scalar.Black);
            return dst;
        }

        // 히스토그램 상위 topPercent% 임계값 × 0.90으로 이진화
        private Mat ThresholdByHistogram(Mat grayImg, double topPercent)
        {
            int th = (int)(GetPercentileThreshold(grayImg, topPercent) * 0.90);
            if (th <= 0) th = 1;
            var dst = new Mat();
            Cv2.Threshold(grayImg, dst, th, 255, ThresholdTypes.Binary);
            return dst;
        }

        // 4px 간격 샘플링으로 히스토그램을 구한 뒤 상위 percent% 경계 픽셀값 반환
        private int GetPercentileThreshold(Mat grayImg, double percent)
        {
            int[] hist = new int[256];
            int count = 0;
            for (int y = 0; y < grayImg.Rows; y += 4)
                for (int x = 0; x < grayImg.Cols; x += 4)
                { hist[grayImg.At<byte>(y, x)]++; count++; }

            int target = (int)((100.0 - percent) / 100.0 * count);
            int cumul = 0;
            for (int i = 0; i < 256; i++)
            {
                cumul += hist[i];
                if (cumul >= target) return i > 0 ? i : 1;
            }
            return 1;
        }

        // ConnectedComponents로 ROI 내 모든 블롭의 경계 사각형 중심 반환
        // roiMargin: 가장자리 제외 px, minArea: 최소 블롭 면적
        private (int cx, int cy) CalcBoundaryCenter(Mat binImg, int roiMargin, int minArea)
        {
            int W = binImg.Width, H = binImg.Height;
            var labels    = new Mat();
            var stats     = new Mat();
            var centroids = new Mat();
            int numLabels = Cv2.ConnectedComponentsWithStats(binImg, labels, stats, centroids);
            labels.Dispose(); centroids.Dispose();

            int bdLeft = W, bdTop = H, bdRight = 0, bdBottom = 0;
            for (int i = 1; i < numLabels; i++) // i=0은 배경
            {
                int left   = stats.At<int>(i, 0);
                int top    = stats.At<int>(i, 1);
                int sw     = stats.At<int>(i, 2);
                int sh     = stats.At<int>(i, 3);
                int area   = stats.At<int>(i, 4);
                int right  = left + sw;
                int bottom = top  + sh;

                if (left < roiMargin || top < roiMargin || right > W - roiMargin || bottom > H - roiMargin) continue;
                if (area < minArea) continue;

                if (bdLeft   > left)   bdLeft   = left;
                if (bdTop    > top)    bdTop    = top;
                if (bdRight  < right)  bdRight  = right;
                if (bdBottom < bottom) bdBottom = bottom;
            }

            stats.Dispose();
            if (bdRight <= bdLeft || bdBottom <= bdTop) return (-1, -1);
            return ((bdLeft + bdRight) / 2, (bdTop + bdBottom) / 2);
        }

        // ────────────────────────────────────────────────────────────────────

        // Sobel Y 필터로 이미지 전체에서 수평 엣지(밝기 변화 지점) 좌표 목록 반환
        // threshold 이상인 픽셀만 엣지로 인정 → 미세 노이즈 제거
        // FindCutoffLines(RANSAC)의 입력 데이터 (Column-Scan 방식에서는 미사용)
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

        // [구버전] RANSAC 방식으로 컷오프 직선 2개 탐지
        // 랜덤 2점 → 직선 후보 → inlier 최대 → 최소자승 정밀화 → 첫 직선 inlier 제거 → 두 번째 직선
        // 현재는 FindCutoffLinesColumnScan(Column-Scan v2)으로 대체됨
        // 원복 시: AnalyzeLowBeam에서 호출 라인 변경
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

                for (int iter = 0; iter < _ransacTryNum; iter++)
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

        public AnalysisResult AnalyzeLowBeam(LampSide lampPosition, CutoffAlgorithm? algorithm = null)
        {
            _isHighBeam = false;
            var result = new AnalysisResult();

            if (_grayImage == null)
            {
                result.IsValid = false;
                result.Message = "Image not loaded";
                return result;
            }

            CutoffAlgorithm useAlgorithm = algorithm.HasValue ? algorithm.Value :
                (_hasModel ? (CutoffAlgorithm)_currentModel.Algorithm.CutoffType : CutoffAlgorithm.None);

            var (hotPoint, hotPointValue) = FindHotPointCpp();
            result.HotPoint = hotPoint;
            result.HotPointValue = hotPointValue;

            var cutoffLines = FindCutoffLines();
            result.CutoffLines = cutoffLines;

            if (cutoffLines.Count >= 2)
            {
                var crossPoint = FindCrossPoint(cutoffLines[0], cutoffLines[1]);
                if (crossPoint.X != 0 || crossPoint.Y != 0)
                    result.CrossPoints.Add(crossPoint);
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
            _isHighBeam = true;
            var result = new AnalysisResult();

            if (_grayImage == null)
            {
                result.IsValid = false;
                result.Message = "Image not loaded";
                return result;
            }

            var (hotPoint, hotPointValue) = FindHotPointCpp();
            result.HotPoint = hotPoint;
            result.HotPointValue = hotPointValue;

            // High beam: 측정점 = Hot Point (ApplyLock으로 프레임 간 떨림 억제)
            result.MeasurementPoint = ApplyLock(new Point2f(result.HotPoint.X, result.HotPoint.Y));
            result.IsValid = hotPointValue > 0;
            result.UsedAlgorithm = CutoffAlgorithm.None;

            return result;
        }

        // 공통 Lock 필터 — 미세 떨림 무시, 연속 N프레임 변화만 반영
        public float LockThreshold { get; set; } = 40f;
        public int LockConfirmFrames { get; set; } = 2;
        private Point2f _lockedPoint = new Point2f(0, 0);
        private bool _pointLocked = false;
        private int _lockBreakCount = 0;
        private Point2f _lockCandidate = new Point2f(0, 0);

        private Point2f ApplyLock(Point2f raw)
        {
            if (!LockEnabled) return raw;

            if (!_pointLocked)
            {
                _lockedPoint = raw;
                _pointLocked = true;
                _lockBreakCount = 0;
                return _lockedPoint;
            }

            float dx = Math.Abs(raw.X - _lockedPoint.X);
            float dy = Math.Abs(raw.Y - _lockedPoint.Y);

            if (dx > LockThreshold || dy > LockThreshold)
            {
                _lockBreakCount++;
                _lockCandidate = raw;
                if (_lockBreakCount >= LockConfirmFrames)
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

        private AnalysisResult CalculateAlgoNone(AnalysisResult result, LampSide lampPosition)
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

        private AnalysisResult CalculateAlgoEdge(AnalysisResult result, LampSide lampPosition)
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

        private AnalysisResult CalculateAlgoFog(AnalysisResult result, LampSide lampPosition)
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

        private AnalysisResult CalculateAlgoCombined(AnalysisResult result, LampSide lampPosition)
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

        private int GetOffsetX(LampSide lampPosition)
        {
            if (!_hasModel) return 0;
            var a = _currentModel.Algorithm;
            if (_isHighBeam)
                return lampPosition == LampSide.Left ? a.OffsetHighLX : a.OffsetHighRX;
            else
                return lampPosition == LampSide.Left ? a.OffsetLowLX : a.OffsetLowRX;
        }

        private int GetOffsetY(LampSide lampPosition)
        {
            if (!_hasModel) return 0;
            var a = _currentModel.Algorithm;
            if (_isHighBeam)
                return lampPosition == LampSide.Left ? a.OffsetHighLY : a.OffsetHighRY;
            else
                return lampPosition == LampSide.Left ? a.OffsetLowLY : a.OffsetLowRY;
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

        #region ColumnScan 비활성 — 현장 테스트에서 컷오프 라인 미검출, 알고리즘/파라미터 검증 필요
        /*
        // ─── Column-Scan 기반 컷오프 라인 탐지 (v2) ────────────────────────
        // 원복: AnalyzeLowBeam의 FindCutoffLinesColumnScan 호출을 FindCutoffLines로 교체

        // 진입점: 프로파일 추출 → 꺾임점 탐지 → 두 직선 피팅 순서로 호출
        public List<LineSegment> FindCutoffLinesColumnScan(int hotY)
        {
            var profile = ExtractBoundaryProfile(hotY);
            if (profile.Count < RANSAC_MIN_SAMPLES * 2)
                return new List<LineSegment>();

            int kinkX = FindKinkX(profile);
            return FitTwoSegments(profile, kinkX);
        }

        // 열(column)별로 "위는 밝고 아래는 어두운" 경계 Y좌표 1개씩 추출
        // hotY 기준 위아래 1/3 범위만 탐색해 이미지 전체 노이즈를 원천 차단
        // 각 열에서 grad = 위픽셀 - 아래픽셀이 가장 큰 위치 = 밝->어둠 경계
        // gap=3 사용: 정상 노출 이미지에서 점진적 경계도 검출 가능
        private List<OpenCvSharp.Point> ExtractBoundaryProfile(int hotY)
        {
            var profile = new List<OpenCvSharp.Point>();
            if (_grayImage == null) return profile;

            int W      = _grayImage.Width;
            int H      = _grayImage.Height;
            int vRange = _csVRange > 0 ? _csVRange : H / 3;
            int gap    = 3;
            int yFrom  = Math.Max(gap,     hotY - vRange);
            int yTo    = Math.Min(H - 1 - gap, hotY + vRange);
            int xFrom  = Math.Max(0,     _csHMargin);
            int xTo    = Math.Min(W - 1, W - _csHMargin);

            for (int x = xFrom; x < xTo; x++)
            {
                int bestY   = -1;
                int maxGrad = _csEdgeGrad;

                for (int y = yFrom; y <= yTo; y++)
                {
                    int grad = _grayImage.At<byte>(y - gap, x) - _grayImage.At<byte>(y + gap, x);
                    if (grad > maxGrad) { maxGrad = grad; bestY = y; }
                }

                if (bestY > 0)
                    profile.Add(new OpenCvSharp.Point(x, bestY));
            }

            if (_profileLogCount < 3)
            {
                _log.WriteLog(string.Format(
                    "[CutoffScan] hotY={0}, yRange=[{1}~{2}], xRange=[{3}~{4}], edgeGrad={5}, profileCount={6}",
                    hotY, yFrom, yTo, xFrom, xTo, _csEdgeGrad, profile.Count));
                _profileLogCount++;
            }

            return profile;
        }

        // 꺾임점(kink) X좌표 탐지
        // 슬라이딩 윈도우로 좌/우 기울기를 계산해 기울기 변화가 가장 큰 지점 = 꺾임점
        // 수평선(기울기≈0)에서 경사선(기울기>0)으로 전환되는 X
        private int FindKinkX(List<OpenCvSharp.Point> profile)
        {
            var sorted = profile.OrderBy(p => p.X).ToList();
            int n = sorted.Count;
            if (n < 10) return sorted[n / 2].X;

            int    win     = Math.Max(5, n / 20);
            int    bestIdx = n / 2;
            double maxChg  = 0;

            for (int i = win; i < n - win; i++)
            {
                double sL  = ComputeSlope(sorted, i - win, i);
                double sR  = ComputeSlope(sorted, i,       i + win);
                double chg = Math.Abs(sR - sL);
                if (chg > maxChg) { maxChg = chg; bestIdx = i; }
            }

            return sorted[bestIdx].X;
        }

        // 두 점 사이의 Y/X 기울기 계산 (FindKinkX 전용 헬퍼)
        private double ComputeSlope(List<OpenCvSharp.Point> pts, int from, int to)
        {
            double dx = pts[to].X - pts[from].X;
            return dx > 0.1 ? (double)(pts[to].Y - pts[from].Y) / dx : 0;
        }

        // 꺾임점 기준으로 좌/우 그룹 분리 후 각각 직선 피팅
        // 좌측(수평 구간) + 우측(경사 구간) 두 LineSegment 반환
        private List<LineSegment> FitTwoSegments(List<OpenCvSharp.Point> profile, int kinkX)
        {
            var lines    = new List<LineSegment>();
            var leftPts  = profile.Where(p => p.X <= kinkX).ToList();
            var rightPts = profile.Where(p => p.X >  kinkX).ToList();

            var seg1 = BuildColumnSegment(leftPts);
            var seg2 = BuildColumnSegment(rightPts);

            if (seg1 != null) lines.Add(seg1);
            if (seg2 != null) lines.Add(seg2);

            return lines;
        }

        // 점 목록 → LineSegment 변환
        // FitLineToPoints(최소자승법)로 직선 계수 계산 후 좌우 끝점 설정
        private LineSegment BuildColumnSegment(List<OpenCvSharp.Point> pts)
        {
            if (pts.Count < RANSAC_MIN_SAMPLES) return null;

            var fit = FitLineToPoints(pts);
            if (Math.Abs(fit.b) < 1e-6) return null;

            int minX = pts.Min(p => p.X);
            int maxX = pts.Max(p => p.X);

            return new LineSegment
            {
                A               = fit.a,
                B               = fit.b,
                C               = fit.c,
                Left            = new OpenCvSharp.Point(minX, (int)(-(fit.a * minX + fit.c) / fit.b)),
                Right           = new OpenCvSharp.Point(maxX, (int)(-(fit.a * maxX + fit.c) / fit.b)),
                InlierCount     = pts.Count,
                AverageDistance = 0
            };
        }
        */
        #endregion

        // ────────────────────────────────────────────────────────────────────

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
