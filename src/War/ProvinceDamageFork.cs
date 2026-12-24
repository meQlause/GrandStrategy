using System;
using GS.Core;

namespace GS.War
{
    public sealed partial class ProvinceDamage
    {
        protected override void Rewire(ForkMap map)
        {
            ForkMap forks = map ?? throw new ArgumentNullException(nameof(map));
            _damage = forks.CopyEach(_damage, forks.Fork);
            _affected = forks.Copy(_affected);
        }
    }
}
