using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace KI_HLADAS
{
    public class SocketServer
    {
        private TcpListener listener;
        private List<SocketClient> clients = new List<SocketClient>();
        private const int MAX_CLIENT = 5;

        public async Task Start(int port)
        {
            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();

            Console.WriteLine($"Server Start : {port}");

            while (true)
            {
                TcpClient tcpClient = await listener.AcceptTcpClientAsync();

                bool reject = false;

                lock (clients)
                {
                    if (clients.Count >= MAX_CLIENT)
                        reject = true;
                }

                if (reject)
                {
                    Console.WriteLine("접속 인원 초과");
                    tcpClient.Close();
                    continue;
                }

                SocketClient client = new SocketClient(tcpClient, this);

                lock (clients)
                {
                    clients.Add(client);
                    Console.WriteLine($"Client Connected : {clients.Count}");
                }

                _ = client.Process();
            }
        }

        public void RemoveClient(SocketClient client)
        {
            lock (clients)
            {
                if (clients.Remove(client))
                {
                    Console.WriteLine($"Client Disconnected : {clients.Count}");
                }
            }
        }

        public void Broadcast(string message)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);

            List<SocketClient> snapshot;

            lock (clients)
            {
                snapshot = new List<SocketClient>(clients);
            }

            foreach (var client in snapshot)
            {
                client.Send(data);
            }
        }
    }
}
