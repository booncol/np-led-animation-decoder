using System;
using System.Collections.Generic;

namespace NpLedAnimationDecoder
{
    internal class LedFrame : ILedFrame
    {
        public LedFrame(
            TimeSpan time,
            byte[] bytes,
            IReadOnlyDictionary<int, BufferInfo> bufferInfos,
            IReadOnlyDictionary<int, LedColor[]> stripColors)
        {
            Time = time;
            Bytes = bytes;
            BufferInfos = bufferInfos;
            StripColors = stripColors;
        }

        public TimeSpan Time
        {
            get;
        }

        public byte[] Bytes
        {

            get;
        }

        public IReadOnlyDictionary<int, BufferInfo> BufferInfos
        {
            get;
        }

        public IReadOnlyDictionary<int, LedColor[]> StripColors
        {
            get;
        }
    }
}
