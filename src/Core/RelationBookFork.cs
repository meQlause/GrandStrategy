using System.Linq;

namespace GS.Core
{
    public sealed partial class RelationBook
    {
        protected internal override void Rewire(ForkMap map)
        {
            _ids = map.Copy(_ids, list => list.ToList());
            _values = map.Copy(_values);
            _dirty = map.Copy(_dirty);
            _settled = map.Copy(_settled, list => list.ToList());
            _year = map.Fork(_year);
        }
    }
}
