using HslCommunication;
using HslCommunication.Profinet.LSIS;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace KI_HLADAS
{
    public partial class _XGTController
    {
        private LSFastEnet plc;
        private short[] _buffer = new short[600];
        private short[] lastBuffer = new short[600];
        private short[] _writeBuffer = new short[600];
        const int MAX_QUEUE = 100;

        private short[] readBuffer = new short[600];

        const int WRITE_MAX_INDEX = 600;
        private int[] servoBuffer = new int[12]; // MD260 ~ MD271
        private volatile bool servoDirty = false;


        public event Action<List<(int index, short value)>> ValuesChanged;

        private ConcurrentQueue<(int index, short value)> writeQueue = new ConcurrentQueue<(int, short)>();


        private String _ip = "";
        private int _port = 2004;

        private CancellationTokenSource _cts;

        private readonly object _plcLock = new object();
        private readonly object _bufferLock = new object();
        private DateTime _lastReconnect = DateTime.MinValue;

        public bool IsConnected { get; private set; }


        public short[] GetBuffer() { return _buffer; }
        public short[] GetWriteBuffer() { return _writeBuffer; }

        public bool Start(String IP, int port = 2004)
        {
            Stop();
            if (String.IsNullOrWhiteSpace(IP))
            {
                return false;
            }

            _ip = IP;
            _port = port > 0 ? port : 2004;

            _cts = new CancellationTokenSource();
            Task.Run(() => ReadLoop(_cts.Token));

            return true;  // 연결은 ReadLoop의 EnsureConnected에서 비동기 처리
        }

        private async Task ReadLoop(CancellationToken token)
        {

            while (!token.IsCancellationRequested)
            {
                try
                {
                    await EnsureConnected(token);
                    if (plc == null || _cts.Token.IsCancellationRequested) continue;

                    if (IsConnected)
                    {


                        lock (_plcLock)
                        {
                            if (servoDirty)
                            {
                                var w = plc.Write("MB520", servoBuffer);
                                if (w.IsSuccess)
                                {
                                    servoDirty = false;
                                }
                                else
                                {
                                    IsConnected = false;
                                }
                            }
                        }


                        if (plc == null) continue;

                        OperateResult<short[]> read1;
                        lock (_plcLock)
                        {
                            if (plc == null) continue;
                            read1 = plc.ReadInt16("MB0", 14);		//MW0 ~ MW13
                            if (!read1.IsSuccess)
                            {
                                GWA.STM("READ 1 FAIL : " + read1.Message);
                            }
                        }

                        OperateResult<short[]> read2;
                        lock (_plcLock)
                        {
                            read2 = plc.ReadInt16("MB40", 60);	//MW20 ~ MW79
                        }

                        if (plc == null) continue;
                        OperateResult<short[]> read3;
                        lock (_plcLock)
                        {
                            if (plc == null) continue;
                            read3 = plc.ReadInt16("MB200", 16);	//MW100 ~ MW115
                            if (!read3.IsSuccess) GWA.STM("READ 3 FAIL : " + read3.Message);
                        }
                        if (plc == null) continue;
                        OperateResult<short[]> read4;
                        lock (_plcLock)
                        {
                            if (plc == null) continue;
                            read4 = plc.ReadInt16("MB1000", 16); //MW500 ~ MW515
                        }
                        if (plc == null) continue;
                        OperateResult<short[]> read5;
                        lock (_plcLock)
                        {
                            if (plc == null) continue;
                            read5 = plc.ReadInt16("MB1040", 23); //MW520 ~ MW542
                        }
                        ProcessWriteQueue();

                        if (read1.IsSuccess && read2.IsSuccess && read3.IsSuccess && read4.IsSuccess && read5.IsSuccess)
                        {
                            Array.Clear(readBuffer, 0, readBuffer.Length);

                            Array.Copy(read1.Content, 0, readBuffer, 0, read1.Content.Length);
                            Array.Copy(read2.Content, 0, readBuffer, 20, read2.Content.Length);
                            Array.Copy(read3.Content, 0, readBuffer, 100, read3.Content.Length);
                            Array.Copy(read4.Content, 0, readBuffer, 500, read4.Content.Length);
                            Array.Copy(read5.Content, 0, readBuffer, 520, read5.Content.Length);
                            Array.Copy(readBuffer, _buffer, readBuffer.Length);

                            DetectChanges();
                        }
                        else
                        {
                            IsConnected = false;
                        }
                    }
                }
                catch (TaskCanceledException)
                {
                    break;
                }
                catch
                {
                    IsConnected = false;
                }

                await Task.Delay(500, token);
            }

        }
        public void Stop()
        {
            try
            {
                _cts?.Cancel();
            }
            catch { }

            lock (_plcLock)
            {
                plc?.ConnectClose();
                plc = null;
            }

            IsConnected = false;
        }
        public short Read(int index)
        {
            if (index < 0 || index >= _buffer.Length)
                return 0;

            return _buffer[index];
        }

        public void WriteDirectMD(int index, int value)
        {
            lock (_plcLock)
            {

                byte[] bytes = BitConverter.GetBytes(value);
                OperateResult result = plc.Write($"MD{index}", bytes);
                if (result.IsSuccess) { GWA.STM("WRITE SUCCESS " + index.ToString() + " VAL : " + value.ToString()); }
                else { GWA.STM("WRITE FAIL " + result.Message); }
            }

        }

        public void WriteDirect(int index, short value)
        {
            lock (_plcLock)
            {
                if (plc == null) return;
                byte[] bytes = BitConverter.GetBytes(value);
                OperateResult result = plc.Write($"MB{index * 2}", bytes);
                if (result.IsSuccess) { GWA.STM("WRITE SUCCESS " + index.ToString() + " VAL : " + value.ToString()); }
                else { GWA.STM("WRITE FAIL " + result.Message); }
            }
        }
        public void WriteDirectMW(int index, short value)
        {
            lock (_plcLock)
            {
                if (plc == null) return;
                byte[] bytes = BitConverter.GetBytes(value);
                OperateResult result = plc.Write("MW500", value);
                if (result.IsSuccess) { GWA.STM("WRITE SUCCESS " + index.ToString() + " VAL : " + value.ToString()); }
                else { GWA.STM("WRITE FAIL " + result.Message); }
            }
        }
        public void Write(int index, short value)
        {
            if (index < 0 || index >= WRITE_MAX_INDEX)
                return;

            if (writeQueue.Count > MAX_QUEUE)
                return;

            writeQueue.Enqueue((index, value));
        }

        public short ReadDirectMW(int mwIndex)
        {
            if (plc == null) return 0;
            lock (_plcLock)
            {
                var r = plc.ReadInt16($"MW{mwIndex}", 1);
                return r.IsSuccess ? r.Content[0] : (short)0;
            }
        }

        public short ReadDirectMB(int byteIndex)
        {
            if (plc == null) return 0;
            lock (_plcLock)
            {
                var r = plc.ReadInt16($"MB{byteIndex}", 1);
                return r.IsSuccess ? r.Content[0] : (short)0;
            }
        }

        /// <summary>
        /// _writeBuffer를 PLC에 전송한 후, 지정 비트의 false→true edge를 생성합니다.
        /// PLC가 rising edge로 이동을 시작하는 신호에 사용합니다.
        /// </summary>
        public void FlushAndTrigger(int index, int bitPos)
        {
            ProcessWriteQueue();

            short valOff = SetBit(index, bitPos, false);
            WriteDirect(index, valOff);
            Thread.Sleep(150);
            short valOn = SetBit(index, bitPos, true);
            WriteDirect(index, valOn);
        }

        private void ProcessWriteQueue()
        {
            while (writeQueue.TryDequeue(out var item))
            {
                if (item.index < 0 || item.index >= WRITE_MAX_INDEX)
                    continue;

                lock (_plcLock)
                {
                    if (plc == null) return;
                    byte[] bytes = BitConverter.GetBytes(item.value);
                    var w = plc.Write($"MB{item.index * 2}", bytes);
                    if (!w.IsSuccess)
                    {
                        writeQueue.Enqueue(item);
                        IsConnected = false;
                        return;
                    }
                }
            }
        }

        public void SetServo(int servoIndex, int speed, int position)
        {
            if (servoIndex < 0 || servoIndex > 5)
                return;

            int idx = servoIndex * 2;

            servoBuffer[idx] = speed;
            servoBuffer[idx + 1] = position;
            servoDirty = true;
        }
        public void WriteServoAll()
        {
            servoDirty = true;
            //lock (_plcLock)
            //{
            //	 plc.Write("MD260", servoBuffer);
            //}
        }

        //SetServo(0, 1000, 50000);
        //SetServo(1, 800, 20000);
        //SetServo(2, 1200, 70000);

        //WriteServoAll(); // 한방에 전송


        private async Task EnsureConnected(CancellationToken token)
        {
            if (IsConnected) return;
            if (token.IsCancellationRequested) return;
            if ((DateTime.Now - _lastReconnect).TotalSeconds < 3) return;

            _lastReconnect = DateTime.Now;
            try
            {
                // ConnectServer는 lock 밖에서 실행 → Stop()이 즉시 lock 획득 가능
                LSFastEnet newPlc;
                lock (_plcLock)
                {
                    plc?.ConnectClose();
                    plc = null;
                    newPlc = new LSFastEnet(_ip, _port);
                    newPlc.ConnectTimeOut = 1500;
                }

                if (token.IsCancellationRequested) return;

                var r = await Task.Run(() => newPlc.ConnectServer(), token).ConfigureAwait(false);

                if (token.IsCancellationRequested) return;

                lock (_plcLock)
                {
                    plc = newPlc;
                    IsConnected = r.IsSuccess;
                }

                if (!IsConnected)
                    await Task.Delay(3000, token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) { }
            catch
            {
                IsConnected = false;
                try { await Task.Delay(3000, token).ConfigureAwait(false); }
                catch (OperationCanceledException) { }
            }
        }
        private void DetectChanges()
        {
            var changes = new List<(int, short)>();

            for (int i = 0; i < _buffer.Length; i++)
            {
                if (_buffer[i] != lastBuffer[i])
                    changes.Add((i, _buffer[i]));
            }

            if (changes.Count > 0)
            {
                try
                {
                    ValuesChanged?.Invoke(changes);
                }
                catch
                {
                    // 이벤트 예외는 무시 (로그만 권장)
                }
            }

            Array.Copy(_buffer, lastBuffer, _buffer.Length);
        }

        //buffer는 short의 배열
        public void SetRawData(int index, short data)
        {
            if (_buffer == null)
            {
                GWA.STM("Buffer Is Null [SetRawData] : " + index.ToString());
                return;
            }


            if (index < 0 || index >= _buffer.Length)
            {
                GWA.STM("Buffer out of range [SetRawData] : " + index.ToString());
                return;
            }

            _buffer[index] = data;
        }

        public short GetRawData(int index)
        {
            if (_buffer == null)
            {
                GWA.STM("Buffer Is Null [GetRawData] : " + index.ToString());
                return 0;
            }


            if (index < 0 || index >= _buffer.Length)
            {
                GWA.STM("Buffer out of range [GetRawData] : " + index.ToString());
                return 0;
            }

            return _buffer[index];
        }

        public short SetBit(int index, int bitPos, bool on)
        { 
            if (index < 0 || index >= _writeBuffer.Length || bitPos < 0 || bitPos > 15)
                return 0;

            lock (_bufferLock)
            {
                if (on)
                    _writeBuffer[index] |= (short)(1 << bitPos);
                else
                    _writeBuffer[index] &= (short)~(1 << bitPos);
                return _writeBuffer[index];
            }
        }

        public void ClearWriteBit(int index, int bitPos)
        {
            if (index < 0 || index >= _writeBuffer.Length || bitPos < 0 || bitPos > 15)
                return;
            lock (_bufferLock)
            {
                _writeBuffer[index] &= (short)~(1 << bitPos);
            }
        }

        public bool GetBit(int index, int bitPos)
        {
            if (_buffer == null)
            {
                GWA.STM("Buffer Is Null [GetBit] : " + index.ToString());
                return false;
            }


            if (index < 0 || index >= _buffer.Length)
            {
                GWA.STM("Buffer out of range [GetBit] : " + index.ToString());
                return false;
            }

            if (bitPos < 0 || bitPos > 15)
            {
                GWA.STM("Buffer out of Position [GetBit] : " + bitPos.ToString());
                return false;
            }

            return (_buffer[index] & (1 << bitPos)) != 0;
        }

        public bool GetWriteBit(int index, int bitPos)
        {
            if (index < 0 || index >= _writeBuffer.Length || bitPos < 0 || bitPos > 15)
                return false;
            lock (_bufferLock)
            {
                return (_writeBuffer[index] & (1 << bitPos)) != 0;
            }
        }
        //public bool GetBit(int index, int bitPos, out bool value)
        //{
        //    value = false;

        //    if (buffer == null ||
        //        (uint)index >= buffer.Length ||
        //        (uint)bitPos > 15)
        //        return false;

        //    value = (buffer[index] & (1 << bitPos)) != 0;
        //    return true;
        //}

    }
}