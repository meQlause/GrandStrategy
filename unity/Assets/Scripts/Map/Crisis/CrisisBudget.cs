using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisBudget
    {
        private readonly int _people;
        private int _left;

        public CrisisBudget(CrisisBudgetConfig config, bool isMobile)
        {
            _people = isMobile ? config.peopleMobile : config.peopleDesktop;
            Scenes = isMobile ? config.scenesMobile : config.scenesDesktop;
            Particles = isMobile ? config.particlesMobile : config.particlesDesktop;
        }

        public int Scenes { get; }
        public int Particles { get; }

        public void Begin() => _left = _people;

        public int Take(int wanted)
        {
            int given = Mathf.Min(wanted, _left);
            _left -= given;
            return given;
        }
    }
}
