using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;
using ExposureMap = System.Collections.Generic.Dictionary<string, double>;
using ZoneIds = System.Collections.Generic.IReadOnlyCollection<string>;
using ZoneList = System.Collections.Generic.List<string>;

namespace GS.Core
{
    public sealed class NavalRules
    {
        private static readonly BlockadeRules EmptyBlockade = new BlockadeRules(0.0, new ExposureMap());
        private static readonly FleetRules EmptyFleet = new FleetRules(string.Empty, 0.0);
        private readonly BlockadeRules _blockade;

        public NavalRules(ZoneIds zones, BlockadeRules blockade, FleetRules fleet, AmphibiousRules amphibious)
        {
            Zones = zones;
            _blockade = blockade;
            Fleet = fleet;
            Amphibious = amphibious;
        }

        public static NavalRules None { get; } =
            new NavalRules(new ZoneList(), EmptyBlockade, EmptyFleet, AmphibiousRules.None);

        public ZoneIds Zones { get; }

        public double MaxAccessLoss => _blockade.MaxAccessLoss;

        public Amounts FocusExposure => _blockade.FocusExposure;

        public FleetRules Fleet { get; }

        public AmphibiousRules Amphibious { get; }
    }
}
