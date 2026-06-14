using System;
using System.Net.Sockets;
using System.Text;

class Client
{
    static void Main()
    {
        Console.WriteLine("Введіть запит (time/date): ");
        string request = Console.ReadLine();

        string serverIp = "127.0.0.1";
        int port = 5000;

        TcpClient client = new TcpClient(serverIp, port);
        NetworkStream stream = client.GetStream();

        byte[] data = Encoding.UTF8.GetBytes(request);
        stream.Write(data, 0, data.Length);

        byte[] buffer = new byte[1024];
        int bytesRead = stream.Read(buffer, 0, buffer.Length);

        string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

        Console.WriteLine("Відповідь сервера: " + response);

        client.Close();
    }
}