using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CivilWoods
    {
        private const int NearLod = 1;
        private const int FarLod = 2;

        private readonly CivilCatalog _catalog = CivilCatalog.Load();
        private readonly Dictionary<int, CivilWood> _woods = new Dictionary<int, CivilWood>();
        private readonly KitAssets _assets;
        private readonly CivilMaterials _materials;

        public CivilWoods(KitAssets assets, UnitStyleConfig style)
        {
            _assets = assets;
            _materials = new CivilMaterials(_catalog, style, null);
        }

        public CivilWood Find(int group)
        {
            if (!_woods.TryGetValue(group, out CivilWood wood))
            {
                wood = Create(group);
                _woods[group] = wood;
            }

            return wood;
        }

        private CivilWood Create(int group)
        {
            CivilEntry entry = _catalog.Named(_assets.ForestGroups.Names[group]);
            if (entry == null)
            {
                return null;
            }

            KitConfig config = _assets.Config;
            List<ScatterSpot> spots = ScatterLayout.Grid(
                config.scatter.clumpsPerSide,
                config.forest.tileKit,
                config.scatter.clumpJitter,
                group
            );
            PropMesh near = CivilLibrary.LoadLod(entry, NearLod);
            PropMesh far = CivilLibrary.LoadLod(entry, FarLod);
            if (near == null || far == null)
            {
                return null;
            }

            return new CivilWood
            {
                Near = ScatterMesh.Build(near, spots, entry.id + "_near"),
                Far = ScatterMesh.Build(far, spots, entry.id + "_far"),
                NearMaterial = ForestMaterial(entry, NearLod, group),
                FarMaterial = ForestMaterial(entry, FarLod, group),
            };
        }

        private Material ForestMaterial(CivilEntry entry, int lod, int group)
        {
            ForestKitConfig forest = _assets.Config.forest;
            Material material = _materials.Create(entry, (lod, CivilGround.Fixed));
            material.SetFloat("_Scatter", (float)CivilScatterKind.Forest);
            material.SetFloat("_RegionTint", forest.regionTint);
            material.SetFloat("_Soft", forest.softness);
            _assets.ApplyCover(material, _assets.ForestGroups.IsPlantation(group));
            return material;
        }
    }

    internal sealed class CivilWood
    {
        public Mesh Near { get; set; }
        public Mesh Far { get; set; }
        public Material NearMaterial { get; set; }
        public Material FarMaterial { get; set; }
    }
}
