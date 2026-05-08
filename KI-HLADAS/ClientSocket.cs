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
            //접수 처리 토큰은 3개임.
            if (tokens.Length != 2 + 1) return;

            String VIN = tokens[1];
            String Model = tokens[2];

            ////DB에 저장한다.
            String TableName = "APP_RESULT";
            DB_DATA dbData = null;
            DBController _db = new DBController();
            _db.GetColumnNameData(TableName, out dbData);
            String TestNo = _db.GetTestNo();

            dbData.Set("TEST_NO", TestNo);
            dbData.Set("VIN", tokens[1]);
            dbData.Set("BARCODE", "");
            dbData.Set("MODEL", tokens[2]);
            dbData.Set("START_DATE_TIME", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            dbData.Set("CREATE_DATE", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            dbData.Set("IS_USE", "Y");

            REG_DATA regData = new REG_DATA();
            regData.VIN = VIN;
            regData.MODEL = Model;
            Broker.testBroker.Publish(Topics.Test.Reg, regData);


            int nRc = _db.InsertRegInfo(dbData);
            //int nRc = 0;


            if (nRc == 0)
            {

                SendCommand("<REGISTRY_OK>\n");

            }
            else
            {
                SendCommand("<REGISTRY_NOK_SAVE_FAIL>\n");
            }
        }
        public void SendResult(DB_RESULT result)
        {
            string beamType = result.BEAM_TYPE == "HIGH" ? "HIGH" : "LOW";
            string type = result.BEAM_TYPE == "HIGH" ? "상향" : "하향";

            string lResult = (result.L_CD_PAN == "OK" && result.L_UD_PAN == "OK" && result.L_LR_PAN == "OK") ? "OK" : "NG";
            string rResult = (result.R_CD_PAN == "OK" && result.R_UD_PAN == "OK" && result.R_LR_PAN == "OK") ? "OK" : "NG";

            string packet = string.Format("<RST/HLT/{0}/{1}/{2}/{3}/{4}/{5}/{6}/{7}/{8}/{9}/{10}/{11}/{12}/{13}/{14}/{15}/{16}/{17}/{18}/{19}/{20}/{21}/{22}/{23}>",
                beamType,           // LOW or HIGH
                result.TEST_NO,
                result.VIN,
                result.MODEL,       // MODEL
                "4",                // KIND (등화 종류 고정)
                type,               // 하향 or 상향
                result.L_CD,
                result.L_CD_PAN,
                result.L_UD,
                result.L_UD_PAN,
                result.L_LR,
                result.L_LR_PAN,
                result.R_CD,
                result.R_CD_PAN,
                result.R_UD,
                result.R_UD_PAN,
                result.R_LR,
                result.R_LR_PAN,
                lResult,
                rResult,
                result.TOTALPAN,
                result.HEIGHT_L,
                result.HEIGHT_R,
                result.TEST_DATE
            );

            SendCommand(packet);
        }
    }
}
