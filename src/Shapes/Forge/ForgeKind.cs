namespace GS.Shapes
{
    public sealed class ForgeKind
    {
        public string Shape { get; internal set; } = string.Empty;
        public string Domain { get; internal set; } = string.Empty;
        public string Ladder { get; internal set; } = string.Empty;
        public float Length { get; internal set; }
        public bool IsMilitary { get; internal set; }
    }
}
