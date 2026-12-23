using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Turnfollow.LPEngine.Inputs;

namespace WideOceanBigJacketAccess
{
    // Everything in the game reads its keys and buttons through this one class, whichever device is in
    // use. While the mod's settings list is open it reads as untouched; during auto-walk, the walk and
    // turn keys read as auto-walk holds them.
    [HarmonyPatch(typeof(InputManagerHub))]
    internal static class GameKeys
    {
        [HarmonyPatch("GetHorizontal"), HarmonyPostfix] private static void A(ref float __result) { Turn(ref __result); }
        [HarmonyPatch("GetHorizontalRaw"), HarmonyPostfix] private static void B(ref float __result) { Turn(ref __result); }
        [HarmonyPatch("GetVertical"), HarmonyPostfix] private static void C(ref float __result) { Go(ref __result); }
        [HarmonyPatch("GetVerticalRaw"), HarmonyPostfix] private static void D(ref float __result) { Go(ref __result); }
        [HarmonyPatch("GetInteractDown"), HarmonyPostfix] private static void E(ref bool __result) { Up(ref __result); }
        [HarmonyPatch("GetBackButtonDown"), HarmonyPostfix] private static void F(ref bool __result) { Up(ref __result); }
        [HarmonyPatch("GetStartButtonDown"), HarmonyPostfix] private static void G(ref bool __result) { Up(ref __result); }
        [HarmonyPatch("GetMenuNav"), HarmonyPostfix] private static void H(ref bool __result, ref int direction) { Still(ref __result, ref direction); }
        [HarmonyPatch("GetDirectionalDoubleTap"), HarmonyPostfix] private static void I(ref bool __result, ref int direction) { Still(ref __result, ref direction); }

        private static void Turn(ref float v) { if (SettingsMenu.HoldsKeys) v = 0f; else if (AutoWalk.On) v = AutoWalk.X; else if (Guide.HoldsTurn(v)) v = 0f; }
        private static void Go(ref float v) { if (SettingsMenu.HoldsKeys) v = 0f; else if (AutoWalk.On) v = AutoWalk.Y; else if (Guide.HoldsGo(v)) v = 0f; }
        private static void Up(ref bool v) { if (SettingsMenu.HoldsKeys) v = false; }
        private static void Still(ref bool v, ref int direction) { if (SettingsMenu.HoldsKeys) { v = false; direction = -1; } }
    }

    // On a controller, the game mustn't act on the buttons that are the mod's. The game has two controller
    // classes, the newer one built on the older; both games use the newer.
    internal static class PadKeys
    {
        private static IEnumerable<MethodBase> Both(string method)
        {
            yield return AccessTools.DeclaredMethod(typeof(ControllerInputManager), method);
            yield return AccessTools.DeclaredMethod(typeof(ControllerInputManagerNew), method);
        }

        [HarmonyPatch]
        private static class Interact
        {
            private static IEnumerable<MethodBase> TargetMethods() { return Both("GetInteractDown"); }
            private static void Postfix(ref bool __result) { if (Controls.BlockInteract) __result = false; }
        }

        [HarmonyPatch]
        private static class Back
        {
            private static IEnumerable<MethodBase> TargetMethods() { return Both("GetBackButtonDown"); }
            private static void Postfix(ref bool __result) { if (Controls.BlockBack) __result = false; }
        }

        [HarmonyPatch]
        private static class Start
        {
            private static IEnumerable<MethodBase> TargetMethods() { return Both("GetStartButtonDown"); }
            private static void Postfix(ref bool __result) { if (Controls.BlockStart) __result = false; }
        }
    }

    // The developers' screenshot button is the left stick click, which the mod uses.
    [HarmonyPatch(typeof(Turnfollow.LPEngine.Utilities.ScreenShotUtility), "Update")]
    internal static class NoScreenshots { private static bool Prefix() { return false; } }
}
