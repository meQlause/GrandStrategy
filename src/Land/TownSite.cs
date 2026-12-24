namespace GS.Land
{
    public readonly struct TownSite
    {
        public TownSite(int cell, double birth, int cityIndex)
        {
            Cell = cell;
            Birth = birth;
            CityIndex = cityIndex;
        }

        public int Cell { get; }

        public double Birth { get; }

        public int CityIndex { get; }

        public bool IsReal => CityIndex >= 0;
    }
}
