using GS.Core;

namespace GS.Sim
{
    internal sealed class WeekCounter : Forkable
    {
        public long Now { get; private set; }

        public int Year => TickScheduler.Resolve(Now).Year;

        public void Advance() => Now++;
    }
}
