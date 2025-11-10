# Bagira TCP Chat Assignment – Sergey Kraivoy

This solution implements the required 2-console-app TCP chat system:

- `ChatServer` – C# console application (server)
- `ChatClient` – C# console application (client)

Features:

- Multi-client public chat over TCP
- Each client identified by a unique nickname
- Private messages using the required `To: Name - message` format
- `/whoson` command to see who is connected
- `/exit` command to disconnect cleanly
- Letter frequency statistics printed on the **server** for all messages since server start

---

## 1. Prerequisites

- .NET 9 SDK (or compatible installed SDK configured for the projects)
- Terminal / PowerShell to run `dotnet` commands

---

## 2. Projects Overview

### `ChatServer`

- Listens on a configurable TCP endpoint.
- Accepts multiple simultaneous clients (each connection handled on its own Task).
- Maintains:
  - A mapping of **NickName → TcpClient**.
  - Global letter statistics for all messages.
- Responsibilities:
  - Handle the initial handshake (`Please enter Name`).
  - Validate unique nickname.
  - Route:
    - Public messages to all clients.
    - Private messages to a specific client.
  - Handle `/whoson` and `/exit`.
  - Print letter frequency stats on the server console after each message.

### `ChatClient`

- Connects to the server (configurable IP/port).
- Allows multiple instances to run in parallel.
- Handles:
  - Nickname prompt.
  - Sending user input to the server.
  - Printing all messages received from the server.

---

## 3. Configuration

Both apps support optional `appsettings.json` for easy port/IP configuration.

### `ChatServer/appsettings.json` (optional)

```json
{
  "Server": {
    "Host": "0.0.0.0",
    "Port": 5000
  }
}
```

### `ChatClient/appsettings.json` (optional)

```json
{
  "Client": {
    "ServerIp": "127.0.0.1",
    "Port": 5000
  }
}
```

---


## 4. Usage & Commands

### Public Messages

Type any text and press Enter.

```text
dd/MM/yyyy HH:mm:ss, NickName - Message content
```

### Private Messages

Format:

```text
To: TargetName - message content
```

Example:

```text
To: John - Hi John, how are you?
```

- If `TargetName` exists:
  - Message is sent to that target.
  - Also echoed back to the sender.
- If not found → `[SYSTEM] Client 'TargetName' not found.`

### ✅ `/whoson`

Show list of currently connected nicknames.

### ✅ `/exit`

Disconnects the client and notifies others.

---

## 5. Letter Frequency Tracking

- Server maintains running totals of letter appearances.
- Updates after each message (case-insensitive).
- Example output:

```text
[LETTER STATS] a:10 b:3 c:7 ...
```

Printed **only on the server console**.

---

## 6. Code Structure

- `ChatServer/Program.cs` → main entry, starts listener, calls ChatManager.
- `ChatServer/ChatManager.cs` → handles client threads, routes messages, updates letter stats.
- `ChatClient/Program.cs` → starts client, handles input/output.
- `ChatClient/ClientManager.cs` → manages connection, read/write loops.
- `PrintHeader.cs` → prints ASCII title banner.

