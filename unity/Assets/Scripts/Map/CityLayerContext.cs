using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CityLayerContext
    {
        public WorldMap25D Map { get; set; }
        public GameSession Session { get; set; }
        public KitAssets Assets { get; set; }
        public PropGrounding Grounding { get; set; }
        public GroundingSettings Settings { get; set; }
        public Transform Parent { get; set; }
        public Mesh DecalMesh { get; set; }
        public FutureStyleRule Future { get; set; }
        public MapState State { get; set; }
        public MapAssetsConfig MapConfig { get; set; }
        public ForestField Field { get; set; }
        public ViewCull Cull { get; set; }
    }
}
