using NpLedAnimationDecoder.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace NpLedAnimationDecoder
{
    public sealed class LedAnimationDecoder : IDisposable
    {
        public static readonly byte[] FileHeader = { 0x4c, 0x45, 0x44, 0x41, 0x4e, 0x49, 0x4d };
        public static readonly byte[] FrameHeader = { 0x46, 0x52, 0x41, 0x4d, 0x45 };
        public static readonly byte[] StripHeader = { 0x53, 0x54, 0x52, 0x49, 0x50 };

        private BinaryReader _reader;

        public static LedAnimationDecoder FromStream(Stream stream)
        {
            var result = new LedAnimationDecoder();
            result.Open(new EndiannessAwareBinaryReader(stream, Endianness.Big));

            return result;
        }

        public int Width
        {
            get; private set;
        }

        public int Height
        {
            get;
            private set;
        }

        public double FrameRate
        {
            get;
            private set;
        }

        public TimeSpan Duration
        {
            get;
            private set;
        }

        public IReadOnlyDictionary<int, StripMapping> Mapping
        {
            get;
            private set;
        }

        public IReadOnlyList<long> SeekPoints
        {
            get;
            private set;
        }

        public void SeekTo(TimeSpan time)
        {
            long position = 0;

            if (SeekPoints.Count > 0)
            {
                int frameNumber = (int)(time.TotalMilliseconds * FrameRate / 1000.0);
                if (frameNumber > SeekPoints.Count - 1)
                {
                    frameNumber = SeekPoints.Count - 1;
                }
                else if (frameNumber < 0)
                {
                    frameNumber = 0;
                }

                position = SeekPoints[frameNumber];
            }

            _reader.BaseStream.Seek(position, SeekOrigin.Begin);
        }

        public void SeekTo(int frameNumber)
        {
            long position = 0;

            if (SeekPoints.Count > 0)
            {
                frameNumber = Math.Max(Math.Min(frameNumber, SeekPoints.Count - 1), 0);
                position = SeekPoints[frameNumber];
            }

            _reader.BaseStream.Seek(position, SeekOrigin.Begin);
        }

        public ILedFrame ReadFrame()
        {
            byte[] header = _reader.ReadBytes(FrameHeader.Length);
            if (!FrameHeader.SequenceEqual(header))
            {
                return null;
            }

            var time = TimeSpan.FromMilliseconds(_reader.ReadUInt32());

            uint length = _reader.ReadUInt32();
            byte[] buffer = _reader.ReadBytes((int)length);
            var bufferInfoCollection = new Dictionary<int, BufferInfo>();
            var colors = new Dictionary<int, LedColor[]>();

            // Decode strips.
            using (var ms = new MemoryStream(buffer))
            {
                using (var reader = new EndiannessAwareBinaryReader(ms, Endianness.Big))
                {
                    foreach (int stripNo in Mapping.Keys)
                    {
                        long startOffset = ms.Position;

                        LedColor[] stripColors = ReadStripColors(reader, stripNo);
                        if (stripColors != null && stripColors.Length > 0)
                        {
                            colors.Add(stripNo, stripColors);
                        }

                        long endOffset = ms.Position;

                        bufferInfoCollection.Add(stripNo, new BufferInfo(startOffset, endOffset - startOffset));
                    }
                }
            }

            return new LedFrame(time, buffer, bufferInfoCollection, colors);
        }

        private LedAnimationDecoder()
        {
            /* */
        }

        private static LedColor[] ReadStripColors(BinaryReader reader, int stripNo)
        {
            byte[] header = reader.ReadBytes(StripHeader.Length);
            if (!StripHeader.SequenceEqual(header))
            {
                return Array.Empty<LedColor>();
            }

            if (stripNo != reader.ReadUInt16())
            {
                return Array.Empty<LedColor>();
            }

            int numPixels = reader.ReadUInt16() / 3;
            var pixels = new LedColor[numPixels];

            for (int i = 0; i < numPixels; i++)
            {
                byte b = reader.ReadByte();
                byte g = reader.ReadByte();
                byte r = reader.ReadByte();

                pixels[i] = LedColor.FromRgb(r, g, b);
            }

            return pixels;
        }

        private void Open(BinaryReader reader)
        {
            _reader = reader;

            // Read header.
            byte[] header = reader.ReadBytes(FileHeader.Length);
            if (!FileHeader.SequenceEqual(header))
            {
                throw new InvalidOperationException("Invalid file header.");
            }

            // Read metadata.
            Width = reader.ReadUInt16();
            Height = reader.ReadUInt16();
            Duration = TimeSpan.FromMilliseconds(reader.ReadUInt32());
            FrameRate = reader.ReadUInt16() * 0.01;
            uint numFrames = reader.ReadUInt16();

            // Read seek points.
            var seekPoints = new List<long>();
            for (uint i = 0; i < numFrames; i++)
            {
                seekPoints.Add(reader.ReadUInt32());
            }

            // Read mapping.
            var mapping = new Dictionary<int, StripMapping>();
            uint numStrips = reader.ReadUInt16();
            for (uint i = 0; i < numStrips; i++)
            {
                uint stripNo = reader.ReadUInt16();
                uint startX = reader.ReadUInt16();
                uint startY = reader.ReadUInt16();
                uint endX = reader.ReadUInt16();
                uint endY = reader.ReadUInt16();

                mapping.Add((int)stripNo, new StripMapping((int)startX, (int)startY, (int)endX, (int)endY));
            }

            Mapping = mapping;

            // Skip content length
            reader.ReadUInt32();

            // Read frames.
            long contentPosition = reader.BaseStream.Position;
            SeekPoints = seekPoints.Select(sp => sp + contentPosition).ToList();
        }

        private void Close()
        {
            _reader?.Dispose();
            _reader = null;
        }

        #region IDisposable

        ~LedAnimationDecoder()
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

            Close();
        }

        #endregion
    }
}
