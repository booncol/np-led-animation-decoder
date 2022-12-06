using System;
using System.Collections.Generic;

namespace NpLedAnimationDecoder
{
    public interface ILedFrame
    {
        TimeSpan Time
        {
            get;
        }

        byte[] Bytes
        {

            get;
        }

        IReadOnlyDictionary<int, BufferInfo> BufferInfos
        {
            get;
        }

        IReadOnlyDictionary<int, LedColor[]> StripColors
        {
            get;
        }
    }
}
