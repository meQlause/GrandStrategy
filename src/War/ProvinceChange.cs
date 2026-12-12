namespace GS.War
{
    public sealed class ProvinceChange
    {
        public ProvinceChange(string provinceId, string fromId, string toId)
        {
            ProvinceId = provinceId;
            FromId = fromId;
            ToId = toId;
        }

        public string ProvinceId { get; }

        public string FromId { get; }

        public string ToId { get; }
    }
}
