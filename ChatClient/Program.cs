using ChatClient.Service;
using Microsoft.Extensions.Configuration;

namespace ChatClient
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

            var serverIp = config.GetValue<string>("Client:ServerIp") ?? "127.0.0.1";
            var port = config.GetValue<int?>("Client:Port") ??5000;

            _print.HeaderPrinter();

            var manager = new ClientManager(serverIp, port);
            manager.Run();
        }
    }
}
