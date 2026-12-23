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
            Make();
            // Plugging in a headset empties sounds made in code: make them again.
            AudioSettings.OnAudioConfigurationChanged += changed => { try { Make(); } catch (Exception e) { Plugin.Log.LogError("Sounds: " + e); } };
        }

        private static void Make()
        {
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

        // ---- The sound glossary in the mod's settings: each sound, what it means, and an example ----

        public static readonly string[] Names =
        {
            "Guide beacon, to one side",
            "Guide beacon, straight on",
            "Guide beacon, behind you",
            "Point reached",
            "Arrived",
            "Something new nearby",
            "Bump",
            "Binoculars, finding a bird",
        };

        public static readonly string[] Meanings =
        {
            "A bright double beep from your left or right: the next point on the guide's way is ahead of you, on that side. Turn toward it. The beeps come faster as you get closer.",
            "A short, high tick from straight ahead: you're facing the next point. Walk forward.",
            "A low, dull beep: the next point is behind you. Turn around.",
            "Two quick notes going up: you reached a point on the way. The beacon now leads to the next one.",
            "Three notes going up: you've arrived, and what you picked is in reach. With the binoculars up, a bird is in view.",
            "Two soft notes, low then high: something new is in reach of the list. Its name is said next.",
            "A low thud: you walked into something.",
            "With the binoculars up, the beacon beep comes from the bird's side, higher when the bird is above the middle of your view and lower when it's below, and faster the closer you aim. The high tick means you're on it.",
        };

        public static void Example(int i)
        {
            _later.Clear();
            switch (i)
            {
                case 0: Play(_ahead, BeaconVolume, -0.8f); Later(0.5f, () => Play(_ahead, BeaconVolume, -0.8f)); Later(1.1f, () => Play(_ahead, BeaconVolume, 0.8f)); Later(1.6f, () => Play(_ahead, BeaconVolume, 0.8f)); break;
                case 1: Play(_line, BeaconVolume); Later(0.4f, () => Play(_line, BeaconVolume)); break;
                case 2: Play(_behind, BeaconVolume); Later(0.6f, () => Play(_behind, BeaconVolume)); break;
                case 3: Point(); break;
                case 4: Arrive(); break;
                case 5: Found(); break;
                case 6: Bump(); break;
                case 7:
                    Play(_ahead, BeaconVolume, 0f, 0.6f); Later(0.5f, () => Play(_ahead, BeaconVolume, 0f, 1f)); Later(1f, () => Play(_ahead, BeaconVolume, 0f, 1.6f));
                    Later(1.6f, () => Play(_line, BeaconVolume)); Later(1.8f, () => Play(_line, BeaconVolume)); break;
            }
        }

        public static void Quiet() { _later.Clear(); }

        private static readonly System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<float, Action>> _later = new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<float, Action>>();
        private static void Later(float seconds, Action a) { _later.Add(new System.Collections.Generic.KeyValuePair<float, Action>(Time.unscaledTime + seconds, a)); }

        // The game stands still while the settings are open, so examples go by the real clock.
        private void Update()
        {
            for (int i = _later.Count - 1; i >= 0; i--)
                if (Time.unscaledTime >= _later[i].Key) { Action a = _later[i].Value; _later.RemoveAt(i); a(); }
        }

        public static void Point() { Play(_point, BeaconVolume); }
        public static void Arrive() { Play(_arrive, BeaconVolume); }
        public static void Found() { Play(_found, 0.5f); }
        public static void Bump() { Play(_bump, 0.9f); }
    }
}
