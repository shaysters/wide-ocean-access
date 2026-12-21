using HarmonyLib;
using Turnfollow.LPEngine.Inputs;

namespace WideOceanBigJacketAccess
{
    // While the mod's settings list is open, the game's keyboard reads as untouched; during auto-walk,
    // the walk and turn keys read as auto-walk holds them.
    [HarmonyPatch(typeof(KeyboardInputManager))]
    internal static class GameKeys
    {
        [HarmonyPatch("GetHorizontal"), HarmonyPostfix] private static void A(ref float __result) { Turn(ref __result); }
        [HarmonyPatch("GetHorizontalRaw"), HarmonyPostfix] private static void B(ref float __result) { Turn(ref __result); }
        [HarmonyPatch("GetVertical"), HarmonyPostfix] private static void C(ref float __result) { Go(ref __result); }
        [HarmonyPatch("GetVerticalRaw"), HarmonyPostfix] private static void D(ref float __result) { Go(ref __result); }
        [HarmonyPatch("GetInteractDown"), HarmonyPostfix] private static void E(ref bool __result) { Up(ref __result); }
        [HarmonyPatch("GetBackButtonDown"), HarmonyPostfix] private static void F(ref bool __result) { Up(ref __result); }
        [HarmonyPatch("GetStartButtonDown"), HarmonyPostfix] private static void G(ref bool __result) { Up(ref __result); }

        private static void Still(ref float v) { if (SettingsMenu.HoldsKeys) v = 0f; }
        private static void Turn(ref float v) { if (AutoWalk.On && !SettingsMenu.HoldsKeys) v = AutoWalk.X; else Still(ref v); }
        private static void Go(ref float v) { if (AutoWalk.On && !SettingsMenu.HoldsKeys) v = AutoWalk.Y; else Still(ref v); }
        private static void Up(ref bool v) { if (SettingsMenu.HoldsKeys) v = false; }
    }
}
