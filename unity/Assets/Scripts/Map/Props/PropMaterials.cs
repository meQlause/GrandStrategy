using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class PropMaterials
    {
        private readonly float _snapKit;

        public PropMaterials(KitAssets assets, float snapKit, MapSiteDecal decal)
        {
            _snapKit = snapKit;
            Site = assets.CreatePropMaterial(false);
            Net = assets.CreatePropMaterial(false);
            Free = assets.CreatePropMaterial(true);
            Pad = assets.CreatePropMaterial(false);
            Pad.EnableKeyword("_KIT_PAD");
            Decal = CreateDecal(assets, decal);
            Plume = new Material(Resources.Load<Shader>("Map/AtlasPlume")) { enableInstancing = true };
        }

        public Material Site { get; }
        public Material Net { get; }
        public Material Free { get; }
        public Material Pad { get; }
        public Material Decal { get; }
        public Material Plume { get; }

        private static Material CreateDecal(KitAssets assets, MapSiteDecal decal)
        {
            var material = new Material(Resources.Load<Shader>("Map/AtlasKitDecal")) { enableInstancing = true };
            material.EnableKeyword("_KIT_SITE");
            material.SetColor("_Tint", new Color(decal.red, decal.green, decal.blue, 1f));
            material.SetFloat("_Strength", decal.strength);
            material.SetFloat("_Softness", decal.softness);
            material.SetFloat("_EdgeNoise", decal.edgeNoise);
            material.SetFloat("_NoiseScale", decal.noiseScale);
            material.SetFloat("_Shape", decal.squareness);
            material.SetFloat("_TerrainMix", decal.terrainMix);
            material.SetFloat("_Lift", decal.lift);
            material.SetFloat("_PadInner", decal.padInner);
            material.SetFloat("_ShoreFade", decal.shoreFade);
            material.SetFloat("_SeaCut", assets.Config.heightSeaCut);
            return material;
        }

        public void ApplyLevel(float scale)
        {
            Site.SetFloat("_SnapSize", _snapKit * scale);
            Net.SetFloat("_SnapSize", 0f);
            Free.SetFloat("_SnapSize", 0f);
            Pad.SetFloat("_SnapSize", 0f);
        }
    }
}
