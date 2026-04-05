using System.Net.Sockets;
using AuthServer._Server.Core.Services;
using Cysharp.Threading.Tasks;
using Shared.Utils;

namespace AuthServer._Server.Network;

public class ClientSession(TcpClient client, IAuthService authService)
{
    private readonly NetworkStream _stream = client.GetStream();
    private readonly PacketHandler _packetHandler = new(authService);
    private readonly PacketParser _packetParser = new();

    public async UniTask ProcessAsync()
    {
        try
        {
            while (client.Connected)
            {
                var memory = _packetParser.GetWriteMemory();
                var bytesRead = await _stream.ReadAsync(memory);
                
               var packet = _packetParser.ParsPacket(bytesRead);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Client error: {ex.Message}");
        }
        finally
        {
            Disconnect();
        }
    }

    private void Disconnect()
    {
        _stream.Close();
        client.Close();

        Console.WriteLine("Client disconnected");
    }
}