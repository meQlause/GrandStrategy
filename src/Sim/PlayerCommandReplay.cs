using GS.Core;

namespace GS.Sim
{
    internal static class PlayerCommandReplay
    {
        public static void Apply(PlayerDesk player, PlayerCommand command)
        {
            switch (command.Kind)
            {
                case PlayerCommandKind.SetPlayer:
                    player.SetPlayerDirect(string.IsNullOrEmpty(command.CountryId) ? null : command.CountryId);
                    break;
                case PlayerCommandKind.ApplyPolicy:
                    player.ApplyPolicyInternal(command.CountryId, command.Steps, out _);
                    break;
                case PlayerCommandKind.ProvinceFocus:
                    player.SetFocusDirect(command.CountryId, command.TargetId, command.ExtraId);
                    break;
                case PlayerCommandKind.ProvinceIntegration:
                    player.SetIntegrationDirect(command.CountryId, command.TargetId, command.ExtraId);
                    break;
                default:
                    ApplyExtra(player, command);
                    break;
            }
        }

        public static PlayerCommand ForPlayer(long week, string? countryId) =>
            new PlayerCommand
            {
                Week = week,
                Kind = PlayerCommandKind.SetPlayer,
                CountryId = countryId ?? string.Empty,
            };

        public static PlayerCommand ForFocus(long week, string id, string prov, string focus) =>
            new PlayerCommand
            {
                Week = week,
                Kind = PlayerCommandKind.ProvinceFocus,
                CountryId = id,
                TargetId = prov,
                ExtraId = focus,
            };

        public static PlayerCommand ForIntegration(long week, string id, string prov, string policy) =>
            new PlayerCommand
            {
                Week = week,
                Kind = PlayerCommandKind.ProvinceIntegration,
                CountryId = id,
                TargetId = prov,
                ExtraId = policy,
            };

        public static PlayerCommand ForDiplomacy(long week, string id, DiplomacyMove move) =>
            new PlayerCommand
            {
                Week = week,
                Kind = PlayerCommandKind.ProposeDiplomacy,
                CountryId = id,
                TargetId = move.TargetId,
                Tier = (int)move.Kind,
                ExtraId = move.ExtraId ?? string.Empty,
            };

        public static PlayerCommand ForRespond(long week, string offerId, bool accept) =>
            new PlayerCommand
            {
                Week = week,
                Kind = PlayerCommandKind.RespondDiplomacy,
                TargetId = offerId,
                Flag = accept,
            };

        public static PlayerCommand ForResearch(long week, string id, string branch, int tier) =>
            new PlayerCommand
            {
                Week = week,
                Kind = PlayerCommandKind.ResearchDirection,
                CountryId = id,
                TargetId = branch,
                Tier = tier,
            };

        public static PlayerCommand ForWar(long week, PlayerCommandKind kind, string id, string target) =>
            new PlayerCommand
            {
                Week = week,
                Kind = kind,
                CountryId = id,
                TargetId = target,
            };

        public static PlayerCommand ForAuto(long week, string id, AdvisorDomain domain, bool enabled) =>
            new PlayerCommand
            {
                Week = week,
                Kind = PlayerCommandKind.SetAutomation,
                CountryId = id,
                Tier = (int)domain,
                Flag = enabled,
            };

        private static void ApplyExtra(PlayerDesk player, PlayerCommand command)
        {
            switch (command.Kind)
            {
                case PlayerCommandKind.ResearchDirection:
                    player.ChooseResearchDirect(command.CountryId, command.TargetId, command.Tier, command.ExtraId);
                    break;
                case PlayerCommandKind.ResearchFocus:
                case PlayerCommandKind.ResearchGoal:
                case PlayerCommandKind.ResearchDesign:
                    player.ApplyResearch(command);
                    break;
                case PlayerCommandKind.SetAutomation:
                    player.ApplyAutomationInternal(command.CountryId, (AdvisorDomain)command.Tier, command.Flag);
                    break;
                case PlayerCommandKind.RespondDiplomacy:
                    player.RespondDiplomacyDirect(command.TargetId, command.Flag);
                    break;
                case PlayerCommandKind.ProposeDiplomacy:
                    player.ProposeDiplomacyDirect(command.CountryId, MoveOf(command));
                    break;
                case PlayerCommandKind.DeclareWar:
                    player.DeclareWarDirect(command.CountryId, command.TargetId);
                    break;
                case PlayerCommandKind.OfferPeace:
                    player.OfferPeaceDirect(command.CountryId, command.TargetId);
                    break;
                default:
                    player.Choices.Replay(command);
                    break;
            }
        }

        private static DiplomacyMove MoveOf(PlayerCommand command)
        {
            string? extra = string.IsNullOrEmpty(command.ExtraId) ? null : command.ExtraId;
            return new DiplomacyMove((DiplomacyMoveKind)command.Tier, command.TargetId, extra);
        }
    }
}
