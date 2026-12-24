namespace GS.Sim
{
    public sealed partial class Simulation
    {
        public CollapseReading ReadCollapse(string countryId) => _collapse.Read(countryId);
    }
}
