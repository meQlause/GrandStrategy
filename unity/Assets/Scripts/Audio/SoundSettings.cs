using UnityEngine;

namespace GS.Unity.Audio
{
    internal static class SoundSettings
    {
        private const string MusicKey = "gs.sound.music";
        private const string EffectsKey = "gs.sound.effects";

        public static bool IsMusicOn
        {
            get => PlayerPrefs.GetInt(MusicKey, 1) == 1;
            set => PlayerPrefs.SetInt(MusicKey, value ? 1 : 0);
        }

        public static bool IsEffectsOn
        {
            get => PlayerPrefs.GetInt(EffectsKey, 1) == 1;
            set => PlayerPrefs.SetInt(EffectsKey, value ? 1 : 0);
        }
    }
}
