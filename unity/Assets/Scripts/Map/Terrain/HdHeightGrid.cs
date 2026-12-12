using System;

namespace GS.Unity.Map
{
    public sealed class HdHeightGrid
    {
        private readonly ushort[] _raw;

        public HdHeightGrid(byte[] bytes, int level)
        {
            Level = level;
            Columns = HdTileFormat.TilesU(level) * HdTileFormat.CellsPerTile + 1;
            Rows = HdTileFormat.TilesV(level) * HdTileFormat.CellsPerTile + 1;
            _raw = new ushort[Columns * Rows];
            if (bytes.Length != _raw.Length * sizeof(ushort))
            {
                throw new ArgumentException($"Height grid L{level} has {bytes.Length} bytes");
            }

            Buffer.BlockCopy(bytes, 0, _raw, 0, bytes.Length);
        }

        public int Level { get; }
        public int Columns { get; }
        public int Rows { get; }

        public float Meters(int column, int row)
        {
            return _raw[row * Columns + column] * HdTileFormat.HeightStepMeters + HdTileFormat.HeightOffsetMeters;
        }
    }
}
