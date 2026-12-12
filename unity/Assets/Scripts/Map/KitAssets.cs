using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class KitAssets
    {
        private const string ModelFolder = "Models/CityKit/";
        private const string Lod0Suffix = "_LOD0";
        private const string Lod1Suffix = "_LOD1";
        private const int DetailSlots = 16;
        private const float PropGrowth = 1.1f;

        private readonly Dictionary<string, GameObject> _cityPrefabs = new Dictionary<string, GameObject>();
        private readonly Shader _shader;
        private readonly Shader _decalShader;
        private readonly Texture2D _landCover;
        private readonly Texture2DArray _detailAlbedo;
        private readonly Texture2DArray _detailNormal;

        public KitAssets(KitConfig config)
        {
            Config = config;
            _shader = Resources.Load<Shader>("Map/AtlasKitLit");
            _decalShader = Resources.Load<Shader>("Map/AtlasKitDecal");
            _landCover = Resources.Load<Texture2D>("Map/hd/L0_0");
            _detailAlbedo = Resources.Load<Texture2DArray>("Map/Kit/prop_detail_albedo");
            _detailNormal = Resources.Load<Texture2DArray>("Map/Kit/prop_detail_normal");
            Shader.SetGlobalFloatArray("_PropDetailStrength", PadStrengths(config.detail.strengthById));
            ForestGroups = new ForestGroups(config.forest);
            LoadForestMeshes();
        }

        public KitConfig Config { get; }
        public ForestGroups ForestGroups { get; }
        public List<Mesh> ForestLod0 { get; } = new List<Mesh>();
        public List<Mesh> ForestLod1 { get; } = new List<Mesh>();

        public GameObject CityPrefab(string style, int tier)
        {
            string key =
                "city_" + style + "_" + Config.city.tierModels[Mathf.Clamp(tier, 0, Config.city.tierModels.Length - 1)];
            if (!_cityPrefabs.TryGetValue(key, out GameObject prefab))
            {
                prefab = Resources.Load<GameObject>(ModelFolder + key);
                _cityPrefabs[key] = prefab;
            }

            return prefab;
        }

        public Material CreateCityMaterial()
        {
            CityKitConfig city = Config.city;
            Material material = CreateMaterial(city.aoHeightKit, city.softness, city.regionTint);
            material.SetFloat("_Growth", 1f);
            return material;
        }

        public Material CreatePropMaterial(bool isFree)
        {
            CityKitConfig city = Config.city;
            Material material = CreateMaterial(city.aoHeightKit, city.softness, city.regionTint);
            material.SetFloat("_Growth", PropGrowth);
            if (isFree)
            {
                material.EnableKeyword("_KIT_FREE");
            }

            return material;
        }

        public Material CreateForestMaterial(bool isPlantation)
        {
            ForestKitConfig forest = Config.forest;
            Material material = CreateMaterial(forest.aoHeightKit, forest.softness, forest.regionTint);
            material.EnableKeyword("_KIT_FOREST");
            material.SetFloat("_BaseDark", forest.baseDark);
            ApplyCover(material, isPlantation);
            return material;
        }

        public Material CreateCityDecalMaterial()
        {
            return CreateDecal(Config.city.decal, false, false);
        }

        public Material CreateForestDecalMaterial(bool isPlantation)
        {
            return CreateDecal(Config.forest.floor, true, isPlantation);
        }

        public static Mesh FindLod(GameObject prefab, bool isHigh)
        {
            string suffix = isHigh ? Lod0Suffix : Lod1Suffix;
            foreach (MeshFilter filter in prefab.GetComponentsInChildren<MeshFilter>(true))
            {
                if (filter.name.EndsWith(suffix))
                {
                    return filter.sharedMesh;
                }
            }

            return null;
        }

        private static float[] PadStrengths(float[] source)
        {
            var padded = new float[DetailSlots];
            System.Array.Copy(source, padded, Mathf.Min(source.Length, DetailSlots));
            return padded;
        }

        private Material CreateMaterial(float aoHeight, float softness, float regionTint)
        {
            var material = new Material(_shader) { enableInstancing = true };
            material.SetFloat("_AoHeight", aoHeight);
            material.SetFloat("_Soft", softness);
            material.SetFloat("_SeaCut", Config.heightSeaCut);
            material.SetFloat("_RegionTint", regionTint);
            if (_detailAlbedo != null && _detailNormal != null)
            {
                material.EnableKeyword("_KIT_DETAIL");
                material.SetTexture("_PropDetailAlbedo", _detailAlbedo);
                material.SetTexture("_PropDetailNormal", _detailNormal);
                material.SetFloat("_DetailTiling", Config.detail.tiling);
                material.SetFloat("_DetailStrength", Config.detail.strength);
                material.SetFloat("_DetailNormal", Config.detail.normal);
            }

            return material;
        }

        private Material CreateDecal(KitDecalConfig decal, bool isForest, bool isPlantation)
        {
            var material = new Material(_decalShader) { enableInstancing = true };
            material.SetColor("_Tint", decal.tint);
            material.SetFloat("_Strength", decal.strength);
            material.SetFloat("_Softness", decal.softness);
            material.SetFloat("_EdgeNoise", decal.edgeNoise);
            material.SetFloat("_NoiseScale", decal.noiseScale);
            material.SetFloat("_Lift", decal.lift);
            material.SetFloat("_SeaCut", Config.heightSeaCut);
            material.SetFloat("_UrbanTiling", decal.tiling);
            material.SetFloat("_UrbanSlice", decal.slice);
            if (isForest)
            {
                material.EnableKeyword("_KIT_FOREST");
                ApplyCover(material, isPlantation);
            }

            return material;
        }

        private void ApplyCover(Material material, bool isPlantation)
        {
            ForestKitConfig forest = Config.forest;
            material.SetTexture("_LcTex", _landCover);
            material.SetVector("_CoverMask", isPlantation ? new Vector4(0f, 0f, 1f, 0f) : new Vector4(1f, 1f, 0f, 0f));
            material.SetVector("_CoverRange", new Vector4(forest.coverLow, forest.coverHigh, 1f, 0f));
        }

        private void LoadForestMeshes()
        {
            foreach (string name in ForestGroups.Names)
            {
                var prefab = Resources.Load<GameObject>(ModelFolder + name);
                ForestLod0.Add(prefab != null ? FindLod(prefab, true) : null);
                ForestLod1.Add(prefab != null ? FindLod(prefab, false) : null);
            }
        }
    }
}
