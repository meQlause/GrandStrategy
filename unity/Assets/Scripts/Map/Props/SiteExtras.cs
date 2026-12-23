using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class SiteExtras
    {
        private readonly PlanContext _context;
        private readonly ChimneyFinder _chimneys = new ChimneyFinder();

        public SiteExtras(PlanContext context)
        {
            _context = context;
        }

        public void Attach(MapSite site, PropMesh mesh, SitePlacement place, float scale)
        {
            AttachPlumes(site, mesh, place, scale);
            MapCrane crane = site.crane;
            bool isBuiltIn = mesh.Skin != null && mesh.Skin.HasCranes;
            PropMesh craneMesh = crane.count > 0 && !isBuiltIn ? _context.Meshes.Get(crane.model) : null;
            for (int index = 0; craneMesh != null && index < crane.count; index++)
            {
                Quaternion turn = Quaternion.Euler(0f, place.Yaw, 0f);
                Vector3 origin = place.Position + turn * new Vector3(0f, 0f, crane.offsetZ * scale);
                origin.y = place.PadHeight;
                _context.Audit?.Record(origin, false, "crane");
                _context.Registry.Cranes.Add(
                    new PropCrane
                    {
                        Mesh = craneMesh,
                        Origin = origin,
                        Yaw = place.Yaw,
                        Span = crane.span * scale,
                        Speed = crane.speed,
                        Phase = index / (float)crane.count,
                        Scale = scale,
                    }
                );
            }
        }

        public void Register(MapSite site, SitePlacement place, SpawnInfo info, float scale)
        {
            var hub = new PropHub
            {
                Position = place.Position,
                Direction = place.Direction,
                Front = place.Position + place.Direction * (site.quay * scale),
                Scale = scale,
                Footprint = site.footprint * scale,
                Seed = info.Seed,
                CountryId = info.CountryId,
            };
            if (site.role == "port")
            {
                _context.Registry.Ports.Add(hub);
                _context.Audit?.Quays.Add(hub.Front);
            }
            else if (site.role == "airport")
            {
                _context.Registry.Airports.Add(hub);
            }

            UnitSpawner.Spawn(_context, site, hub, info);
        }

        public void EmitGround(MapSite site, SitePlacement place, float scale)
        {
            MapPlumeStyle style = PlumeStyles.Find(_context.Config, site.plume);
            if (style == null || _context.Registry.Emitters.Count >= _context.Profile.maxPlumes)
            {
                return;
            }

            float ground = _context.Terrain.Height(place.Position.x, place.Position.z);
            _context.Registry.Emitters.Add(
                new PropEmitter
                {
                    Position = new Vector3(place.Position.x, ground, place.Position.z),
                    Style = style,
                    Scale = scale,
                    Seed = _context.Registry.Emitters.Count,
                }
            );
        }

        private void AttachPlumes(MapSite site, PropMesh mesh, SitePlacement place, float scale)
        {
            MapPlumeStyle style = PlumeStyles.Find(_context.Config, site.plume);
            if (style == null)
            {
                return;
            }

            List<Vector3> anchors = _chimneys.Find(mesh, site.chimneyTop);
            Quaternion turn = Quaternion.Euler(0f, place.Yaw, 0f);
            float ground = place.HasPad ? place.PadHeight : _context.Terrain.Height(place.Position.x, place.Position.z);
            foreach (Vector3 anchor in anchors)
            {
                if (_context.Registry.Emitters.Count >= _context.Profile.maxPlumes)
                {
                    return;
                }

                Vector3 world = place.Position + turn * (anchor * scale);
                world.y = ground + anchor.y * scale;
                _context.Registry.Emitters.Add(
                    new PropEmitter
                    {
                        Position = world,
                        Style = style,
                        Scale = scale,
                        Seed = _context.Registry.Emitters.Count,
                    }
                );
            }
        }
    }
}
