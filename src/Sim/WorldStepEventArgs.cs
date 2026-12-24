using System;

namespace GS.Sim
{
    public sealed class WorldStepEventArgs : EventArgs
    {
        internal WorldStepEventArgs(WorldStep step)
        {
            Step = step;
        }

        public WorldStep Step { get; }
    }
}
