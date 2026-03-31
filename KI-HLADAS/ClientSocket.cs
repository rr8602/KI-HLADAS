using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace KI_HLADAS
{
    public class ClientSocket
    {
        private TcpClient client;
        private NetworkStream stream;

        private readonly object _lock = new object();

        private PacketParser parser = new PacketParser();

        private string _serverIP;
        private int _port = 9000; // CMD_PORT 대응

        public ClientSocket(string ip, int port)
        {
            _serverIP = ip;
            _port = port;
        }

        public void Create()
        {
            ConnectServer();
        }

        public bool IsConnected()
        {
            return client != null && client.Connected;
        }

        public void ConnectServer()
        {
            try
            {
                client = new TcpClient();
                client.Connect(_serverIP, _port);
                stream = client.GetStream();

                Console.WriteLine("SERVER CONNECT SUCCESS");

                StartReceive();
            }
            catch
            {
                Console.WriteLine("SERVER CONNECT FAIL");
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
            else if (cmd == "PING")
            {
                Console.WriteLine("PING 수신");
            }
        }

        public void SendCommand(string strSendPacket)
        {
            if (!IsConnected())
            {
                ConnectServer();
                Thread.Sleep(1000);
            }

            Console.WriteLine("SEND TO SERVER : " + strSendPacket);

            byte[] data = Encoding.UTF8.GetBytes(strSendPacket);

            stream.Write(data, 0, data.Length);

            Console.WriteLine($"SENDING SIZE : {data.Length}");
        }

        public void SendResult(DB_RESULT result)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<RST/HLT/");

            if(result.BEAM_TYPE == "HIGH") sb.Append(result.BEAM_TYPE + "/");
            if (result.BEAM_TYPE == "LOW") sb.Append(result.BEAM_TYPE + "/");

            sb.Append(result.TEST_NO + "/");
            sb.Append(result.VIN + "/");
            sb.Append(result.MODEL + "/");
            sb.Append(result.TYPE + "/");
            if (result.BEAM_TYPE == "HIGH") sb.Append("상향/");
            if (result.BEAM_TYPE == "LOW") sb.Append("하향/");

            sb.Append(result.L_CD + "/");
            sb.Append(result.L_CD_PAN + "/");
            sb.Append(result.L_UD + "/");
            sb.Append(result.L_UD_PAN + "/");
            sb.Append(result.L_LR + "/");
            sb.Append(result.L_LR_PAN + "/");

            sb.Append(result.R_CD + "/");
            sb.Append(result.R_CD_PAN + "/");
            sb.Append(result.R_UD + "/");
            sb.Append(result.R_UD_PAN + "/");
            sb.Append(result.R_LR + "/");
            sb.Append(result.R_LR_PAN + "/");

            sb.Append(result.TOTALPAN + "/");
            sb.Append(result.HEIGHT_L + "/");
            sb.Append(result.HEIGHT_R + "/");
            sb.Append(result.START_DATE_TIME);
            
            sb.Append(">");

            SendCommand(sb.ToString());
        }
    }
}
