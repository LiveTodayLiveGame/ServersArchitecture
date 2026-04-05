using AuthServer._Server.Core.Services;
using Cysharp.Threading.Tasks;
using Shared.Utils;
using Shared.Utils.Serializers;

namespace AuthServer._Server.Network;

public class PacketHandler(IAuthService authService)
{
    public async UniTask HandlePacket(Stream stream, ReadOnlyMemory<byte> data)
    {
        if (data.IsEmpty) return;

        var reader = new BinaryReaderEx(data.Span);
        
        var packetId = reader.ReadUInt16();

        switch (packetId)
        {
            case 1:
                await HandleLogin(stream, data);
                break;
            case 2:
                await HandleRegister(stream, data);
                break;
            default:
                Console.WriteLine($"Unknown packetId: {packetId}");
                break;
        }
    }

    private async UniTask HandleLogin(Stream stream, ReadOnlyMemory<byte> data)
    {
        var reader = new BinaryReaderEx(data.Span);
        
        var email = reader.ReadString();
        var password = reader.ReadString();

        var token = await authService.LoginAsync(email, password);

        var response = new byte[1024];
        var writer = new BinaryWriterEx(response.AsSpan());

        writer.WriteUInt16(1); // PacketId ответа

        if (token != null)
        {
            writer.WriteByte(1); // Успех
            writer.WriteString(token);
        }
        else
        {
            writer.WriteByte(0); // Неуспех
            writer.WriteString("Invalid credentials or banned");
        }

        await stream.WriteAsync(response.AsMemory(0, writer.Position));
    }

    private async UniTask HandleRegister(Stream stream, ReadOnlyMemory<byte> data)
    {
        var reader = new BinaryReaderEx(data.Span);
        
        var email = reader.ReadString();
        var password = reader.ReadString();

        var success = await authService.RegisterAsync(email, password);

        var response = new byte[1024];
        var writer = new BinaryWriterEx(response.AsSpan());

        writer.WriteUInt16(2);

        writer.WriteByte(success ? (byte)1 : (byte)0);
        writer.WriteString(success ? "Registered successfully" : "Email already exists");

        await stream.WriteAsync(response.AsMemory(0, writer.Position));
    }
}