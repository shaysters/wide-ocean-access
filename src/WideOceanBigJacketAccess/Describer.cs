using System;
using System.Collections.Generic;
using HarmonyLib;
using Turnfollow.LPEngine;
using Turnfollow.LPEngine.Dialogs;
using Turnfollow.LPEngine.Interactables;
using Turnfollow.LPEngine.Players;
using UnityEngine;
using WideOceanBigJacketAccess.Speech;

namespace WideOceanBigJacketAccess
{
    // Says the descriptions at the right moment: the place when a chapter lets you look around,
    // a person after their first line, and things that happen without words.
    internal class Describer : MonoBehaviour
    {
        private string _visit = "";
        private float _since;
        private bool _told = true;

        private void Update()
        {
            try
            {
                string visit = World.Visit;
                if (visit != _visit) { _visit = visit; _told = false; _since = 0; }
                if (_told) return;
                bool free = World.Walking || (LookAround.Live != null && !Dialogue.Active && !Menus.Open && !GameManager.PAUSE.IsPaused() && !GameManager.TransitionManager.IsInTransition);
                if (!free) { _since = 0; return; }
                _since += Time.unscaledDeltaTime;
                if (_since < 0.35f) return;
                _told = true;
                string place = Settings.Places.On ? DescriptionText.Place(World.SceneName) : null;
                if (place != null) { Covered(place); Tell.Queue(place); }
            }
            catch (Exception e) { Plugin.Log.LogError("Describer: " + e); }
        }

        // ---- People ----

        // The picture shown for a name, null when it has none.
        public static string Portrait(PortraitDialogLineHandler h, string who)
        {
            if (h == null || string.IsNullOrEmpty(who)) return null;
            var all = Traverse.Create(h).Field("_portraitProviderObject").GetValue<PortraitProviderObject>();
            return all != null && all.GetSprite(who, out Sprite s) && s != null ? s.name : null;
        }

        // A description that names somebody has described them already, so the one for
        // meeting them is not said on top of it. Kept with the settings, like meetings.
        public static void Covered(string text)
        {
            if (text == null) return;
            bool changed = false;
            foreach (KeyValuePair<string, string> p in DescriptionText.PeopleNames())
                if (!Settings.Met.Contains(p.Key) && System.Text.RegularExpressions.Regex.IsMatch(text, @"\b" + p.Value + @"\b")) changed = Settings.Met.Add(p.Key);
            if (changed) Settings.Save();
        }

        // After the first line somebody says, once and for all, unless a description covered them.
        public static void Met(string portrait)
        {
            if (!Settings.People.On || portrait == null || Settings.Met.Contains(portrait)) return;
            string text = DescriptionText.Person(portrait);
            if (text == null) return;
            Settings.Met.Add(portrait);
            Settings.Save();
            Tell.Queue(text);
        }

        // ---- Things that happen without words ----

        private static void Happened(string key)
        {
            if (!Settings.Happenings.On) return;
            string text = DescriptionText.Happening(World.SceneName, key);
            if (text != null) { Covered(text); Tell.Queue(text); }
        }

        [HarmonyPatch(typeof(Interactable), nameof(Interactable.Interact))]
        private static class Used
        {
            private static void Prefix(Interactable __instance)
            {
                try { Happened(Prompts.Nice(__instance.InteractionLabel)); } catch (Exception e) { Plugin.Log.LogError("Happening: " + e); }
            }
        }

        [HarmonyPatch(typeof(CartwheelAmbientPlayerAnimationController), "DoSuccessCartwheel")]
        private static class Cartwheel { private static void Postfix() { Ambient("cartwheel"); } }

        [HarmonyPatch(typeof(CartwheelAmbientPlayerAnimationController), "DoFailedCartwheel")]
        private static class Tumble { private static void Postfix() { Ambient("tumble"); } }

        [HarmonyPatch(typeof(TriggerAmbientPlayerAnimationController), "PlayAmbientAnimation")]
        private static class Gesture { private static void Prefix(bool ____inAnimation, string ____triggerName) { if (!____inAnimation) Ambient(____triggerName); } }

        [HarmonyPatch(typeof(LayerWeightAmbientPlayerAnimationController), "PlayAmbientAnimation")]
        private static class Layer { private static void Prefix(bool ____inAnimation, int ____layer) { if (!____inAnimation) Ambient("layer " + ____layer); } }

        private static void Ambient(string what)
        {
            try
            {
#if DEV_TOOLS
                if (Dev.Sandbox.On) Plugin.Log.LogInfo("AMBIENT " + what);
#endif
                string text = Settings.Happenings.On ? DescriptionText.Ambient(what) : null;
                if (text != null) { Covered(text); Tell.Now(text); }
            }
            catch (Exception e) { Plugin.Log.LogError("Ambient: " + e); }
        }
    }
}
