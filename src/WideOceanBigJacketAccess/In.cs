using System;
using HarmonyLib;
using UnityEngine;

namespace WideOceanBigJacketAccess
{
    // The keyboard. Unity 2019.1 (the demo) keeps its Input class in another DLL than 2019.4
    // (the full game), so it's found by name at run time and one build serves both.
    internal static class In
    {
        private static readonly Func<KeyCode, bool> DownNow, HeldNow;

        static In()
        {
            Type t = Type.GetType("UnityEngine.Input, UnityEngine.InputLegacyModule") ?? Type.GetType("UnityEngine.Input, UnityEngine.CoreModule");
            var one = new[] { typeof(KeyCode) };
            DownNow = (Func<KeyCode, bool>)Delegate.CreateDelegate(typeof(Func<KeyCode, bool>), AccessTools.Method(t, "GetKeyDown", one));
            HeldNow = (Func<KeyCode, bool>)Delegate.CreateDelegate(typeof(Func<KeyCode, bool>), AccessTools.Method(t, "GetKey", one));
        }

        public static bool Down(KeyCode k)
        {
#if DEV_TOOLS
            if (Dev.Sandbox.On) return Dev.FakeKeys.Down(k);   // tests never hear the real keyboard
#endif
            return DownNow(k);
        }

        public static bool Held(KeyCode k)
        {
#if DEV_TOOLS
            if (Dev.Sandbox.On) return Dev.FakeKeys.Held(k);
#endif
            return HeldNow(k);
        }
    }
}
