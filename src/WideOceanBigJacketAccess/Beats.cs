using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using WideOceanBigJacketAccess.Speech;

namespace WideOceanBigJacketAccess
{
    // The game builds each part of its story as an object under "[BEATS]", and switches from one
    // to the next. Silent scenes are described in time with those switches.
    internal class Beats : MonoBehaviour
    {
        private readonly List<Transform> _roots = new List<Transform>();
        private readonly HashSet<Transform> _on = new HashSet<Transform>();
        private static readonly List<KeyValuePair<float, string>> _due = new List<KeyValuePair<float, string>>();
        private int _scenes = -1;
        private float _next;

        private void Update()
        {
            try
            {
                // Game time, so that the words keep step with the pictures.
                while (_due.Count > 0 && Time.time >= _due[0].Key) { string s = _due[0].Value; _due.RemoveAt(0);
                    // Who you play is always said.
                    if (Settings.Happenings.On) Tell.Queue(s); else if (s.StartsWith("You are")) Tell.Queue(s.Substring(0, s.IndexOf('.') + 1)); }
                if (Time.unscaledTime < _next) return;
                _next = Time.unscaledTime + 0.1f;
                Find();
                Cards();
                foreach (Transform root in _roots)
                    if (root != null)
                        foreach (Transform beat in root)
                            if (!beat.gameObject.activeInHierarchy) _on.Remove(beat);
                            else if (_on.Add(beat)) Began(beat);
            }
            catch (Exception e) { Plugin.Log.LogError("Beats: " + e); }
        }

        // Titles and credits appear a card at a time, by themselves, over the picture.
        private readonly List<TextMeshProUGUI> _texts = new List<TextMeshProUGUI>();
        private readonly HashSet<TMP_Text> _shown = new HashSet<TMP_Text>();
        private readonly List<TMP_Text> _card = new List<TMP_Text>();
        private float _cardAt;

        private void Cards()
        {
            foreach (TextMeshProUGUI t in _texts)
            {
                if (t == null) continue;
                float alpha = t.isActiveAndEnabled ? t.color.a * t.canvasRenderer.GetAlpha() : 0f;
                for (Transform p = t.transform; p != null && alpha > 0f; p = p.parent) { var g = p.GetComponent<CanvasGroup>(); if (g != null) alpha *= g.alpha; }
                if (alpha < 0.3f) _shown.Remove(t);
                else if (_shown.Add(t) && t.text.Trim().Length > 0) { _card.Add(t); _cardAt = Time.unscaledTime + 0.4f; }
            }
            // The lines of one card fade in together: say them as one, from the top.
            if (_card.Count == 0 || Time.unscaledTime < _cardAt) return;
            _card.RemoveAll(t => t == null);
            _card.Sort((a, b) => b.transform.position.y.CompareTo(a.transform.position.y));
            Tell.Queue(string.Join(". ", _card.ConvertAll(t => Prompts.Nice(string.Join(", ", Array.ConvertAll(t.text.Trim().Split('\n'), l => Names(l.Trim()))))).ToArray()).Replace("by. ", "by ").Replace("By. ", "By ") + ".");
            _card.Clear();
        }

        // Some names are typed in small letters, and only drawn as capitals.
        private static string Names(string s) { return s != s.ToLowerInvariant() || s.EndsWith("by") ? s : System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(s); }

        private void Find()
        {
            int now = 0;
            for (int i = 0; i < SceneManager.sceneCount; i++) { Scene s = SceneManager.GetSceneAt(i); if (s.isLoaded) now = now * 31 + s.handle; }
            if (now == _scenes) return;
            _scenes = now; _roots.Clear(); _on.RemoveWhere(t => t == null); _due.Clear(); _texts.Clear(); _shown.Clear(); _card.Clear();
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene s = SceneManager.GetSceneAt(i);
                if (!s.isLoaded) continue;
                foreach (GameObject g in s.GetRootGameObjects())
                    foreach (Transform t in g.GetComponentsInChildren<Transform>(true))
                        if (t.name == "EndingAnimation") _roots.Add(t);   // the demo's last picture, which starts with its own camera
                        else if (t.name == "[BEATS]" || t.name.StartsWith("[SCENE_CLIFF")) { _roots.Add(t); _texts.AddRange(t.GetComponentsInChildren<TextMeshProUGUI>(true)); }
            }
        }

        public static void Began(Transform beat)
        {
            // Also places the player walks into: the part of the story they stand under.
            string scene = beat.gameObject.scene.name;
#if DEV_TOOLS
            if (Dev.Sandbox.On) { Plugin.Log.LogInfo("BEAT " + scene + "|" + beat.name + " at " + Time.time.ToString("F1")); Dev.TestDriver.BeatBegan(beat.name); }
#endif
            string text = DescriptionText.Silent(scene, beat.name);
            if (text == null) return;
            if (Settings.Happenings.On) Describer.Covered(text);
            // "0 First this. / 3.5 Then that."
            _due.Clear();
            foreach (string part in text.Split('/'))
            {
                string p = part.Trim(); int cut = p.IndexOf(' ');
                _due.Add(new KeyValuePair<float, string>(Time.time + float.Parse(p.Substring(0, cut), System.Globalization.CultureInfo.InvariantCulture), p.Substring(cut + 1)));
            }
        }
    }
}
