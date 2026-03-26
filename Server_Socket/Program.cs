using System.Data;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server_Socket
{
    public class Program
    {
        private const int port = 5001;

        static void Main(string[] args)
        {
            Console.WriteLine($"Starting server on port {port}...");

            // 1. Create
            Socket serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            // 2. Bind   связывает сокет с айпи адресом и портом   Socket = Ip-address + Port
            serverSocket.Bind(new IPEndPoint(IPAddress.Any, port));

            // 3. Listen   - подготовка сокета к приёму входящих подключений от клиентов.
            // Чтобы сокет начал принимать подключения.
            // 1 - максимальное число клиентов в очереди 
            
            serverSocket.Listen(1);
            Console.WriteLine($"Server is listening to {port} ...");

            // 4. Accept  - принять входящее подкючение от клиента
            // клиент подключился - Accept возвращает новый сокет, через который 
            Socket clientSocket = serverSocket.Accept();

            if (clientSocket != null)
            {
                Console.WriteLine($"Client connected! {clientSocket.LocalEndPoint.ToString()}");

                string message = "Hello from server!";

                byte[] buffer = Encoding.UTF8.GetBytes(message);

                // 5. Send | Receive 
                clientSocket.Send(buffer);
                Console.WriteLine("Message has been sent!");

                // 6. Close connection
                clientSocket.Close();
            }

            else
            {
                Console.WriteLine("Failed to accept client connection.");
            }

            serverSocket.Close();

        }
    }
}
