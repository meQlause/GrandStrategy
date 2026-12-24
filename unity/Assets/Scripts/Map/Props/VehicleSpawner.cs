using UnityEngine;

namespace GS.Unity.Map
{
    internal static class VehicleSpawner
    {
        public static void Spawn(PlanContext context, VehicleRequest request)
        {
            foreach (MapVehicle vehicle in request.Network.vehicles)
            {
                PropMesh mesh = context.Meshes.Get(vehicle.model, request.Snap);
                if (mesh == null || !context.State.Passes(request.Snap, vehicle.requires))
                {
                    continue;
                }

                int count = Mathf.Max(1, Mathf.RoundToInt(vehicle.perLength * (request.End - request.From)));
                for (int index = 0; index < count && context.Registry.Movers.Count < context.Profile.maxMovers; index++)
                {
                    context.Registry.Movers.Add(Build(context, request, vehicle, index));
                }

                Vector3 middle = request.Link.Start + request.Link.Direction * ((request.From + request.End) * 0.5f);
                context.Audit?.Mark(middle, vehicle.model);
            }
        }

        private static PropMover Build(PlanContext context, VehicleRequest request, MapVehicle vehicle, int index)
        {
            CityLink link = request.Link;
            int seed =
                Mathf.RoundToInt(link.Start.x * 100f)
                + Mathf.RoundToInt(link.Start.z * 100f) * 7
                + Mathf.RoundToInt(request.From * 1000f) * 13;
            return new PropMover
            {
                Mesh = context.Meshes.Get(vehicle.model, request.Snap),
                From = link.Start + link.Direction * request.From,
                End = link.Start + link.Direction * request.End,
                Speed = vehicle.speed * context.Scale,
                Phase = PropHash.Unit(seed, index, 11),
                Scale = context.MoverScale(context.Config.exaggeration.vehicle) * vehicle.scale,
                Lateral = vehicle.lateral * context.Scale,
                Altitude = vehicle.altitude,
                IsFree = false,
            };
        }
    }
}
