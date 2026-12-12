using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class PlanContext
    {
        public MapAssetsConfig Config { get; set; }
        public MapProfile Profile { get; set; }
        public MapState State { get; set; }
        public PropTerrain Terrain { get; set; }
        public PropMeshes Meshes { get; set; }
        public UnitLibrary Units { get; set; }
        public PropMaterials Materials { get; set; }
        public PropBatch Statics { get; set; }
        public PropRegistry Registry { get; set; }
        public ForestField Field { get; set; }
        public PropMesh DecalMesh { get; set; }
        public CityStyles Styles { get; set; }
        public FutureStyleRule Future { get; set; }
        public Occupancy Occupancy { get; set; }
        public AuditLog Audit { get; set; }
        public float[] TierRadius { get; set; }
        public float Scale { get; set; }
        public float Radius { get; set; }
        public Vector3 Target { get; set; }
        public int Level { get; set; }

        public float MoverScale(float category)
        {
            return Scale * Config.levels[Level].moverScale * category;
        }
    }
}
