using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace NpLedAnimationDecoder.IO
{
    internal class EndiannessAwareBinaryWriter : BinaryWriter
    {
        private readonly Endianness _endianness = Endianness.Little;

        public EndiannessAwareBinaryWriter(Stream output)
            : base(output)
        {
            /* */
        }

        public EndiannessAwareBinaryWriter(Stream output, Encoding encoding)
            : base(output, encoding)
        {
            /* */
        }

        public EndiannessAwareBinaryWriter(Stream output, Encoding encoding, bool leaveOpen)
            : base(output, encoding, leaveOpen)
        {
            /* */
        }

        public EndiannessAwareBinaryWriter(Stream output, Endianness endianness)
            : base(output)
        {
            _endianness = endianness;
        }

        public EndiannessAwareBinaryWriter(Stream output, Encoding encoding, Endianness endianness)
            : base(output, encoding)
        {
            _endianness = endianness;
        }

        public EndiannessAwareBinaryWriter(Stream output, Encoding encoding, bool leaveOpen, Endianness endianness)
            : base(output, encoding, leaveOpen)
        {
            _endianness = endianness;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Write(short value, Endianness endianness)
        {
            WriteForEndianness(BitConverter.GetBytes(value), endianness);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override void Write(short value)
        {
            Write(value, _endianness);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Write(int value, Endianness endianness)
        {
            WriteForEndianness(BitConverter.GetBytes(value), endianness);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override void Write(int value)
        {
            Write(value, _endianness);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Write(long value, Endianness endianness)
        {
            WriteForEndianness(BitConverter.GetBytes(value), endianness);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override void Write(long value)
        {
            Write(value, _endianness);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Write(ushort value, Endianness endianness)
        {
            WriteForEndianness(BitConverter.GetBytes(value), endianness);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override void Write(ushort value)
        {
            Write(value, _endianness);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Write(uint value, Endianness endianness)
        {
            WriteForEndianness(BitConverter.GetBytes(value), endianness);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override void Write(uint value)
        {
            Write(value, _endianness);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Write(ulong value, Endianness endianness)
        {
            WriteForEndianness(BitConverter.GetBytes(value), endianness);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override void Write(ulong value)
        {
            Write(value, _endianness);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void WriteForEndianness(byte[] bytes, Endianness endianness)
        {
            if (endianness == Endianness.Little && !BitConverter.IsLittleEndian
                || endianness == Endianness.Big && BitConverter.IsLittleEndian)
            {
                Array.Reverse(bytes);
            }

            Write(bytes);
        }
    }
}
