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
            _clickClip = BuildToneClip("Click", new[] { 1900f, 3100f, 4700f }, 0.04f, 0.1f);
            _sealClip = BuildToneClip("Seal", new[] { 220f, 331f, 440f }, 0.45f, 0.22f);
            UiSound.Pressed = PlayClick;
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

        private static AudioClip BuildToneClip(string name, float[] tones, float seconds, float volume)
        {
            int rate = 22050;
            int samples = Mathf.Max(64, Mathf.RoundToInt(rate * seconds));
            var data = new float[samples];
            for (int index = 0; index < samples; index++)
            {
                float time = (float)index / rate;
                float fade = 1f - ((float)index / samples);
                float mix = 0f;
                foreach (float tone in tones)
                {
                    mix += Mathf.Sin(2f * Mathf.PI * tone * time);
                }

                data[index] = mix / tones.Length * fade * fade * volume;
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
