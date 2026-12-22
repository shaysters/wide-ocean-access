using System;
using HarmonyLib;
using UnityEngine;

namespace WideOceanBigJacketAccess
{
    // The keyboard, and the controller buttons the mod turns into keys. Unity 2019.1 (the demo) keeps its Input class in another DLL than 2019.4
    // (the full game), so it's found by name at run time and one build serves both.
    internal static class In
    {
        private static readonly Func<KeyCode, bool> DownNow, HeldNow;
        private static readonly Func<bool> AnyDown;
        private static readonly Func<string[]> Names;
        private static readonly Func<string, float> AxisNow;

        static In()
        {
            Type t = Type.GetType("UnityEngine.Input, UnityEngine.InputLegacyModule") ?? Type.GetType("UnityEngine.Input, UnityEngine.CoreModule");
            var one = new[] { typeof(KeyCode) };
            DownNow = (Func<KeyCode, bool>)Delegate.CreateDelegate(typeof(Func<KeyCode, bool>), AccessTools.Method(t, "GetKeyDown", one));
            HeldNow = (Func<KeyCode, bool>)Delegate.CreateDelegate(typeof(Func<KeyCode, bool>), AccessTools.Method(t, "GetKey", one));
            AnyDown = (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>), AccessTools.PropertyGetter(t, "anyKeyDown"));
            AxisNow = (Func<string, float>)Delegate.CreateDelegate(typeof(Func<string, float>), AccessTools.Method(t, "GetAxisRaw", new[] { typeof(string) }));
            Names = (Func<string[]>)Delegate.CreateDelegate(typeof(Func<string[]>), AccessTools.Method(t, "GetJoystickNames"));
        }

        public static bool Down(KeyCode k)
        {
#if DEV_TOOLS
            if (Dev.Sandbox.On) return Dev.FakeKeys.Down(k) || Controls.VirtualDown(k);   // tests never hear the real keyboard
#endif
            return DownNow(k) || Controls.VirtualDown(k);
        }

        public static bool Held(KeyCode k)
        {
#if DEV_TOOLS
            if (Dev.Sandbox.On) return Dev.FakeKeys.Held(k) || Controls.VirtualHeld(k);
#endif
            return HeldNow(k) || Controls.VirtualHeld(k);
        }

        // A key on the keyboard was pressed this frame (not a controller button or the mouse).
        public static bool KeyboardUsed()
        {
#if DEV_TOOLS
            if (Dev.Sandbox.On) return Dev.FakeKeys.Now;
#endif
            if (!AnyDown()) return false;
            for (KeyCode k = KeyCode.JoystickButton0; k <= KeyCode.JoystickButton19; k++) if (DownNow(k)) return false;
            return !DownNow(KeyCode.Mouse0) && !DownNow(KeyCode.Mouse1) && !DownNow(KeyCode.Mouse2);
        }

        // The controller itself, without the mod's buttons-as-keys.
        public static bool RawHeld(KeyCode k) { return HeldNow(k); }
        public static float Axis(string name) { try { return AxisNow(name); } catch (Exception) { return 0f; } }

        public static string[] JoystickNames() { try { return Names() ?? new string[0]; } catch (Exception) { return new string[0]; } }
    }
}
