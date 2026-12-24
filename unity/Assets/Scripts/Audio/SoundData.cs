using System;

namespace GS.Unity.Audio
{
    [Serializable]
    internal sealed class SoundEntry
    {
        public string id;
        public string berkas;
        public string[] kait;
        public float volume;
        public bool berulang;
    }

    [Serializable]
    internal sealed class SoundMap
    {
        public SoundEntry[] bunyi;
    }

    [Serializable]
    internal sealed class EventMood
    {
        public string @event;
        public string mood;
    }

    [Serializable]
    internal sealed class RecordCue
    {
        public string record;
        public string cue;
    }

    [Serializable]
    internal sealed class SoundRules
    {
        public float crossfadeSeconds;
        public float holdSeconds;
        public float silenceMinSeconds;
        public float silenceMaxSeconds;
        public int tracksBeforeSilence;
        public float duckLevel;
        public int sameVoices;
        public int effectsPerStep;
        public float pitchMin;
        public float pitchMax;
        public float farZoom;
        public float cityRadius;
        public float losingTerritory;
        public float crisisInflation;
        public float crisisGrowth;
        public float boomGrowth;
        public int eraYear;
        public int eventMoodWeeks;
        public string[] moments;
        public EventMood[] eventMoods;
        public RecordCue[] diplomacy;
    }
}
