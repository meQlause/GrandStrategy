using Expectations = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.Aspiration>;
using Levels = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Society
{
    internal sealed class Appraisal
    {
        public Appraisal(Levels levels, Expectations expectations)
        {
            Levels = levels;
            Expectations = expectations;
        }

        public Levels Levels { get; }

        public Expectations Expectations { get; }
    }
}
