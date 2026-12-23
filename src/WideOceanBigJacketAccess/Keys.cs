using System;
using UnityEngine;
using WideOceanBigJacketAccess.Speech;

namespace WideOceanBigJacketAccess
{
    // The mod's keys that work everywhere. The rest are read by the part that owns them.
    internal class Keys : MonoBehaviour
    {
        // The mod's keys are free: its settings list isn't open.
        public static bool Free => !SettingsMenu.HoldsKeys;
        public static bool Down(KeyCode k) { return Free && In.Down(k); }
        public static bool Ctrl => In.Held(KeyCode.LeftControl) || In.Held(KeyCode.RightControl);

        // The list's next and previous: Page Down and Page Up, or ' and ; (the laptop keys); both work in either layout.
        public static bool ListNext => Down(KeyCode.PageDown) || Down(KeyCode.Quote);
        public static bool ListPrev => Down(KeyCode.PageUp) || Down(KeyCode.Semicolon);

        public static bool Shift => In.Held(KeyCode.LeftShift) || In.Held(KeyCode.RightShift);

        private void Update()
        {
            try
            {
                if (Down(KeyCode.R) && (!Birds.Looking || Menus.Open || Birds.Note != null)) Tell.Now(Again());
                else if (Down(KeyCode.H)) Tell.Now(Controls.UsingPad ? Controls.PadHelp() : Help);
            }
            catch (Exception e) { Plugin.Log.LogError("Keys: " + e); }
        }

        // The most useful thing to hear again: the focused menu item, the dialogue line, the way
        // the guide leads, the selected thing with its direction from here, or the last words.
        private static string Again()
        {
            if (Menus.Open) return Menus.Focused() ?? Tell.Last;
            if (Birds.Note != null) return Birds.Note;
            if (Dialogue.Active && Dialogue.Current != null) return Dialogue.Current;
            if (!World.Walking) return Tell.Last;
            if (Guide.On) return Guide.Status();
            if (Prompts.Current != null) return "In reach: " + Prompts.End(Prompts.Current);
            return Scanner.Selected != null && Scanner.Selected.Alive ? Scanner.Line(Scanner.Selected) + "." : Tell.Last;
        }

        public static string Help => (Settings.Laptop ? LaptopHelp : StandardHelp);

        private const string LaptopHelp = "Keys. Walk with Up and Down, or w and s; turn with Left and Right, or a and d; tap Down twice to turn around. Space or e: talk, pick up, select, or next line. Escape: pause menu, or back. " +
            "Apostrophe and semicolon: what's around you, next and previous. Right and left bracket: people, things, goals or scenery. Slash: face it. g: guide to it, on or off. Shift g: walk there by itself; any walking key stops it. " +
            "z: where am I. x: describe it, or whoever is speaking. Shift x: describe the place. i: what to do here. Backspace: back to the last clear spot. " +
            "r: repeat. Comma and period: earlier and later dialogue. m: mod settings. h: this help.";

        private const string StandardHelp = "Keys. Walk with Up and Down, or w and s; turn with Left and Right, or a and d; tap Down twice to turn around. Space or e: talk, pick up, select, or next line. Escape: pause menu, or back. " +
            "Page Down and Page Up: what's around you. Control with Page Down and Page Up: people, things, goals or scenery. Slash: face it. g: guide to it, on or off. Shift g: walk there by itself; any walking key stops it. " +
            "z: where am I. x: describe it, or whoever is speaking. Shift x: describe the place. i: what to do here. Backspace: back to the last clear spot. " +
            "r: repeat. Comma and period: earlier and later dialogue. m: mod settings. h: this help.";
    }
}
