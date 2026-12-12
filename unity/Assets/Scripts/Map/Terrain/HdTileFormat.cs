using UnityEngine;

namespace GS.Unity.Map
{
    public static class HdTileFormat
    {
        public const int PlaneCount = 5;
        public const int ShadePlane = 2;
        public const int HeaderBytes = 4;
        public const int TilesPerRowAtLevel1 = 16;
        public const int RowsAtLevel1 = 8;
        public const int CorePixels = 508;
        public const int TilePixels = 512;
        public const int CellsPerTile = 64;
        public const float HeightOffsetMeters = -10800f;
        public const float HeightStepMeters = 0.3f;

        public static TextureFormat Runtime =>
            SystemInfo.SupportsTextureFormat(TextureFormat.ASTC_6x6) ? TextureFormat.ASTC_6x6 : TextureFormat.DXT5;

        public static string FolderFor(TextureFormat format) => format == TextureFormat.ASTC_6x6 ? "astc" : "dxt";

        public static string ToUrl(string root)
        {
            string path = root.Replace('\\', '/');
            if (path.Contains("://"))
            {
                return path;
            }

            return path.Length > 1 && path[1] == ':' ? "file:///" + path : "file://" + path;
        }

        public static int Key(int level, int tileU, int tileV) => level * 4096 + tileU * 64 + tileV;

        public static int TilesU(int level) => TilesPerRowAtLevel1 << (level - 1);

        public static int TilesV(int level) => RowsAtLevel1 << (level - 1);
    }
}
