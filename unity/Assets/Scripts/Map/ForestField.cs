using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class ForestField
    {
        private readonly Color32[] _pixels;
        private readonly int _width;
        private readonly int _height;

        private ForestField(Color32[] pixels, int width, int height)
        {
            _pixels = pixels;
            _width = width;
            _height = height;
        }

        public static ForestField Build(ForestKitConfig config)
        {
            var source = Resources.Load<Texture2D>("Map/hd/L0_0");
            var climate = Resources.Load<Texture2D>("Map/world_climate");
            var shader = Resources.Load<Shader>("Map/AtlasForestField");
            if (source == null || climate == null || shader == null)
            {
                return null;
            }

            var material = new Material(shader);
            material.SetTexture("_Lc0Tex", source);
            material.SetTexture("_ClimateTex", climate);
            material.SetFloat("_Mip", config.fieldMip);
            return new ForestField(Readback(material, config), config.fieldWidth, config.fieldHeight);
        }

        public Color32 At(float worldX, float worldZ)
        {
            int px = Mathf.Clamp((int)((worldX / WorldMap25D.MapWidth + 0.5f) * _width), 0, _width - 1);
            int py = Mathf.Clamp((int)((worldZ / WorldMap25D.MapHeight + 0.5f) * _height), 0, _height - 1);
            return _pixels[py * _width + px];
        }

        private static Color32[] Readback(Material material, ForestKitConfig config)
        {
            var target = new RenderTexture(
                config.fieldWidth,
                config.fieldHeight,
                0,
                RenderTextureFormat.ARGB32,
                RenderTextureReadWrite.Linear
            );
            Graphics.Blit(null, target, material);
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = target;
            var image = new Texture2D(config.fieldWidth, config.fieldHeight, TextureFormat.RGBA32, false, true);
            image.ReadPixels(new Rect(0f, 0f, config.fieldWidth, config.fieldHeight), 0, 0);
            RenderTexture.active = previous;
            Color32[] pixels = image.GetPixels32();
            Object.Destroy(image);
            target.Release();
            Object.Destroy(material);
            return pixels;
        }
    }
}
