using System;
using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using Kind = GS.Sim.PlayerCommandKind;

namespace GS.Sim
{
    public sealed partial class PlayerChoices : Forkable
    {
        private ModelSet _models;
        private ActorStep _actors;
        private WeekCounter _week;
        private List<PlayerCommand> _commands;
        private long _lastCrisisChoice = long.MinValue / 2;

        internal PlayerChoices(ModelSet models, ActorStep actors, WeekCounter week, List<PlayerCommand> commands)
        {
            _models = models;
            _actors = actors;
            _week = week;
            _commands = commands;
        }

        public bool HoldsEvents { get; private set; }

        internal EventDesk? Events { get; set; }

        internal Func<string, bool> IsCollapsing { get; set; } = _ => false;

        public IReadOnlyList<WarOption> WarOptions(string countryId)
        {
            if (!_actors.TryGovernment(countryId, out Government? government) || !_models.IsLive(countryId))
            {
                return new List<WarOption>();
            }

            return _actors
                .War.PlayerMoves(_models.ById[countryId], _week.Year)
                .Select(item => new WarOption(item, government!.Capital, MoneyFor(item)))
                .ToList();
        }

        public IReadOnlyList<PeaceOffer> PeaceOffers(string countryId) =>
            _models.War.IsActive
                ? _models.War.Book.Offers.Where(offer => offer.TargetId == countryId).ToList()
                : new List<PeaceOffer>();

        public IReadOnlyList<CrisisChoiceOption> CrisisOptions(string countryId) =>
            CrisisCandidates(countryId).Select(item => new CrisisChoiceOption(item.Label.Subject, item.Cost)).ToList();

        public IReadOnlyList<PendingChoice> PendingEvents() => Events?.Pending(_week.Now) ?? new List<PendingChoice>();

        public bool TakeWarMove(string countryId, WarMove move) =>
            Record(TakeWarDirect(countryId, move), WarCommand(countryId, move));

        public bool AnswerPeace(string countryId, string proposerId, bool isAccepted)
        {
            PlayerCommand command = Flagged(Kind.AnswerPeace, countryId, proposerId, isAccepted);
            return Record(AnswerPeaceDirect(countryId, proposerId, isAccepted), command);
        }

        public bool ChooseCrisis(string countryId, string optionId) =>
            Record(ChooseCrisisDirect(countryId, optionId), Command(Kind.CrisisChoice, countryId, optionId));

        public bool ChooseEvent(string instanceId, string choiceId)
        {
            PlayerCommand command = Command(Kind.ChooseEvent, string.Empty, instanceId);
            command.ExtraId = choiceId;
            return Record(ChooseEventDirect(instanceId, choiceId), command);
        }

        public void HoldEvents(bool isHeld)
        {
            HoldsEvents = isHeld;
            _commands.Add(Flagged(Kind.HoldEvents, string.Empty, string.Empty, isHeld));
        }

        internal void Replay(PlayerCommand command)
        {
            string id = command.CountryId;
            switch (command.Kind)
            {
                case Kind.WarMove:
                    var terms = command.Flag ? PeaceTerms.KeepOccupied : PeaceTerms.StatusQuo;
                    TakeWarDirect(id, new WarMove((WarMoveKind)command.Tier, command.TargetId, terms));
                    break;
                case Kind.AnswerPeace:
                    AnswerPeaceDirect(id, command.TargetId, command.Flag);
                    break;
                case Kind.CrisisChoice:
                    ChooseCrisisDirect(id, command.TargetId);
                    break;
                case Kind.ChooseEvent:
                    ChooseEventDirect(command.TargetId, command.ExtraId);
                    break;
                case Kind.HoldEvents:
                    HoldsEvents = command.Flag;
                    break;
            }
        }

        protected override void Rewire(ForkMap map)
        {
            ForkMap forks = map ?? throw new ArgumentNullException(nameof(map));
            _models = forks.Fork(_models);
            _actors = forks.Fork(_actors);
            _week = forks.Fork(_week);
            _commands = forks.Copy(_commands, list => list.ToList());
            Events = forks.Fork(Events);
        }

        private double MoneyFor(Candidate candidate)
        {
            switch (candidate.Edit.War!.Kind)
            {
                case WarMoveKind.SendAid:
                    return _models.War.Rules.Aid.Package.Money;
                case WarMoveKind.ProxySupply:
                    return _models.War.Rules.Proxy.Money;
                default:
                    return 0.0;
            }
        }

        private bool TakeWarDirect(string countryId, WarMove move) =>
            _actors.TryGovernment(countryId, out _)
            && _models.IsLive(countryId)
            && _actors.War.TakePlayerMove(_models.ById[countryId], move, _week.Year);

        private bool AnswerPeaceDirect(string countryId, string proposerId, bool isAccepted)
        {
            PeaceOffer? offer = PeaceOffers(countryId).FirstOrDefault(item => item.ProposerId == proposerId);
            if (offer == null)
            {
                return false;
            }

            if (isAccepted)
            {
                var move = new WarMove(WarMoveKind.Accept, offer.ProposerId, offer.Terms);
                _models.War.SetYear(_week.Year);
                _models.War.Apply(move, countryId, new List<ScoreTerm>());
            }

            _models.War.Book.Withdraw(offer);
            return true;
        }

        private bool ChooseEventDirect(string instanceId, string choiceId) =>
            Events?.Choose(instanceId, choiceId, _week.Now) ?? false;

        private PlayerCommand Command(Kind kind, string countryId, string target) =>
            new PlayerCommand
            {
                Week = _week.Now,
                Kind = kind,
                CountryId = countryId,
                TargetId = target,
            };

        private PlayerCommand Flagged(Kind kind, string countryId, string target, bool isOn)
        {
            PlayerCommand command = Command(kind, countryId, target);
            command.Flag = isOn;
            return command;
        }

        private PlayerCommand WarCommand(string countryId, WarMove move)
        {
            bool isKeeping = move.Terms == PeaceTerms.KeepOccupied;
            PlayerCommand command = Flagged(Kind.WarMove, countryId, move.TargetId, isKeeping);
            command.Tier = (int)move.Kind;
            return command;
        }

        private bool Record(bool isApplied, PlayerCommand command)
        {
            if (isApplied)
            {
                _commands.Add(command);
            }

            return isApplied;
        }
    }
}
