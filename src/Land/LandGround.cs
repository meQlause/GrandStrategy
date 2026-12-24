using System;

namespace GS.Land
{
    public readonly struct LandGround
    {
        public LandGround(byte[] harsh, byte[] appeal)
        {
            Harsh = harsh ?? throw new ArgumentNullException(nameof(harsh));
            Appeal = appeal ?? throw new ArgumentNullException(nameof(appeal));
        }

        public byte[] Harsh { get; }

        public byte[] Appeal { get; }
    }
}
