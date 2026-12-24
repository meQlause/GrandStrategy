namespace GS.Shapes
{
    internal sealed class LogoView
    {
        public LogoView(int size, float yaw, float pitch, float squash)
        {
            Size = size;
            Yaw = yaw;
            Pitch = pitch;
            Squash = squash;
        }

        public int Size { get; }
        public float Yaw { get; }
        public float Pitch { get; }
        public float Squash { get; }
    }
}
