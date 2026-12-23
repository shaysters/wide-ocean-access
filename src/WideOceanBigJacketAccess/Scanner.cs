using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using WideOceanBigJacketAccess.Speech;

namespace WideOceanBigJacketAccess
{
    // A list of what's around, nearest first, browsed without moving. The design, and its keys,
    // follow Darkvision by Bradley Renshaw (github.com/bradjrenshaw/darkvision-wotr); the code is new.
    internal class Scanner : MonoBehaviour
    {
        public static Target Selected { get; private set; }

        private static readonly string[] Categories = { "Everything to do", "People", "Things", "Goals", "Scenery" };
        private int _category;
        private List<Target> _known = new List<Target>();
        private readonly List<KeyValuePair<Target, float>> _recent = new List<KeyValuePair<Target, float>>();
        private string _scene = "";
        private float _checkAt, _sceneAt;
        private bool _greeted;

        private void Update()
        {
            try
            {
                if (!World.Walking)
                {
                    _checkAt = Time.unscaledTime + 0.6f;
                    return;
                }
                if (Keys.ListNext) { if (Keys.Ctrl) Category(1); else Next(1); }
                else if (Keys.ListPrev) { if (Keys.Ctrl) Category(-1); else Next(-1); }
                else if (Keys.Down(KeyCode.RightBracket)) Category(1);
                else if (Keys.Down(KeyCode.LeftBracket)) Category(-1);
                else if (Keys.Down(KeyCode.Slash)) Face();
                else if (Keys.Down(KeyCode.X)) About();
                else if (Keys.Down(KeyCode.I)) ToDo();
                if (Time.unscaledTime > _checkAt) { _checkAt = Time.unscaledTime + 0.5f; Watch(); }
            }
            catch (Exception e) { Plugin.Log.LogError("Scanner: " + e); }
        }

        private static List<Target> Sorted(IEnumerable<Target> all)
        {
            Vector3 me = World.Motor.transform.position;
            return all.Where(t => t.Alive).OrderBy(t => World.Flat(t.Position - me).sqrMagnitude).ToList();
        }

        private List<Target> List()
        {
            IEnumerable<Target> all = World.Targets();
            switch (_category)
            {
                case 1: all = all.Where(t => t.Kind == Kind.Person); break;
                case 2: all = all.Where(t => t.Kind == Kind.Thing); break;
                case 3: all = all.Where(t => t.Kind == Kind.Goal); break;
                case 4: all = Landmarks.Scenery(); break;
            }
            // Scenery has nothing to use, so it has only a list of its own, to know what's around.
            return Sorted(all);
        }

        private void Next(int by)
        {
            List<Target> list = List();
            if (list.Count == 0) { Tell.Now(_category == 0 ? Controls.F("Nothing to do in reach of the list right now. {category} lists the scenery.") : "No " + Categories[_category].ToLowerInvariant() + " here."); return; }
            int at = Selected == null ? -1 : list.FindIndex(t => t.Same(Selected));
            int to = at < 0 ? (by > 0 ? 0 : list.Count - 1) : (at + by + list.Count) % list.Count;
            Selected = list[to];
            Tell.Now(Line(Selected) + ". " + (to + 1) + " of " + list.Count);
        }

        private void Category(int by)
        {
            _category = (_category + by + Categories.Length) % Categories.Length;
            List<Target> list = List();
            Selected = list.FirstOrDefault();
            Tell.Now(Categories[_category] + ", " + list.Count + ". " + (Selected != null ? Line(Selected) : ""));
        }

        public static string Line(Target t) { return t.Name + ", " + World.Where(t); }

        // The thing g leads to and / faces when nothing was picked: the nearest that matters.
        public static Target Pick()
        {
            if (Selected != null && Selected.Alive) return Selected;
            return Selected = Sorted(World.Targets()).FirstOrDefault();
        }

        // The thing that has just slipped out of reach becomes the one that / faces and g leads to.
        public static Target Select(Turnfollow.LPEngine.Interactables.Interactable x)
        {
            Target t = World.Targets().FirstOrDefault(o => o.Interactable == x || (o.Litter && x.transform.parent == o.At));
            if (t != null) Selected = t;
            return t;
        }

        public static void Select(Target t) { Selected = t; }

        private static void Face()
        {
            if (Guide.On) { Guide.FaceNext(); return; }
            Target t = Pick();
            if (t == null) { Tell.Now("Nothing to face."); return; }
            Walk.TurnTo(World.FacePoint(t));
            Tell.Now("Facing " + t.Name + ", " + World.Metres(World.Flat(t.Position - World.Motor.transform.position).magnitude) + ".");
        }

        private static void About()
        {
            if (Keys.Shift) { Tell.Now(DescriptionText.Place(World.SceneName) ?? "No description of this place."); return; }
            Target t = Pick();
            if (t == null) { Tell.Now("Nothing selected."); return; }
            string text = Describe(t);
            Describer.Covered(text);
            Tell.Now(text ?? t.Name + ". No description.");
        }

        public static string Describe(Target t)
        {
            string text = DescriptionText.Thing(t.About, World.SceneName, t.Name);
            // A thing whose prompt changes as you use it ("Cook the dogs", then "It's dog time") keeps its first description.
            if (text == null && t.Interactable != null) text = DescriptionText.Thing(Prompts.Nice(World.FirstPrompt(t.Interactable)), World.SceneName);
            return text;
        }

        private static void ToDo()
        {
            List<Target> list = Sorted(World.Targets());
            string hint = DescriptionText.Hint(World.SceneName);
            string things = list.Count == 0 ? "" : "Here: " + string.Join("; ", list.Take(8).Select(Line).ToArray()) + ".";
            string all = ((hint ?? "") + " " + things).Trim();
            Tell.Now(all.Length == 0 ? "Nothing to interact with right now." : all);
        }

        // Says what's here when a chapter starts, and what the story adds afterwards.
        private void Watch()
        {
            string scene = World.Visit;
            List<Target> now = World.Targets();
            if (scene != _scene)
            {
                _scene = scene; _sceneAt = Time.unscaledTime; _greeted = false; _known = now; _recent.Clear();
                Selected = null;
                return;
            }
            if (Selected != null && !Selected.Alive) Selected = null;
            if (!_greeted)
            {
                if (Time.unscaledTime - _sceneAt < 1f) return;
                _greeted = true; _known = now;
                if (Settings.Nearby.On && now.Count > 0) Tell.Queue("Around you: " + string.Join("; ", Sorted(now).Take(5).Select(Line).ToArray()) + (now.Count > 5 ? "; and " + (now.Count - 5) + " more" : "") + ".");
                return;
            }
            // Something that drops out of the list for a moment, as you turn or step, is not new again.
            float time = Time.unscaledTime;
            _recent.RemoveAll(r => time - r.Value > 10f || now.Any(t => t.Same(r.Key)));
            _recent.AddRange(_known.Where(k => !now.Any(t => t.Same(k))).Select(k => new KeyValuePair<Target, float>(k, time)));
            List<Target> fresh = now.Where(t => !_known.Any(k => k.Same(t)) && !_recent.Any(r => r.Key.Same(t))).ToList();
            _known = now;
            if (fresh.Count == 0 || !Settings.Nearby.On) return;
            if (fresh.Count == 1 && fresh[0].Interactable != null && World.Hands != null && World.Hands.ActiveInteractable == fresh[0].Interactable) return;   // the prompt says it
            Sounds.Found();
            Tell.Queue("New: " + string.Join("; ", Sorted(fresh).Take(5).Select(Line).ToArray()) + ".");
        }
    }
}
