using System;
using System.Collections.Generic;
using HarmonyLib;
using Turnfollow.LPEngine;
using Turnfollow.LPEngine.Dialogs;
using UnityEngine;
using WideOceanBigJacketAccess.Speech;

namespace WideOceanBigJacketAccess
{
    // Reads every line of dialogue as the game starts to write it, whole. Space first finishes
    // the writing on screen, then goes to the next line, as in the unmodded game.
    internal class Dialogue : MonoBehaviour
    {
        // The line on screen, null between conversations.
        public static string Current { get; private set; }
        public static bool Active => GameManager.DIALOG != null && GameManager.DIALOG.IsInDialog;

        private static readonly List<string> History = new List<string>();
        private static int _at = -1;
        private static string _speaker;
        private static bool _first = true;

        private void Update()
        {
            try
            {
                if (!Active && Current != null) { Current = null; _first = true; _speaker = null; }
                if (Keys.Down(KeyCode.Comma)) Back(-1);
                else if (Keys.Down(KeyCode.Period)) Back(1);
                else if (Active && Keys.Down(KeyCode.X)) Tell.Now(Keys.Shift ? DescriptionText.Place(World.SceneName) ?? "No description of this place." : DescriptionText.Person(Portrait) ?? "No portrait here.");
            }
            catch (Exception e) { Plugin.Log.LogError("Dialogue: " + e); }
        }

        private static void Back(int by)
        {
            if (History.Count == 0) { Tell.Now("No dialogue yet."); return; }
            int to = Mathf.Clamp(_at + by, 0, History.Count - 1);
            string edge = to == _at ? (by < 0 ? "Oldest line. " : "Newest line. ") : "";
            _at = to;
            Tell.Now(edge + History[to]);
        }

        // Who is speaking, as the name of the drawn portrait; null when there is none.
        public static string Portrait { get; private set; }

        private static void Show(Line line, PortraitDialogLineHandler h = null)
        {
            try
            {
                if (line == null || line.isDialogOver) return;
                // The game shows only what's between the first and second colon.
                string[] parts = (line.line ?? "").Split(':');
                string text = Tell.Plain(parts.Length > 1 ? parts[1] : parts[0]);
                // Only dots: screen readers often say nothing for them, but the pause is part of the talk.
                if (text.Length > 0 && text.Trim('.', ' ', '\u2026').Length == 0) text = "ellipsis";
                string who = Speaker(line.character);
                string whole = who.Length > 0 ? who + ": " + text : text;
                Current = whole;
                History.Add(whole);
                if (History.Count > 200) History.RemoveAt(0);
                _at = History.Count - 1;
                bool name = Settings.Names.On || who != _speaker;
                _speaker = who;
                string say = name ? whole : text;
                // The first line follows whatever was being said; the player asked for the next ones.
                if (_first) Tell.Queue(say); else Tell.Now(say);
                _first = false;
                Portrait = Describer.Portrait(h, line.character);
                Describer.Met(Portrait);
            }
            catch (Exception e) { Plugin.Log.LogError("Dialogue line: " + e); }
        }

        private static string Speaker(string s) { return string.IsNullOrEmpty(s) ? "" : Prompts.Nice(s); }

        [HarmonyPatch(typeof(PortraitDialogLineHandler), nameof(PortraitDialogLineHandler.DisplayLine))]
        private static class WithPortrait { private static void Prefix(Line line, PortraitDialogLineHandler __instance) { Show(line, __instance); } }

        [HarmonyPatch(typeof(SimpleDialogLineHandler), nameof(SimpleDialogLineHandler.DisplayLine))]
        private static class Simple { private static void Prefix(Line line) { Show(line); } }
    }
}
