namespace GS.Sim
{
    public sealed partial class Simulation
    {
        public CollapseReading ReadCollapse(string countryId) => _collapse.Read(countryId);

        private void WatchCollapses()
        {
            _secession.IsCollapsing = _collapse.IsCollapsing;
            _actors.IsCollapsing = _collapse.IsCollapsing;
            _player.Choices.IsCollapsing = _collapse.IsCollapsing;
        }
    }
}
