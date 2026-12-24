using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Audio
{
    internal sealed class MusicPlayer
    {
        private readonly SoundCatalog _catalog;
        private readonly AudioSource[] _beds;
        private readonly AudioSource _moment;
        private List<SoundEntry> _tracks = new List<SoundEntry>();
        private string _mood = string.Empty;
        private float _since;
        private float _quietUntil;
        private float _duck = 1f;
        private int _front;
        private int _turn;
        private int _played;

        public MusicPlayer(SoundCatalog catalog, GameObject host)
        {
            _catalog = catalog;
            _beds = new[] { Source(host), Source(host) };
            _moment = Source(host);
        }

        private SoundRules Rules => _catalog.Rules;

        public void Want(string mood, bool isUrgent)
        {
            bool isHeld = !isUrgent && Time.unscaledTime - _since < Rules.holdSeconds;
            if (mood == _mood || (isHeld && _mood.Length > 0))
            {
                return;
            }

            List<SoundEntry> tracks = _catalog.Tracks(mood);
            if (tracks.Count == 0)
            {
                return;
            }

            _mood = mood;
            _since = Time.unscaledTime;
            _tracks = tracks;
            _played = 0;
            _quietUntil = 0f;
            Start();
        }

        public void Moment(SoundEntry entry)
        {
            _moment.clip = _catalog.Clip(entry);
            _moment.volume = entry.volume;
            _moment.Play();
        }

        public void Tick()
        {
            bool isOn = SoundSettings.IsMusicOn;
            _duck = Fade(_duck, _moment.isPlaying ? Rules.duckLevel : 1f);
            _moment.mute = !SoundSettings.IsMusicOn;
            for (int index = 0; index < _beds.Length; index++)
            {
                Level(_beds[index], index == _front && isOn);
            }

            FollowOn();
        }

        private void Level(AudioSource bed, bool isFront)
        {
            float target = isFront && _tracks.Count > 0 ? _tracks[_turn % _tracks.Count].volume * _duck : 0f;
            bed.volume = Fade(bed.volume, target);
            if (!isFront && bed.isPlaying && bed.volume <= 0f && SoundSettings.IsMusicOn)
            {
                bed.Stop();
            }
        }

        private void FollowOn()
        {
            AudioSource bed = _beds[_front];
            bool isDone = _tracks.Count > 1 && !bed.isPlaying && bed.clip != null && Application.isFocused;
            if (!isDone || Time.unscaledTime < _quietUntil)
            {
                return;
            }

            if (_played >= Rules.tracksBeforeSilence)
            {
                _played = 0;
                _quietUntil = Time.unscaledTime + Random.Range(Rules.silenceMinSeconds, Rules.silenceMaxSeconds);
                return;
            }

            _turn++;
            Start();
        }

        private void Start()
        {
            _front = 1 - _front;
            AudioSource bed = _beds[_front];
            bed.clip = _catalog.Clip(_tracks[_turn % _tracks.Count]);
            bed.loop = _tracks.Count == 1;
            bed.volume = 0f;
            bed.Play();
            _played++;
        }

        private float Fade(float from, float target) =>
            Mathf.MoveTowards(from, target, Time.unscaledDeltaTime / Rules.crossfadeSeconds);

        private static AudioSource Source(GameObject host)
        {
            AudioSource source = host.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            return source;
        }
    }
}
