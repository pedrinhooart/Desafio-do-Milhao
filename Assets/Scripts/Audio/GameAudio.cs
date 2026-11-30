using System.Collections.Generic;
using UnityEngine;

namespace DesafioDoMilhao
{
    /// <summary>Small procedural UI effects played through AudioSource, with no external paid or web asset.</summary>
    [RequireComponent(typeof(AudioSource))]
    public sealed class GameAudio : MonoBehaviour
    {
        private const int SampleRate = 22050;
        private const float Seconds = .12f;
        private AudioSource source;
        // Cada frequência gera um único AudioClip, reutilizado (antes um clip novo vazava a cada som).
        private readonly Dictionary<int, AudioClip> clips = new Dictionary<int, AudioClip>();

        private void Awake() { source = GetComponent<AudioSource>(); source.playOnAwake = false; }

        public void Play(float frequency, bool enabled)
        {
            if (!enabled || source == null) return;
            source.PlayOneShot(ClipFor(Mathf.RoundToInt(frequency)));
        }

        private AudioClip ClipFor(int frequency)
        {
            if (clips.TryGetValue(frequency, out var cached) && cached != null) return cached;
            var samples = new float[(int)(SampleRate * Seconds)];
            for (var i = 0; i < samples.Length; i++) samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * i / SampleRate) * Mathf.Exp(-i / (float)samples.Length * 5f) * .12f;
            var clip = AudioClip.Create("UI Tone " + frequency, samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            clips[frequency] = clip;
            return clip;
        }

        private void OnDestroy()
        {
            foreach (var clip in clips.Values) if (clip != null) Destroy(clip);
            clips.Clear();
        }
    }
}
