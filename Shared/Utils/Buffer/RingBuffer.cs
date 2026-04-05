using System;
using System.Buffers;

namespace Shared.Utils.Buffer
{
    public class RingBuffer
    {
        private readonly byte[] _buffer;
        private int _readPos;
        private int _writePos;
        private int _length;

        public int Capacity => _buffer.Length;
        public int Length => _length;
        public int Free => Capacity - _length;

        public RingBuffer(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be > 0");

            _buffer = new byte[capacity];
        }
        
        public ReadOnlySequence<byte> GetReadOnlySequence(int length)
        {
            if (length > _length)
                throw new ArgumentOutOfRangeException(nameof(length));

            if (length == 0)
                return ReadOnlySequence<byte>.Empty;

            var firstPart = Math.Min(length, GetContiguousData());
            
            if (firstPart == length)
            {
                return new ReadOnlySequence<byte>(
                    _buffer,
                    _readPos,
                    length
                );
            }
            
            var firstMemory = _buffer.AsMemory(_readPos, firstPart);
            var secondMemory = _buffer.AsMemory(0, length - firstPart);

            var firstSegment = new BufferSegment(firstMemory);
            var secondSegment = firstSegment.Append(secondMemory);

            return new ReadOnlySequence<byte>(firstSegment, 0, secondSegment, secondMemory.Length);
        }
        
        public Memory<byte> GetWriteMemory(int sizeHint = 0)
        {
            if (Free == 0)
                return Memory<byte>.Empty;

            var contiguous = GetContiguousFreeSpace();
            if (sizeHint > 0)
                contiguous = Math.Min(contiguous, sizeHint);

            return _buffer.AsMemory(_writePos, contiguous);
        }

        public Span<byte> GetWriteSpan(int sizeHint = 0)
        {
            if (Free == 0)
                return Span<byte>.Empty;

            var contiguous = GetContiguousFreeSpace();
            if (sizeHint > 0)
                contiguous = Math.Min(contiguous, sizeHint);

            return _buffer.AsSpan(_writePos, contiguous);
        }

        public void AdvanceWrite(int count)
        {
            if (count < 0 || count > Free)
                throw new ArgumentOutOfRangeException(nameof(count));

            _writePos = (_writePos + count) % Capacity;
            _length += count;
        }
        
        public ReadOnlyMemory<byte> GetWrittenMemory()
        {
            if (_length == 0)
                return ReadOnlyMemory<byte>.Empty;

            var contiguous = GetContiguousData();
            return _buffer.AsMemory(_readPos, contiguous);
        }

        public ReadOnlySpan<byte> GetWrittenSpan()
        {
            if (_length == 0)
                return ReadOnlySpan<byte>.Empty;

            var contiguous = GetContiguousData();
            return _buffer.AsSpan(_readPos, contiguous);
        }

        public void AdvanceRead(int count)
        {
            if (count < 0 || count > _length)
                throw new ArgumentOutOfRangeException(nameof(count));

            _readPos = (_readPos + count) % Capacity;
            _length -= count;
        }
        
        public void CopyTo(Span<byte> destination)
        {
            if (destination.Length > _length)
                throw new ArgumentOutOfRangeException(nameof(destination));

            var firstPart = Math.Min(destination.Length, GetContiguousData());

            _buffer.AsSpan(_readPos, firstPart).CopyTo(destination);

            if (firstPart < destination.Length)
            {
                _buffer.AsSpan(0, destination.Length - firstPart)
                    .CopyTo(destination.Slice(firstPart));
            }
        }
        
        private int GetContiguousFreeSpace()
        {
            if (_writePos >= _readPos)
            {
                return Math.Min(Capacity - _writePos, Free);
            }
            else
            {
                return _readPos - _writePos;
            }
        }

        private int GetContiguousData()
        {
            if (_readPos <= _writePos)
            {
                return _writePos - _readPos;
            }
            else
            {
                return Capacity - _readPos;
            }
        }
    }
}