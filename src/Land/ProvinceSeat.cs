namespace GS.Land
{
    public readonly struct ProvinceSeat
    {
        public ProvinceSeat(string provinceId, string homeId, double peopleShare)
        {
            ProvinceId = provinceId;
            HomeId = homeId;
            PeopleShare = peopleShare;
        }

        public string ProvinceId { get; }

        public string HomeId { get; }

        public double PeopleShare { get; }
    }
}
