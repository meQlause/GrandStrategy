using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CivilSkin : IPropSkin
    {
        private readonly PropMesh[] _lods;
        private readonly CivilMaterials _materials;
        private readonly CivilEntry _entry;
        private readonly Dictionary<(int, CivilGround), Material> _cache =
            new Dictionary<(int, CivilGround), Material>();

        public CivilSkin(CivilEntry entry, PropMesh[] lods, CivilMaterials materials)
        {
            _entry = entry;
            _lods = lods;
            _materials = materials;
        }

        public bool HasCranes => System.Array.IndexOf(_entry.parts, "gantry_crane") >= 0;

        public int LodAt(Matrix4x4 world, LodView view)
        {
            var position = new Vector3(world.m03, world.m13, world.m23);
            float length = _entry.length * new Vector3(world.m00, world.m10, world.m20).magnitude;
            int index = _materials.LodRule.IndexFor(length / view.WorldPerPixel(_materials.LodRule, position));
            return Mathf.Min(index, _lods.Length - 1);
        }

        public PropBody Body(int lod, Material kit) => new PropBody(_lods[lod], Material(lod, kit));

        private Material Material(int lod, Material kit)
        {
            var key = (lod, _materials.GroundOf(kit));
            if (!_cache.TryGetValue(key, out Material material))
            {
                material = _materials.Create(_entry, key);
                _cache[key] = material;
            }

            return material;
        }
    }

    internal enum CivilGround
    {
        Origin = 0,
        Fixed = 1,
        Drape = 2,
    }
}
