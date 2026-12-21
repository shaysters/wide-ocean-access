using System;
using UnityEngine;

namespace WideOceanBigJacketAccess
{
    // The mod's few short sounds, made here from plain tones (no sound files). They play
    // through the game's own output, so the game's master volume covers them.
    internal class Sounds : MonoBehaviour
    {
        private const int Rate = 44100;
        private static AudioSource[] _voices;
        private static int _next;
        private static AudioClip _ahead, _behind, _line, _point, _bump, _arrive, _found;

        private void Awake()
        {
            _voices = new AudioSource[6];
            for (int i = 0; i < _voices.Length; i++)
            {
                _voices[i] = gameObject.AddComponent<AudioSource>();
                _voices[i].spatialBlend = 0f; _voices[i].playOnAwake = false;
                _voices[i].ignoreListenerPause = true;
            }
            _ahead = Tone("ahead", 0.09f, t => Sine(t, 880f) + 0.3f * Sine(t, 1760f));
            _behind = Tone("behind", 0.11f, t => Sine(t, 440f));
            _line = Tone("line", 0.07f, t => Sine(t, 1320f) + 0.4f * Sine(t, 2640f));
            _point = Tone("point", 0.16f, t => t < 0.07f ? Sine(t, 988f) : Sine(t, 1319f));
            _bump = Tone("bump", 0.12f, t => Sine(t, 95f) + 0.6f * Sine(t, 63f));
            _arrive = Tone("arrive", 0.3f, t => t < 0.1f ? Sine(t, 784f) : t < 0.2f ? Sine(t, 988f) : Sine(t, 1175f));
            _found = Tone("found", 0.14f, t => t < 0.06f ? Sine(t, 660f) : Sine(t, 880f));
        }

        private static float Sine(float t, float hz) { return Mathf.Sin(2f * Mathf.PI * hz * t); }

        private static AudioClip Tone(string name, float seconds, Func<float, float> wave)
        {
            int n = (int)(seconds * Rate);
            var data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float edge = Mathf.Min(1f, Mathf.Min(t / 0.004f, (seconds - t) / 0.02f));
                data[i] = wave(t) * edge * Mathf.Exp(-4f * t / seconds) * 0.5f;
            }
            AudioClip c = AudioClip.Create("access-" + name, n, 1, Rate, false);
            c.SetData(data, 0);
            return c;
        }

        private static void Play(AudioClip c, float volume, float pan = 0f, float pitch = 1f)
        {
            if (_voices == null) return;
            AudioSource v = _voices[_next = (_next + 1) % _voices.Length];
            v.clip = c; v.volume = volume; v.panStereo = Mathf.Clamp(pan, -1f, 1f); v.pitch = pitch;
            v.Play();
        }

        private static float BeaconVolume => Settings.Beacon.Index == 0 ? 0.25f : Settings.Beacon.Index == 1 ? 0.5f : 0.9f;

        // From the direction of the next point: brighter when it's straight ahead, dull behind.
        public static void Beacon(float bearing)
        {
            float a = Mathf.Abs(bearing);
            float pan = Mathf.Sin(bearing * Mathf.Deg2Rad);
            if (a < 8f) Play(_line, BeaconVolume);
            else if (a <= 95f) Play(_ahead, BeaconVolume, pan);
            else Play(_behind, BeaconVolume, pan);
        }

        // Binoculars: sideways where the bird is, pitch how high it is above the middle of the view.
        public static void Spot(float right, float up, bool on)
        {
            if (on) Play(_line, BeaconVolume);
            else Play(_ahead, BeaconVolume, Mathf.Sin(Mathf.Clamp(right * 1.5f, -90f, 90f) * Mathf.Deg2Rad), Mathf.Pow(2f, Mathf.Clamp(up, -30f, 30f) / 30f));
        }

        public static void Point() { Play(_point, BeaconVolume); }
        public static void Arrive() { Play(_arrive, BeaconVolume); }
        public static void Found() { Play(_found, 0.5f); }
        public static void Bump() { Play(_bump, 0.9f); }
    }
}
