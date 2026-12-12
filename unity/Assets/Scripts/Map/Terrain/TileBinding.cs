using UnityEngine;

namespace GS.Unity.Map
{
    public readonly struct TileBinding
    {
        public TileBinding(Texture2D[] planes, Vector4 transform)
        {
            Planes = planes;
            Transform = transform;
        }

        public Texture2D[] Planes { get; }
        public Vector4 Transform { get; }

        public static Vector4 TransformFor(int level, int tileU, int tileV)
        {
            if (level == 0)
            {
                return new Vector4(1f, 1f, 0f, 0f);
            }

            int tilesU = HdTileFormat.TilesU(level);
            int tilesV = HdTileFormat.TilesV(level);
            float core = (float)HdTileFormat.CorePixels / HdTileFormat.TilePixels;
            float gutter = (HdTileFormat.TilePixels - HdTileFormat.CorePixels) * 0.5f / HdTileFormat.TilePixels;
            float scaleX = core * tilesU;
            float scaleY = core * tilesV;
            float vMin = 1f - (tileV + 1f) / tilesV;
            return new Vector4(scaleX, scaleY, gutter - tileU / (float)tilesU * scaleX, gutter - vMin * scaleY);
        }
    }
}
