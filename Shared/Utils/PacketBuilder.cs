using System;
using Google.Protobuf;
using Shared.Utils.Buffer;
using Shared.Utils.Serializers;

namespace Shared.Utils
{
    public class PacketBuilder
    {
        private readonly RingBuffer _buffer = new RingBuffer(1024);
        
        public ReadOnlyMemory<byte> BuildPacket<T>(ushort packetId, T message) where T : IMessage
        {
            var protoSize = message.CalculateSize();
            var fullSize = protoSize + 4;
            var span = _buffer.GetWriteSpan(fullSize);
            var writer = new BinaryWriterEx(span);
            
            writer.WriteUInt16(packetId);
            message.WriteTo(span.Slice(writer.Position, protoSize));
            writer.Advance(protoSize);
            var length = (ushort)(writer.Position - 4);
            writer.WriteLength(length);
            _buffer.AdvanceWrite(fullSize);
            
            var memory = _buffer.GetWrittenMemory();
            _buffer.AdvanceRead(fullSize);
            return memory;
        }
    }
}