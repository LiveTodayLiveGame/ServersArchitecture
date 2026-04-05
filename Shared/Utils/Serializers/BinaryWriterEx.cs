using System;
using System.Buffers.Binary;
using System.Text;

namespace Shared.Utils.Serializers
{
    public ref struct BinaryWriterEx
    {
        private readonly Span<byte> _span;

        public BinaryWriterEx(Span<byte> span)
        {
            Position = 2;
            _span = span;
        }
        public int Position {get; private set; }

        public void WriteByte(byte value)
        {
            _span[Position++] = value;
        }
        public void WriteUInt16(ushort value)
        {
            var slice = _span.Slice(Position);
            BinaryPrimitives.WriteUInt16LittleEndian(slice, value);
            Position += 2;
        }

        public void WriteInt32(int value)
        {
            var slice = _span.Slice(Position);
            BinaryPrimitives.WriteInt32LittleEndian(slice, value);
            Position += 4;
        }

        public void WriteInt64(long value)
        {
            var slice = _span.Slice(Position);
            BinaryPrimitives.WriteInt64LittleEndian(slice, value);
            Position += 8;
        }

        public void WriteString(string value)
        {
            var bytes = Encoding.UTF8.GetBytes(value);
            WriteInt32(bytes.Length);
            var slice = _span.Slice(Position);
            bytes.CopyTo(slice);
            Position += bytes.Length;
        }

        public void WriteLength(ushort length)
        {
            var slice  = _span.Slice(0);
            BinaryPrimitives.WriteUInt16LittleEndian(slice, length);
        }

        public void Advance(int count) => Position += count;
    }
}