using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace NpLedAnimationDecoder.IO
{
    internal class EndiannessAwareBinaryReader : BinaryReader
    {
        private readonly Endianness _endianness = Endianness.Little;

        public EndiannessAwareBinaryReader(Stream input)
            : base(input)
        {
            /* */
        }

        public EndiannessAwareBinaryReader(Stream input, Encoding encoding)
            : base(input, encoding)
        {
            /* */
        }

        public EndiannessAwareBinaryReader(Stream input, Encoding encoding, bool leaveOpen)
            : base(input, encoding, leaveOpen)
        {
            /* */
        }

        public EndiannessAwareBinaryReader(Stream input, Endianness endianness)
            : base(input)
        {
            _endianness = endianness;
        }

        public EndiannessAwareBinaryReader(Stream input, Encoding encoding, Endianness endianness)
            : base(input, encoding)
        {
            _endianness = endianness;
        }

        public EndiannessAwareBinaryReader(Stream input, Encoding encoding, bool leaveOpen, Endianness endianness)
            : base(input, encoding, leaveOpen)
        {
            _endianness = endianness;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public short ReadInt16(Endianness endianness)
        {
            return BitConverter.ToInt16(ReadForEndianness(sizeof(short), endianness), 0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override short ReadInt16()
        {
            return ReadInt16(_endianness);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ReadInt32(Endianness endianness)
        {
            return BitConverter.ToInt32(ReadForEndianness(sizeof(int), endianness), 0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int ReadInt32()
        {
            return ReadInt32(_endianness);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public long ReadInt64(Endianness endianness)
        {
            return BitConverter.ToInt64(ReadForEndianness(sizeof(long), endianness), 0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override long ReadInt64()
        {
            return ReadInt64(_endianness);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ushort ReadUInt16(Endianness endianness)
        {
            return BitConverter.ToUInt16(ReadForEndianness(sizeof(ushort), endianness), 0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override ushort ReadUInt16()
        {
            return ReadUInt16(_endianness);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public uint ReadUInt32(Endianness endianness)
        {
            return BitConverter.ToUInt32(ReadForEndianness(sizeof(uint), endianness), 0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override uint ReadUInt32()
        {
            return ReadUInt32(_endianness);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ulong ReadUInt64(Endianness endianness)
        {
            return BitConverter.ToUInt64(ReadForEndianness(sizeof(ulong), endianness), 0);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override ulong ReadUInt64()
        {
            return ReadUInt64(_endianness);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private byte[] ReadForEndianness(int bytesToRead, Endianness endianness)
        {
            byte[] bytesRead = ReadBytes(bytesToRead);

            if (endianness == Endianness.Little && !BitConverter.IsLittleEndian
                || endianness == Endianness.Big && BitConverter.IsLittleEndian)
            {
                Array.Reverse(bytesRead);
            }

            return bytesRead;
        }
    }
}
