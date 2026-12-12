namespace GS.Core
{
    public sealed class ForceRules
    {
        public ForceRules(double equipmentPerTroop, double unequippedPower, double wearPerStrength)
        {
            EquipmentPerTroop = equipmentPerTroop;
            UnequippedPower = unequippedPower;
            WearPerStrength = wearPerStrength;
        }

        public double EquipmentPerTroop { get; }

        public double UnequippedPower { get; }

        public double WearPerStrength { get; }
    }
}
