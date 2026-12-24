using System.Collections.Generic;

namespace GS.Sim
{
    public sealed class ProvinceCard
    {
        internal ProvinceCard(string provinceId, ProvinceProfileReading profile)
        {
            ProvinceId = provinceId;
            Profile = profile;
        }

        public string ProvinceId { get; }

        public ProvinceProfileReading Profile { get; }

        public string HomeId { get; internal set; } = string.Empty;

        public string OwnerId { get; internal set; } = string.Empty;

        public string ControllerId { get; internal set; } = string.Empty;

        public string Terrain { get; internal set; } = string.Empty;

        public string Latitude { get; internal set; } = string.Empty;

        public bool IsCoastal { get; internal set; }

        public string FocusId { get; internal set; } = string.Empty;

        public double People { get; internal set; }

        public double IncomePerPerson { get; internal set; }

        public double Output { get; internal set; }

        public double Separatism { get; internal set; }

        public double SeparatismAlarm { get; internal set; }

        public IReadOnlyDictionary<string, double> Damage { get; internal set; } = new Dictionary<string, double>();

        public IReadOnlyDictionary<string, double> Production { get; internal set; } = new Dictionary<string, double>();

        public bool CanIntegrate { get; internal set; }

        public bool IsOccupied => OwnerId != ControllerId;

        public bool IsAnnexed => OwnerId != HomeId;
    }
}
