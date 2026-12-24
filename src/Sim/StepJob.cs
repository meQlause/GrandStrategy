using System.Threading;
using GS.Core;

namespace GS.Sim
{
    internal sealed class StepJob
    {
        public StepJob(WorldStep source, long endWeek, int branch, CancellationToken token)
        {
            Source = source;
            EndWeek = endWeek;
            Branch = branch;
            Token = token;
        }

        public bool IsYear => EndWeek % TickScheduler.WeeksPerYear == 0;

        public WorldStep Source { get; }

        public long EndWeek { get; }

        public int Branch { get; }

        public CancellationToken Token { get; }
    }
}
