using GS.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class TurbineSpawner
    {
        private readonly PlanContext _context;

        public TurbineSpawner(PlanContext context)
        {
            _context = context;
        }

        public bool Spawn(MapSite site, SitePlacement place, float scale, CountrySnapshot snap)
        {
            PropMesh tower = _context.Meshes.Get(site.model, snap);
            PropMesh rotor = _context.Meshes.Get(site.rotor, snap);
            if (tower == null || rotor == null)
            {
                return false;
            }

            var spec = new TurbineSpec
            {
                Tower = tower,
                Rotor = rotor,
                Yaw = place.Yaw,
                Scale = scale,
                IsSea = site.kind == "sea",
                Name = site.id,
            };
            int columns = Mathf.CeilToInt(Mathf.Sqrt(site.cluster));
            float spacing = site.footprint * scale * 2f / columns;
            Quaternion turn = Quaternion.Euler(0f, place.Yaw, 0f);
            int placed = 0;
            for (int index = 0; index < site.cluster; index++)
            {
                float column = index % columns - (columns - 1) * 0.5f;
                float row = index / columns - (columns - 1) * 0.5f;
                Vector3 point = place.Position + turn * new Vector3(column, 0f, row) * spacing;
                placed += Place(spec, point) ? 1 : 0;
            }

            return placed > 0;
        }

        private bool Place(TurbineSpec spec, Vector3 point)
        {
            float clearance = spec.Tower.Radius * spec.Scale * 2f;
            PropTerrain terrain = _context.Terrain;
            bool fits = spec.IsSea
                ? terrain.IsSeaClear(point.x, point.z, clearance)
                : terrain.IsLandClear(point.x, point.z, clearance);
            if (!fits)
            {
                return false;
            }

            float baseY = spec.IsSea ? _context.Config.anim.waterLift : terrain.Height(point.x, point.z);
            var origin = new Vector3(point.x, baseY, point.z);
            Matrix4x4 world = Matrix4x4.TRS(origin, Quaternion.Euler(0f, spec.Yaw, 0f), Vector3.one * spec.Scale);
            _context.Statics.Add(spec.Tower, _context.Materials.Free, world);
            _context.Registry.Rotors.Add(
                new PropRotor
                {
                    Mesh = spec.Rotor,
                    Hub = origin + Vector3.up * (spec.Tower.Height * spec.Scale),
                    Yaw = spec.Yaw,
                    Scale = spec.Scale,
                    Phase = PropHash.Unit((int)(point.x * 100f), (int)(point.z * 100f), 17) * Mathf.PI * 2f,
                }
            );
            _context.Audit?.Record(origin, spec.IsSea, spec.Name);
            return true;
        }
    }
}
