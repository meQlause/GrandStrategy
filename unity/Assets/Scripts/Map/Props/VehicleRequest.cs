using GS.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal readonly struct VehicleRequest
    {
        public VehicleRequest(CityLink link, MapNetwork network, Vector2 window, CountrySnapshot snap)
        {
            Link = link;
            Network = network;
            From = Mathf.Clamp(window.x, 0f, link.Length);
            End = Mathf.Clamp(window.y, 0f, link.Length);
            Snap = snap;
        }

        public CityLink Link { get; }
        public MapNetwork Network { get; }
        public float From { get; }
        public float End { get; }
        public CountrySnapshot Snap { get; }
    }
}
