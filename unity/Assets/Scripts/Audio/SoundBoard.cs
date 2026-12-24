using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Audio
{
    internal sealed class SoundBoard : MonoBehaviour
    {
        public const string MenuMood = "layar:menu_utama";

        private SoundCatalog _catalog;
        private MusicPlayer _music;
        private EffectPlayer _effects;

        public static SoundBoard Current { get; private set; }

        public SoundRules Rules => _catalog.Rules;

        public static SoundBoard Create(GameObject host)
        {
            var board = host.AddComponent<SoundBoard>();
            board._catalog = SoundCatalog.Load();
            board._music = new MusicPlayer(board._catalog, host);
            board._effects = new EffectPlayer(board._catalog, host);
            Current = board;
            UI.UiSound.Played = board.Cue;
            board.Mood(MenuMood, true);
            return board;
        }

        public void Mood(string mood, bool isUrgent) => _music.Want(mood, isUrgent);

        public void Surround(string hook) => _effects.Surround(hook);

        public void Cue(string hook)
        {
            List<SoundEntry> entries = _catalog.Effects(hook);
            if (entries.Count == 0)
            {
                return;
            }

            SoundEntry entry = entries[Random.Range(0, entries.Count)];
            if (entry.id.StartsWith("stg_", System.StringComparison.Ordinal))
            {
                _music.Moment(entry);
                return;
            }

            _effects.Play(entry);
        }

        private void Update()
        {
            _music.Tick();
            _effects.Tick();
        }
    }
}
