namespace GS.Data
{
    public sealed class ProvinceClassBand
    {
        public ProvinceClassBand(string id, double min)
        {
            ClassId = id;
            Min = min;
        }

        public string ClassId { get; }

        public double Min { get; }
    }
}
