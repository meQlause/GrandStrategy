using GS.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class ShipPlanner
    {
        private const int SeaTries = 8;

        private readonly PlanContext _context;
        private readonly SeaPatrols _patrols;

        public ShipPlanner(PlanContext context)
        {
            _context = context;
            _patrols = new SeaPatrols(context);
        }

        public void Plan()
        {
            MapShipConfig config = _context.Config.ships;
            var ports = _context.Registry.Ports;
            for (int index = 0; index < ports.Count; index++)
            {
                CountrySnapshot snap = _context.State.Read(ports[index].CountryId);
                if (!_context.State.IsKnown(snap) || !_context.State.Passes(snap, config.requires))
                {
                    continue;
                }

                Vector3 start = Offshore(ports[index]);
                float clearance = _context.Config.anim.shipClearance * _context.Scale;
                bool isOpen = _context.Terrain.IsSeaClear(start.x, start.z, clearance);
                float length = isOpen ? LaneLength(start, ports[index], config) : 0f;
                for (int ship = 0; ship < Mathf.RoundToInt(config.perPort) && length > 0f; ship++)
                {
                    Add(start, start + ports[index].Direction * length, ports[index].Seed + ship, snap);
                }

                if (length > 0f)
                {
                    _patrols.Add(start, start + ports[index].Direction * length, ports[index].Seed, snap);
                }
            }
        }

        private Vector3 Offshore(PropHub port)
        {
            float clearance = _context.Config.anim.shipClearance * _context.Scale;
            Vector3 point = port.Front + port.Direction * clearance;
            float step = _context.Config.ships.seaStep * _context.Scale;
            for (int tries = 0; tries < SeaTries && !_context.Terrain.IsSeaClear(point.x, point.z, clearance); tries++)
            {
                point += port.Direction * step;
            }

            return point;
        }

        private float LaneLength(Vector3 start, PropHub port, MapShipConfig config)
        {
            float wanted = Mathf.Lerp(config.laneMin, config.laneMax, PropHash.Unit(port.Seed, 5, 41)) * _context.Scale;
            float step = config.seaStep * _context.Scale;
            float length = 0f;
            while (length + step <= wanted)
            {
                Vector3 next = start + port.Direction * (length + step);
                float clearance = _context.Config.anim.shipClearance * _context.Scale;
                if (!_context.Terrain.IsSeaClear(next.x, next.z, clearance))
                {
                    break;
                }

                length += step;
            }

            return length >= step ? length : 0f;
        }

        private void Add(Vector3 from, Vector3 end, int seed, CountrySnapshot snap)
        {
            MapShipConfig config = _context.Config.ships;
            if (_context.Registry.Movers.Count >= _context.Profile.maxMovers)
            {
                return;
            }

            int pick = Mathf.FloorToInt(PropHash.Unit(seed, 7, 43) * config.models.Length);
            PropMesh mesh = _context.Meshes.Get(config.models[Mathf.Clamp(pick, 0, config.models.Length - 1)], snap);
            if (mesh == null)
            {
                return;
            }

            _context.Audit?.Record(from, true, "ship");
            _context.Audit?.Record(Vector3.Lerp(from, end, 0.5f), true, "ship");
            _context.Audit?.Record(end, true, "ship");
            _context.Registry.Movers.Add(
                new PropMover
                {
                    Mesh = mesh,
                    From = from,
                    End = end,
                    Speed = config.speed * _context.Scale,
                    Phase = PropHash.Unit(seed, 9, 47),
                    Scale = _context.MoverScale(_context.Config.exaggeration.ship) * config.scale,
                    Altitude = 0f,
                    IsFree = true,
                }
            );
        }
    }
}
