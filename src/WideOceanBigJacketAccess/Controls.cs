using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace WideOceanBigJacketAccess
{
    // Controllers. Xbox controllers, and PlayStation controllers that Steam or DS4Windows present
    // as Xbox ones, are read through XInput; a PlayStation controller the game sees directly is
    // read through Unity's joystick buttons. The mod's buttons become its keyboard keys for the
    // frame they're pressed in ("virtual keys"), so every part of the mod works the same either way.
    // The mod also knows whether the keyboard or a controller was used last, and names the keys or
    // buttons of that one in everything it says.
    [DefaultExecutionOrder(-100)]   // before the parts that read keys, so a button counts in the frame it's pressed
    internal class Controls : MonoBehaviour
    {
        public enum Btn { A, B, X, Y, LB, RB, LT, RT, View, Menu, LS, RS, Up, Down, Left, Right }

        public static bool UsingPad { get; private set; }
        public static bool LtHeld => Has(Btn.LT, _now);
        public static bool PressedNow(Btn b) { return Has(b, _now) && !Has(b, _before); }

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

        public static bool VirtualDown(KeyCode k) { return _virtualFrame == Time.frameCount && Virtual.Contains(k); }
        public static bool VirtualHeld(KeyCode k)
        {
            if (_virtualFrame != Time.frameCount) return false;
            if (k == KeyCode.LeftShift) return _vShift;
            if (k == KeyCode.LeftControl) return _vCtrl;
            return Virtual.Contains(k);
        }

        // The stick or the d-pad is pushed: auto-walk stops for that, as for the walking keys.
        public static bool Moving => _stick.sqrMagnitude > 0.25f || Has(Btn.Up, _now) || Has(Btn.Down, _now) || Has(Btn.Left, _now) || Has(Btn.Right, _now);

        // ---- Reading the controller ----

        private void Update()
        {
            try
            {
                _before = _now;
                Read(out _now, out _stick);
                bool pressed = (_now & ~_before) != 0 || _stick.sqrMagnitude > 0.25f;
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

        private static float _scanAt;
        private static int _slot = -1;

        private static void Read(out int bits, out Vector2 stick)
        {
            bits = 0; stick = Vector2.zero;
#if DEV_TOOLS
            if (Dev.Sandbox.On) { bits = Dev.FakeButtons.Bits; _sony = Dev.FakeButtons.Sony; return; }
#endif
            if (!Application.isFocused) return;
            // XInput: asking an empty slot every frame is slow, so empty slots are tried again every two seconds.
            if (_slot >= 0 && !XInput(_slot, ref bits, ref stick)) _slot = -1;
            if (_slot < 0 && Time.unscaledTime > _scanAt)
            {
                _scanAt = Time.unscaledTime + 2f;
                for (int i = 0; i < 4 && _slot < 0; i++) if (XInput(i, ref bits, ref stick)) _slot = i;
                _sony = Array.Exists(In.JoystickNames(), n => IsSony(n));
            }
            if (_slot < 0 && _sony) Raw(ref bits);
        }

        private static bool IsSony(string n)
        {
            if (string.IsNullOrEmpty(n)) return false;
            n = n.ToLowerInvariant();
            return n.Contains("wireless controller") || n.Contains("dualsense") || n.Contains("dualshock") || n.Contains("playstation") || n.Contains("sony") || n.Contains("ps4") || n.Contains("ps5");
        }

        // A PlayStation controller as Unity sees it directly.
        private static readonly int[] RawSony = { 1, 2, 0, 3, 4, 5, 6, 7, 8, 9, 10, 11 };   // A=Cross, B=Circle, X=Square, Y=Triangle, LB=L1, RB=R1, LT=L2, RT=R2, View=Share, Menu=Options, LS=L3, RS=R3
        private static void Raw(ref int bits)
        {
            for (int b = 0; b < RawSony.Length; b++)
                if (In.Held(KeyCode.JoystickButton0 + RawSony[b])) bits |= 1 << b;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct XState { public uint Packet; public ushort Buttons; public byte LeftTrigger, RightTrigger; public short LX, LY, RX, RY; }

        [DllImport("xinput1_4.dll", EntryPoint = "XInputGetState")] private static extern int Get14(int i, out XState s);
        [DllImport("xinput9_1_0.dll", EntryPoint = "XInputGetState")] private static extern int Get910(int i, out XState s);
        private static int _dll;   // 0 untried, 1 xinput1_4, 2 xinput9_1_0, 3 none

        private static bool XInput(int slot, ref int bits, ref Vector2 stick)
        {
            XState s = default;
            int r = -1;
            if (_dll == 3) return false;
            try { r = _dll == 2 ? Get910(slot, out s) : Get14(slot, out s); if (_dll == 0) _dll = 1; }
            catch (Exception)
            {
                if (_dll == 0 || _dll == 1) { _dll = 2; try { r = Get910(slot, out s); } catch (Exception) { _dll = 3; return false; } }
                else { _dll = 3; return false; }
            }
            if (r != 0) return false;
            ushort w = s.Buttons;
            Set(ref bits, Btn.Up, (w & 0x1) != 0); Set(ref bits, Btn.Down, (w & 0x2) != 0); Set(ref bits, Btn.Left, (w & 0x4) != 0); Set(ref bits, Btn.Right, (w & 0x8) != 0);
            Set(ref bits, Btn.Menu, (w & 0x10) != 0); Set(ref bits, Btn.View, (w & 0x20) != 0); Set(ref bits, Btn.LS, (w & 0x40) != 0); Set(ref bits, Btn.RS, (w & 0x80) != 0);
            Set(ref bits, Btn.LB, (w & 0x100) != 0); Set(ref bits, Btn.RB, (w & 0x200) != 0);
            Set(ref bits, Btn.A, (w & 0x1000) != 0); Set(ref bits, Btn.B, (w & 0x2000) != 0); Set(ref bits, Btn.X, (w & 0x4000) != 0); Set(ref bits, Btn.Y, (w & 0x8000) != 0);
            Set(ref bits, Btn.LT, s.LeftTrigger > 100); Set(ref bits, Btn.RT, s.RightTrigger > 100);
            stick = new Vector2(s.LX / 32767f, s.LY / 32767f);
            return true;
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

        // X is one of the game's interact buttons, and with LT held, A and B are the mod's.
        public static bool BlockInteract => LtHeld || (PressedNow(Btn.X) && !PressedNow(Btn.A)) || SettingsMenu.HoldsKeys;
        public static bool BlockBack => LtHeld || SettingsMenu.HoldsKeys;
        // The game opens its menu with the right stick click (Xbox) or R2 (PlayStation) as well as Menu.
        public static bool BlockStart => LtHeld || ((PressedNow(Btn.RS) || PressedNow(Btn.RT)) && !PressedNow(Btn.Menu)) || SettingsMenu.HoldsKeys;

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

        private static string With(Btn b) { return Name(Btn.LT) + " plus " + Name(b); }

        // Fills in {interact}, {list} and the rest with the keys or the buttons in use.
        public static string F(string text)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf('{') < 0) return text;
            bool p = UsingPad;
            return text
                .Replace("{interact}", p ? Name(Btn.A) : "Space")
                .Replace("{back}", p ? Name(Btn.B) : "Escape")
                .Replace("{look}", p ? "Left and Right on the stick" : "Left and Right")
                .Replace("{list}", p ? Name(Btn.RB) : "Page Down")
                .Replace("{category}", p ? With(Btn.RB) : "Control with Page Down")
                .Replace("{guide}", p ? Name(Btn.Y) : "g")
                .Replace("{walk}", p ? With(Btn.Y) : "Shift g")
                .Replace("{describe}", p ? Name(Btn.X) : "x")
                .Replace("{todo}", p ? Name(Btn.LS) : "i")
                .Replace("{clear}", p ? With(Btn.B) : "Backspace")
                .Replace("{where}", p ? With(Btn.RS) : "z")
                .Replace("{repeat}", p ? Name(Btn.RS) : "r")
                .Replace("{help}", p ? With(Btn.View) : "h")
                .Replace("{steer}", p ? "the stick" : "the arrow keys");
        }

        public static string PadHelp()
        {
            return "Buttons. Hold " + Name(Btn.LT) + " for the second use of a button. Walk and turn with the left stick or the d-pad. " + Name(Btn.A) + ": talk, pick up, select, or next line. " + Name(Btn.B) + ": back. " + Name(Btn.Menu) + ": pause menu. " +
                Name(Btn.RB) + " and " + Name(Btn.LB) + ": what's around you; in a conversation, later and earlier lines. " + Name(Btn.LT) + " plus " + Name(Btn.RB) + " or " + Name(Btn.LB) + ": people, things, goals or scenery. " +
                Name(Btn.RT) + ": face it. " + Name(Btn.Y) + ": guide to it, on or off. " + With(Btn.Y) + ": walk there by itself; moving the stick stops it. " +
                Name(Btn.X) + ": describe it, or whoever is speaking. " + With(Btn.X) + ": describe the place. " + Name(Btn.LS) + ": what to do here. " +
                With(Btn.RS) + ": where am I. " + Name(Btn.RS) + ": repeat. " + With(Btn.B) + ": back to the last clear spot. " +
                Name(Btn.View) + ": mod settings. " + With(Btn.View) + ": this help.";
        }
    }
}
