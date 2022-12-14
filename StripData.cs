namespace NpLedAnimationDecoder
{
    public class StripData
    {
        public StripData(int stripNo, StripMapping mapping, LedColor[] colors)
        {
            StripNo = stripNo;
            Mapping = mapping;
            Colors = colors;
        }

        public int StripNo
        {
            get;
        }

        public StripMapping Mapping
        {
            get;
        }

        public LedColor[] Colors
        {
            get;
        }
    }
}
