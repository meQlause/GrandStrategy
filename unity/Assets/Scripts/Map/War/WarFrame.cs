using System.Collections.Generic;
using GS.Sim;

namespace GS.Unity.Map
{
    internal sealed class WarFrame
    {
        private readonly Dictionary<string, GroundReading> _moved = new Dictionary<string, GroundReading>();
        private readonly Dictionary<string, FrontReading> _fronts = new Dictionary<string, FrontReading>();

        public WarFrame(long week, IReadOnlyList<FrontReading> fronts, IReadOnlyList<GroundReading> moved)
        {
            Week = week;
            Moved = moved;
            foreach (GroundReading ground in moved)
            {
                _moved[ground.ProvinceId] = ground;
            }

            foreach (FrontReading front in fronts)
            {
                _fronts[KeyOf(front)] = front;
            }
        }

        public long Week { get; }
        public IReadOnlyList<GroundReading> Moved { get; }
        public IReadOnlyDictionary<string, FrontReading> Fronts => _fronts;

        public static string KeyOf(FrontReading front) =>
            front.SideA.CountryId + ">" + front.SideB.CountryId + ">" + front.StartYear;

        public bool TryMoved(string provinceId, out GroundReading ground) => _moved.TryGetValue(provinceId, out ground);
    }
}
