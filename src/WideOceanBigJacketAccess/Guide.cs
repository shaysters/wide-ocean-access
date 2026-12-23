using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WideOceanBigJacketAccess.Speech;

namespace WideOceanBigJacketAccess
{
    // Leads the player, who does the walking: a beacon beeps from the direction of the next
    // point on a checked route, and each turn is said. Never moves the character itself.
    internal class Guide : MonoBehaviour
    {
        public static bool On => _target != null;
        public static Target Target => _target;
        public static Vector3? NextPoint => _route != null && _at < _route.Count ? _route[_at] : (Vector3?)null;
        public static bool Planning { get; private set; }

        internal static IEnumerable<Vector3> Points() { return _route ?? new List<Vector3>(); }

        private static Guide _me;
        private static Target _target;
        private static List<Vector3> _route;
        private static int _at;
        private static bool _whole;            // the route really reaches the target
        private static bool _atEnd;            // in reach, only facing it is left
        private static readonly List<Vector3> Blocked = new List<Vector3>();
        private static float _beepAt, _planAt;
        private static int _replans;
        private static bool _wasLined;
        private static Vector3 _lastPos;
        private static bool _taken;            // the story put the player somewhere else
        private static bool _asked;            // the player has just asked for the way

        private void Awake() { _me = this; }

        private void Update()
        {
            try
            {
                if (World.Walking && !Keys.Shift && Keys.Down(KeyCode.G)) { if (On) Stop("Guide off."); else Begin(Scanner.Pick()); }
                if (!On) return;
                if (World.Motor == null || !_target.Alive)
                {
                    // Used, or taken away by the story: what happens next says itself.
                    Stop(null);
                    return;
                }
                Vector3 me = World.Motor.transform.position;
                if ((me - _lastPos).sqrMagnitude > 9f) _taken = true;
                _lastPos = me;
                if (!World.Walking) return;
                if (_taken)
                {
                    // The old route, or one still being looked for, starts at the wrong place.
                    _taken = false; Blocked.Clear(); _replans = 0;
                    if (World.Elsewhere(_target.Position)) { Stop(null); Tell.Queue("The story has moved you on. Guide off."); } else { _asked = false; Plan(true); }
                    return;
                }
                if (Planning || _route == null) return;
                Follow();
            }
            catch (Exception e) { Plugin.Log.LogError("Guide: " + e); Stop(null); }
        }

        public static void Begin(Target t)
        {
            if (t == null) { Tell.Now("Nothing to guide to."); return; }
            _target = t; Blocked.Clear(); _replans = 0; _lastPos = World.Motor.transform.position; _taken = false; _asked = true;
            if (InHand()) { Tell.Now(t.Name + " is in reach."); Stop(null); return; }
            Plan(true);
        }

        public static void Stop(string say)
        {
            _target = null; _route = null; Planning = false;
            if (_me != null) _me.StopAllCoroutines();
            if (say != null) Tell.Now(say);
        }

        // Turning is quick: by the time "In reach" is heard, a key still held has turned the player past the thing.
        // So where the guide leads, the turn stops there by itself, until the key is let go, or held on purpose.
        // The same goes for walking on past it.
        private static bool _heldTurn, _heldGo; private static float _heldAt;
        public static bool HoldsTurn(float key) { return Holds(ref _heldTurn, key); }
        public static bool HoldsGo(float key) { return Holds(ref _heldGo, key); }
        private static bool Holds(ref bool held, float key)
        {
            if (held && (Mathf.Abs(key) < 0.1f || Time.unscaledTime - _heldAt > 1.2f || !World.Walking)) held = false;
            return held;
        }

        private static bool InHand()
        {
            Turnfollow.LPEngine.Interactables.Interactable now = World.Hands != null ? World.Hands.ActiveInteractable : null;
            // Litter gets its prompt only once the player is there: it's a part of the litter.
            return now != null && (now == _target.Interactable || (_target.Interactable == null && _target.Kind == Kind.Thing && now.transform.parent == _target.At));
        }

        private static void Plan(bool announce)
        {
            _me.StopAllCoroutines();
            _me.StartCoroutine(_me.Work(announce));
        }

        private IEnumerator Work(bool announce)
        {
            Planning = true; _atEnd = false; _planAt = Time.unscaledTime;
            Target t = _target;
            var grid = new Grid(World.Motor.Controller, World.Root, Blocked);
            IEnumerator work = grid.Find(World.Motor.transform.position, t.Position, p => World.InReach(t, p), p => World.InReach(t, p, true));
            bool said = false;
            while (work.MoveNext())
            {
                if (!said && announce && Time.unscaledTime - _planAt > 1f) { said = true; Tell.Now("Finding the way to " + t.Name + "."); }
                yield return null;
            }
            Planning = false;
            if (_target != t || World.Motor == null || _taken) yield break;
            _route = grid.Route; _whole = grid.Reached; _at = 1; _wasLined = false; _beepAt = 0;
            float length = 0;
            for (int i = 1; i < _route.Count; i++) length += Vector3.Distance(_route[i - 1], _route[i]);
            Plugin.Log.LogInfo("Guide: " + t.Name + (_whole ? "" : " (partial)") + ", " + _route.Count + " points, " + length.ToString("F1") + " m, looked at " + grid.Looked + " cells in " + (Time.unscaledTime - _planAt).ToString("F2") + " s");
            if (!_whole && length < 1f) { Stop("No way to " + t.Name + " from here."); yield break; }
            string head = !_whole ? "No clear way all the way to " + t.Name + "; this goes as close as I can. " : announce && length >= 1f ? "Guide to " + t.Name + ", " + World.Metres(length) + ". " : "";
            string say = !AutoWalk.On ? head + Leg() : _whole ? "" : head.Trim();
            if (_asked) Tell.Now(say); else Tell.Gently(say);
            _asked = false;
        }

        // "2 o'clock, 5 metres": which way to turn, and how far to walk, for the next point.
        private static string Leg()
        {
            if (_atEnd || _at >= _route.Count)
            {
                float t = World.Bearing(World.FacePoint(_target));
                return Mathf.Abs(t) < 15f ? _target.Name + ", straight ahead." : World.TurnTo(t) + " to face " + _target.Name + ".";
            }
            Vector3 p = _route[_at];
            float b = World.Bearing(p), d = World.Flat(p - World.Motor.transform.position).magnitude;
            string way = Mathf.Abs(b) < 15f ? "Straight ahead" : World.Way(b);
            string s = char.ToUpperInvariant(way[0]) + way.Substring(1) + ", " + World.Metres(d) + ".";
            return s;
        }

        // What r says while the guide is on.
        public static string Status()
        {
            if (_route == null) return "Still finding the way to " + _target.Name + ".";
            float left = 0; Vector3 last = World.Motor.transform.position;
            for (int i = _at; i < _route.Count; i++) { left += Vector3.Distance(last, _route[i]); last = _route[i]; }
            return "Guide to " + _target.Name + ". " + Leg() + (_at < _route.Count - 1 ? " " + World.Metres(left) + " left in all." : "");
        }

        public static void FaceNext()
        {
            Vector3 to = _route == null || _atEnd || _at >= _route.Count ? World.FacePoint(_target) : _route[_at];
            Walk.TurnTo(to);
            Tell.Now(_route == null ? "Facing " + _target.Name + "." : _atEnd || _at >= _route.Count ? "Facing " + _target.Name + "." : "Ahead, " + World.Metres(World.Flat(to - World.Motor.transform.position).magnitude) + ".");
        }

        // The player walked into something on the way.
        public static void Bumped()
        {
            if (!On || Planning || _route == null || _atEnd) return;
            if (Mathf.Abs(NextPoint.HasValue ? World.Bearing(NextPoint.Value) : 0) > 35f) return;   // not walking along the route
            if (++_replans > 12) { Stop(Controls.F("I can't find a way past this. Guide off. {clear} takes you back to the last clear spot.")); return; }
            Transform me = World.Motor.transform;
            Blocked.Add(me.position + me.forward * (World.Motor.Controller.radius + 0.35f));
#if DEV_TOOLS
            if (Dev.Sandbox.On) Dev.TestDriver.Probe();
#endif
            Tell.Gently("Blocked. Finding another way.");
            Plan(false);
        }

        private void Follow()
        {
            Transform me = World.Motor.transform;
            if (InHand()) { Sounds.Arrive(); _heldAt = Time.unscaledTime; _heldTurn = _heldGo = true; Stop(null); return; }   // the prompt was read as it appeared
            if (_target.Kind == Kind.Goal || _target.Kind == Kind.Scenery)
            {
                if (World.InReach(_target, me.position) && _target.Kind == Kind.Scenery) { string n = _target.Name; Sounds.Arrive(); Stop(null); Tell.Gently("You're at " + n + ". " + Prompts.Scenery()); return; }
            }

            Vector3 aim;
            if (!_atEnd && _at < _route.Count)
            {
                aim = _route[_at];
                Vector3 gap = World.Flat(aim - me.position);
                Vector3 leg = World.Flat(aim - _route[_at - 1]);
                bool last = _at == _route.Count - 1;
                float along = leg.sqrMagnitude < 0.01f ? 1f : Vector3.Dot(World.Flat(me.position - _route[_at - 1]), leg.normalized) / leg.magnitude;
                float aside = leg.sqrMagnitude < 0.01f ? 0f : Vector3.Cross(leg.normalized, World.Flat(me.position - _route[_at - 1])).magnitude;
                if (gap.magnitude < (last ? 0.35f : 0.5f) || (along >= 1f && aside < (last ? 0.4f : 0.7f)))
                {
                    _at++; _wasLined = false; _beepAt = 0;
                    if (_at >= _route.Count) { End(); return; }
                    Sounds.Point();
                    aim = _route[_at];
                    // Short pieces straight on need no words: the chime is enough.
                    if (!AutoWalk.On && (Mathf.Abs(World.Bearing(aim)) > 15f || World.Flat(aim - me.position).magnitude > 2.5f)) Tell.Gently(Leg());
                }
                else if ((aside > 1.6f || along < -1.5f / Mathf.Max(leg.magnitude, 0.5f)) && Time.unscaledTime - _planAt > 1.5f)
                {
                    // Off the route: a new one from here.
                    Plan(false);
                    return;
                }
            }
            else
            {
                aim = World.FacePoint(_target);
                // Wandered off again after reaching the end.
                if (!World.InReach(_target, me.position, true) && (World.Flat(aim - me.position).magnitude > 1.5f ? Time.unscaledTime - _planAt > 2f : _whole && Time.unscaledTime - _planAt > 4f)) { Plan(false); return; }
            }

            float bearing = World.Bearing(aim), distance = World.Flat(aim - me.position).magnitude;
            bool lined = Mathf.Abs(bearing) < 8f;
            if (lined && !_wasLined) _beepAt = 0;   // at once when the turn is right
            _wasLined = lined;
            if (Time.unscaledTime >= _beepAt)
            {
                _beepAt = Time.unscaledTime + Mathf.Lerp(0.35f, 1.1f, Mathf.Clamp01(distance / 10f));
                Sounds.Beacon(bearing);
            }
        }

        private static void End()
        {
            if (!_whole) { Sounds.Arrive(); string n = _target.Name; string where = World.Where(_target); Stop("This is as close as the ground allows. " + n + ", " + where + "."); return; }
            _atEnd = true;
            if (_target.Interactable != null || _target.Litter)
            {
                float b = World.Bearing(World.FacePoint(_target));
                Sounds.Point();
                if (!AutoWalk.On) Tell.Gently(Mathf.Abs(b) < 15f ? _target.Name + ", just ahead." : Leg());
            }
        }
    }
}
