using GS.Land;
using UnityEngine;

namespace GS.Unity.Map
{
    internal static class LandSurveyor
    {
        private static readonly string[] Planes = { "_CoverA", "_CoverB", "_Shade", "_Terrain", "_Ink" };

        public static Color32[] Read(LandSurveyConfig config, int width, int height)
        {
            var shader = Resources.Load<Shader>("Map/AtlasLandSurvey");
            var climate = Resources.Load<Texture2D>("Map/world_climate");
            if (shader == null || climate == null)
            {
                return null;
            }

            var material = new Material(shader);
            for (int plane = 0; plane < Planes.Length; plane++)
            {
                material.SetTexture(Planes[plane], Resources.Load<Texture2D>("Map/hd/L0_" + plane));
            }

            material.SetTexture("_ClimateTex", climate);
            Push(material, config);
            Color32[] pixels = Capture(material, width, height);
            Object.Destroy(material);
            return pixels;
        }

        public static LandSurvey Build(Color32[] pixels, ushort[] provinces, int width)
        {
            var built = new byte[pixels.Length];
            var harsh = new byte[pixels.Length];
            var appeal = new byte[pixels.Length];
            for (int cell = 0; cell < pixels.Length; cell++)
            {
                built[cell] = pixels[cell].r;
                harsh[cell] = pixels[cell].g;
                appeal[cell] = pixels[cell].b;
            }

            return new LandSurvey(width, provinces, built, new LandGround(harsh, appeal));
        }

        private static void Push(Material material, LandSurveyConfig config)
        {
            material.SetVector(
                "_SurveyA",
                new Vector4(config.slopeFrom, config.slopeTo, config.snowFrom, config.snowTo)
            );
            material.SetVector(
                "_SurveyB",
                new Vector4(config.bareWeight, config.wetWeight, config.lakeFrom, config.coldWeight)
            );
            material.SetVector(
                "_SurveyC",
                new Vector4(config.coldFrom, config.coldTo, config.coastWeight, config.riverWeight)
            );
            material.SetFloat("_SurveyCrop", config.cropWeight);
        }

        private static Color32[] Capture(Material material, int width, int height)
        {
            var linear = RenderTextureReadWrite.Linear;
            var target = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32, linear);
            Graphics.Blit(null, target, material);
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = target;
            var image = new Texture2D(width, height, TextureFormat.RGBA32, false, true);
            image.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
            RenderTexture.active = previous;
            Color32[] pixels = image.GetPixels32();
            Object.Destroy(image);
            target.Release();
            return pixels;
        }
    }
}
