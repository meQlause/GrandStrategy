using System;

namespace GS.Land
{
    public sealed class LandGround
    {
        private readonly byte[] _harsh;
        private readonly byte[] _appeal;

        public LandGround(byte[] harsh, byte[] appeal)
        {
            _harsh = harsh ?? throw new ArgumentNullException(nameof(harsh));
            _appeal = appeal ?? throw new ArgumentNullException(nameof(appeal));
        }

        public int HarshAt(int cell) => _harsh[cell];

        public int AppealAt(int cell) => _appeal[cell];
    }
}
