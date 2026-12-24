using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GS.Unity.Map
{
    internal sealed class CivilTowns
    {
        private const float MiddleScreen = 0.1f;

        private readonly CivilCatalog _catalog = CivilCatalog.Load();
        private readonly Dictionary<string, CivilTown> _towns = new Dictionary<string, CivilTown>();
        private readonly KitConfig _config;
        private readonly CivilMaterials _materials;

        public CivilTowns(KitConfig config, UnitStyleConfig style)
        {
            _config = config;
            _materials = new CivilMaterials(_catalog, style, null);
        }

        public CivilTown Find(string key, int tier)
        {
            if (!_towns.TryGetValue(key, out CivilTown town))
            {
                town = Create(_catalog.Named(key), tier);
                _towns[key] = town;
            }

            return town;
        }

        private CivilTown Create(CivilEntry entry, int tier)
        {
            if (entry == null)
            {
                return null;
            }

            entry.length = _config.scatter.blockSize;
            int rings = _config.scatter.cityRings[Mathf.Clamp(tier, 0, _config.scatter.cityRings.Length - 1)];
            List<ScatterSpot> spots = ScatterLayout.Rings(rings, _config.scatter.blockSize);
            var town = new CivilTown(entry.id);
            for (int lod = 0; lod < UnitModel.LodCount; lod++)
            {
                PropMesh block = CivilLibrary.LoadLod(entry, lod);
                if (block == null)
                {
                    return null;
                }

                town.Meshes[lod] = ScatterMesh.Build(block, spots, entry.id + "_town" + lod);
                town.Materials[lod] = CityMaterial(entry, lod);
            }

            return town;
        }

        private Material CityMaterial(CivilEntry entry, int lod)
        {
            Material material = _materials.Create(entry, (lod, CivilGround.Fixed));
            material.SetFloat("_Scatter", (float)CivilScatterKind.City);
            material.SetFloat("_SeaCut", _config.heightSeaCut);
            material.SetFloat("_RegionTint", _config.city.regionTint);
            material.SetFloat("_Soft", _config.city.softness);
            return material;
        }

        public GameObject Spawn(CivilTown town, Transform parent, Material[] materials)
        {
            var root = new GameObject(town.Name, typeof(LODGroup));
            root.transform.SetParent(parent, false);
            float[] screens = { _config.city.lod0Screen, MiddleScreen, _config.city.lod1Screen };
            var levels = new LOD[UnitModel.LodCount];
            for (int lod = 0; lod < levels.Length; lod++)
            {
                var child = new GameObject("lod" + lod, typeof(MeshFilter), typeof(MeshRenderer));
                child.transform.SetParent(root.transform, false);
                child.GetComponent<MeshFilter>().sharedMesh = town.Meshes[lod];
                var renderer = child.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = materials[lod];
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                levels[lod] = new LOD(screens[lod], new Renderer[] { renderer });
            }

            var group = root.GetComponent<LODGroup>();
            group.SetLODs(levels);
            group.RecalculateBounds();
            return root;
        }
    }

    internal sealed class CivilTown
    {
        public CivilTown(string name)
        {
            Name = name;
        }

        public string Name { get; }
        public Mesh[] Meshes { get; } = new Mesh[UnitModel.LodCount];
        public Material[] Materials { get; } = new Material[UnitModel.LodCount];
    }

    internal enum CivilScatterKind
    {
        None = 0,
        City = 1,
        Forest = 2,
    }
}
