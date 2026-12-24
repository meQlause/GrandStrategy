using GS.Research;

namespace GS.Sim
{
    public sealed partial class PlayerDesk
    {
        public bool SetResearchFocus(string id, string branchId, TechFocus focus) =>
            Order(PlayerCommandKind.ResearchFocus, id, branchId, (int)focus);

        public bool SetResearchGoal(string id, string techId) =>
            Order(PlayerCommandKind.ResearchGoal, id, techId ?? string.Empty, 0);

        public bool SetResearchDesign(string id, string techId, int direction) =>
            Order(PlayerCommandKind.ResearchDesign, id, techId, direction);

        internal bool ApplyResearch(PlayerCommand command)
        {
            TechDesk? desk = _models.Research?.Tech;
            if (desk == null || !_models.ById.ContainsKey(command.CountryId))
            {
                return false;
            }

            TechState state = _models.Research!.State(command.CountryId).Tech!;
            switch (command.Kind)
            {
                case PlayerCommandKind.ResearchFocus:
                    return desk.Engine.SetFocus(state, command.TargetId, command.Tier);
                case PlayerCommandKind.ResearchGoal:
                    return desk.Engine.SetGoal(state, desk.Engine.Tree.IndexOf(command.TargetId));
                default:
                    return desk.Engine.Plan(state, command.TargetId, command.Tier);
            }
        }

        private bool Order(PlayerCommandKind kind, string id, string target, int value)
        {
            var command = new PlayerCommand
            {
                Week = _week(),
                Kind = kind,
                CountryId = id,
                TargetId = target,
                Tier = value,
            };
            return RecordIf(ApplyResearch(command), command);
        }
    }
}
