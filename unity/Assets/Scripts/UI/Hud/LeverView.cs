using GS.Core;

namespace GS.Unity.UI
{
    internal sealed class LeverView
    {
        public LeverView(string target, LeverRange range, int currentStep)
        {
            Target = target;
            Range = range;
            CurrentStep = currentStep;
        }

        public string Target { get; }

        public LeverRange Range { get; }

        public int CurrentStep { get; }

        public string NameOf(int step) => Range.Names[step].Replace('_', ' ');
    }
}
