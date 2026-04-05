using System.Net;
using System.Net.Sockets;
using AuthServer._Server.Core.Services;
using Cysharp.Threading.Tasks;

namespace AuthServer._Server.Network;

public class ServerPacketListener(int port, IAuthService authService)
{
    private readonly TcpListener _listener = new(IPAddress.Any, port);

    public async UniTask StartAsync()
    {
        _listener.Start();

        Console.WriteLine($"AuthServer listening host: {IPAddress.Any} on port: {((IPEndPoint)_listener.LocalEndpoint).Port}");

        while (true)
        {
            var client = await _listener.AcceptTcpClientAsync();

            HandleClient(client).Forget();
        }
    }

    private async UniTaskVoid HandleClient(TcpClient client)
    {
        Console.WriteLine($"Client connected: {client.Client.RemoteEndPoint}");

        var session = new ClientSession(client, authService);

        await session.ProcessAsync();
    }
}