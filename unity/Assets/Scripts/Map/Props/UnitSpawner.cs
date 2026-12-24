using UnityEngine;

namespace GS.Unity.Map
{
    internal static class UnitSpawner
    {
        public static void Spawn(PlanContext context, MapSite site, PropHub hub, SpawnInfo info)
        {
            foreach (MapVehicle unit in site.units)
            {
                UnitLook look = context.Units.Look(unit.unit, info.Snap, hub.CountryId);
                PropMesh mesh = look == null ? context.Meshes.Get(unit.model) : null;
                if ((look == null && mesh == null) || !context.State.Passes(info.Snap, unit.requires))
                {
                    continue;
                }

                for (
                    int index = 0;
                    index < unit.count && context.Registry.Movers.Count < context.Profile.maxMovers;
                    index++
                )
                {
                    PropMover mover = Build(context, hub, unit, index);
                    mover.Look = look;
                    mover.Mesh = mesh;
                    context.Registry.Movers.Add(mover);
                }
            }
        }

        private static PropMover Build(PlanContext context, PropHub hub, MapVehicle unit, int index)
        {
            float angle = PropHash.Unit(hub.Seed, index, 23) * Mathf.PI;
            Vector3 reach = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * hub.Footprint * 1.3f;
            return new PropMover
            {
                From = hub.Position + reach,
                End = hub.Position - reach,
                Speed = unit.speed * context.Scale,
                Phase = PropHash.Unit(hub.Seed, index, 29),
                Scale = context.MoverScale(context.Config.exaggeration.unit) * unit.scale,
                Lateral = unit.lateral * context.Scale,
                Altitude = unit.altitude * context.Scale,
                IsFree = unit.altitude > 0f,
            };
        }
    }
}
