using System.Linq;
using GS.Core;

namespace GS.Sim
{
    internal sealed partial class DiplomacyStep
    {
        protected override void Rewire(ForkMap map)
        {
            _propagandaExpires = map.Copy(_propagandaExpires);
            _powerScores = map.Copy(_powerScores);
            _records = map.Copy(_records, list => list.ToList());
            _random = map.Fork(_random);
            Book = map.Fork(Book);
            Book.Organizations.OrganizationDissolved += RecordDissolution;
        }
    }
}
