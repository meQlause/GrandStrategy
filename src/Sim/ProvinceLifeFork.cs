using System.Linq;
using GS.Core;

namespace GS.Sim
{
    internal sealed partial class ProvinceLife
    {
        protected override void Rewire(ForkMap map)
        {
            _people = map.Copy(_people);
            _pressure = map.Copy(_pressure);
            _campus = map.Copy(_campus);
            _tourism = map.Copy(_tourism);
            _alarmed = map.Copy(_alarmed);
            _integration = map.Fork(_integration);
            _readings = map.Copy(_readings);
            _notes = map.CopyEach(_notes, list => list.ToList());
        }
    }
}
