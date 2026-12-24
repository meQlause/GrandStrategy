namespace GS.Shapes
{
    internal sealed class PartSkin
    {
        private readonly Formula? _slot;
        private readonly Formula? _team;

        public PartSkin(Formula? slot, Formula? team)
        {
            _slot = slot;
            _team = team;
        }

        public ShapeSkin Over(ShapeSkin parent, ShapeScope scope)
        {
            int slot = _slot != null ? (int)_slot.Read(scope) : parent.Slot;
            float team = _team != null ? _team.Read(scope) : parent.Team;
            return new ShapeSkin(slot, team, 0f);
        }
    }
}
