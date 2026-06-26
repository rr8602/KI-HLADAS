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
        const int MAX_QUEUE = 20;

        private short[] readBuffer = new short[600];

        const int WRITE_BASE = 500;
        const int WRITE_MAX_INDEX = 600;
        private int[] servoBuffer = new int[12]; // MD260 ~ MD271
        private volatile bool servoDirty = false;


        public event Action<List<(int index, short value)>> ValuesChanged;

        private ConcurrentQueue<(int index, short value)> writeQueue = new ConcurrentQueue<(int, short)>();


        private String _ip = "";

        private CancellationTokenSource _cts;

        private readonly object _plcLock = new object();
        private DateTime _lastReconnect = DateTime.MinValue;

        public bool IsConnected { get; private set; }


        public short[] GetBuffer() { return _buffer; }

        public bool Start(String IP)
        {
            Stop();
            if (String.IsNullOrWhiteSpace(IP))
            {
                return false;
            }


            _ip = IP;





            plc = new LSFastEnet(_ip, 2004);

            var r = plc.ConnectServer();
            IsConnected = r.IsSuccess;

            _cts = new CancellationTokenSource();
            Task.Run(() => ReadLoop(_cts.Token));

            return IsConnected;
        }

        private async Task ReadLoop(CancellationToken token)
        {

            while (!token.IsCancellationRequested)
            {
                try
                {
                    await EnsureConnected();
                    if (plc == null) continue;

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


                        OperateResult<short[]> read1;
                        lock (_plcLock)
                        {
                            //read1 = plc.ReadUInt16("MW2", 1);		//MW2 ~ MW13

                            read1 = plc.ReadInt16("MB0", 14);		//MW2 ~ MW13
                            if (!read1.IsSuccess)
                            {
                                GWA.STM("READ 1 FAIL : " + read1.Message);
                            }
                            for (int i = 0; i < 14; i++)
                            {
                                //GWA.STM($"MB{i} VALUE : " + read1.Content[i].ToString());
                            }
                        }

                        OperateResult<short[]> read2;
                        lock (_plcLock)
                        {
                            read2 = plc.ReadInt16("MB40", 60);	//MW20 ~ MW78
                        }

                        OperateResult<short[]> read3;
                        lock (_plcLock)
                        {
                            read3 = plc.ReadInt16("MB100", 12);	//MW100 ~ MW111
                        }
                        OperateResult<short[]> read4;
                        lock (_plcLock)
                        {
                            read4 = plc.ReadInt16("MB1000", 16); //MW500 ~ MW515
                        }
                        OperateResult<short[]> read5;
                        lock (_plcLock)
                        {
                            read5 = plc.ReadInt16("MB1040", 12); //MW520 ~ MW515
                        }
                        //if (read1.IsSuccess && read2.IsSuccess && read3.IsSuccess && read4.IsSuccess)
                        if (read1.IsSuccess)
                        {
                            Array.Clear(readBuffer, 0, readBuffer.Length);

                            Array.Copy(read1.Content, 0, readBuffer, 0, read1.Content.Length);
                            Array.Copy(read2.Content, 0, readBuffer, 20, read2.Content.Length);
                            Array.Copy(read3.Content, 0, readBuffer, 100, read3.Content.Length);
                            Array.Copy(read4.Content, 0, readBuffer, 500, read4.Content.Length);
                            Array.Copy(read5.Content, 0, readBuffer, 520, read5.Content.Length);
                            Array.Copy(readBuffer, _buffer, readBuffer.Length);

                            ProcessWriteQueue();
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
        public void WriteDirect(int index, short value)
        {
            lock (_plcLock)
            {

                byte[] bytes = BitConverter.GetBytes(value);
                OperateResult result =  plc.Write($"MB{index*2}", bytes);
                if (result.IsSuccess) { GWA.STM("WRITE SUCCESS " + index.ToString() + " VAL : " + value.ToString());   }
                else { GWA.STM("WRITE FAIL " + result.Message); }
            }

        }
        public void WriteDirectMW(int index, short value)
        {
            lock (_plcLock)
            {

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

        private void ProcessWriteQueue()
        {
            OperateResult w;

            while (writeQueue.TryDequeue(out var item))
            {
                if (item.index < 0 || item.index >= WRITE_MAX_INDEX)
                    continue;

                lock (_plcLock)
                {
                    byte[] bytes = BitConverter.GetBytes(item.value);
                    w = plc.Write($"MB{item.index*2}", bytes);
                }

                if (!w.IsSuccess)
                {
                    GWA.STM("WRITE FAIL " + w.Message);
                    writeQueue.Enqueue(item);
                    IsConnected = false;
                    break;
                }
                else
                {
                    GWA.STM("WRITE SUCCESS " + item.index.ToString() + " VAL : " + item.value.ToString());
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


        private async Task EnsureConnected()
        {
            if (IsConnected) return;
            if ((DateTime.Now - _lastReconnect).TotalSeconds < 3)
                return;

            _lastReconnect = DateTime.Now;
            try
            {
                lock (_plcLock)
                {
                    plc?.ConnectClose();
                    plc = new LSFastEnet(_ip, 2004);
                    var r = plc.ConnectServer();
                    IsConnected = r.IsSuccess;
                }



                if (!IsConnected)
                    await Task.Delay(3000);
            }
            catch
            {
                IsConnected = false;
                await Task.Delay(3000);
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
            if (_buffer == null)
            {
                GWA.STM("Buffer Is Null [SetBit] : " + index.ToString());
                return 0;
            }


            if (index < 0 || index >= _buffer.Length)
            {
                GWA.STM("Buffer out of range [SetBit] : " + index.ToString());
                return 0;
            }

            if (bitPos < 0 || bitPos > 15)
            {
                GWA.STM("Buffer out of Position [SetBit] : " + bitPos.ToString());
                return 0; 
            }


            if (on)
                _buffer[index] |= (short)(1 << bitPos);
            else
                _buffer[index] &= (short)~(1 << bitPos);
            return _buffer[index];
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