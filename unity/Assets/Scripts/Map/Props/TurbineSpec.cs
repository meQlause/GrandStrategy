namespace GS.Unity.Map
{
    internal sealed class TurbineSpec
    {
        public PropMesh Tower { get; set; }
        public PropMesh Rotor { get; set; }
        public float Yaw { get; set; }
        public float Scale { get; set; }
        public bool IsSea { get; set; }
        public string Name { get; set; }
    }
}
