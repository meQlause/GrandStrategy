using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisEntry
    {
        public CrisisEntry(CrisisCase item, bool isFresh)
        {
            Case = item;
            IsFresh = isFresh;
        }

        public CrisisCase Case { get; set; }
        public CrisisScene Scene { get; set; }
        public bool IsFresh { get; set; }
        public bool IsLive { get; set; }
        public bool IsOwn { get; set; }
        public bool IsOver { get; set; }
        public float Rank { get; set; }
        public Vector2 Spot => Scene.Spot;
    }
}
