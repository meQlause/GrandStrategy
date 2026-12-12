using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class PropHeightField
    {
        private static readonly int HeightTexId = Shader.PropertyToID("_PropHeightTex");
        private static readonly int HeightMapId = Shader.PropertyToID("_PropHeightMap");

        private readonly Texture2D _texture;

        public PropHeightField(TerrainSurface surface)
        {
            int cols = TerrainSurface.GridX + 1;
            int rows = TerrainSurface.GridZ + 1;
            var pixels = new Color[cols * rows];
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    pixels[row * cols + col] = new Color(surface.VertexHeight(col, row), 0f, 0f, 0f);
                }
            }

            _texture = new Texture2D(cols, rows, TextureFormat.RHalf, false, true)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
            };
            _texture.SetPixels(pixels);
            _texture.Apply(false, true);
        }

        public void Bind()
        {
            Shader.SetGlobalTexture(HeightTexId, _texture);
            Shader.SetGlobalVector(
                HeightMapId,
                new Vector4(
                    1f / WorldMap25D.MapWidth,
                    1f / WorldMap25D.MapHeight,
                    TerrainSurface.GridX,
                    TerrainSurface.GridZ
                )
            );
        }
    }
}
