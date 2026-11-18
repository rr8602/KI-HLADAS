using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using KI_HLADAS.Messaging;
using KI_HLADAS.Models;

namespace KI_HLADAS
{
    public class ClientSocket
    {
        private TcpClient client;
        private NetworkStream stream;

        private readonly object _lock = new object();

        private PacketParser parser = new PacketParser();

        private string _serverIP;
        private int _port = 50001;

        public ClientSocket() { }

        public bool IsConnected()
        {
            return client != null && client.Connected;
        }

        public void ConnectServer(string ip, int port)
        {
            _serverIP = ip;
            _port = port;

            try
            {
                client = new TcpClient();
                client.Connect(_serverIP, _port);
                stream = client.GetStream();

                GWA.STM("SERVER CONNECT SUCCESS");

                StartReceive();
            }
            catch (Exception ex)
            {
                GWA.STM("SERVER CONNECT FAIL : " + ex.Message);
                System.Diagnostics.Debug.WriteLine("[CLIENT] ConnectServer FAIL: " + ex.Message);
            }
        }

        private void StartReceive()
        {
            Task.Run(async () =>
            {
                byte[] buffer = new byte[1024];

                while (true)
                {
                    try
                    {
                        int size = await stream.ReadAsync(buffer, 0, buffer.Length);

                        if (size <= 0)
                            break;

                        OnReceive(buffer, size);
                    }
                    catch
                    {
                        Console.WriteLine("Receive Error");
                        break;
                    }
                }
            });
        }

        private void OnReceive(byte[] data, int size)
        {
            lock (_lock)
            {
                parser.Write(data, size);

                while (parser.TryReadPacket(out string packet))
                {
                    HandlePacket(packet);
                }
            }
        }

        private void HandlePacket(string packet)
        {
            string[] tokens = packet.Split('/');

            if (tokens.Length == 0)
                return;

            string cmd = tokens[0];

            if (cmd == "WHO")
            {
                string source = tokens.Length > 1 ? tokens[1] : "";

                if (source == "SVR")
                {
                    string response = "<CON/HLT>";
                    SendCommand(response);
                }
            }
            else if (cmd == "REG")
            {
                RegProcess(tokens); //접수번호
            }
            else if (cmd == "PING")
            {
                Console.WriteLine("PING 수신");
            }
        }

        public void SendCommand(string strSendPacket)
        {
            if (!IsConnected())
            {
                ConnectServer(_serverIP, _port);
                Thread.Sleep(1000);
            }

            if (!IsConnected() || stream == null)
            {
                GWA.STM("SEND FAIL : 서버 미연결");
                return;
            }

            GWA.STM("SEND TO SERVER : " + strSendPacket);

            byte[] data = Encoding.UTF8.GetBytes(strSendPacket);

            stream.Write(data, 0, data.Length);

            GWA.STM($"SENDING SIZE : {data.Length}");
        }

        private void RegProcess(String[] tokens)
        {
            if (tokens.Length != 2 + 1) return;

            string vin = tokens[2];
            string model = tokens[3];

            var regData = new RegData { VIN = vin, MODEL = model };
            Broker.testBroker.Publish(Topics.Test.Reg, regData);

            SendCommand("<REGISTRY_OK>\n");
        }

        public void SendResult(HltResult r, string beamType)
        {
            bool h = beamType == "HIGH";
            string packet = string.Format(
                "<RST/HLT/{0}/{1}/{2}/{3}/{4}/{5}/{6}/{7}/{8}/{9}/{10}/{11}/{12}/{13}/{14}/{15}/{16}/{17}/{18}/{19}/{20}/{21}/{22}>",
                r.TestNo, r.Vin, r.Model, beamType,
                h ? r.HighLCd : r.LowLCd,
                h ? r.HighLUd : r.LowLUd,
                h ? r.HighLLr : r.LowLLr,
                h ? r.HighRCd : r.LowRCd,
                h ? r.HighRUd : r.LowRUd,
                h ? r.HighRLr : r.LowRLr,
                h ? r.HighLCdPan : r.LowLCdPan,
                h ? r.HighLUdPan : r.LowLUdPan,
                h ? r.HighLLrPan : r.LowLLrPan,
                h ? r.HighRCdPan : r.LowRCdPan,
                h ? r.HighRUdPan : r.LowRUdPan,
                h ? r.HighRLrPan : r.LowRLrPan,
                h ? r.HighTotalPan : r.LowTotalPan,
                h ? r.HighLCdBefore : r.LowLCdBefore,
                h ? r.HighLUdBefore : r.LowLUdBefore,
                h ? r.HighLLrBefore : r.LowLLrBefore,
                h ? r.HighRCdBefore : r.LowRCdBefore,
                h ? r.HighRUdBefore : r.LowRUdBefore,
                h ? r.HighRLrBefore : r.LowRLrBefore,
                r.StartDateTime);

            SendCommand(packet);
        }
    }
}
