using System;

namespace GS.Land
{
    public sealed class LandSurvey
    {
        private readonly ushort[] _provinces;
        private readonly byte[] _built;
        private readonly byte[] _harsh;
        private readonly byte[] _appeal;

        public LandSurvey(int width, ushort[] provinces, byte[] built, LandGround ground)
        {
            _provinces = provinces ?? throw new ArgumentNullException(nameof(provinces));
            _built = built ?? throw new ArgumentNullException(nameof(built));
            _harsh = ground.Harsh;
            _appeal = ground.Appeal;
            Width = width;
            Height = provinces.Length / width;
        }

        public int Width { get; }

        public int Height { get; }

        public int CellCount => _provinces.Length;

        public int ProvinceAt(int cell) => _provinces[cell];

        public int BuiltAt(int cell) => _built[cell];

        public int HarshAt(int cell) => _harsh[cell];

        public int AppealAt(int cell) => _appeal[cell];

        public int Shift(int cell, int cols, int rows)
        {
            int col = (cell % Width) + cols;
            int row = (cell / Width) + rows;
            return col < 0 || row < 0 || col >= Width || row >= Height ? -1 : (row * Width) + col;
        }
    }
}
