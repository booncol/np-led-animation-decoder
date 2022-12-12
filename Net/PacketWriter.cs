using NpLedAnimationDecoder.IO;
using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace NpLedAnimationDecoder.Net
{
    internal sealed class PacketWriter : IDisposable
    {
        private static readonly byte[] PacketHeader = { (byte)'L', (byte)'E', (byte)'D' };
        private static readonly byte[] EndFrameHeader = { (byte)'E', (byte)'N', (byte)'D' };

        private const int MaxSendBufferLength = 1500;
        private static readonly int MaxWriteBufferLength = MaxSendBufferLength - PacketHeader.Length - 6;

        private readonly byte[] _writeBuffer = new byte[MaxWriteBufferLength];
        private readonly byte[] _sendBuffer = new byte[MaxSendBufferLength];

        private MemoryStream _writeBufferStream;
        private EndiannessAwareBinaryWriter _writer;

        public PacketWriter()
        {
            _writeBufferStream = new MemoryStream(_writeBuffer);
            _writer = new EndiannessAwareBinaryWriter(_writeBufferStream, Endianness.Big);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteFrame(ILedFrame frame, Action<byte[], int> sendFunc, bool splitStrips)
        {
            if (splitStrips)
            {
                WriteSplittedFrame(frame, sendFunc);
            }
            else
            {
                WriteUnsplittedFrame(frame, sendFunc);
            }
        }

        private void WriteUnsplittedFrame(ILedFrame frame, Action<byte[], int> sendFunc)
        {
            try
            {
                int numStrips = frame.BufferInfos.Count;
                int packetIndex = 0;

                _writeBufferStream.Position = 0;

                using (var inputStream = new MemoryStream(frame.Bytes))
                {
                    using (var inputReader = new EndiannessAwareBinaryReader(inputStream, Endianness.Big))
                    {
                        foreach (BufferInfo bi in frame.BufferInfos.Values)
                        {
                            inputStream.Position = bi.Position + LedAnimationDecoder.StripHeader.Length;

                            int stripNo = inputReader.ReadUInt16();
                            int numPixelBytes = inputReader.ReadUInt16();

                            if (_writeBufferStream.Position + LedAnimationDecoder.StripHeader.Length + 6 + numPixelBytes >= MaxWriteBufferLength)
                            {
                                Send(packetIndex, numStrips, sendFunc);
                                packetIndex++;
                            }

                            _writer.Write(LedAnimationDecoder.StripHeader);
                            _writer.Write((ushort)stripNo);
                            _writer.Write((ushort)numPixelBytes);
                            _writer.Write(inputReader.ReadBytes(numPixelBytes));
                        }
                    }
                }

                if (_writeBufferStream.Position + EndFrameHeader.Length >= MaxWriteBufferLength)
                {
                    Send(packetIndex, numStrips, sendFunc);
                    packetIndex++;
                }

                _writer.Write(EndFrameHeader);
                Send(packetIndex, numStrips, sendFunc);
            }
            catch
            {
                /* */
            }
        }

        private void WriteSplittedFrame(ILedFrame frame, Action<byte[], int> sendFunc)
        {
            int numStrips = frame.BufferInfos.Count;
            int packetIndex = 0;

            _writeBufferStream.Position = 0;

            using (var inputStream = new MemoryStream(frame.Bytes))
            {
                using (var inputReader = new EndiannessAwareBinaryReader(inputStream, Endianness.Big))
                {
                    foreach (BufferInfo bi in frame.BufferInfos.Values)
                    {
                        inputStream.Position = bi.Position + LedAnimationDecoder.StripHeader.Length;

                        int stripNo = inputReader.ReadUInt16();
                        int numPixelBytes = inputReader.ReadUInt16();
                        int numPixels = numPixelBytes / 3;

                        while (numPixels > 0)
                        {
                            if (_writeBufferStream.Position + LedAnimationDecoder.StripHeader.Length + 9 >= MaxWriteBufferLength)
                            {
                                Send(packetIndex, numStrips, sendFunc);
                                packetIndex++;
                            }

                            _writer.Write(LedAnimationDecoder.StripHeader);
                            _writer.Write((ushort)stripNo);

                            int pixelsToWrite = Math.Min((int)((MaxWriteBufferLength - _writeBufferStream.Position - 2) / 3), numPixels);
                            _writer.Write((ushort)(pixelsToWrite * 3));
                            _writer.Write(inputReader.ReadBytes(pixelsToWrite * 3));

                            numPixels -= pixelsToWrite;
                        }
                    }
                }
            }

            if (_writeBufferStream.Position + EndFrameHeader.Length >= MaxWriteBufferLength)
            {
                Send(packetIndex, numStrips, sendFunc);
                packetIndex++;
            }

            _writer.Write(EndFrameHeader);
            Send(packetIndex, numStrips, sendFunc);
        }

        private void Send(int packetIndex, int numStrips, Action<byte[], int> sendFunc)
        {
            int bytesToSend = (int)_writeBufferStream.Position + PacketHeader.Length + 6;

            using (var ms = new MemoryStream(_sendBuffer))
            {
                using (var writer = new EndiannessAwareBinaryWriter(ms, Endianness.Big))
                {
                    writer.Write(PacketHeader);
                    writer.Write((ushort)packetIndex);
                    writer.Write((ushort)numStrips);
                    writer.Write((ushort)_writeBufferStream.Position);
                    writer.Write(_writeBuffer, 0, (int)_writeBufferStream.Position);
                }
            }

            sendFunc(_sendBuffer, bytesToSend);
            _writeBufferStream.Position = 0;
        }

        #region IDisposable

        ~PacketWriter()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private void Dispose(bool disposing)
        {
            if (!disposing)
            {
                return;
            }

            _writer?.Dispose();
            _writer = null;

            _writeBufferStream?.Dispose();
            _writeBufferStream = null;
        }

        #endregion
    }
}
