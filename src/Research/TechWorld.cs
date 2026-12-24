using System;
using System.Collections.Generic;

namespace GS.Research
{
    public sealed class TechWorld
    {
        private readonly int[] _holders;
        private readonly bool _isShared;

        public TechWorld(TechTree tree)
        {
            _holders = new int[(tree ?? throw new ArgumentNullException(nameof(tree))).Nodes.Count];
        }

        private TechWorld(TechWorld source, bool isShared)
        {
            _holders = isShared ? source._holders : (int[])source._holders.Clone();
            _isShared = isShared;
            Live = source.Live;
        }

        public int Live { get; private set; }

        public TechWorld Clone() => new TechWorld(this, false);

        public TechWorld Watch() => new TechWorld(this, true);

        public int Holders(int index) => _holders[index];

        public double Share(int index) => Live > 0 ? Math.Min(1.0, _holders[index] / (double)Live) : 0.0;

        public void Learn(int index)
        {
            if (!_isShared)
            {
                _holders[index]++;
            }
        }

        public void Count(IReadOnlyList<TechState> states)
        {
            if (_isShared)
            {
                return;
            }

            IReadOnlyList<TechState> living = states ?? throw new ArgumentNullException(nameof(states));
            Live = living.Count;
            for (int index = 0; index < _holders.Length; index++)
            {
                int holders = 0;
                for (int item = 0; item < living.Count; item++)
                {
                    holders += living[item].Knows(index) ? 1 : 0;
                }

                _holders[index] = holders;
            }
        }
    }
}
