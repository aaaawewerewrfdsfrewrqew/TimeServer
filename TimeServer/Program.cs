using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Server
{
    static void Main()
    {
        int port = 5000;
        TcpListener server = new TcpListener(IPAddress.Any, port);

        server.Start();
        Console.WriteLine("Сервер запущено...");

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();
            NetworkStream stream = client.GetStream();

            byte[] buffer = new byte[1024];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);

            string request = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim().ToLower();
            Console.WriteLine("Запит: " + request);

            string response;

            if (request == "time")
                response = DateTime.Now.ToString("HH:mm:ss");
            else if (request == "date")
                response = DateTime.Now.ToString("yyyy-MM-dd");
            else
                response = "Невідомий запит";

            byte[] data = Encoding.UTF8.GetBytes(response);
            stream.Write(data, 0, data.Length);

            client.Close();
        }
    }
}