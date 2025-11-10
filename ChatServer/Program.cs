using ChatServer.Service;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Sockets;

namespace ChatServer
{
    internal class Program
    {
        static PrintHeader _print = new();

        static void Main(string[] args)
        {

            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();

            var host = config.GetValue<string>("Server:Host") ?? "0.0.0.0";
            var port = config.GetValue<int?>("Server:Port") ??5000;

            _print.HeaderPrinter();

            IPAddress ip;
            if (host == "0.0.0.0")
                ip = IPAddress.Any;
            else
                ip = IPAddress.Parse(host);

            var listener = new TcpListener(ip, port);
            listener.Start();
            Console.WriteLine($"Listening on {host}:{port}...");

            while (true)
            {
                var client = listener.AcceptTcpClient();
                Task.Run(() => ChatManager.HandleClient(client));
            }
        }
    }
}
