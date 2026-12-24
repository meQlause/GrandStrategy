using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GS.Unity.Audio
{
    internal sealed class SoundCatalog
    {
        private const string Root = "Audio/";
        private const string MusicPrefix = "mus_";

        private readonly Dictionary<string, List<SoundEntry>> _byHook = new Dictionary<string, List<SoundEntry>>();
        private readonly Dictionary<string, AudioClip> _clips = new Dictionary<string, AudioClip>();

        private SoundCatalog(SoundMap map, SoundRules rules)
        {
            Rules = rules;
            foreach (SoundEntry entry in map.bunyi)
            {
                foreach (string hook in entry.kait)
                {
                    Under(hook).Add(entry);
                }
            }
        }

        public SoundRules Rules { get; }

        public static SoundCatalog Load() =>
            new SoundCatalog(Read<SoundMap>("audio_map"), Read<SoundRules>("audio_rules"));

        public List<SoundEntry> Tracks(string hook) => Under(hook).Where(IsMusic).ToList();

        public List<SoundEntry> Effects(string hook) => Under(hook).Where(entry => !IsMusic(entry)).ToList();

        public AudioClip Clip(SoundEntry entry)
        {
            if (!_clips.TryGetValue(entry.id, out AudioClip clip))
            {
                string path = entry.berkas.Substring(0, entry.berkas.LastIndexOf('.'));
                clip = Resources.Load<AudioClip>(Root + path);
                _clips[entry.id] = clip;
            }

            return clip;
        }

        private static bool IsMusic(SoundEntry entry) =>
            entry.id.StartsWith(MusicPrefix, System.StringComparison.Ordinal);

        private static TData Read<TData>(string name) =>
            JsonUtility.FromJson<TData>(Resources.Load<TextAsset>(Root + name).text);

        private List<SoundEntry> Under(string hook)
        {
            if (!_byHook.TryGetValue(hook, out List<SoundEntry> list))
            {
                list = new List<SoundEntry>();
                _byHook[hook] = list;
            }

            return list;
        }
    }
}
