using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;

namespace WideOceanBigJacketAccess
{
    // Controllers, read from the same place as the game reads them (Unity's Gamepad.current), so the mod
    // and the game always see the same controller and the same presses. The mod's buttons become its
    // keyboard keys for the frame they're pressed in ("virtual keys"), so every part of the mod works the
    // same either way. The mod also knows whether the keyboard or a controller was used last, and names
    // the keys or buttons of that one in everything it says.
    internal class Controls : MonoBehaviour
    {
        public enum Btn { A, B, X, Y, LB, RB, LT, RT, View, Menu, LS, RS, Up, Down, Left, Right }

        public static bool UsingPad { get; private set; }
        public static bool LtHeld { get { Poll(); return Has(Btn.LT, _now); } }
        public static bool HeldNow(Btn b) { Poll(); return Has(b, _now); }
        public static bool PressedNow(Btn b) { Poll(); return Has(b, _now) && !Has(b, _before); }

        private static int _now, _before;          // a bit for each Btn
        private static Vector2 _stick;
        private static bool _sony;                 // the connected controller is a PlayStation one
        private static readonly HashSet<KeyCode> Virtual = new HashSet<KeyCode>();
        private static bool _vShift, _vCtrl;
        private static int _virtualFrame = -1;
        private static float _repeatAt;
        private static int _repeatDir;

        private static bool Has(Btn b, int bits) { return (bits & (1 << (int)b)) != 0; }

        // ---- What the rest of the mod asks ----

        public static bool VirtualDown(KeyCode k) { Poll(); return Virtual.Contains(k); }
        public static bool VirtualHeld(KeyCode k)
        {
            Poll();
            if (k == KeyCode.LeftShift) return _vShift;
            if (k == KeyCode.LeftControl) return _vCtrl;
            return Virtual.Contains(k);
        }

        // The stick or the d-pad is pushed: auto-walk stops for that, as for the walking keys.
        public static bool Moving { get { Poll(); return _stick.sqrMagnitude > 0.25f || Has(Btn.Up, _now) || Has(Btn.Down, _now) || Has(Btn.Left, _now) || Has(Btn.Right, _now); } }

        // The game's own interact button was pressed.
        public static bool InteractPressed => PressedNow(Btn.A);

        // ---- Reading the controller ----

        private void Update() { Poll(); }

        // Read once a frame, by whichever part of the mod asks first, so the order the parts run in doesn't matter.
        private static int _polled = -1;
        private static bool _stickOut, _seen;
        private static void Poll()
        {
            if (_polled == Time.frameCount) return;
            _polled = Time.frameCount;
            try
            {
                _before = _now;
                Read(out _now, out _stick);
                bool stickOut = _stick.sqrMagnitude > 0.25f;
                bool pressed = _seen && ((_now & ~_before) != 0 || (stickOut && !_stickOut));   // a drifting stick doesn't count
                _stickOut = stickOut; _seen = _kind != "none";
                if (pressed && Focused) UsingPad = true;
                else if (In.KeyboardUsed()) UsingPad = false;
                MakeVirtual();
            }
            catch (Exception e) { Plugin.Log.LogError("Controls: " + e); }
        }

        private static bool Focused
        {
            get
            {
#if DEV_TOOLS
                if (Dev.Sandbox.On) return true;   // test games run in the background
#endif
                return Application.isFocused;
            }
        }

        private static string _kind = "none";
        private static float _scanAt;

        private static void Read(out int bits, out Vector2 stick)
        {
            bits = 0; stick = Vector2.zero;
            if (!Focused) return;
            Gamepad g = Gamepad.current;
            if (Time.unscaledTime > _scanAt)
            {
                _scanAt = Time.unscaledTime + 2f;
                _sony = IsSony(g);
                string kind = g == null ? "none" : g.layout + (_sony ? ", PlayStation" : "");
                if (kind != _kind) { _kind = kind; Plugin.Log.LogInfo("Controller: " + kind); }
            }
            if (g == null) { Unknown(); return; }
            // By place, as the game does it: A is the lower button, Cross on a PlayStation controller.
            Set(ref bits, Btn.A, g.buttonSouth.isPressed); Set(ref bits, Btn.B, g.buttonEast.isPressed); Set(ref bits, Btn.X, g.buttonWest.isPressed); Set(ref bits, Btn.Y, g.buttonNorth.isPressed);
            Set(ref bits, Btn.LB, g.leftShoulder.isPressed); Set(ref bits, Btn.RB, g.rightShoulder.isPressed);
            Set(ref bits, Btn.LT, g.leftTrigger.ReadValue() > 0.4f); Set(ref bits, Btn.RT, g.rightTrigger.ReadValue() > 0.4f);
            Set(ref bits, Btn.View, g.selectButton.isPressed); Set(ref bits, Btn.Menu, g.startButton.isPressed);
            Set(ref bits, Btn.LS, g.leftStickButton.isPressed); Set(ref bits, Btn.RS, g.rightStickButton.isPressed);
            Set(ref bits, Btn.Up, g.dpad.up.isPressed); Set(ref bits, Btn.Down, g.dpad.down.isPressed); Set(ref bits, Btn.Left, g.dpad.left.isPressed); Set(ref bits, Btn.Right, g.dpad.right.isPressed);
            // The game walks with either stick.
            Vector2 left = g.leftStick.ReadValue(), right = g.rightStick.ReadValue();
            stick = left.sqrMagnitude >= right.sqrMagnitude ? left : right;
        }

        // A controller newer than the game, such as a DualSense, isn't a gamepad to it, and nothing on it works.
        // Pressing its buttons would be met with silence, so say why.
        private static float _unknownAt = -100f;
        private static void Unknown()
        {
            if (Time.unscaledTime - _unknownAt < 20f || !In.JoystickPressed()) return;
            _unknownAt = Time.unscaledTime;
            Speech.Tell.Now("The game can't use this controller by itself. Start the game from Steam, with Steam Input turned on for the controller, or use DS4Windows.");
        }

        // Steam and DS4Windows present a PlayStation controller as an Xbox one, but its own name is still in Windows' list.
        private static bool IsSony(Gamepad g)
        {
#if DEV_TOOLS
            if (Dev.Sandbox.On) return Dev.FakeButtons.Sony;
#endif
            return g != null && (g is DualShockGamepad || Array.Exists(In.JoystickNames(), IsSony));
        }

        private static bool IsSony(string n)
        {
            if (string.IsNullOrEmpty(n)) return false;
            n = n.ToLowerInvariant();
            if (n.Contains("xbox")) return false;   // "Xbox Wireless Controller"
            return n.Contains("wireless controller") || n.Contains("dualsense") || n.Contains("dualshock") || n.Contains("playstation") || n.Contains("sony") || n.Contains("ps4") || n.Contains("ps5");
        }

        private static void Set(ref int bits, Btn b, bool on) { if (on) bits |= 1 << (int)b; }

        // ---- Buttons to keys ----

        private static void Press(KeyCode k, bool shift = false, bool ctrl = false) { Virtual.Add(k); _vShift |= shift; _vCtrl |= ctrl; }

        private static void MakeVirtual()
        {
            Virtual.Clear(); _vShift = _vCtrl = false; _virtualFrame = Time.frameCount;
            bool lt = LtHeld;
            if (SettingsMenu.Open)
            {
                // The settings list: up and down move (held, they repeat), A or right changes, B or View closes.
                int dir = Has(Btn.Up, _now) || _stick.y > 0.6f ? -1 : Has(Btn.Down, _now) || _stick.y < -0.6f ? 1 : 0;
                if (dir != 0 && (dir != _repeatDir || Time.unscaledTime > _repeatAt))
                {
                    _repeatAt = Time.unscaledTime + (dir != _repeatDir ? 0.45f : 0.15f);
                    Press(dir < 0 ? KeyCode.UpArrow : KeyCode.DownArrow);
                }
                _repeatDir = dir;
                if (PressedNow(Btn.A) || PressedNow(Btn.Right)) Press(KeyCode.Return);
                if (PressedNow(Btn.Left)) Press(KeyCode.LeftArrow);
                if (PressedNow(Btn.B) || PressedNow(Btn.View)) Press(KeyCode.Escape);
                return;
            }
            _repeatDir = 0;
            if (PressedNow(Btn.View)) { if (lt) Press(KeyCode.H); else Press(KeyCode.M); }
            if (PressedNow(Btn.RB)) { if (lt) Press(KeyCode.PageDown, ctrl: true); else Press(Dialogue.Active ? KeyCode.Period : KeyCode.PageDown); }
            if (PressedNow(Btn.LB)) { if (lt) Press(KeyCode.PageUp, ctrl: true); else Press(Dialogue.Active ? KeyCode.Comma : KeyCode.PageUp); }
            if (PressedNow(Btn.Y)) Press(KeyCode.G, shift: lt);
            if (PressedNow(Btn.X)) Press(KeyCode.X, shift: lt);
            if (PressedNow(Btn.RT)) Press(KeyCode.Slash);
            if (PressedNow(Btn.RS)) Press(lt ? KeyCode.Z : KeyCode.R);
            if (PressedNow(Btn.LS)) Press(KeyCode.I);
            if (lt && PressedNow(Btn.B)) Press(KeyCode.Backspace);
        }

        // ---- The game mustn't also act on the mod's buttons ----

        // With LT held, A and B are the mod's.
        public static bool BlockInteract => LtHeld;
        public static bool BlockBack => LtHeld;
        // The game opens its menu with View as well as Menu; View is the mod's.
        public static bool BlockStart => !HeldNow(Btn.Menu);

        // ---- Names ----

        public static bool Sony => Settings.PadNames.Index == 2 || (Settings.PadNames.Index == 0 && _sony);

        public static string Name(Btn b)
        {
            if (Sony)
                switch (b)
                {
                    case Btn.A: return "Cross"; case Btn.B: return "Circle"; case Btn.X: return "Square"; case Btn.Y: return "Triangle";
                    case Btn.LB: return "L1"; case Btn.RB: return "R1"; case Btn.LT: return "L2"; case Btn.RT: return "R2";
                    case Btn.View: return "Create or Share"; case Btn.Menu: return "Options"; case Btn.LS: return "L3"; case Btn.RS: return "R3";
                }
            switch (b)
            {
                case Btn.LS: return "Left stick click"; case Btn.RS: return "Right stick click";
                case Btn.View: return "View"; case Btn.Menu: return "Menu";
                default: return b.ToString();
            }
        }

        public static string InteractName => Name(Btn.A);
        public static string BackName => Name(Btn.B);

        private static string With(Btn b) { return Name(Btn.LT) + " plus " + Name(b); }

        // Fills in {interact}, {list} and the rest with the keys or the buttons in use.
        public static string F(string text) { return F(text, UsingPad); }

        public static string F(string text, bool p)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf('{') < 0) return text;
            return text
                .Replace("{interact}", p ? InteractName : "Space")
                .Replace("{back}", p ? BackName : "Escape")
                .Replace("{look}", p ? "Left and Right on the stick" : "Left and Right")
                .Replace("{list}", p ? Name(Btn.RB) : Settings.Laptop ? "apostrophe" : "Page Down")
                .Replace("{category}", p ? With(Btn.RB) : Settings.Laptop ? "right bracket" : "Control with Page Down")
                .Replace("{guide}", p ? Name(Btn.Y) : "g")
                .Replace("{walk}", p ? With(Btn.Y) : "Shift g")
                .Replace("{face}", p ? Name(Btn.RT) : "slash")
                .Replace("{describe}", p ? Name(Btn.X) : "x")
                .Replace("{todo}", p ? Name(Btn.LS) : "i")
                .Replace("{clear}", p ? With(Btn.B) : "Backspace")
                .Replace("{where}", p ? With(Btn.RS) : "z")
                .Replace("{repeat}", p ? Name(Btn.RS) : "r")
                .Replace("{help}", p ? With(Btn.View) : "h")
                .Replace("{menu}", p ? Name(Btn.Menu) : "Escape")
                .Replace("{glossaryplay}", p ? Name(Btn.A) : "Enter or Space")
                .Replace("{glossaryback}", p ? Name(Btn.B) : "Escape or Left")
                .Replace("{steer}", p ? "the stick" : "the arrow keys");
        }

        public static string PadHelp()
        {
            return "Buttons. Hold " + Name(Btn.LT) + " for the second use of a button. Walk and turn with the left stick or the d-pad; to turn around, hold the stick back and press " + BackName + ". " + InteractName + ": talk, pick up, select, or next line. " + BackName + ": back. " + Name(Btn.Menu) + ": pause menu. " +
                Name(Btn.RB) + " and " + Name(Btn.LB) + ": what's around you; in a conversation, later and earlier lines. " + Name(Btn.LT) + " plus " + Name(Btn.RB) + " or " + Name(Btn.LB) + ": people, things, goals or scenery. " +
                Name(Btn.RT) + ": face it. " + Name(Btn.Y) + ": guide to it, on or off. " + With(Btn.Y) + ": walk there by itself; moving the stick stops it. " +
                Name(Btn.X) + ": describe it, or whoever is speaking. " + With(Btn.X) + ": describe the place. " + Name(Btn.LS) + ": what to do here. " +
                With(Btn.RS) + ": where am I. " + Name(Btn.RS) + ": repeat. " + With(Btn.B) + ": back to the last clear spot. " +
                Name(Btn.View) + ": mod settings. " + With(Btn.View) + ": this help.";
        }
    }
}
