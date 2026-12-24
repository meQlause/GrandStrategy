using System;
using GS.Core;

namespace GS.Economy
{
    public sealed partial class FinanceModel
    {
        protected override void Rewire(ForkMap map)
        {
            ForkMap forks = map ?? throw new ArgumentNullException(nameof(map));
            _states = forks.CopyEach(_states, forks.Fork);
        }
    }
}
