using System;
using System.Linq;
using UnityEngine;
using WideOceanBigJacketAccess.Speech;

namespace WideOceanBigJacketAccess
{
    // Who the player walks as. The story hands over from one character to the next without a
    // word about it; on the screen you just see somebody else's back.
    internal class Who : MonoBehaviour
    {
        private static readonly string[][] Models =
        {
            new[] { "mord", "Mord" }, new[] { "ben", "Ben" }, new[] { "uncle", "Brad" }, new[] { "aunt", "Cloanne" }, new[] { "ranger", "Meryl" }, new[] { "alan", "Alan" },
        };

        private string _is = "", _scene = "", _new = "";
        private float _next, _since;
        private int _count;

        private void Update()
        {
            try
            {
                if (Time.unscaledTime < _next) return;
                _next = Time.unscaledTime + 0.25f;
                if (!World.Walking) { _since = Time.unscaledTime; return; }
                string now = Name(), scene = World.SceneName;
                if (now.Length == 0) return;
                if (now + scene != _new) { _new = now + scene; _since = Time.unscaledTime; _count = Tell.Count; return; }
                if (now == _is && scene == _scene) return;
                // A description may have said it already, or be about to.
                if (Time.unscaledTime - _since < 1.5f) return;
                bool same = scene == _scene;
                _is = now; _scene = scene;
                int said = Mathf.Min(Tell.Count - _count + 3, Tell.Recent.Count);
                if (Tell.Recent.Skip(Tell.Recent.Count - said).Any(t => t.StartsWith("You are ") && now.Split(' ').All(t.Contains))) return;
                Tell.Queue("You are " + now + (same ? " now." : "."));
            }
            catch (Exception e) { Plugin.Log.LogError("Who: " + e); }
        }

        // "Mord", or "Mord and Ben"; empty when nobody is walked.
        public static string Name()
        {
            if (World.Motor == null || World.Root == null) return "";
            string[] drawn = World.Root.GetComponentsInChildren<SkinnedMeshRenderer>().Where(r => r.enabled).Select(r => r.name.ToLowerInvariant()).ToArray();
            return string.Join(" and ", Models.Where(m => drawn.Any(d => d.StartsWith(m[0]))).Select(m => m[1]).ToArray());
        }
    }
}
