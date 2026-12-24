using System.Linq;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class SeaPatrols
    {
        private readonly PlanContext _context;

        public SeaPatrols(PlanContext context)
        {
            _context = context;
        }

        public void Add(Vector3 from, Vector3 end, int seed, CountrySnapshot snap)
        {
            MapVehicle[] fleet = _context
                .Config.ships.patrols.Where(item => _context.State.Passes(snap, item.requires))
                .ToArray();
            if (snap == null || fleet.Length == 0 || _context.Registry.Movers.Count >= _context.Profile.maxMovers)
            {
                return;
            }

            int pick = Mathf.Min((int)(PropHash.Unit(seed, 11, 67) * fleet.Length), fleet.Length - 1);
            MapVehicle ship = fleet[pick];
            UnitLook look = _context.Units.Look(ship.unit, snap, snap.CountryId);
            if (look == null)
            {
                return;
            }

            _context.Audit?.Record(from, true, "ship");
            _context.Audit?.Record(end, true, "ship");
            _context.Registry.Movers.Add(
                new PropMover
                {
                    Look = look,
                    From = from,
                    End = end,
                    Speed = ship.speed * _context.Scale,
                    Phase = PropHash.Unit(seed, 13, 71),
                    Scale = _context.MoverScale(_context.Config.exaggeration.ship) * ship.scale,
                    Lateral = ship.lateral * _context.Scale,
                    IsFree = true,
                }
            );
        }
    }
}
