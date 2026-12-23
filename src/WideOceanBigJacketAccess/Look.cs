using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TMPro;
using Turnfollow.LPEngine;
using Turnfollow.LPEngine.Cameras;
using Turnfollow.LPEngine.Interactables;
using Turnfollow.LPEngine.Players;
using UnityEngine;
using WideOceanBigJacketAccess.Speech;

namespace WideOceanBigJacketAccess
{
    // Scenes where you sit or stand still and Left and Right look at one thing after another.
    internal class LookAround : MonoBehaviour
    {
        private PointsOfInterestCamera _camera;
        private Transform _seen;
        private float _since, _searchAt;
        private bool _told = true;

        // The camera of such a scene while the player controls it.
        public static PointsOfInterestCamera Live { get; private set; }

        private void Update()
        {
            try
            {
                if (Time.unscaledTime > _searchAt)
                {
                    _searchAt = Time.unscaledTime + 0.3f;
                    Live = World.Motor != null ? null : FindObjectsOfType<PointsOfInterestCamera>().FirstOrDefault(c => c.isActiveAndEnabled && c.Camera != null && c.Camera.isActiveAndEnabled);
                }
                if (Live == null || GameManager.PAUSE.IsPaused() || Dialogue.Active || Menus.Open || GameManager.TransitionManager.IsInTransition) return;
                Transform now = Current();
                if (World.Visit != _visit) { _visit = World.Visit; _posed.Clear(); }   // a chapter played again is described again
                if (Live != _camera) { _camera = Live; _seen = null; _talk.Clear(); }
                // The same person with something new to say is in a new pose, too.
                Interactable talk = World.Hands != null ? World.Hands.ActiveInteractable : null;
                if (talk != null && now != null) _talk[now] = talk;
                if (talk != null && talk != _said) { _said = talk; if (now == _seen) { _since = Time.unscaledTime; _told = false; } }
                if (now != _seen)
                {
                    bool first = _seen == null;
                    _seen = now; _since = Time.unscaledTime; _told = false;
                    if (first)
                    {
                        List<Transform> all = Targets();
                        if (all.Count > 1) Tell.Queue(Controls.F("You can look around: {look} look at the next of " + all.Count + " things."));
                    }
                }
                // A thing with a label of its own is said by the label.
                if (!_told && Time.unscaledTime - _since > 0.7f)
                {
                    _told = true;
                    if (Prompts.Current == null) Tell.Queue(Name(now) + ".");
                    // What this person or thing looks like at this point of the story, once each time it changes.
                    string pose = Pose(now);
#if DEV_TOOLS
                    if (Dev.Sandbox.On) Dev.TestDriver.Seen(World.SceneName + "|" + Key(now), pose);
#endif
                    if (pose != null && Settings.Happenings.On && _posed.Add(World.SceneName + "|" + Key(now))) { Describer.Covered(pose); Tell.Queue(pose); }
                }
                if (Keys.Down(KeyCode.Z)) Tell.Now(Describe(now));
                else if (Keys.Down(KeyCode.X)) { if (Keys.Shift) Tell.Now(DescriptionText.Place(World.SceneName) ?? "No description of this place."); else { string text = Pose(now) ?? DescriptionText.Thing(Name(now), World.SceneName); Describer.Covered(text); Tell.Now(text ?? Describe(now)); } }
                else if (Keys.Down(KeyCode.I)) Tell.Now(((DescriptionText.Hint(World.SceneName) ?? "") + " You can look at: " + string.Join("; ", Targets().Select(Name).ToArray()) + ".").Trim());
            }
            catch (Exception e) { Plugin.Log.LogError("LookAround: " + e); }
        }

        private static readonly Dictionary<Transform, Interactable> _talk = new Dictionary<Transform, Interactable>();
        private Interactable _said;
        private readonly HashSet<string> _posed = new HashSet<string>();
        private string _visit = "";
        private static string Pose(Transform t) { return t == null ? null : DescriptionText.Pose(World.SceneName, Key(t)) ?? DescriptionText.Pose(World.SceneName, Part(Landmarks.Path(t))); }

        // Where the looked-at thing sits in the scene: the part of the story, and who. "dinner2/Ben"
        private static string Key(Transform t)
        {
            // The camera's targets stay the same all through; the person at one of them is
            // another object in each part of the story.
            string path = t == null ? "" : _talk.TryGetValue(t, out Interactable x) && x != null ? Landmarks.Path(x.transform.parent) : Landmarks.Path(t);
            return Part(path);
        }

        private static string Part(string path)
        {
            int at = path.IndexOf("[BEATS]/", StringComparison.Ordinal);
            return at < 0 ? path : path.Substring(at + 8);
        }

        // In some scenes the row of things has an end, and the game says nothing about it.
        private static float _endAt;
        [HarmonyPatch(typeof(PointsOfInterestCamera), "SwitchTarget")]
        private static class End
        {
            private static void Prefix(int ____targetIndex, out int __state) { __state = ____targetIndex; }
            private static void Postfix(PointsOfInterestCamera __instance, int ____targetIndex, int __state)
            {
                if (____targetIndex != __state || __instance != Live || Dialogue.Active || Time.unscaledTime < _endAt) return;
                _endAt = Time.unscaledTime + 1.5f;   // the key repeats while it's held
                Tell.Now("Nothing further that way.");
            }
        }

        private static List<Transform> Targets() { return Live.Targets.Where(t => t != null && t.gameObject.activeInHierarchy).ToList(); }

        private static Transform Current()
        {
            int i = Traverse.Create(Live).Field("_targetIndex").GetValue<int>();
            return i >= 0 && i < Live.Targets.Count ? Live.Targets[i] : null;
        }

        private static string Describe(Transform t)
        {
            List<Transform> all = Targets();
            return "Looking at: " + Name(t) + ", " + (all.IndexOf(t) + 1) + " of " + all.Count + "." + (Prompts.Current != null ? " In reach: " + Prompts.Current + "." : "");
        }

        private static string Name(Transform t)
        {
            if (t == null) return "Nothing";
            string n = Landmarks.View(t);
            if (n.Length > 0) return n;
            var x = t.GetComponentInChildren<Turnfollow.LPEngine.Interactables.Interactable>();
            return x != null && x.InteractionLabel.Length > 0 ? Prompts.Nice(x.InteractionLabel) : "Something";
        }
    }

    // Binoculars: a tone leads to the nearest bird not looked at yet. It moves left and right
    // with the bird, is higher when the bird is above the view and lower when it's below, and
    // rings when the bird is in the middle.
    internal class Birds : MonoBehaviour
    {
        public static bool Looking { get; private set; }
        public static string Note { get; private set; }   // the words about a bird on screen, null when there are none

        private BirdwatchingController _glasses;
        private float _searchAt, _beepAt;
        private BirdwatchingInfo _bird, _shown;
        // The birds to choose from, in an order that stays the same while the binoculars are up,
        // so next and previous reach every bird and lead back to the one before.
        private readonly List<BirdwatchingInfo> _order = new List<BirdwatchingInfo>();
        private int _line = -1;
        private string _text = "";

        private void Update()
        {
            try
            {
                if (_glasses == null || !_glasses.isActiveAndEnabled)
                {
                    if (Time.unscaledTime > _searchAt) { _searchAt = Time.unscaledTime + 1f; _glasses = FindObjectOfType<BirdwatchingController>(); }
                    if (_glasses == null) { Looking = false; Note = null; return; }
                }
                bool on = _glasses.IsBirdwatching;
                if (!on) Note = null;
                if (on != Looking)
                {
                    Looking = on; _order.Clear(); _bird = null; _shown = null; _line = -1; _text = "";
                    if (on)
                    {
                        List<BirdwatchingInfo> all = All();
                        Tell.Now(Controls.F("Binoculars up. " + (all.Count == 0 ? "Nothing new to spot from here." : "Follow the tone with {steer}: left and right, and higher or lower with its pitch. " + Way(all[0])) + " {interact} with nothing in view, or {back}, puts them down."));
                    }
                    else Tell.Queue("Binoculars down.");
                }
                if (!on || Menus.Open || SettingsMenu.Open) return;
                if (Reading()) return;
                Prompt();
                Steer();
            }
            catch (Exception e) { Plugin.Log.LogError("Birds: " + e); }
        }

        private Transform Eye => Traverse.Create(Traverse.Create(_glasses).Field("_raycaster").GetValue()).Field("_rayCastOrigin").GetValue<Transform>();

        // Not looked at yet and near enough for the binoculars, nearest to the middle of the view first.
        private List<BirdwatchingInfo> All()
        {
            Transform eye = Eye;
            return FindObjectsOfType<BirdwatchingInfo>().Where(b => !Traverse.Create(b).Field("_hasBeenSeen").GetValue<bool>() && (Middle(b) - eye.position).magnitude < 98f)
                .OrderBy(b => Vector3.Angle(eye.forward, Middle(b) - eye.position)).ToList();
        }

        private static Vector3 Middle(BirdwatchingInfo b) { Collider c = b.GetComponent<Collider>(); return c != null ? c.bounds.center : b.transform.position; }

        private void Angles(BirdwatchingInfo b, out float right, out float up)
        {
            Transform eye = Eye;
            Vector3 d = Middle(b) - eye.position;
            right = Vector3.SignedAngle(World.Flat(eye.forward), World.Flat(d), Vector3.up);
            up = Mathf.Asin(d.normalized.y) * Mathf.Rad2Deg - Mathf.Asin(eye.forward.y) * Mathf.Rad2Deg;
        }

        private string Way(BirdwatchingInfo b)
        {
            Angles(b, out float right, out float up);
            string s = Mathf.Abs(right) > 150 ? "behind you" : Mathf.Abs(right) < 4 ? "" : (Mathf.Abs(right) > 60 ? "far to the " : Mathf.Abs(right) > 15 ? "to the " : "a little to the ") + (right > 0 ? "right" : "left");
            string v = Mathf.Abs(up) < 3 ? "" : up > 0 ? "higher up" : "lower down";
            string all = s.Length > 0 && v.Length > 0 ? s + ", " + v : s + v;
            return all.Length == 0 ? "Something straight ahead." : "Something " + all + ".";
        }

        private void Steer()
        {
            bool next = Keys.ListNext, prev = !next && Keys.ListPrev;
            if (next || prev)
            {
                List<BirdwatchingInfo> now = All();
                _order.RemoveAll(b => !now.Contains(b));
                _order.AddRange(now.Where(b => !_order.Contains(b)).ToList());
                if (_order.Count == 0) { Tell.Now("Nothing new to spot from here."); return; }
                int at = _order.IndexOf(_bird);
                _bird = _order[at < 0 ? (next ? 0 : _order.Count - 1) : (at + (next ? 1 : -1) + _order.Count) % _order.Count];
#if DEV_TOOLS
                Plugin.Log.LogInfo("BIRD " + _bird.GetInstanceID() + ", " + (_order.IndexOf(_bird) + 1) + " of " + _order.Count + "; by view: " + (now.IndexOf(_bird) + 1));
#endif
                Tell.Now(Way(_bird));
            }
            if (_bird == null || Traverse.Create(_bird).Field("_hasBeenSeen").GetValue<bool>()) _bird = All().FirstOrDefault();
            if (_bird == null) return;
            if (Keys.Down(KeyCode.Z) || Keys.Down(KeyCode.R)) Tell.Now(Way(_bird));
#if DEV_TOOLS
            Angles(_bird, out float r, out float u);
            Dev.TestDriver.BirdAt(r, u);
#endif
            if (Time.unscaledTime < _beepAt) return;
            Angles(_bird, out float right, out float up);
            float off = Mathf.Sqrt(right * right + up * up);
            _beepAt = Time.unscaledTime + Mathf.Lerp(0.15f, 0.6f, off / 60f);
            Sounds.Spot(right, up, off < 1.5f);
        }

        private void Prompt()
        {
            bool showing = Traverse.Create(_glasses).Field("_isPromptShowing").GetValue<bool>();
            BirdwatchingInfo b = showing ? Traverse.Create(_glasses).Field("_activeInfo").GetValue<BirdwatchingInfo>() : null;
            if (b == _shown) return;
            _shown = b;
            if (b != null) { Sounds.Arrive(); Tell.Now(Controls.F("In view: " + BirdName(b) + ". Press {interact}.")); }
        }

        // The game spells the woodpecker with a typed-over letter.
        private static string BirdName(BirdwatchingInfo b) { string s = Prompts.Nice(b.PromptText); return s.EndsWith("pecker") ? "Woodpecker" : s; }

        // Cloanne's words about the bird, line by line.
        private bool Reading()
        {
            Traverse g = Traverse.Create(_glasses);
            if (!g.Field("_isInfoShowing").GetValue<bool>())
            {
                bool closed = _line >= 0;
                _line = -1; _text = ""; Note = null;
                if (closed) { _bird = All().FirstOrDefault(); Tell.Now(_bird == null ? "Nothing new to spot from here." : "Next: s" + Way(_bird).Substring(1)); }
                return false;
            }
            string text = g.Field("_infoText").GetValue<TextMeshProUGUI>().text ?? "";
            string[] lines = Current(g);
            if (lines == null) return true;
            // The game shows a line letter by letter, by moving a mark that hides the rest. The next line has other
            // words, or the mark is back near the start.
            if (_line < 0) { if (text.Length > 0) Say(lines, 0); }
            else if (_line + 1 < lines.Length && (Tell.Plain(text) != Tell.Plain(_text) || Mark(text) < Mark(_text))) Say(lines, _line + 1);
            _text = text;
            return true;
        }

        private static int Mark(string text) { return text.IndexOf("<alpha=", StringComparison.Ordinal); }

        private static string[] _lines;
        private static string[] Current(Traverse g)
        {
            var b = g.Field("_activeInfo").GetValue<BirdwatchingInfo>();
            if (b != null) _lines = b.InfoText;
            return _lines;
        }

        private void Say(string[] lines, int i) { _line = i; Note = "Cloanne: " + Tell.Plain(lines[i]); Tell.Now((i == 0 ? "Cloanne: " : "") + Tell.Plain(lines[i])); }
    }
}
