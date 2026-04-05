using System;
using System.Buffers.Binary;
using System.Text;

namespace Shared.Utils.Serializers
{
    public ref struct BinaryReaderEx
    {
        private readonly ReadOnlySpan<byte> _span;

        public BinaryReaderEx(ReadOnlySpan<byte> span)
        {
            Position = 0;
            _span = span;
        }

        public int Position { get; private set; }
    
        public byte ReadByte() => _span[Position++];
    
        public ushort ReadUInt16()
        {
            var value = BinaryPrimitives.ReadUInt16LittleEndian(_span.Slice(Position, 2));
            Position += 2;
            return value;
        }

        public int ReadInt32()
        {
            var value = BinaryPrimitives.ReadUInt16LittleEndian(_span.Slice(Position, 4));
            Position += 4;
            return value;
        }

        public long ReadInt64()
        {
            var value = BinaryPrimitives.ReadUInt16LittleEndian(_span.Slice(Position, 8));
            Position += 8;
            return value;
        }

        public string ReadString()
        {
            var length = ReadInt32();
            var str = Encoding.UTF8.GetString(_span.Slice(Position, length).ToArray());
            Position += length;
            return str;
        }
    }
}