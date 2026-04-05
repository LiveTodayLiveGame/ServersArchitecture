using Google.Protobuf;

namespace Shared.Packets
{
    public readonly struct PacketSlice
    {
        public readonly PacketId PacketId;
        public readonly IMessage Data;

        public PacketSlice(PacketId packetId, IMessage data)
        {
            PacketId = packetId;
            Data = data;
        }
    }
}