using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Turnfollow.LPEngine;
using Turnfollow.LPEngine.Inputs;
using Turnfollow.LPEngine.Interactables;
using Turnfollow.LPEngine.Players;
using Turnfollow.LPEngine.Tutorials;
using UnityEngine;
using WideOceanBigJacketAccess.Speech;

namespace WideOceanBigJacketAccess
{
    // Says what Space does now (the label the game slides in when something is in reach), and
    // the game's tutorial tips, which it shows as pictures of keys.
    internal class Prompts : MonoBehaviour
    {
        // The label in reach, null when there's none.
        public static string Current { get; private set; }

        private static Interactable _said, _last;
        private static string _saidLabel;
        private static float _goneAt;
        private static int _taught;

        private static readonly KeyCode[] Moves = { KeyCode.W, KeyCode.A, KeyCode.S, KeyCode.D, KeyCode.UpArrow, KeyCode.DownArrow, KeyCode.LeftArrow, KeyCode.RightArrow };
        private static float _movedAt = -10f;

        private void Update()
        {
            try
            {
                foreach (KeyCode k in Moves) if (In.Held(k)) _movedAt = Time.unscaledTime;
                if (Controls.Moving) _movedAt = Time.unscaledTime;
                if (Current == null && _said != null && Time.unscaledTime - _goneAt > 1.5f) { _said = null; _saidLabel = null; }
                if (Keys.Down(KeyCode.Space) || Keys.Down(KeyCode.E) || (Keys.Free && !Controls.LtHeld && Controls.InteractPressed)) Pressed();
                Tips();
            }
            catch (Exception e) { Plugin.Log.LogError("Prompts: " + e); }
        }

        // Space or e with nothing in reach does nothing in the game, so say so.
        private static void Pressed()
        {
            if (!World.Walking || Current != null || Dialogue.Active || Menus.Open || Birds.Looking || Time.unscaledTime - _goneAt < 0.25f) return;
            var moves = World.Root != null ? World.Root.GetComponentInChildren<WithAmbientPlayerAnimationController>() : null;
            if (moves is BirdwatchingAmbientAnimationController && moves.AmbientAnimationAvailable()) return;   // up go the binoculars
            // Turned or walked past it a moment ago.
            if (_last != null && _last.isActiveAndEnabled && _last.CanInteract() && World.Flat(_last.transform.position - World.Motor.transform.position).magnitude < 4f && Time.unscaledTime - _goneAt < 8f)
            {
                Target t = Scanner.Select(_last);
                if (t != null) { Tell.Now(Controls.F(t.Name + " is just out of reach, " + World.Way(World.Bearing(World.FacePoint(t))) + ". Press {face} to face it.")); return; }
            }
            if (Time.unscaledTime - _goneAt < 1f) return;
            // Standing right at something, but turned away from it.
            Target near = World.Targets().Where(o => (o.Interactable != null || o.Litter) && o.Kind != Kind.Goal && o.Kind != Kind.Scenery && World.InReach(o, World.Motor.transform.position)).OrderBy(o => World.Flat(o.Position - World.Motor.transform.position).sqrMagnitude).FirstOrDefault();
            if (near != null) { Scanner.Select(near); Tell.Now(Controls.F(near.Name + " is just out of reach, " + World.Way(World.Bearing(World.FacePoint(near))) + ". Press {face} to face it.")); return; }
            if (moves != null && moves.AmbientAnimationAvailable()) return;   // the character's own little move
            Tell.Now(_nothingTold++ == 0 ? Controls.F("Nothing in reach to use. {list} lists what's around you; {todo} says what to do here.") : "Nothing in reach to use.");
        }
        private static int _nothingTold, _sceneryTold;

        // Said on reaching scenery with the guide.
        // A full stop after the label, unless it ends with its own mark ("....hmm?").
        public static string End(string label) { return label.Length > 0 && ".?!".IndexOf(label[label.Length - 1]) >= 0 ? label : label + "."; }

        public static string Scenery()
        {
            return _sceneryTold++ == 0 ? Controls.F("It's scenery: there's nothing to use here. {todo} says what to do.") : "It's scenery: nothing to use.";
        }

        [HarmonyPatch(typeof(InteractionUI), "OnInteractableUpdated")]
        private static class Updated
        {
            private static void Postfix(Interactable obj)
            {
                try { Changed(obj); } catch (Exception e) { Plugin.Log.LogError("Prompt: " + e); }
            }
        }

        private static void Changed(Interactable thing)
        {
            string label = thing != null && thing.isActiveAndEnabled ? Nice(thing.InteractionLabel) : "";
            if (label.Length > 0) label = Landmarks.Clearer(label, thing.transform);
            if (label.Length == 0)
            {
                if (Current != null) _goneAt = Time.unscaledTime;
                Current = null;
                return;
            }
            Current = label; _last = thing;
            if (Dialogue.Active) return;
            // The game sends the same label again after a pause, or as the ray flickers.
            if (thing == _said && label == _saidLabel) return;
            bool next = thing == _said;   // the same thing asking a second question
            _said = thing; _saidLabel = label;
            if (next) Tell.Now(label);
            else
            {
                // It comes at once while walking or looking, but doesn't cut off a description
                // when it only turned up because a scene began.
                string say = "In reach: " + End(label) + (_taught++ < 3 ? Controls.F(" Press {interact}.") : "");
                if (Time.unscaledTime - _movedAt < 1f) Tell.Gently(say); else Tell.Queue(say);
            }
        }

        private static readonly string[] Names = { "Mord", "Ben", "Brad", "Cloanne", "Alan", "Meryl", "Glen", "Laura", "Esher" };

        // The game writes labels in capitals, which some voices spell out: "FLAT PATCH" -> "Flat patch".
        public static string Nice(string label)
        {
            string s = Tell.Plain(label);
            if (s.Length == 0 || s != s.ToUpperInvariant()) return s;
            string[] words = s.ToLowerInvariant().Split(' ');
            for (int i = 0; i < words.Length; i++)
            {
                string bare = words[i].Trim('?', '!', '.', ',', '\'', '"');
                string name = Names.FirstOrDefault(n => string.Equals(n, bare, StringComparison.OrdinalIgnoreCase));
                if (name != null) words[i] = words[i].Replace(bare, name);
                else if (bare == "i") words[i] = words[i].Replace("i", "I");
            }
            s = string.Join(" ", words);
            return char.ToUpperInvariant(s[0]) + s.Substring(1);
        }

        // ---- Tutorial tips ----

        private static BaseTutorialView _tip;

        private static void Tips()
        {
            TutorialManager all = GameManager.TUTORIAL;
            if (all == null) return;
            var active = Traverse.Create(all).Field("_activeTutorialView").GetValue<BaseTutorialView>();
            if (active == null) { _tip = null; return; }
            if (active == _tip || Dialogue.Active || Menus.Open || GameManager.TransitionManager.IsInTransition) return;
            if (active is PcTutorialView pc)
            {
                Traverse t = Traverse.Create(pc);
                if (!t.Field("_shouldShow").GetValue<bool>() || !t.Field("_internalShow").GetValue<bool>()) return;
            }
            _tip = active;
            string text = Controls.F(Text(active, Controls.UsingPad || InputManagerHub.ActiveInputStyle == InputManagerHub.InputStyles.Controller));
            if (text != null) Tell.Queue("Tip: " + text);
        }

        private static string Text(BaseTutorialView v, bool pad)
        {
            switch (v)
            {
                case MovementPcTutorialView _:
                    return pad ? "walk with the left stick; left and right turn you. {list} lists what's around you, {guide} guides you to it, and {walk} walks you there."
                               : "hold w or Up to walk, s or Down to step back, and a and d, or Left and Right, to turn. " + (Settings.Laptop ? "Apostrophe" : "Page Down") + " lists what's around you, g guides you to it, and Shift g walks you there.";
                case QuickTurnPCTutorialView _:
                    return pad ? "hold the stick back and press {back} to turn around; left or right with {back} turns you a little." : "tap s or Down twice to turn around. Tap Left or Right twice for a smaller turn.";
                case TurningCameraPcTutorialView _: return pad ? "left and right look at something else." : "Left and Right look at something else.";
                case InteractionPcTutorialView _: return "press {interact} to interact.";
                case DrinkBeerPcTutorialView _: return "with nothing in reach, press {interact} to sip your beer.";
                case CartwheelPcTutorialView _: return "with nothing in reach, press {interact} to try a cartwheel.";
                case BirdwatchingPcTutorialView _: return "with nothing in reach, press {interact} to raise your binoculars and look for birds.";
                default: return Tell.Plain(v.Key);
            }
        }
    }
}
