using UnityEngine;

namespace GS.Unity.UI
{
    public sealed class EraThemeAndAudio : MonoBehaviour
    {
        private AudioSource _audio;
        private AudioClip _clickClip;
        private AudioClip _sealClip;

        public bool SoundEnabled { get; set; } = true;
        public bool LowGraphicsMode { get; set; }

        public void Initialize()
        {
            _audio = gameObject.AddComponent<AudioSource>();
            _audio.playOnAwake = false;
            _clickClip = BuildToneClip("Click", 540f, 0.045f, 0.14f);
            _sealClip = BuildToneClip("Seal", 260f, 0.11f, 0.22f);
        }

        public void PlayClick()
        {
            if (SoundEnabled && _audio != null && _clickClip != null)
            {
                _audio.PlayOneShot(_clickClip);
            }
        }

        public void PlaySeal()
        {
            if (SoundEnabled && _audio != null && _sealClip != null)
            {
                _audio.PlayOneShot(_sealClip);
            }
        }

        private static AudioClip BuildToneClip(string name, float freq, float seconds, float volume)
        {
            int rate = 22050;
            int samples = Mathf.Max(64, Mathf.RoundToInt(rate * seconds));
            var data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / rate;
                float env = 1f - ((float)i / samples);
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * env * volume;
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
