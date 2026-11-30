using UnityEngine;

namespace DesafioDoMilhao
{
    /// <summary>Small procedural UI effects played through AudioSource, with no external paid or web asset.</summary>
    [RequireComponent(typeof(AudioSource))]
    public sealed class GameAudio : MonoBehaviour
    {
        private AudioSource source;
        private void Awake() { source = GetComponent<AudioSource>(); source.playOnAwake = false; }
        public void Play(float frequency, bool enabled)
        {
            if (!enabled || source == null) return;
            const int sampleRate = 22050;
            const float seconds = .12f;
            var samples = new float[(int)(sampleRate * seconds)];
            for (var i = 0; i < samples.Length; i++) samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * i / sampleRate) * Mathf.Exp(-i / (float)samples.Length * 5f) * .12f;
            var clip = AudioClip.Create("UI Tone", samples.Length, 1, sampleRate, false);
            clip.SetData(samples, 0);
            source.PlayOneShot(clip);
        }
    }
}
