using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ChatServer.Service
{
    public static class ChatManager
    {
        private static readonly ConcurrentDictionary<string, TcpClient> Clients = new();
        private static readonly Dictionary<char, int> LetterCounts = new();
        private static readonly object LetterLock = new();
        private static readonly object ConsoleLock = new();

        public static void HandleClient(TcpClient client)
        {
            using var stream = client.GetStream();
            using var reader = new StreamReader(stream, Encoding.UTF8);
            using var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

            try
            {
                writer.WriteLine("Please enter Name:");
                var name = reader.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    writer.WriteLine("Invalid name. Disconnecting.");
                    client.Close();
                    return;
                }

                name = name.Trim();

                if (!Clients.TryAdd(name, client))
                {
                    writer.WriteLine("Name already in use. Disconnecting.");
                    client.Close();
                    return;
                }

                writer.WriteLine($"Client connected successfully as '{name}'.");

                SystemMessage($"{name} joined the chat.", name);



                ServerConsoleWrite($"[INFO] {name} connected.");
             

                //messages from user when writing
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    line = line.Trim();
                    if (line.Equals("/exit", StringComparison.OrdinalIgnoreCase))
                        break;

                    if (line.Equals("/whoson", StringComparison.OrdinalIgnoreCase)) {
                        WhosOnline(name);
                        continue;
                    
                    }

                    var timestamp = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                    var isPrivate = TryParsePrivateMessage(line, out var targetName, out var privateContent);

                    if (isPrivate && !string.IsNullOrWhiteSpace(targetName))
                    {
                        var formatted = $"{timestamp}, {name} -> {targetName}: {privateContent}";
                        SendPrivate(name, targetName!, formatted);
                        UpdateLetterStats(privateContent);
                    }
                    else
                    {
                        var formatted = $"{timestamp}, {name} - {line}";
                        BroadcastMessage(formatted);
                        UpdateLetterStats(line);
                    }
                }
            }
            catch (IOException)
            {
                // Connection dropped, ignore
            }
            finally
            {
                var kvp = Clients.FirstOrDefault(x => x.Value == client);
                if (!string.IsNullOrEmpty(kvp.Key))
                {
                    Clients.TryRemove(kvp.Key, out _);
                    SystemMessage($"{kvp.Key} left the chat.", kvp.Key);


                    ServerConsoleWrite($"[INFO] {kvp.Key} disconnected.");
            
                }

                client.Close();
            }
        }

        private static void BroadcastMessage(string message)
        {
     
            ServerConsoleWrite(message);

            foreach (var kvp in Clients)
            {
                SendLineSafe(kvp.Value, message);
            }
        }



        private static void SystemMessage(string message, string? excludeName = null)
        {
            var formatted = $"[SYSTEM] {message}";

            ServerConsoleWrite(formatted);

            foreach (var kvp in Clients)
            {
                if (kvp.Key == excludeName)
                    continue;

                SendLineSafe(kvp.Value, formatted);
            }
        }

        private static void ServerConsoleWrite(string formatted)
        {


            lock (ConsoleLock)
            {
                Console.WriteLine(formatted);
            }
        }


        private static void WhosOnline(string name)
        {
            ServerConsoleWrite($"User {name} requested look up!");
            foreach (var client in Clients)
            {
                if (name != client.Key)
                    SendPrivate(name, client.Key);
            }
        }
        private static bool TryParsePrivateMessage(string line, out string? targetName, out string? content)
        {
            // Format: To: ClientName - message content
            targetName = null;
            content = null;

            if (!line.StartsWith("To:", StringComparison.OrdinalIgnoreCase))
                return false;

            var withoutPrefix = line.Substring(3).Trim(); // after "To:"
            var parts = withoutPrefix.Split('-', 2);

            if (parts.Length != 2)
                return false;

            targetName = parts[0].Trim();
            content = parts[1].Trim();

            return !string.IsNullOrWhiteSpace(targetName) && !string.IsNullOrWhiteSpace(content);
        }

        private static void SendLineSafe(TcpClient client, string line)
        {
            try
            {
                if (!client.Connected) return;
                var stream = client.GetStream();
                var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
                writer.WriteLine(line);
            }
            catch
            {
                // ignore send errors
            }
        }

        private static void SendPrivate(string from, string to, string message)
        {
            if (Clients.TryGetValue(to, out var targetClient))
            {
                // To target
                SendLineSafe(targetClient, message);

                // To sender (confirmation)
                if (Clients.TryGetValue(from, out var fromClient))
                {
                    SendLineSafe(fromClient, message);
                }


                ServerConsoleWrite($"[PRIVATE] {message}");

            }
            else
            {
                if (Clients.TryGetValue(from, out var fromClient))
                {
                    SendLineSafe(fromClient, $"[SYSTEM] Client '{to}' not found.");
                }
            }
        }

        private static void SendPrivate(string name, string message)
        {
            if (Clients.TryGetValue(name, out var targetClient))
            {
                // To target
                SendLineSafe(targetClient, message);

                // To sender (confirmation)

            }

        }

        private static void UpdateLetterStats(string text)
        {
            lock (LetterLock)
            {
                foreach (var ch in text)
                {
                    if (char.IsLetter(ch))
                    {
                        var key = char.ToLowerInvariant(ch);
                        if (!LetterCounts.ContainsKey(key))
                            LetterCounts[key] = 0;

                        LetterCounts[key]++;
                    }
                }

                // Print aggregated counts (letters that appeared at least once)
                var ordered = LetterCounts
                .Where(kv => kv.Value > 0)
                .OrderBy(kv => kv.Key)
                .ToList();





                lock (ConsoleLock)
                {
                    Console.Write("[LETTER STATS] ");
                    foreach (var kv in ordered)
                    {
                        Console.Write($"{kv.Key}:{kv.Value} ");
                    }
                    Console.WriteLine();
                }
            }
        }
    }
}
