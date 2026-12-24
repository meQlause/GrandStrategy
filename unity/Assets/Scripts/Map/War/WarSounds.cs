using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class WarSounds
    {
        private const string Folder = "Audio/";
        private const float NearDistance = 4f;
        private const float QuietFloor = 0.18f;

        private readonly Dictionary<string, WarSoundConfig> _configs = new Dictionary<string, WarSoundConfig>();
        private readonly Dictionary<string, AudioClip[]> _clips = new Dictionary<string, AudioClip[]>();
        private readonly Dictionary<string, float> _played = new Dictionary<string, float>();
        private readonly Dictionary<string, AudioSource> _loops = new Dictionary<string, AudioSource>();
        private readonly AudioSource _source;
        private readonly GameObject _host;
        private float _nearness;

        public WarSounds(GameObject host, WarSoundConfig[] configs)
        {
            _host = host;
            _source = host.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            foreach (WarSoundConfig config in configs)
            {
                _configs[config.id] = config;
            }
        }

        public bool IsOn { get; set; } = true;

        public void Update(WarView view, float heat)
        {
            _nearness = Mathf.Clamp(NearDistance / Mathf.Max(view.Distance, 0.1f), QuietFloor, 1f);
            foreach (KeyValuePair<string, WarSoundConfig> item in _configs)
            {
                if (item.Value.isLoop)
                {
                    Loop(item.Value, IsOn ? heat * _nearness * item.Value.volume : 0f, view.Delta);
                }
            }
        }

        public void Play(string id)
        {
            if (!IsOn || !_configs.TryGetValue(id, out WarSoundConfig config))
            {
                return;
            }

            float now = Time.unscaledTime;
            AudioClip[] clips = Clips(config);
            if (clips.Length == 0 || (_played.TryGetValue(id, out float last) && now - last < config.gap))
            {
                return;
            }

            _played[id] = now;
            _source.pitch = config.isFlat ? 1f : Random.Range(0.95f, 1.05f);
            _source.PlayOneShot(clips[Random.Range(0, clips.Length)], config.volume * (config.isFlat ? 1f : _nearness));
        }

        private void Loop(WarSoundConfig config, float volume, float delta)
        {
            if (!_loops.TryGetValue(config.id, out AudioSource source))
            {
                AudioClip[] clips = volume > 0.01f ? Clips(config) : null;
                if (clips == null || clips.Length == 0)
                {
                    return;
                }

                source = _host.AddComponent<AudioSource>();
                source.clip = clips[0];
                source.loop = true;
                source.volume = 0f;
                source.Play();
                _loops[config.id] = source;
            }

            source.volume = Mathf.Lerp(source.volume, volume, WarView.Damp(3f, delta));
        }

        private AudioClip[] Clips(WarSoundConfig config)
        {
            if (!_clips.TryGetValue(config.id, out AudioClip[] clips))
            {
                var found = new List<AudioClip>();
                foreach (string name in config.clips)
                {
                    AudioClip clip = Resources.Load<AudioClip>(Folder + name);
                    if (clip != null)
                    {
                        found.Add(clip);
                    }
                }

                clips = found.ToArray();
                _clips[config.id] = clips;
            }

            return clips;
        }
    }
}
