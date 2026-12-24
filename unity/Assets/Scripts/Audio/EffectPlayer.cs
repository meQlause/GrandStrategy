using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Audio
{
    internal sealed class EffectPlayer
    {
        private const int Voices = 8;

        private readonly SoundCatalog _catalog;
        private readonly AudioSource[] _voices = new AudioSource[Voices];
        private readonly AudioSource _ambience;
        private string _ambienceHook = string.Empty;
        private float _ambienceVolume;
        private int _next;

        public EffectPlayer(SoundCatalog catalog, GameObject host)
        {
            _catalog = catalog;
            for (int index = 0; index < Voices; index++)
            {
                _voices[index] = Source(host);
            }

            _ambience = Source(host);
            _ambience.loop = true;
        }

        public void Play(SoundEntry entry)
        {
            AudioClip clip = _catalog.Clip(entry);
            if (!SoundSettings.IsEffectsOn || clip == null || Sounding(clip) >= _catalog.Rules.sameVoices)
            {
                return;
            }

            AudioSource voice = _voices[_next];
            _next = (_next + 1) % Voices;
            voice.clip = clip;
            voice.volume = entry.volume;
            bool isVaried = entry.id.StartsWith("sfx_perang_", System.StringComparison.Ordinal);
            voice.pitch = isVaried ? Random.Range(_catalog.Rules.pitchMin, _catalog.Rules.pitchMax) : 1f;
            voice.Play();
        }

        public void Surround(string hook)
        {
            if (hook == _ambienceHook)
            {
                return;
            }

            _ambienceHook = hook;
            List<SoundEntry> loops = _catalog.Effects(hook);
            _ambienceVolume = loops.Count > 0 ? loops[0].volume : 0f;
            _ambience.clip = loops.Count > 0 ? _catalog.Clip(loops[0]) : null;
            _ambience.volume = 0f;
            if (_ambience.clip != null)
            {
                _ambience.Play();
            }
        }

        public void Tick()
        {
            float target = SoundSettings.IsEffectsOn ? _ambienceVolume : 0f;
            float step = Time.unscaledDeltaTime / _catalog.Rules.crossfadeSeconds;
            _ambience.volume = Mathf.MoveTowards(_ambience.volume, target, step);
        }

        private int Sounding(AudioClip clip)
        {
            int count = 0;
            foreach (AudioSource voice in _voices)
            {
                count += voice.isPlaying && voice.clip == clip ? 1 : 0;
            }

            return count;
        }

        private static AudioSource Source(GameObject host)
        {
            AudioSource source = host.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            return source;
        }
    }
}
