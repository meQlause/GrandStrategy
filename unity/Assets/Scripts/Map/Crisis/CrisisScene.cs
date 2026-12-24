using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisScene
    {
        private const float Gone = 0.01f;

        private readonly List<CrisisPart> _parts = new List<CrisisPart>();
        private readonly CrisisPaceConfig _pace;

        public CrisisScene(CrisisCase item, CrisisTools tools)
        {
            Case = item;
            Seed = CrisisHash.From(item.Key);
            _pace = tools.Config.pace;
            Home = tools.Places.Locate(item);
            Spot = Home;
            Country = tools.Places.IndexOf(item.CountryId);
            Reach = item.ProvinceId.Length > 0 ? tools.Places.ReachOf(item.ProvinceId) : 1f;
            ColorUtility.TryParseHtmlString(item.Scene.color, out Color tint);
            Tint = tint;
            foreach (CrisisPartConfig part in item.Scene.parts)
            {
                _parts.Add(CrisisPart.Create(part, this, tools));
            }
        }

        public CrisisCase Case { get; set; }
        public int Seed { get; }
        public int Country { get; }
        public float Reach { get; }
        public Color Tint { get; }
        public Vector2 Home { get; }
        public Vector2 Spot { get; set; }
        public List<WarLine> Lines { get; } = new List<WarLine>();
        public CrisisTown Town { get; set; }
        public float Square { get; set; }
        public float CampSpan { get; set; }
        public float Power { get; private set; }
        public float Progress { get; private set; }
        public float Tilt { get; private set; }
        public float PulseTimer { get; set; }
        public bool IsPlaced { get; set; }
        public bool HasStreets { get; set; }
        public bool IsOver { get; set; }
        public bool IsGone => IsOver && Power < Gone;
        public IReadOnlyList<CrisisPart> Parts => _parts;

        public void Update(float delta, float week)
        {
            float left = Case.LeftAt(week);
            float target = IsOver ? 0f : Case.Severity * Mathf.Lerp(0.3f, 1f, left);
            float seconds = target > Power ? _pace.growSeconds : _pace.fadeSeconds;
            Power = Mathf.MoveTowards(Power, target, delta / seconds);
            Progress = Mathf.MoveTowards(Progress, IsOver ? 1f : 1f - left, delta / _pace.growSeconds);
            Tilt = Mathf.Lerp(Tilt, Case.Tilt, WarView.Damp(1f, delta));
        }

        public void Jump(float week)
        {
            float left = Case.LeftAt(week);
            Progress = 1f - left;
            Power = Case.Severity * Mathf.Lerp(0.3f, 1f, left);
            Tilt = Case.Tilt;
        }
    }
}
