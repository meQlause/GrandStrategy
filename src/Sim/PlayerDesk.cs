using System;
using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using Cmd = GS.Sim.PlayerCommandReplay;
using Kind = GS.Sim.PlayerCommandKind;
using Steps = System.Collections.Generic.IReadOnlyDictionary<string, int>;

namespace GS.Sim
{
    public sealed partial class PlayerDesk : Forkable
    {
        private ModelSet _models;
        private ActorStep _actors;
        private WeekCounter _week;
        private List<PlayerCommand> _commands = new List<PlayerCommand>();

        internal PlayerDesk(ModelSet models, ActorStep actors, WeekCounter week, RankingBook rankings)
        {
            _models = models;
            _actors = actors;
            _week = week;
            Hud = new HudDesk(models, actors, this, rankings);
            Choices = new PlayerChoices(models, actors, week, _commands);
        }

        public string? PlayerCountryId { get; private set; }

        public HudDesk Hud { get; private set; }

        public PlayerChoices Choices { get; private set; }

        public bool IsAutomated(string countryId, AdvisorDomain domain) =>
            _actors.Automation.IsAutomated(countryId, domain);

        public void SetAutomation(string countryId, AdvisorDomain domain, bool enabled)
        {
            _actors.Automation.SetAutomated(countryId, domain, enabled);
            _commands.Add(Cmd.ForAuto(_week.Now, countryId, domain, enabled));
        }

        public bool IsLeverOpen(string countryId, string target) =>
            _models.ById.ContainsKey(countryId) && EmergencyGate.IsOpen(_models, countryId, target);

        public PolicyPreview PreviewPolicy(string countryId, Steps changes)
        {
            Steps checkedChanges = changes ?? throw new ArgumentNullException(nameof(changes));
            if (!_models.ById.ContainsKey(countryId) || !_actors.TryGovernment(countryId, out Government? government))
            {
                return new PolicyPreview(0.0, 0.0, 0, 0);
            }

            checkedChanges = EmergencyGate.Allowed(_models, countryId, checkedChanges);
            PolicyRules rules = _models.Content.World.Politics.Actors.Policy;
            Steps current = _models.Finance.Policy(countryId).Steps;
            double direction = _models.Society.Read(countryId).Direction;
            double costScale = rules.CostScale.PowerAt(direction);
            int delay = (int)Math.Round(rules.DelayMonths.PowerAt(direction) * government!.Leader.DelayScale);
            (double raw, int maxDelay, int count) = AdvisorEngine.TallyChanges(rules, current, checkedChanges, delay);
            double discount = count > 1 ? rules.Packages.Discount : 1.0;
            return new PolicyPreview(raw * costScale * discount, government.Capital, maxDelay, count);
        }

        public bool ApplyPolicy(string countryId, Steps changes)
        {
            Steps checkedChanges = changes ?? throw new ArgumentNullException(nameof(changes));
            if (!ApplyPolicyInternal(countryId, checkedChanges, out Dictionary<string, int> valid))
            {
                return false;
            }

            var command = new PlayerCommand
            {
                Week = _week.Now,
                Kind = PlayerCommandKind.ApplyPolicy,
                CountryId = countryId,
            };
            foreach (KeyValuePair<string, int> item in valid)
            {
                command.Steps[item.Key] = item.Value;
            }

            _commands.Add(command);
            return true;
        }

        public AdvisorSuggestion? Advise(string countryId, AdvisorDomain? domain = null) =>
            AdvisorEngine.Advise(_models, _actors, countryId, domain);

        public bool DeclareWar(string id, string target) =>
            RecordIf(DeclareWarDirect(id, target), Cmd.ForWar(_week.Now, Kind.DeclareWar, id, target));

        public bool OfferPeace(string id, string target) =>
            RecordIf(OfferPeaceDirect(id, target), Cmd.ForWar(_week.Now, Kind.OfferPeace, id, target));

        internal IReadOnlyList<PlayerCommand> RecordedCommands() => _commands;

        internal IReadOnlyDictionary<string, LeverRange> LeverRanges() =>
            _models.Content.World.Politics.Actors.Policy.Levers.ToDictionary(item => item.Target, item => item.Range);

        internal void Replay(PlayerCommand command)
        {
            PlayerCommandReplay.Apply(this, command);
            _commands.Add(command);
        }

        internal void SetPlayer(string? id)
        {
            SetPlayerDirect(id);
            _commands.Add(PlayerCommandReplay.ForPlayer(_week.Now, id));
        }

        internal bool SetFocus(string id, string prov, string focus) =>
            RecordIf(SetFocusDirect(id, prov, focus), PlayerCommandReplay.ForFocus(_week.Now, id, prov, focus));

        internal bool SetIntegration(string id, string prov, string pol) =>
            RecordIf(SetIntegrationDirect(id, prov, pol), PlayerCommandReplay.ForIntegration(_week.Now, id, prov, pol));

        internal bool ProposeDiplomacy(string id, DiplomacyMove move) =>
            RecordIf(ProposeDiplomacyDirect(id, move), PlayerCommandReplay.ForDiplomacy(_week.Now, id, move));

        internal bool RespondDiplomacy(string id, bool accept) =>
            RecordIf(RespondDiplomacyDirect(id, accept), PlayerCommandReplay.ForRespond(_week.Now, id, accept));

        internal bool ChooseResearch(string id, string branch, int tier, string dir)
        {
            PlayerCommand cmd = PlayerCommandReplay.ForResearch(_week.Now, id, branch, tier);
            cmd.ExtraId = dir;
            return RecordIf(ChooseResearchDirect(id, branch, tier, dir), cmd);
        }

        internal void ApplyAutomationInternal(string countryId, AdvisorDomain domain, bool enabled) =>
            _actors.Automation.SetAutomated(countryId, domain, enabled);

        internal void SetPlayerDirect(string? countryId)
        {
            PlayerCountryId = countryId;
            _models.Diplomacy.SetPlayerCountry(countryId);
        }

        internal bool SetFocusDirect(string id, string prov, string focus) =>
            _models.Focus?.Override(id, prov, focus) ?? false;

        internal bool SetIntegrationDirect(string id, string prov, string policy) =>
            _actors.SetProvinceIntegration(id, prov, policy);

        internal bool ProposeDiplomacyDirect(string id, DiplomacyMove move) =>
            _actors.Diplomacy.ProposeDirect(id, move, _week.Year);

        internal bool RespondDiplomacyDirect(string offerId, bool accept) =>
            _actors.Diplomacy.RespondOffer(offerId, accept, _week.Year);

        internal bool ChooseResearchDirect(string id, string branch, int tier, string direction) =>
            _models.Research?.ChooseDirection(id, branch, tier, direction) ?? false;

        internal bool ApplyPolicyInternal(string countryId, Steps changes, out Dictionary<string, int> valid)
        {
            valid = new Dictionary<string, int>();
            PolicyPreview preview = PreviewPolicy(countryId, changes);
            if (!preview.CanAfford || !_actors.TryGovernment(countryId, out Government? government))
            {
                return false;
            }

            if (!government!.TrySpend(preview.TotalCost, CapitalReasons.Policy))
            {
                return false;
            }

            PolicyRules rules = _models.Content.World.Politics.Actors.Policy;
            Steps allowed = EmergencyGate.Allowed(_models, countryId, changes);
            valid = AdvisorEngine.ValidChanges(rules, _models.Finance.Policy(countryId).Steps, allowed);
            government.Queue.Add(new PolicyEdit(valid, null), preview.MaxDelayMonths);
            return true;
        }

        protected override void Rewire(ForkMap map)
        {
            ForkMap forks = map ?? throw new ArgumentNullException(nameof(map));
            _models = forks.Fork(_models);
            _actors = forks.Fork(_actors);
            _week = forks.Fork(_week);
            _commands = forks.Copy(_commands, list => list.ToList());
            Hud = forks.Fork(Hud);
            Choices = forks.Fork(Choices);
        }

        private bool RecordIf(bool applied, PlayerCommand command)
        {
            if (applied)
            {
                _commands.Add(command);
            }

            return applied;
        }
    }
}
