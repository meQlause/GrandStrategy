using GS.Sim;

namespace GS.Unity.Map
{
    internal sealed class CrisisCase
    {
        public CrisisCase(string key, CrisisSceneConfig scene)
        {
            Key = key;
            Scene = scene;
        }

        public string Key { get; }
        public CrisisSceneConfig Scene { get; }
        public string CountryId { get; set; } = string.Empty;
        public string OtherId { get; set; } = string.Empty;
        public string ProvinceId { get; set; } = string.Empty;
        public float Severity { get; set; }
        public float Tilt { get; set; }
        public TroubleReading Trouble { get; set; }

        public string ChoiceId => Trouble != null ? Trouble.ChoiceId : string.Empty;

        public float LeftAt(double week) => Trouble != null ? (float)Trouble.LeftAt(week) : 1f;
    }
}
