namespace GS.Sim
{
    public sealed class GroundReading
    {
        internal GroundReading(string provinceId, string homeId, string ownerId, string controllerId)
        {
            ProvinceId = provinceId;
            HomeId = homeId;
            OwnerId = ownerId;
            ControllerId = controllerId;
        }

        public string ProvinceId { get; }

        public string HomeId { get; }

        public string OwnerId { get; }

        public string ControllerId { get; }

        public bool IsOccupied => ControllerId != OwnerId;
    }
}
