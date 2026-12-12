namespace GS.Actors
{
    public sealed class LeverMove
    {
        public LeverMove(string leverId, string role, string from, string target)
        {
            LeverId = leverId;
            Role = role;
            From = from;
            Target = target;
        }

        public string LeverId { get; }

        public string Role { get; }

        public string From { get; }

        public string Target { get; }
    }
}
