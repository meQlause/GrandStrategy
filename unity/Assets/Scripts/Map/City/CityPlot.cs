using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CityPlot
    {
        public CityPlot(ICityGround ground, CityFormConfig config, MetroPlan metros, Metro metro)
        {
            Ground = ground;
            Config = config;
            Metro = metro;
            Seam = new CitySeam(metros, metro, config.metro.seam);
        }

        public ICityGround Ground { get; }
        public CityFormConfig Config { get; }
        public Metro Metro { get; }
        public CitySeam Seam { get; }
    }

    internal sealed class CitySeam
    {
        private readonly MetroPlan _metros;
        private readonly Metro _metro;
        private readonly float _seam;

        public CitySeam(MetroPlan metros, Metro metro, float seam)
        {
            _metros = metros;
            _metro = metro;
            _seam = seam;
        }

        public bool IsInside(Vector2 spot) => _metros.IsOwned(_metro, spot, _seam);

        public bool IsOwn(Vector2 spot) => _metros.IsOwned(_metro, spot, 0f);
    }
}
