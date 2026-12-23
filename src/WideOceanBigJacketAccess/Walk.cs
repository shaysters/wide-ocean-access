using System;
using System.Collections.Generic;
using Turnfollow.LPEngine;
using UnityEngine;
using WideOceanBigJacketAccess.Speech;

namespace WideOceanBigJacketAccess
{
    // Feedback for walking by hand: which way you face after a turn, a thud and a word when
    // something is in the way, and Backspace to go back to where you last stood freely.
    internal class Walk : MonoBehaviour
    {
        private static Vector3? _turnTo;
        private Vector3 _last, _was;
        private float _lastYaw, _turned, _still, _pushing, _bumpAt;
        private int _edges;
        private readonly List<Vector3> _safe = new List<Vector3>();
        private string _visit = "";

        // Turns the character on the spot, quickly but smoothly.
        public static void TurnTo(Vector3 to) { _turnTo = to; }

        private void Update()
        {
            try
            {
                if (World.Motor != null)
                {
                    // Moved by the story: the clear spots so far belong to another part of the scene.
                    Vector3 here = World.Motor.transform.position;
                    if ((here - _was).sqrMagnitude > 9f) _safe.Clear();
                    _was = here;
                }
                if (!World.Walking) { _turnTo = null; if (World.Motor != null) { _last = World.Motor.transform.position; _lastYaw = Yaw; _turned = 0; _pushing = 0; } return; }
                string visit = World.Visit;
                if (_visit != visit) { _visit = visit; _safe.Clear(); }
                Transform me = World.Motor.transform;
                if (_turnTo.HasValue) Turn(me);
                Facing();
                Pushing(me);
                if (Keys.Down(KeyCode.Backspace)) Rescue(me);
                else if (Keys.Down(KeyCode.Z)) WhereAmI();
                _last = me.position;
            }
            catch (Exception e) { Plugin.Log.LogError("Walk: " + e); }
        }

        private static float Yaw => World.Motor.transform.eulerAngles.y;

        private void Turn(Transform me)
        {
            float left = World.Bearing(_turnTo.Value);
            float step = 420f * Time.deltaTime;
            if (Mathf.Abs(left) <= step) { me.Rotate(0, left, 0, Space.World); _turnTo = null; }
            else me.Rotate(0, Mathf.Sign(left) * step, 0, Space.World);
            _lastYaw = Yaw; _turned = 0;   // the key that asked for it says where it faces
        }

        private void Facing()
        {
            float by = Mathf.DeltaAngle(_lastYaw, Yaw);
            _lastYaw = Yaw;
            if (Mathf.Abs(by) > 0.2f) { _turned += Mathf.Abs(by); _still = 0; return; }
            if (_turned < 12f) { _still = 0; if (_turned > 0 && Mathf.Abs(by) < 0.01f) _turned = Mathf.Max(0, _turned - Time.deltaTime * 4f); return; }
            _still += Time.deltaTime;
            if (_still < 0.3f) return;
            _turned = 0; _still = 0;
            if (!Settings.Facing.On || Prompts.Current != null || AutoWalk.On) return;
            string s = Mathf.Abs(GameManager.INPUT.GetVerticalRaw()) > 0.1f && Guide.On ? null : World.Compass(Yaw);
            if (s == null) return;
            Target t = Guide.On ? null : InFront();
            Tell.Queue(Tell.Stop(char.ToUpperInvariant(s[0]) + s.Substring(1) + (t != null ? ", towards " + t.Name : "")));
        }

        private static Target InFront()
        {
            Target best = null; float off = 12f;
            foreach (Target t in World.Targets())
            {
                float b = Mathf.Abs(World.Bearing(t.Position));
                if (b < off && World.Flat(t.Position - World.Motor.transform.position).magnitude < 30f) { off = b; best = t; }
            }
            return best;
        }

        private void Pushing(Transform me)
        {
            float dt = Time.deltaTime;
            if (dt <= 0) return;
            float input = GameManager.INPUT.GetVerticalRaw();
            float speed = World.Flat(me.position - _last).magnitude / dt;
            bool trying = Mathf.Abs(input) > 0.5f && !World.Motor.IsInQuickTurn;
            if (trying && speed < 0.45f) _pushing += dt; else { _pushing = 0; if (trying) _edges = 0; }
            if (trying && speed > 1f) Remember(me.position);
            if (_pushing < 0.45f || Time.unscaledTime < _bumpAt) return;
            _bumpAt = Time.unscaledTime + 1.5f; _pushing = 0;
            if (Settings.Walls.On)
            {
                Sounds.Bump();
                if (!Guide.On) Tell.Now(input < 0 ? "Something's behind you." : Obstacle(me));
            }
            if (input > 0) Guide.Bumped();
        }

        // What's in the way, and which side is open.
        private string Obstacle(Transform me)
        {
            CharacterController body = World.Motor.Controller;
            Vector3 chest = me.position + Vector3.up * 0.9f;
            string what = "Blocked";
            if (Physics.Raycast(chest, me.forward, 3f, 1 << 14)) what = "The edge of the area";
            else if (Physics.SphereCast(chest - me.forward * 0.3f, body.radius * 0.6f, me.forward, out RaycastHit hit, 2f, ~(1 << 14), QueryTriggerInteraction.Ignore) && !hit.collider.transform.IsChildOf(World.Root))
            {
                string n = Landmarks.NameFor(hit.collider.transform);
                if (n.Length > 0) what = n;
            }
            var grid = new Grid(body, World.Root, new List<Vector3>());
            float right = Free(grid, me, 60f), left = Free(grid, me, -60f);
            string way = right < 0.7f && left < 0.7f ? ". Turn around" : right > left + 0.4f ? ". Clear to the right" : left > right + 0.4f ? ". Clear to the left" : ". Clear on both sides";
            _edges++;
            return what + way + (_edges > 3 ? Controls.F(", or press {clear} to go back.") : ".");
        }

        private static float Free(Grid grid, Transform me, float turn)
        {
            Vector3 dir = Quaternion.Euler(0, turn, 0) * World.Flat(me.forward).normalized;
            Vector3 at = me.position; float d = 0;
            for (; d < 3f; d += 0.25f)
            {
                if (!grid.Ground(at + dir * 0.25f, at.y, out Vector3 g) || Mathf.Abs(g.y - at.y) > 0.25f || (d > 0.3f && !grid.Fits(g, 0f))) break;
                at = g;
            }
            return d;
        }

        private void Remember(Vector3 p)
        {
            if (!World.Motor.Controller.isGrounded) return;
            if (_safe.Count > 0 && (p - _safe[_safe.Count - 1]).sqrMagnitude < 2.2f) return;
            if (!new Grid(World.Motor.Controller, World.Root, new List<Vector3>()).Fits(p, 0.1f)) return;
            _safe.Add(p);
            if (_safe.Count > 40) _safe.RemoveAt(0);
        }

        private void Rescue(Transform me)
        {
            while (_safe.Count > 0 && (me.position - _safe[_safe.Count - 1]).sqrMagnitude < 1f) _safe.RemoveAt(_safe.Count - 1);
            if (_safe.Count == 0) { Tell.Now("No earlier spot to go back to."); return; }
            Vector3 to = _safe[_safe.Count - 1];
            _safe.RemoveAt(_safe.Count - 1);
            GameManager.PLAYER.SetPositionAndRotation(to + Vector3.up * 0.05f, me.rotation);
            _was = me.position;   // this jump is the mod's own
            Tell.Now("Back at the last clear spot.");
            if (Guide.On) Guide.Begin(Guide.Target);
        }

        private static void WhereAmI()
        {
            Target t = Scanner.Pick();
            string place = DescriptionText.PlaceName(World.SceneName);
            string who = Who.Name();
            Tell.Now((who.Length > 0 ? "You are " + who + ". " : "") + (place != null ? place + ". " : "") + "Facing " + World.Compass(Yaw) + "." + (t != null ? " " + Scanner.Line(t) + "." : "") + (Prompts.Current != null ? " In reach: " + Prompts.Current + "." : ""));
        }
    }
}
