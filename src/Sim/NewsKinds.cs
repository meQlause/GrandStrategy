using System.Collections.Generic;

namespace GS.Sim
{
    public static class NewsKinds
    {
        public const string Event = "event";
        public const string Peace = "peace";
        public const string Pact = "pact";
        public const string War = "war";
        public const string Crisis = "crisis";

        public static IReadOnlyCollection<string> All { get; } = new[] { Event, Peace, Pact, War, Crisis };
    }
}
