using System.Linq;
using System.Threading.Tasks;
using GS.Land;
using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class LandGrowth
    {
        private readonly LandGrowthConfig _config;
        private readonly WarGrid _grid;
        private readonly LandClock _clock;
        private readonly Task<LandGrowthPlan> _work;
        private LandGrowthPlan _plan;
        private LandUseMap _map;
        private float _pending;

        private LandGrowth(WorldMap25D map, GameSession session, LandGrowthConfig config)
        {
            _config = config;
            _grid = WarGrid.FromTexture(map.IdTexture);
            _clock = new LandClock(session);
            var source = new LandGrowthSource
            {
                Grid = _grid,
                Table = map.Table,
                Countries = session.Sim.Countries.ToList(),
                Cities = WorldCityTable.Load(),
                Pixels = LandSurveyor.Read(config.survey, _grid.Width, _grid.Height),
                Config = config,
                Seed = session.Sim.Seed,
            };
            _work = Task.Run(() => LandGrowthPlan.Build(source));
        }

        public bool IsReady => _map != null;

        public LandGrowthPlan Plan => _plan;

        public WarGrid Grid => _grid;

        public LandClock Clock => _clock;

        public float CostScale => _config.spread.maxCost * _grid.CellSize;

        public static LandGrowth Start(WorldMap25D map, GameSession session)
        {
            LandGrowthConfig config = LandGrowthConfig.Load();
            bool canRun = config != null && session?.Sim != null && map.IdTexture != null && map.IdTexture.isReadable;
            return canRun ? new LandGrowth(map, session, config) : null;
        }

        public void Tick()
        {
            if (_map == null)
            {
                Adopt();
                return;
            }

            if (_map.IsBusy)
            {
                _map.Step();
                return;
            }

            Move();
            if (_pending >= _config.look.minShift)
            {
                _map.Begin();
            }
        }

        public Vector4 LimitsAt(int seat) => _map.LimitsAt(seat);

        public float UrbanAt(float worldX, float worldZ)
        {
            return TryPlace(worldX, worldZ, out Vector4 limits, out float cost) ? limits.y - cost : -1f;
        }

        public void Close()
        {
            _clock.Close();
            _map?.Close();
        }

        private bool TryPlace(float worldX, float worldZ, out Vector4 limits, out float cost)
        {
            int cell = _grid.CellAt(new Vector2(worldX, worldZ));
            int seat = _map != null ? _plan.Seats.Cells[cell] : 0;
            limits = seat != 0 ? _map.LimitsAt(seat) : Vector4.zero;
            cost = seat != 0 ? _plan.Costs[cell] / (float)ushort.MaxValue : 1f;
            return seat != 0;
        }

        private void Adopt()
        {
            if (!_work.IsCompleted)
            {
                return;
            }

            _plan = _work.GetAwaiter().GetResult();
            _map = new LandUseMap(_plan, _grid, _config.look);
        }

        private void Move()
        {
            _pending = 0f;
            for (int seat = 0; seat < _plan.Seats.List.Count; seat++)
            {
                if (_clock.TryNeed(_plan.Seats.List[seat].ProvinceId, out LandNeed need))
                {
                    float moved = _map.Put(seat + 1, _plan.LimitsOf(seat, need), (float)need.Ruin);
                    _pending = Mathf.Max(_pending, moved);
                }
            }
        }
    }
}
