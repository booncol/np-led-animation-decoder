namespace NpLedAnimationDecoder
{
    public class BufferInfo
    {
        internal BufferInfo(long position, long length)
        {
            Position = position;
            Length = length;
        }

        public long Position
        {
            get;
        }

        public long Length
        {
            get;
        }
    }
}
