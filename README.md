# AWE Chat

A Windows desktop chat client built in C# WinForms for a fictional law firm client ("AWE Legal"), as an application development project at Bow Valley College.

## Features

- **Login screen:** enter a display name, with validation that blocks empty names
- **Remember me:** the name is saved to a small JSON file in the user's AppData folder and filled in on the next launch
- **Chat window:** send messages over TCP and see the conversation history
- **Test server:** an included console app listens on `localhost:1234` and echoes messages back, so the client can be tested without a real backend

## Tech

C# · .NET 6 · Windows Forms · TCP sockets (`TcpClient` / `TcpListener`) · Newtonsoft.Json

## Project layout

```
Code/Preparations/Forms/WinFormsApp1/
├── WinFormsApp1/   Chat client: LoginForm, ChatForm, NamePersistenceService
└── Server/         TCP echo server used for testing
```

## Run it

Requires Windows and the .NET 6 Desktop Runtime (or Visual Studio 2022).

1. Open `WinFormsApp1.sln`.
2. Start the **Server** project first.
3. Start **WinFormsApp1**, enter a name and start chatting.
