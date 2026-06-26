using System;
using System.Collections.Generic;
using OpenCvSharp;

namespace KI_HLADAS.HLT.ImageProcessing
{
    /// <summary>
    /// 램프 중심 정보
    /// </summary>
    public class LampCenterInfo
    {
        public const int MAX_LAMP_NUM = 10;

        /// <summary>
        /// 각 램프의 면적
        /// </summary>
        public int[] Area { get; } = new int[MAX_LAMP_NUM];

        /// <summary>
        /// 각 램프의 경계 사각형
        /// </summary>
        public Rect[] BoundingRect { get; } = new Rect[MAX_LAMP_NUM];

        /// <summary>
        /// 각 램프의 중심 위치
        /// </summary>
        public Point2f[] Center { get; } = new Point2f[MAX_LAMP_NUM];

        /// <summary>
        /// 크기 순서 (0: 가장 큼)
        /// </summary>
        public int[] SizeOrder { get; } = new int[MAX_LAMP_NUM];

        /// <summary>
        /// 모든 램프를 포함하는 경계 사각형
        /// </summary>
        public Rect Boundary { get; set; }

        /// <summary>
        /// 램프들의 무게 중심
        /// </summary>
        public Point2f Centroid { get; set; }

        /// <summary>
        /// 검출된 램프 수
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// Moving Average 적용된 중심 위치
        /// </summary>
        public Point2f[] AvgCenter { get; } = new Point2f[MAX_LAMP_NUM + 2];

        /// <summary>
        /// Moving Average 샘플 수
        /// </summary>
        public int[] AvgSampleNum { get; } = new int[MAX_LAMP_NUM + 2];
    }

    /// <summary>
    /// 정대 결과
    /// </summary>
    public class AlignmentResult
    {
        /// <summary>
        /// 검출된 램프 수
        /// </summary>
        public int LampCount { get; set; }

        /// <summary>
        /// 경계 사각형 중심 (정대 기준점)
        /// </summary>
        public Point2f BoundaryCenter { get; set; }

        /// <summary>
        /// 무게 중심
        /// </summary>
        public Point2f Centroid { get; set; }

        /// <summary>
        /// 가장 왼쪽 램프 중심
        /// </summary>
        public Point2f LeftLampCenter { get; set; }

        /// <summary>
        /// 가장 오른쪽 램프 중심
        /// </summary>
        public Point2f RightLampCenter { get; set; }

        /// <summary>
        /// 정대 성공 여부
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// 메시지
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// 이진화 이미지 (디버그용)
        /// </summary>
        public Mat BinaryImage { get; set; }

        public void GetSize(out int width, out int height)
        {
            width = BinaryImage != null ? BinaryImage.Width : 0;
            height = BinaryImage != null ? BinaryImage.Height : 0;
        }
    }

    /// <summary>
    /// 헤드램프 정대 분석기
    /// </summary>
    public class HeadlampAligner : IDisposable
    {
        private Mat _currentImage;
        private Mat _binaryImage;
        private bool _disposed;
        private readonly object _imageLock = new object();

        private LampCenterInfo _centerInfo = new LampCenterInfo();

        // Moving Average 파라미터
        private int _avgWindowLen = 1;
        private double _avgThreshold = 0.0;

        public int ImageWidth => _currentImage != null ? _currentImage.Width : 0;
        public int ImageHeight => _currentImage != null ? _currentImage.Height : 0;

        public HeadlampAligner()
        {
            SetAvgParameters(1, 0.0);
        }

        public void SetAvgParameters(int windowLen, double threshold)
        {
            _avgWindowLen = windowLen;
            _avgThreshold = threshold;

            for (int i = 0; i < LampCenterInfo.MAX_LAMP_NUM + 2; i++)
            {
                _centerInfo.AvgSampleNum[i] = 0;
                _centerInfo.AvgCenter[i] = new Point2f(0, 0);
            }
        }

        public void SetImage(Mat image)
        {
            if (_disposed) return;
            lock (_imageLock)
            {
                if (_currentImage != null)
                    _currentImage.Dispose();
                _currentImage = image.Clone();
            }
        }

        public void SetImage(System.Drawing.Bitmap bitmap)
        {
            if (_disposed) return;
            lock (_imageLock)
            {
                if (_currentImage != null)
                    _currentImage.Dispose();
                _currentImage = KI_HLADAS.HLT.Helpers.BitmapMatConverter.ToMat(bitmap);

                if (_currentImage.Channels() > 1)
                {
                    Mat gray = new Mat();
                    Cv2.CvtColor(_currentImage, gray, ColorConversionCodes.BGR2GRAY);
                    _currentImage.Dispose();
                    _currentImage = gray;
                }
            }
        }

        /// <summary>
        /// 상위 percent% 밝기의 픽셀값 반환
        /// </summary>
        private int GetPercentPixel(double percent)
        {
            if (_currentImage == null) return 128;

            Mat hist = new Mat();
            int[] histSize = { 256 };
            Rangef[] ranges = { new Rangef(0, 256) };

            Cv2.CalcHist(new Mat[] { _currentImage }, new int[] { 0 }, null, hist, 1, histSize, ranges);

            int totalPixels = _currentImage.Rows * _currentImage.Cols;
            int targetCount = (int)((100.0 - percent) / 100.0 * totalPixels);

            int cumulative = 0;
            for (int i = 255; i >= 0; i--)
            {
                cumulative += (int)hist.At<float>(i);
                if (cumulative >= (totalPixels - targetCount))
                {
                    hist.Dispose();
                    return Math.Max(i, 1);
                }
            }

            hist.Dispose();
            return 1;
        }

        private void MakeBinary(int threshold)
        {
            if (_currentImage == null) return;

            if (_binaryImage != null)
                _binaryImage.Dispose();
            _binaryImage = new Mat();
            Cv2.Threshold(_currentImage, _binaryImage, threshold, 255, ThresholdTypes.Binary);
        }

        /// <summary>
        /// 램프 중심 검색 (정대)
        /// </summary>
        public AlignmentResult SearchLampCenter(int margin = 0, int boundaryX = 0, int boundaryY = 0)
        {
            var result = new AlignmentResult();

            lock (_imageLock)
            {
                if (_currentImage == null)
                {
                    result.IsValid = false;
                    result.Message = "이미지가 설정되지 않았습니다.";
                    return result;
                }

                try
                {
                    if (margin > 0)
                        ApplyMargin(margin);

                    if (boundaryX > 0 || boundaryY > 0)
                        ApplyBoundary(boundaryX, boundaryY);

                    // 상위 1.3% 밝기 기준, 90%로 조정하여 이진화
                    int pixelValue = GetPercentPixel(1.3);
                    pixelValue = (int)(pixelValue * 0.90);
                    if (pixelValue <= 0) pixelValue = 1;
                    MakeBinary(pixelValue);

                    // 모폴로지: Open→Close→Open→Close (지역 변수로 스레드 안전)
                    Mat processImage = new Mat();

                    Mat smallKernel = Cv2.GetStructuringElement(MorphShapes.Rect, new OpenCvSharp.Size(5, 5));
                    Mat openKernel = Cv2.GetStructuringElement(MorphShapes.Rect, new OpenCvSharp.Size(33, 33));
                    Mat closeKernel = Cv2.GetStructuringElement(MorphShapes.Rect, new OpenCvSharp.Size(55, 55));

                    Mat temp = new Mat();
                    Cv2.MorphologyEx(_binaryImage, temp, MorphTypes.Open, smallKernel);
                    Cv2.MorphologyEx(temp, processImage, MorphTypes.Close, closeKernel);
                    Cv2.MorphologyEx(processImage, processImage, MorphTypes.Open, openKernel);
                    Cv2.MorphologyEx(processImage, processImage, MorphTypes.Close, closeKernel);
                    temp.Dispose();

                    Mat labels = new Mat();
                    Mat stats = new Mat();
                    Mat centroids = new Mat();

                    int numLabels = Cv2.ConnectedComponentsWithStats(processImage, labels, stats, centroids);

                    int count = 0;
                    for (int i = 1; i < numLabels && count < LampCenterInfo.MAX_LAMP_NUM; i++)
                    {
                        int left = stats.At<int>(i, (int)ConnectedComponentsTypes.Left);
                        int top = stats.At<int>(i, (int)ConnectedComponentsTypes.Top);
                        int width = stats.At<int>(i, (int)ConnectedComponentsTypes.Width);
                        int height = stats.At<int>(i, (int)ConnectedComponentsTypes.Height);
                        int area = stats.At<int>(i, (int)ConnectedComponentsTypes.Area);

                        if (left == 0 || top == 0 ||
                            left + width >= _currentImage.Width ||
                            top + height >= _currentImage.Height)
                            continue;

                        _centerInfo.BoundingRect[count] = new Rect(left, top, width, height);
                        _centerInfo.Area[count] = area;
                        _centerInfo.Center[count] = new Point2f(
                            (float)centroids.At<double>(i, 0),
                            (float)centroids.At<double>(i, 1));
                        count++;
                    }
                    _centerInfo.Count = count;

                    CalculateSizeOrder();

                    Mat labels2 = new Mat();
                    Mat stats2 = new Mat();
                    Mat centroids2 = new Mat();

                    int numLabels2 = Cv2.ConnectedComponentsWithStats(_binaryImage, labels2, stats2, centroids2);

                    CalculateBoundaryAndCentroid(stats2, centroids2, numLabels2);

                    labels.Dispose();
                    stats.Dispose();
                    centroids.Dispose();
                    labels2.Dispose();
                    stats2.Dispose();
                    centroids2.Dispose();
                    processImage.Dispose();

                    CalculateAvgLampPositions();

                    result.LampCount = _centerInfo.Count;
                    result.BoundaryCenter = GetBoundaryCenter(true);
                    result.Centroid = GetLampCentroid(true);
                    result.LeftLampCenter = GetLampCenterLeft(true);
                    result.RightLampCenter = GetLampCenterRight(true);
                    result.IsValid = _centerInfo.Count > 0;
                    result.Message = _centerInfo.Count > 0 ? string.Format("{0}개 램프 검출", _centerInfo.Count) : "램프를 찾을 수 없습니다.";
                    result.BinaryImage = _binaryImage != null ? _binaryImage.Clone() : null;
                }
                catch (Exception ex)
                {
                    result.IsValid = false;
                    result.Message = string.Format("정대 오류: {0}", ex.Message);
                }

            }

            return result;
        }

        private void ApplyMargin(int margin)
        {
            if (_currentImage == null) return;

            _currentImage.RowRange(0, margin).SetTo(0);
            _currentImage.RowRange(_currentImage.Height - margin, _currentImage.Height).SetTo(0);
            _currentImage.ColRange(0, margin).SetTo(0);
            _currentImage.ColRange(_currentImage.Width - margin, _currentImage.Width).SetTo(0);
        }

        private void ApplyBoundary(int boundaryX, int boundaryY)
        {
            if (_currentImage == null || (boundaryX == 0 && boundaryY == 0)) return;

            int centerX = _currentImage.Width / 2;
            int centerY = _currentImage.Height / 2;

            // 하단 절반에서 중앙 영역만 남기고 0으로 설정
            for (int y = centerY; y < _currentImage.Height; y++)
            {
                for (int x = 0; x < _currentImage.Width; x++)
                {
                    if (y < centerY + boundaryY)
                    {
                        if (x >= centerX - boundaryX && x <= centerX + boundaryX)
                            continue;
                    }
                    _currentImage.Set(y, x, (byte)0);
                }
            }
        }

        private void CalculateSizeOrder()
        {
            for (int i = 0; i < LampCenterInfo.MAX_LAMP_NUM; i++)
                _centerInfo.SizeOrder[i] = -1;

            for (int i = 0; i < _centerInfo.Count; i++)
            {
                int order = 0;
                for (int j = 0; j < _centerInfo.Count; j++)
                {
                    if (i != j && _centerInfo.Area[i] < _centerInfo.Area[j])
                        order++;
                }
                _centerInfo.SizeOrder[i] = order;
            }
        }

        private void CalculateBoundaryAndCentroid(Mat stats, Mat centroids, int numLabels)
        {
            if (_currentImage == null) return;

            int roiMargin = 50;
            int minArea = 225; // 15x15

            int bdLeft = _currentImage.Width;
            int bdTop = _currentImage.Height;
            int bdRight = 0;
            int bdBottom = 0;
            int sumArea = 0;
            Point2f centroid = new Point2f(0, 0);

            for (int i = 1; i < numLabels; i++)
            {
                int left = stats.At<int>(i, (int)ConnectedComponentsTypes.Left);
                int top = stats.At<int>(i, (int)ConnectedComponentsTypes.Top);
                int width = stats.At<int>(i, (int)ConnectedComponentsTypes.Width);
                int height = stats.At<int>(i, (int)ConnectedComponentsTypes.Height);
                int area = stats.At<int>(i, (int)ConnectedComponentsTypes.Area);
                int right = left + width;
                int bottom = top + height;

                if (left < roiMargin || top < roiMargin ||
                    right > _currentImage.Width - roiMargin * 2 ||
                    bottom > _currentImage.Height - roiMargin * 2)
                    continue;

                if (area < minArea)
                    continue;

                float cx = (float)centroids.At<double>(i, 0);
                float cy = (float)centroids.At<double>(i, 1);

                if (bdLeft > left) bdLeft = left;
                if (bdTop > top) bdTop = top;
                if (bdRight < right) bdRight = right;
                if (bdBottom < bottom) bdBottom = bottom;

                centroid.X = (centroid.X * sumArea + cx * area) / (sumArea + area);
                centroid.Y = (centroid.Y * sumArea + cy * area) / (sumArea + area);
                sumArea += area;
            }

            _centerInfo.Boundary = new Rect(bdLeft, bdTop, bdRight - bdLeft, bdBottom - bdTop);
            _centerInfo.Centroid = centroid;
        }

        private void CalculateAvgLampPositions()
        {
            if (_avgWindowLen < 0 || _centerInfo.Count <= 0 || _avgThreshold < 0.0)
                return;

            for (int idx = 0; idx < _centerInfo.Count; idx++)
            {
                ApplyMovingAverage(idx, _centerInfo.Center[idx]);
            }

            Point2f boundaryCenter = new Point2f(
                _centerInfo.Boundary.X + _centerInfo.Boundary.Width / 2f,
                _centerInfo.Boundary.Y + _centerInfo.Boundary.Height / 2f);
            ApplyMovingAverage(LampCenterInfo.MAX_LAMP_NUM, boundaryCenter);

            ApplyMovingAverage(LampCenterInfo.MAX_LAMP_NUM + 1, _centerInfo.Centroid);
        }

        private void ApplyMovingAverage(int idx, Point2f current)
        {
            if (_centerInfo.AvgSampleNum[idx] < _avgWindowLen)
                _centerInfo.AvgSampleNum[idx]++;

            if (_centerInfo.AvgSampleNum[idx] == 1)
            {
                _centerInfo.AvgCenter[idx] = current;
            }
            else
            {
                double dist = Math.Sqrt(
                    Math.Pow(_centerInfo.AvgCenter[idx].X - current.X, 2) +
                    Math.Pow(_centerInfo.AvgCenter[idx].Y - current.Y, 2));

                if (dist <= _avgThreshold)
                {
                    int n = _centerInfo.AvgSampleNum[idx];
                    _centerInfo.AvgCenter[idx].X =
                        (_centerInfo.AvgCenter[idx].X * (n - 1) + current.X) / n;
                    _centerInfo.AvgCenter[idx].Y =
                        (_centerInfo.AvgCenter[idx].Y * (n - 1) + current.Y) / n;
                }
                else
                {
                    _centerInfo.AvgCenter[idx] = current;
                    _centerInfo.AvgSampleNum[idx] = 1;
                }
            }
        }

        #region Lamp Center Getters

        public Point2f GetLampCenterLeft(bool useAverage = false)
        {
            if (_centerInfo.Count <= 0)
                return new Point2f(-1, -1);

            int idx = 0;
            for (int i = 1; i < _centerInfo.Count; i++)
            {
                if (_centerInfo.Center[i].X < _centerInfo.Center[idx].X)
                    idx = i;
            }

            return useAverage ? _centerInfo.AvgCenter[idx] : _centerInfo.Center[idx];
        }

        public Point2f GetLampCenterRight(bool useAverage = false)
        {
            if (_centerInfo.Count <= 0)
                return new Point2f(-1, -1);

            int idx = 0;
            for (int i = 1; i < _centerInfo.Count; i++)
            {
                if (_centerInfo.Center[i].X > _centerInfo.Center[idx].X)
                    idx = i;
            }

            return useAverage ? _centerInfo.AvgCenter[idx] : _centerInfo.Center[idx];
        }

        public Point2f GetLampCenterTop(bool useAverage = false)
        {
            if (_centerInfo.Count <= 0)
                return new Point2f(-1, -1);

            int idx = 0;
            for (int i = 1; i < _centerInfo.Count; i++)
            {
                if (_centerInfo.Center[i].Y < _centerInfo.Center[idx].Y)
                    idx = i;
            }

            return useAverage ? _centerInfo.AvgCenter[idx] : _centerInfo.Center[idx];
        }

        public Point2f GetLampCenterBottom(bool useAverage = false)
        {
            if (_centerInfo.Count <= 0)
                return new Point2f(-1, -1);

            int idx = 0;
            for (int i = 1; i < _centerInfo.Count; i++)
            {
                if (_centerInfo.Center[i].Y > _centerInfo.Center[idx].Y)
                    idx = i;
            }

            return useAverage ? _centerInfo.AvgCenter[idx] : _centerInfo.Center[idx];
        }

        public Point2f GetBoundaryCenter(bool useAverage = false)
        {
            if (useAverage && _centerInfo.Count > 0)
                return _centerInfo.AvgCenter[LampCenterInfo.MAX_LAMP_NUM];

            if (_centerInfo.Boundary.Width > 0 && _centerInfo.Boundary.Height > 0)
            {
                return new Point2f(
                    _centerInfo.Boundary.X + _centerInfo.Boundary.Width / 2f,
                    _centerInfo.Boundary.Y + _centerInfo.Boundary.Height / 2f);
            }

            // 경계가 없으면 가장 큰 램프 중심 반환
            return GetLampCenterBySizeOrder(0, useAverage);
        }

        public Point2f GetLampCentroid(bool useAverage = false)
        {
            if (useAverage && _centerInfo.Count > 0)
                return _centerInfo.AvgCenter[LampCenterInfo.MAX_LAMP_NUM + 1];

            return _centerInfo.Centroid;
        }

        public Point2f GetLampCenterBySizeOrder(int order, bool useAverage = false)
        {
            if (_centerInfo.Count <= 0 || order >= _centerInfo.Count)
                return new Point2f(-1, -1);

            // order에 해당하는 인덱스 찾기
            for (int i = 0; i < _centerInfo.Count; i++)
            {
                if (_centerInfo.SizeOrder[i] == order)
                {
                    return useAverage ? _centerInfo.AvgCenter[i] : _centerInfo.Center[i];
                }
            }

            return new Point2f(-1, -1);
        }

        public int GetLampCount()
        {
            return _centerInfo.Count;
        }

        public Rect GetBoundary()
        {
            return _centerInfo.Boundary;
        }

        #endregion

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            if (_currentImage != null)
            {
                _currentImage.Dispose();
                _currentImage = null;
            }
            if (_binaryImage != null)
            {
                _binaryImage.Dispose();
                _binaryImage = null;
            }

            GC.SuppressFinalize(this);
        }

        ~HeadlampAligner()
        {
            Dispose();
        }
    }
}
