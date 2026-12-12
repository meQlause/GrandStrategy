using System.Collections.Generic;

namespace GS.Actors
{
    public sealed class CandidateFilter
    {
        public CandidateFilter(bool isInCrisis, ISet<string>? partners)
        {
            IsInCrisis = isInCrisis;
            Partners = partners;
        }

        public bool IsInCrisis { get; }

        public ISet<string>? Partners { get; }
    }
}
