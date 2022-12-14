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
            IReadOnlyDictionary<int, StripData> stripDatas)
        {
            Time = time;
            Bytes = bytes;
            BufferInfos = bufferInfos;
            StripDatas = stripDatas;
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

        public IReadOnlyDictionary<int, StripData> StripDatas
        {
            get;
        }
    }
}
