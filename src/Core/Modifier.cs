namespace GS.Core
{
    public sealed class Modifier
    {
        public Modifier(string source, string targetRecipeId, double multiplier, double addend)
        {
            Source = source;
            TargetRecipeId = targetRecipeId;
            Multiplier = multiplier;
            Addend = addend;
        }

        public string Source { get; }

        public string TargetRecipeId { get; }

        public double Multiplier { get; }

        public double Addend { get; }
    }
}
