using GS.Sim;

namespace GS.Unity.Map
{
    internal readonly struct SpawnInfo
    {
        public SpawnInfo(CountrySnapshot snap, string countryId, float fraction, int seed)
        {
            Snap = snap;
            CountryId = countryId;
            Fraction = fraction;
            Seed = seed;
        }

        public CountrySnapshot Snap { get; }
        public string CountryId { get; }
        public float Fraction { get; }
        public int Seed { get; }
    }
}
