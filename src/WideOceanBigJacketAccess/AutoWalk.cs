using System;
using UnityEngine;
using WideOceanBigJacketAccess.Speech;

namespace WideOceanBigJacketAccess
{
    // Shift+g: the character walks the guide's route by itself, to what you picked. The game's own
    // walking and turning do the moving, as if the arrow keys were held. Any walking or turning key,
    // Escape, or Shift+g again stops it.
    internal class AutoWalk : MonoBehaviour
    {
        public static bool On { get; private set; }
        public static float X, Y;   // what the game reads as the turn and walk keys while it's on

        private static readonly KeyCode[] Moves = { KeyCode.UpArrow, KeyCode.DownArrow, KeyCode.LeftArrow, KeyCode.RightArrow, KeyCode.W, KeyCode.A, KeyCode.S, KeyCode.D, KeyCode.Escape };
        private static float _movedAt, _startAt;
        private static int _nudge;
        private static Vector3 _last;

        private void Update()
        {
            try
            {
                X = Y = 0;
                if (World.Walking && Keys.Shift && Keys.Down(KeyCode.G)) { if (On) Stop("Auto-walk off."); else Begin(Scanner.Pick()); return; }
                if (!On) return;
                if (!Guide.On) { On = false; return; }   // there, or the guide said why it stopped
                foreach (KeyCode k in Moves) if (In.Held(k)) { Stop("Auto-walk off."); return; }
                if (Controls.Moving || Controls.PressedNow(Controls.Btn.B)) { Stop("Auto-walk off."); return; }
                // Somebody talks, a menu opens, the story takes over: you carry on from there.
                if (!World.Walking || Dialogue.Active || Menus.Open || SettingsMenu.Open || Birds.Looking) { Stop(null); return; }
                Vector3 me = World.Motor.transform.position;
                if (World.Flat(me - _last).magnitude > 0.05f || Guide.Planning) { _movedAt = Time.unscaledTime; _last = me; }
                if (Time.unscaledTime - _movedAt > 6f && Time.unscaledTime - _startAt > 6f) { Stop("Auto-walk stopped: it can't get any further. " + Guide.Target?.Name + ", " + World.Where(Guide.Target) + "."); return; }
                Steer();
            }
            catch (Exception e) { Plugin.Log.LogError("AutoWalk: " + e); Stop(null); }
        }

        public static void Begin(Target t)
        {
            if (t == null) { Tell.Now("Nothing to walk to."); return; }
            On = true; _startAt = _movedAt = Time.unscaledTime; _last = World.Motor.transform.position; _nudge = 0;
            Guide.Begin(t);
            if (!Guide.On) { On = false; return; }   // already in reach, or no way there: the guide said so
            Tell.Now("Walking to " + t.Name + ".");
        }

        private static void Stop(string say)
        {
            if (!On) return;
            On = false; X = Y = 0;
            Guide.Stop(null);
            if (say != null) Tell.Now(say);
        }

        // Turn towards the next point of the route, and walk once facing it.
        private void Steer()
        {
            if (Guide.Planning) return;
            Vector3? next = Guide.NextPoint;
            Vector3 aim = next ?? Guide.Target.Position;
            float b = World.Bearing(aim);
            if (Mathf.Abs(b) > 25f) X = Mathf.Sign(b);
            else if (Mathf.Abs(b) > 6f) X = Mathf.Sign(b) * 0.4f;
            // At the end, step forward in short pushes until the thing is in reach.
            if (next.HasValue ? Mathf.Abs(b) < 30f : Mathf.Abs(b) < 6f && ++_nudge % 60 > 30) Y = 1;
        }
    }
}
