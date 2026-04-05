using System;
using AuthPackets;
using Shared.Packets;
using Shared.Utils.Buffer;
using Shared.Utils.Serializers;

namespace Shared.Utils
{
    public class PacketParser
    {
        private readonly RingBuffer _buffer;

        public PacketParser(int bufferSizeByDefault = 1024) => _buffer = new RingBuffer(bufferSizeByDefault);

        public Memory<byte> GetWriteMemory() => _buffer.GetWriteMemory();
        
        public PacketSlice ParsPacket(int bytesRead)
        {
            _buffer.AdvanceWrite(bytesRead);
            PacketSlice slice = default;

            while (TryParsPacket(out var parsed))
                slice = parsed;

            return slice;
        }
        
        private bool TryParsPacket(out PacketSlice slice)
        {
            slice = default;

            if (!TryPeekHeader(out var length, out var packetId)) return false;

            var totalSize = 2 + length;    
            var bodySize = length - 2;   
            
            if (_buffer.Length < totalSize) return false;
            
            _buffer.AdvanceRead(4);
            var sequence = _buffer.GetReadOnlySequence(bodySize);

            var data = AuthRequest.Parser.ParseFrom(sequence); //
            
            _buffer.AdvanceRead(bodySize);
            slice = new PacketSlice(packetId, data);

            return true;
        }
        
        private bool TryPeekHeader(out ushort length, out PacketId packetId)
        {
            length = 0;
            packetId = default;

            if (_buffer.Length < 4) return false;

            Span<byte> temp = stackalloc byte[4];
            _buffer.CopyTo(temp);

            var reader = new BinaryReaderEx(temp);

            length = reader.ReadUInt16();
            packetId = (PacketId)reader.ReadUInt16();

            return true;
        }
    }
}