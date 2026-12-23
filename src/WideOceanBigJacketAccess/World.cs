using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Turnfollow.LPEngine;
using Turnfollow.LPEngine.Actions;
using Turnfollow.LPEngine.Actions.Triggers;
using Turnfollow.LPEngine.Interactables;
using Turnfollow.LPEngine.Players;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WideOceanBigJacketAccess
{
    internal enum Kind { Person, Thing, Goal, Scenery }

    // Something in the scene the scanner can name and the guide can lead to.
    internal class Target
    {
        public string Name;
        public Kind Kind;
        public Interactable Interactable;   // null for goals and scenery
        public Collider Area;               // what has to be reached or touched
        public Transform At;
        public Renderer Look;               // scenery: how far it spreads
        public string About;                // description key

        public bool Alive => At != null && At.gameObject.activeInHierarchy && (Interactable == null || Interactable.CanInteract()) && !(Kind == Kind.Goal && World.Been(this));
        public Vector3 Position => Area != null && Area.enabled ? Area.bounds.center : Look != null ? Look.bounds.center : At.position;
        public bool Litter;                // gets its prompt only once it's looked at from close by
        // Litter is listed by its parent from afar, and by its prompt when you're beside it: the same thing.
        public bool Same(Target o)
        {
            return o != null && o.Kind == Kind && (o.At == At || (Litter && o.At != null && o.At.parent == At) || (o.Litter && At != null && At.parent == o.At));
        }
    }

    // What's around the player: who and what can be interacted with, places the story needs
    // the player to walk to, and landmarks.
    internal static class World
    {
        // The character the player walks as, null in menus and sitting scenes.
        public static PlayerMotor Motor
        {
            get
            {
                BasePlayerAndCameraSingleton pcs = GameManager.PLAYER;
                if (pcs == null || pcs.Player == null) return null;
                if (pcs != _pcs) { _pcs = pcs; _motor = pcs.Player.GetComponentInChildren<PlayerMotor>(); _interactor = pcs.Player.GetComponentInChildren<Interactor>(); }
                return _motor;
            }
        }
        private static BasePlayerAndCameraSingleton _pcs;
        private static PlayerMotor _motor;
        private static Interactor _interactor;

        public static Transform Root => _pcs != null ? _pcs.transform : null;
        public static Interactor Hands { get { _ = Motor; return _interactor; } }

        // The player can walk right now: no dialogue, menu, transition or cutscene.
        public static bool Walking => Motor != null && Motor.isActiveAndEnabled && !GameManager.PAUSE.IsPaused() && !Dialogue.Active && !Menus.Open
                                      && !GameManager.TransitionManager.IsInTransition && !SettingsMenu.Open;

        public static string SceneName => SceneNow(out _);

        // This visit to the scene: the same chapter started again is another visit, with everything in it new.
        public static string Visit { get { string name = SceneNow(out int handle); return name + "#" + handle; } }

        private static string SceneNow(out int handle)
        {
            handle = 0; int rvHandle = 0;
            {
                // The chapter's own scene is loaded after its base level. One chapter loads two places
                // at once, one far above the other: the player is in the one with ground at their height.
                string last = "", rv = null;
                for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
                {
                    Scene s = SceneManager.GetSceneAt(i); string n = s.name;
                    if (n == "CONTROL_SCENE" || n.EndsWith("BASE_LEVEL")) continue;
                    if (last.Length == 0) { last = n; handle = s.handle; }
                    if (n.StartsWith("RV_")) { rv = n; rvHandle = s.handle; }
                }
                if (rv == null || rv == last || Motor == null || Motor.transform.position.y <= 50f) return last;
                handle = rvHandle; return rv;
            }
        }

        private static readonly string[] PersonWords = { "mord", "ben", "brad", "cloanne", "alan", "meryl", "teen", "teens", "ranger", "guy", "man", "kids", "girls" };

        // Nearest first is the caller's job.
        public static List<Target> Targets()
        {
            var found = new List<Target>();
            foreach (Interactable x in UnityEngine.Object.FindObjectsOfType<Interactable>())
            {
                if (!x.isActiveAndEnabled || !x.CanInteract()) continue;
                if (!Usable(x)) { Hidden(x, x.InteractionLabel, "other layer"); continue; }
                string label = Prompts.Nice(x.InteractionLabel);
                if (label.Length == 0) label = Prompts.Nice(FirstPrompt(x));
                if (label.Length == 0) label = Landmarks.NameFor(x.transform);
                if (label.Length == 0) continue;
                Collider c = x.GetComponent<Collider>();
                if (c == null || !c.enabled) continue;
                // A leftover label on a part of something that has a label itself ("Brad" on a teenager).
                bool inner = false;
                for (Transform p = x.transform.parent != null ? x.transform.parent.parent : null; p != null && !inner; p = p.parent)
                    foreach (Transform c2 in p) if (c2 != x.transform) { var outer = c2.GetComponent<Interactable>(); if (outer != null && outer.isActiveAndEnabled && (label == "Brad" || Flat(c2.position - x.transform.position).magnitude < 1.5f)) inner = true; }
                if (inner) { Hidden(x, label, "leftover"); continue; }
                bool person = label.ToLowerInvariant().Split(' ', '&').Any(w => PersonWords.Contains(w)) && label.Split(' ').Length <= 4;
                string name = Landmarks.Clearer(label, x.transform);
                bool give = name.StartsWith("Give the stick to");
                found.Add(new Target { Name = name, Kind = person || give ? Kind.Person : Kind.Thing, Interactable = x, Area = c, At = x.transform, About = give ? name : label });
            }
            // The game's "stick" is a prompt area around a solid thing with a prompt of its own: once is enough.
            found.RemoveAll(t => found.Any(o => o != t && o.At.parent == t.At.parent && o.Interactable is OneShotInteractable && t.Interactable is InTriggerInteractable && !Reachable(o)));
            foreach (OnTriggerEnterActionTrigger x in UnityEngine.Object.FindObjectsOfType<OnTriggerEnterActionTrigger>())
            {
                string name = Landmarks.Goal(x);
                Collider c = x.GetComponent<Collider>();
                if (name == null || c == null || !c.enabled) continue;
                var goal = new Target { Name = name, Kind = Kind.Goal, Area = c, At = x.transform, About = name };
                if (!Been(goal)) found.Add(goal);
            }
            found.AddRange(Litter(found));
            if (Motor != null) found.RemoveAll(t => Elsewhere(t.Position));
            return found;
        }

        // In another place, loaded far below or above this one. The story takes the player there by itself.
        public static bool Elsewhere(Vector3 p) { return Motor != null && Mathf.Abs(p.y - Motor.transform.position.y) > 25f; }

        // Some places work once, but stay switched on. After standing in one for a moment, it's done.
        private static readonly Dictionary<Transform, float> _been = new Dictionary<Transform, float>();
        public static bool Been(Target goal)
        {
            if (_been.TryGetValue(goal.At, out float since) && Time.time - since > 0.6f) return true;
            if (!Walking) return false;
            if (!InReach(goal, Motor.transform.position)) _been.Remove(goal.At);
            else if (!_been.ContainsKey(goal.At)) { _been[goal.At] = Time.time; if (goal.At.parent != null) Beats.Began(goal.At.parent); }
            return false;
        }

        // Test runs note once whatever the scanner leaves out, so nothing gets lost unseen.
        private static readonly HashSet<int> _hidden = new HashSet<int>();
        private static void Hidden(Interactable x, string label, string why)
        {
#if DEV_TOOLS
            if (Dev.Sandbox.On && _hidden.Add(x.GetInstanceID())) Plugin.Log.LogInfo("HIDDEN " + label + ", " + why + ": " + Landmarks.Path(x.transform));
#endif
        }

        // Litter lies in plain sight, but the game switches its prompt on only when the player is near.
        private static readonly List<Interactable> _litter = new List<Interactable>();
        private static string _litterFor = "";
        private static IEnumerable<Target> Litter(List<Target> found)
        {
            string scene = SceneName, visit = Visit;
            if (visit != _litterFor)
            {
                _litterFor = visit; _litter.Clear();
                if (scene.EndsWith("_Demo"))
                    _litter.AddRange(Resources.FindObjectsOfTypeAll<Interactable>().Where(x => x.gameObject.scene.isLoaded && x.transform.parent != null && x.transform.parent.name.StartsWith("Trash")));
            }
            return _litter.Where(x => x != null && !x.isActiveAndEnabled && x.transform.parent.gameObject.activeInHierarchy)
                .Select(x => new Target { Name = Prompts.Nice(x.InteractionLabel), Kind = Kind.Thing, Litter = true, At = x.transform.parent, Look = x.transform.parent.GetComponentInChildren<Renderer>(), About = Prompts.Nice(x.InteractionLabel) })
                .Where(t => t.Look != null && t.Name.Length > 0 && !found.Any(o => o.Name == t.Name && Flat(o.Position - t.Position).magnitude < 1f)).ToList();
        }

        public static string FirstPrompt(Interactable x)
        {
            string[] all = x is MultiPromptInteractable ? Traverse.Create(x).Field("_promptStrings").GetValue<string[]>() : null;
            return all != null && all.Length > 0 ? all[0] : "";
        }

        // The label can really appear: an area the player walks into, or something on the
        // layer the player's "hand" ray looks at. (Leftover labels on other layers never can.)
        private static bool Usable(Interactable x)
        {
            if (x is InTriggerInteractable || x is InTriggerMultiPromptInteractable) return true;
            int mask = RayMask;
            return mask != 0 && (mask & (1 << x.gameObject.layer)) != 0;
        }

        private static bool Reachable(Target t) { return Usable(t.Interactable); }

        // ---- The "hand" ray of the current character ----

        public static int RayMask => Hands is RayCastInteractor r ? Traverse.Create(r).Field("_castLayer").GetValue<int>() : 0;
        public static float RayLength => Hands is RayCastInteractor r ? Traverse.Create(r).Field("_maxCastDistance").GetValue<float>() : 0f;
        public static Vector3 RayStart(Vector3 feet)
        {
            if (!(Hands is RayCastInteractor r)) return feet + Vector3.up;
            Transform o = Traverse.Create(r).Field("_castOrigin").GetValue<Transform>();
            return feet + Vector3.up * (o.position.y - Motor.transform.position.y);
        }

        // Some characters reach out well to one side of where they face: whoever carries the stick, about 30 degrees.
        private static float HandYaw
        {
            get
            {
                if (!(Hands is RayCastInteractor r)) return 0f;
                Transform o = Traverse.Create(r).Field("_castOrigin").GetValue<Transform>(), aim = Traverse.Create(r).Field("_castTarget").GetValue<Transform>();
                Vector3 way = Flat(aim != null ? aim.position - o.position : o.forward);
                return way.sqrMagnitude < 0.0001f ? 0f : Vector3.SignedAngle(Flat(Motor.transform.forward), way, Vector3.up);
            }
        }

        // Where to turn to so that the target is in reach. Further off, simply where it is.
        public static Vector3 FacePoint(Target t)
        {
            Vector3 me = Motor.transform.position, gap = Flat(t.Position - me);
            if (t.Litter || t.Area == null || t.Interactable == null || t.Kind == Kind.Goal || t.Kind == Kind.Scenery || t.Interactable is InTriggerInteractable || t.Interactable is InTriggerMultiPromptInteractable || gap.magnitude > 2.5f) return t.Position;
            return me + Quaternion.AngleAxis(-HandYaw, Vector3.up) * gap;
        }

        // Would the target be in reach from here (for a ray, after turning to it)?
        // "Barely" also counts the outer edge of an area, for where something solid keeps the player there.
        public static bool InReach(Target t, Vector3 feet, bool barely = false)
        {
            if (t.Litter) return LitterInReach(t, feet);
            if (t.Area == null) return Flat((t.Look != null ? t.Look.bounds.ClosestPoint(feet) : t.Position) - feet).magnitude < 1.2f;
            CharacterController body = Motor.Controller;
            if (t.Kind == Kind.Goal || t.Interactable is InTriggerInteractable || t.Interactable is InTriggerMultiPromptInteractable)
            {
                // The player's own collider has to be a little way inside the area.
                Vector3 chest = feet + body.center;
                Vector3 near = Closest(t.Area, chest);
                Vector3 gap = near - chest;
                return Flat(gap).magnitude < (barely ? body.radius - 0.12f : body.radius * 0.5f) && Mathf.Abs(gap.y) < body.height * 0.5f - 0.1f;
            }
            Vector3 from = RayStart(feet);
            Vector3 to = Flat(t.Area.bounds.center - from);
            if (to.sqrMagnitude < 0.01f) return false;
            return Physics.Raycast(from, to.normalized, out RaycastHit hit, RayLength - 0.15f, RayMask) && hit.collider == t.Area;
        }

        // Litter gets its prompt when the player stands close and the character's level look lands
        // on it. From the top of a slope the look passes over it; from right above it, too.
        private static bool LitterInReach(Target t, Vector3 feet)
        {
            var seen = t.At.GetComponentInChildren<IsLookedAtActionTrigger>();
            var eyes = Motor.GetComponentInParent<IsLookingActor>() ?? Motor.GetComponentInChildren<IsLookingActor>();
            Collider box = seen != null ? seen.GetComponent<Collider>() : null;
            Transform look = eyes != null ? Traverse.Create(eyes).Field("_lookCastOrigin").GetValue<Transform>() : null;
            if (box == null || look == null) return Flat(t.Position - feet).magnitude < 1.2f;
            float gap = Flat(box.bounds.center - feet).magnitude;
            float from = Flat(look.position - Motor.transform.position).magnitude;
            float thick = Mathf.Min(box.bounds.extents.x, box.bounds.extents.z), far = gap - from - thick;
            if (far < 0.15f || far > seen.MaxDistance - 0.1f) return false;
            float up = Mathf.Tan(Mathf.Asin(Mathf.Clamp(look.forward.y, -0.9f, 0.9f)));
            float high = feet.y + (look.position.y - Motor.transform.position.y) + up * far;
            if (high < box.bounds.min.y + 0.05f || high > box.bounds.max.y - 0.05f) return false;
            SphereCollider area = t.At.GetComponentsInChildren<SphereCollider>(true).FirstOrDefault(c => c.isTrigger && c.GetComponent<Interactable>() != null);
            if (area == null) return true;
            Vector3 mid = area.transform.TransformPoint(area.center);
            return Flat(mid - feet).magnitude < area.radius * Mathf.Abs(area.transform.lossyScale.x) + Motor.Controller.radius - 0.1f;
        }

        public static Vector3 Closest(Collider c, Vector3 p)
        {
            return c is MeshCollider m && !m.convex ? c.bounds.ClosestPoint(p) : c.ClosestPoint(p);
        }

        public static Vector3 Flat(Vector3 v) { v.y = 0; return v; }

        // ---- Directions ----

        // Degrees from where the player faces: 0 ahead, 90 right.
        public static float Bearing(Vector3 to)
        {
            Vector3 d = Flat(to - Motor.transform.position);
            return d.sqrMagnitude < 0.0001f ? 0f : Vector3.SignedAngle(Flat(Motor.transform.forward), d, Vector3.up);
        }

        // Where something is from here, in the style chosen in the settings: 2 o'clock, north-east,
        // or ahead on your right.
        public static string Way(float bearing)
        {
            switch (Settings.Directions.Index)
            {
                case 1: return Compass(Motor.transform.eulerAngles.y + bearing);
                case 2: return Words(bearing);
                default: return Clock(bearing);
            }
        }

        // Which way to turn to face something there: "Turn to 2 o'clock", "Turn north-east", "Turn right".
        public static string TurnTo(float bearing)
        {
            switch (Settings.Directions.Index)
            {
                case 1: return "Turn " + Compass(Motor.transform.eulerAngles.y + bearing);
                case 2:
                    float a = Mathf.Abs(bearing);
                    return a > 135f ? "Turn around" : (a < 60f ? "Turn a little " : "Turn ") + (bearing > 0 ? "right" : "left");
                default: string c = Clock(bearing); return c == "behind you" ? "Turn around" : c == "ahead" ? "Turn a little " + (bearing > 0 ? "right" : "left") : "Turn to " + c;
            }
        }

        private static readonly string[] Sides = { "ahead", "ahead on your right", "on your right", "behind you on the right", "behind you", "behind you on the left", "on your left", "ahead on your left" };
        public static string Words(float bearing) { return Sides[Mathf.RoundToInt(((bearing % 360f) + 360f) % 360f / 45f) % 8]; }

        public static string Clock(float bearing)
        {
            int h = Mathf.RoundToInt(((bearing % 360f) + 360f) % 360f / 30f) % 12;
            return h == 0 ? "ahead" : h == 6 ? "behind you" : h + " o'clock";
        }

        private static readonly string[] Winds = { "north", "north-east", "east", "south-east", "south", "south-west", "west", "north-west" };
        public static string Compass(float yaw) { return Winds[Mathf.RoundToInt(((yaw % 360f) + 360f) % 360f / 45f) % 8]; }

        public static string Metres(float d)
        {
            int m = Mathf.Max(1, Mathf.RoundToInt(d));
            return m == 1 ? "1 metre" : m + " metres";
        }

        public static string Where(Target t)
        {
            Vector3 me = Motor.transform.position;
            float d = Flat(t.Position - me).magnitude, up = t.Position.y - me.y - 1f;
            string s = Way(Bearing(t.Position)) + ", " + Metres(d);
            if (Mathf.Abs(up) > 2.5f) s += up > 0 ? ", higher up" : ", lower down";
            return s;
        }
    }
}
