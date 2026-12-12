namespace GS.Core
{
    public sealed class LeverTerms
    {
        public LeverTerms(double cost, bool isDelayed, string role)
        {
            Cost = cost;
            IsDelayed = isDelayed;
            Role = role;
        }

        public double Cost { get; }

        public bool IsDelayed { get; }

        public string Role { get; }
    }
}
