using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Trade;

namespace GS.Sim
{
    internal sealed class MarketStep : Forkable
    {
        private readonly IReadOnlyList<Participant> _ghosts;
        private ModelSet _models;
        private List<Participant> _ghostBuffer;
        private List<Participant> _seatsBuffer = new List<Participant>();
        private List<Participant> _allBuffer = new List<Participant>();

        public MarketStep(ModelSet models, IReadOnlyList<Participant> ghosts)
        {
            _models = models;
            _ghosts = ghosts;
            _ghostBuffer = Fresh(ghosts);
        }

        public void Settle(IReadOnlyList<Country> live)
        {
            _seatsBuffer.Clear();
            for (int index = 0; index < live.Count; index++)
            {
                _seatsBuffer.Add(Seat(live[index]));
            }

            List<Participant> all = _seatsBuffer;
            if (_ghostBuffer.Count > 0)
            {
                _allBuffer.Clear();
                for (int index = 0; index < _seatsBuffer.Count; index++)
                {
                    _allBuffer.Add(_seatsBuffer[index]);
                }

                for (int index = 0; index < _ghosts.Count; index++)
                {
                    Participant ghost = _ghosts[index];
                    _ghostBuffer[index].ResetFrom(ghost, Access(ghost.CountryId));
                    _allBuffer.Add(_ghostBuffer[index]);
                }

                all = _allBuffer;
            }

            _models.Trade.Settle(all);
            for (int index = 0; index < _seatsBuffer.Count; index++)
            {
                Report(_seatsBuffer[index], live[index]);
            }
        }

        public TradeReading Read(Country country)
        {
            return _models.Trade.Read(Seat(country));
        }

        public void Trim(Country country)
        {
            _models.Trade.Trim(Seat(country));
        }

        public void CloseYear()
        {
            _models.Trade.CloseYear();
        }

        protected override void Rewire(ForkMap map)
        {
            _models = map.Fork(_models);
            _ghostBuffer = Fresh(_ghosts);
            _seatsBuffer = new List<Participant>();
            _allBuffer = new List<Participant>();
        }

        private static List<Participant> Fresh(IReadOnlyList<Participant> ghosts) =>
            ghosts.Select(item => item.Fresh()).ToList();

        private void Report(Participant seat, Country country)
        {
            string id = seat.CountryId;
            _models.Trade.Respond(seat, country);
            _models.Finance.Credit(id, _models.Trade.Customs(id), _models.Trade.Duty(id));
            _models.Finance.SetMarket(id, _models.Trade.Quote(seat));
            _models.Finance.SetContagion(id, _models.Trade.ContagionExposure(id, _models.Finance.IsInCrisis));
        }

        private Participant Seat(Country country)
        {
            string id = country.CountryId;
            double level = _models.Finance.Level(id);
            var seat = new Participant(id, country.Ledger, _models.Finance.Policy(id).Trade, level);
            seat.SetIdentity(country.Identity);
            seat.SetOrders(_models.Finance.Flow(id));
            double access = Access(id);
            return access < 1.0 ? seat.WithTradeAccess(access) : seat;
        }

        private double Access(string countryId)
        {
            if (_models.War.Book.Fronts.Count == 0 || _models.War.Book.FrontOf(countryId) == null)
            {
                return 1.0;
            }

            return 1.0 - _models.War.Blockade(countryId, _models.Focus);
        }
    }
}
