using System.Linq;
using GS.Core;

namespace GS.Sim
{
    internal sealed partial class CollapseStep
    {
        protected override void Rewire(ForkMap map)
        {
            _models = map.Fork(_models);
            _uprising = map.Fork(_uprising);
            _states = map.CopyEach(_states, map.Fork);
            _lines = map.Copy(_lines, list => list.ToList());
        }
    }
}
