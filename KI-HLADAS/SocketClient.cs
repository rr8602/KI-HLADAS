using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace KI_HLADAS
{

    public class PacketParser
    {
        private StringBuilder buffer = new StringBuilder();

        public void Write(byte[] data, int length)
        {
            buffer.Append(Encoding.UTF8.GetString(data, 0, length));
        }

        public bool TryReadPacket(out string packet)
        {
            packet = null;

            string data = buffer.ToString();

            int start = data.IndexOf('<');

            if (start == -1)
            {
                buffer.Clear();
                return false;
            }

            int end = data.IndexOf('>', start);

            if (end == -1)
                return false;

            packet = data.Substring(start + 1, end - start - 1);

            buffer.Remove(0, end + 1);

            return true;
        }
    }

    public class SocketClient
    {


        private TcpClient client;
        private NetworkStream stream;
        private SocketServer server;
        private PacketParser parser = new PacketParser();
        public SocketClient(TcpClient client, SocketServer server)
        {
            this.client = client;
            this.server = server;
            stream = client.GetStream();
        }

        public async Task Process()
        {
            byte[] buffer = new byte[1024];

            try
            {
                while (true)
                {
                    if (IsDisconnected())
                        break;

                    int length = await stream.ReadAsync(buffer, 0, buffer.Length);

                    if (length == 0)
                        break;

                    parser.Write(buffer, length);

                    while (parser.TryReadPacket(out string packet))
                    {
                        HandlePacket(packet);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                Disconnect();
            }
        }

        private bool IsDisconnected()
        {
            try
            {
                Socket socket = client.Client;

                return socket.Poll(0, SelectMode.SelectRead) && socket.Available == 0;
            }
            catch
            {
                return true;
            }
        }

        private void Disconnect()
        {
            Console.WriteLine("Client Disconnect");

            try
            {
                stream?.Close();
                client?.Close();
            }
            catch { }

            server.RemoveClient(this);
        }
        void HandlePacket(string packet)
        {

            //ㅁㅁㅁㅁ
            Console.WriteLine($"Recv Packet : {packet}");

            string[] tokens = packet.Split('/');

            if (tokens.Length == 0)
                return;


            string cmd = tokens[0];

            switch (cmd)
            {
                case "CHAT":

                    if (tokens.Length > 1)
                    {
                        string msg = tokens[1];
                        server.Broadcast($"<CHAT/{msg}>");
                    }

                    break;

                case "MOVE":

                    if (tokens.Length >= 3)
                    {
                        int x = int.Parse(tokens[1]);
                        int y = int.Parse(tokens[2]);

                        Console.WriteLine($"Move : {x},{y}");
                    }

                    break;

                case "PING":

                    Send(Encoding.UTF8.GetBytes("<PONG>"));

                    break;
            }
        }
        public void Send(byte[] data)
        {
            try
            {
                if (IsDisconnected())
                {
                    Disconnect();
                    return;
                }

                stream.Write(data, 0, data.Length);
            }
            catch
            {
                Disconnect();
            }
        }

    }
}
