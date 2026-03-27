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
		private short[] buffer;
		private short[] lastBuffer;
		const int MAX_QUEUE = 10;

		public event Action<List<(int index, short value)>> ValuesChanged;

		private ConcurrentQueue<(int index, short value)> writeQueue	= new ConcurrentQueue<(int, short)>();


		private String _ip = "";
		private ushort _count = 0;
		private CancellationTokenSource _cts;

		private readonly object _plcLock = new object();
		private DateTime _lastReconnect = DateTime.MinValue;

		public bool IsConnected { get; private set; }

		public bool Start(String IP, ushort nCount)
		{
			Stop();
			if (String.IsNullOrWhiteSpace(IP))
			{
				return false; 
			}



			if(nCount <= 0)
			{
				return false; 
			}

			

			_ip = IP;
			_count = nCount;


			buffer = new short[_count];
			lastBuffer = new short[_count];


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
					if (plc == null)	continue;

					if (IsConnected)
					{
						OperateResult<short[]> read;
						lock (_plcLock)
						{
							read = plc.ReadInt16("MW100", _count);
						}
						

						if (read.IsSuccess)
						{
							

							int len = Math.Min(read.Content.Length, buffer.Length);
							Array.Copy(read.Content, buffer, len);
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

				await Task.Delay(200, token);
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
			if (index < 0 || index >= buffer.Length)
				return 0;

			return buffer[index];
		}

		private void WriteDirect(int index, short value)
		{
			plc.Write($"MW{100 + index}", value);


		}
		public void Write(int index, short value)
		{
            if (index < 0 || index >= buffer.Length)
                return ;
            if (writeQueue.Count > MAX_QUEUE)
				return;
			writeQueue.Enqueue((index, value));
		}

		private void ProcessWriteQueue()
		{
			OperateResult w;
			while (writeQueue.TryDequeue(out var item))
			{
				
				lock (_plcLock)
				{
					w = plc.Write($"MW{100 + item.index}", item.value);
				}



				if (!w.IsSuccess)
				{
					writeQueue.Enqueue(item); // 다시 넣기
					IsConnected = false;
					break;
				}
			}
		}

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

			for (int i = 0; i < buffer.Length; i++)
			{
				if (buffer[i] != lastBuffer[i])
					changes.Add((i, buffer[i]));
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

			Array.Copy(buffer, lastBuffer, buffer.Length);
		}

        //buffer는 short의 배열
        public void SetRawData(int index, short data)
        {
            if (buffer == null)
			{
                GWA.STM("Buffer Is Null [SetRawData] : " + index.ToString());
                return; 
			}
                

            if (index < 0 || index >= buffer.Length)
			{
                GWA.STM("Buffer out of range [SetRawData] : " + index.ToString());
                return; 
			}

            buffer[index] = data;
        }

        public short GetRawData(int index)
        {
            if (buffer == null)
            {
                GWA.STM("Buffer Is Null [GetRawData] : " + index.ToString());
                return - 1;
            }


            if (index < 0 || index >= buffer.Length)
            {
                GWA.STM("Buffer out of range [GetRawData] : " + index.ToString());
                return -1;
            }

            return buffer[index];
        }

        public void SetBit(int index, int bitPos, bool on)
        {
            if (buffer == null)
            {
                GWA.STM("Buffer Is Null [SetBit] : " + index.ToString());
                return;
            }


            if (index < 0 || index >= buffer.Length)
            {
                GWA.STM("Buffer out of range [SetBit] : " + index.ToString());
                return;
            }

            if (bitPos < 0 || bitPos > 15)
			{
                GWA.STM("Buffer out of Position [SetBit] : " + bitPos.ToString());
                return;
			}


            if (on)
                buffer[index] |= (short)(1 << bitPos);
            else
                buffer[index] &= (short)~(1 << bitPos);
        }

		public bool GetBit(int index, int bitPos)
		{
			if (buffer == null)
			{
				GWA.STM("Buffer Is Null [GetBit] : " + index.ToString());
				return false;
			}


			if (index < 0 || index >= buffer.Length)
			{
                GWA.STM("Buffer out of range [GetBit] : " + index.ToString());
                return false;
			}

			if (bitPos < 0 || bitPos > 15)
			{
                GWA.STM("Buffer out of Position [GetBit] : " + bitPos.ToString());
                return false;
			}

			return (buffer[index] & (1 << bitPos)) != 0;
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
