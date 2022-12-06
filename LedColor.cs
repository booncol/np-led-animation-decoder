namespace NpLedAnimationDecoder
{
    public class LedColor
    {
        public static LedColor FromRgb(byte r, byte g, byte b)
        {
            return new LedColor(r, g, b);
        }

        private LedColor(byte r, byte g, byte b)
        {
            R = r;
            G = g;
            B = b;
        }

        public byte R
        {
            get;
        }

        public byte G
        {
            get;
        }

        public byte B
        {
            get;
        }
    }
}
