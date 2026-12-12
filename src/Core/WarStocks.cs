namespace GS.Core
{
    public sealed class WarStocks
    {
        public WarStocks(string troops, string equipment, string ammo, string fuel)
        {
            TroopsId = troops;
            EquipmentId = equipment;
            AmmoId = ammo;
            FuelId = fuel;
        }

        public string TroopsId { get; }

        public string EquipmentId { get; }

        public string AmmoId { get; }

        public string FuelId { get; }
    }
}
