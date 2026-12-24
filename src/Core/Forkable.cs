namespace GS.Core
{
    public abstract class Forkable
    {
        internal Forkable Duplicate() => (Forkable)MemberwiseClone();

        protected internal virtual void Rewire(ForkMap map) => _ = map;
    }
}
