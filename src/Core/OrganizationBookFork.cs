namespace GS.Core
{
    public sealed partial class OrganizationBook
    {
        protected internal override void Rewire(ForkMap map)
        {
            _organizations = map.Copy(_organizations, list => list.ConvertAll(item => map.Fork(item)));
            _cooldowns = map.Copy(_cooldowns);
            OrganizationDissolved = null;
        }
    }
}
