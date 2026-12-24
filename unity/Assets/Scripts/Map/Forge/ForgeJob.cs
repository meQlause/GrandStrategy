using System;

namespace GS.Unity.Map
{
    internal abstract class ForgeJob
    {
        public Exception Fault { get; set; }

        public abstract void Work(ForgeTools tools);

        public abstract void Finish();
    }
}
