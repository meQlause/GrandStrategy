using System;

namespace GS.Unity.Map
{
    [Serializable]
    internal sealed class CrisisScaleConfig
    {
        public float headPoints;
        public float headMin;
        public float headMax;
        public float squareStep;
        public float peopleFadeFrom;
        public float peopleFadeTo;
        public float landmarkFadeFrom;
        public float landmarkFadeTo;
        public float pulseFrom;
        public float pulsePoints;
        public float refugeeCrowd;
    }

    [Serializable]
    internal sealed class CrisisBudgetConfig
    {
        public int scenesMobile;
        public int scenesDesktop;
        public int peopleMobile;
        public int peopleDesktop;
        public int particlesMobile;
        public int particlesDesktop;
        public int pulses;
        public int zones;
        public float reach;
        public float ownBonus;
    }

    [Serializable]
    internal sealed class CrisisPaceConfig
    {
        public float idle;
        public float restSeconds;
        public float growSeconds;
        public float fadeSeconds;
        public float pulseSeconds;
        public float particleDensity;
    }

    [Serializable]
    internal sealed class CrisisGroundConfig
    {
        public float night;
        public float blockUnits;
        public float blockSeconds;
        public float crackPoints;
        public float edge;
    }

    [Serializable]
    internal sealed class CrisisSceneConfig
    {
        public string id = string.Empty;
        public string pull = string.Empty;
        public string place = string.Empty;
        public string color = string.Empty;
        public float square;
        public float camp;
        public float traffic = 1f;
        public CrisisPartConfig[] parts = Array.Empty<CrisisPartConfig>();
    }

    [Serializable]
    internal sealed class CrisisPartConfig
    {
        public string kind = string.Empty;
        public string layout = string.Empty;
        public string tone = string.Empty;
        public string side = string.Empty;
        public string site = string.Empty;
        public string[] models = Array.Empty<string>();
        public string[] choices = Array.Empty<string>();
        public int least;
        public int most;
        public int across;
        public float inner;
        public float radius;
        public float angle;
        public float arc;
        public float offset;
        public float size = 1f;
        public float points;
        public float pad;
        public string padModel = string.Empty;
        public float speed;
        public float rate;
        public float lift;
        public float from;
        public float until = 1f;
        public bool isFacing;
        public bool isLandmark;
    }
}
