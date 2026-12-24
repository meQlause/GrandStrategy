using GS.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class AirPlanner
    {
        private readonly PlanContext _context;

        public AirPlanner(PlanContext context)
        {
            _context = context;
        }

        public void Plan()
        {
            MapAirConfig config = _context.Config.air;
            var airports = _context.Registry.Airports;
            for (int index = 0; index < airports.Count; index++)
            {
                CountrySnapshot snap = _context.State.Read(airports[index].CountryId);
                if (!_context.State.IsKnown(snap) || !_context.State.Passes(snap, config.requires))
                {
                    continue;
                }

                Vector3 target = Destination(airports, index, config);
                int planes = Mathf.RoundToInt(config.perCity * (1f + _context.State.Fraction(snap, config.traffic)));
                for (int plane = 0; plane < planes; plane++)
                {
                    Add(airports[index], target, config, plane);
                }
            }
        }

        private Vector3 Destination(System.Collections.Generic.List<PropHub> airports, int index, MapAirConfig config)
        {
            float best = float.MaxValue;
            Vector3 target = Vector3.zero;
            bool found = false;
            for (int other = 0; other < airports.Count; other++)
            {
                float distance = (airports[other].Position - airports[index].Position).sqrMagnitude;
                if (other != index && distance < best)
                {
                    best = distance;
                    target = airports[other].Position;
                    found = true;
                }
            }

            if (found)
            {
                return target;
            }

            float angle = PropHash.Unit(airports[index].Seed, 13, 53) * Mathf.PI * 2f;
            return airports[index].Position
                + new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * (config.range * _context.Scale);
        }

        private void Add(PropHub from, Vector3 end, MapAirConfig config, int plane)
        {
            if (_context.Registry.Movers.Count >= _context.Profile.maxMovers)
            {
                return;
            }

            int pick = Mathf.FloorToInt(PropHash.Unit(from.Seed, plane, 59) * config.models.Length);
            PropMesh mesh = _context.Meshes.Get(
                config.models[Mathf.Clamp(pick, 0, config.models.Length - 1)],
                _context.State.Read(from.CountryId)
            );
            if (mesh == null)
            {
                return;
            }

            _context.Registry.Movers.Add(
                new PropMover
                {
                    Mesh = mesh,
                    From = from.Position,
                    End = end,
                    Speed = config.speed * _context.Scale,
                    Phase = PropHash.Unit(from.Seed, plane, 61),
                    Scale = _context.MoverScale(_context.Config.exaggeration.aircraft) * config.scale,
                    Altitude = config.altitude * _context.Scale,
                    IsFree = true,
                }
            );
        }
    }
}
