using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ChatClient.Service
{
 public class ClientManager
 {
 private readonly string _serverIp;
 private readonly int _port;

 public ClientManager(string serverIp, int port)
 {
 _serverIp = serverIp;
 _port = port;
 }

 public void Run()
 {
 try
 {
 using var client = new TcpClient();
 client.Connect(_serverIp, _port);

 using var stream = client.GetStream();
 using var reader = new StreamReader(stream, Encoding.UTF8);
 using var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

 // Read "Please enter Name:" from server and forward to console
 var requestName = reader.ReadLine();
 Console.WriteLine(requestName);

 var name = Console.ReadLine();
 writer.WriteLine(name);

 var response = reader.ReadLine();
 Console.WriteLine(response);

 if (response == null || !response.Contains("successfully"))
 {
 Console.WriteLine("Failed to connect. Press any key to exit.");
 Console.ReadKey();
 return;
 }

 Console.WriteLine("You can now type messages.");
 Console.WriteLine("Use 'To: Name - message' for private messages.");
 Console.WriteLine("Type /exit to leave.");
 Console.WriteLine("Or /whoson to to show all users.");

 // Start listener for server messages
 var listenTask = Task.Run(() => ListenLoop(reader));

 // Send user input
 SendLoop(writer);

 // allow listener to finish
 listenTask.Wait(500);
 }
 catch (Exception ex)
 {
 Console.WriteLine($"Error: {ex.Message}");
 }

 Console.WriteLine("Disconnected. Press any key to exit.");
 Console.ReadKey();
 }

 private void ListenLoop(StreamReader reader)
 {
 try
 {
 string? lineFromServer;
 while ((lineFromServer = reader.ReadLine()) != null)
 {
 Console.WriteLine(lineFromServer);
 }
 }
 catch
 {
 // connection closed
 }
 }

 private void SendLoop(StreamWriter writer)
 {
 string? input;
 while (!string.IsNullOrEmpty(input = Console.ReadLine()))
 {
 writer.WriteLine(input);

 if (input.Equals("/exit", StringComparison.OrdinalIgnoreCase))
 break;
 }
 }
 }
}
