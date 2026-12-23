using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using WideOceanBigJacketAccess.Speech;

namespace WideOceanBigJacketAccess
{
    // One mod setting: a name and a list of values to step through.
    internal class Setting
    {
        public readonly string Key, Name;
        public readonly string[] Values;
        public int Index;

        public Setting(string key, string name, int start, params string[] values) { Key = key; Name = name; Index = start; Values = values; }

        public bool On => Index == 1;   // for on/off settings ("off", "on")
        public string Value => Values[Index];
        public void Step(int by) { Index = (Index + by + Values.Length) % Values.Length; }
    }

    internal static class Settings
    {
        private static readonly string[] OffOn = { "off", "on" };

        public static readonly Setting Places = new Setting("Places", "Describe each new place", 1, OffOn);
        public static readonly Setting People = new Setting("People", "Describe characters when you first meet them", 1, OffOn);
        public static readonly Setting Happenings = new Setting("Happenings", "Describe things that happen without words", 1, OffOn);
        public static readonly Setting Nearby = new Setting("Nearby", "Say when something new is in reach or gone", 1, OffOn);
        public static readonly Setting Walls = new Setting("Walls", "Sound and speech when you walk into something", 1, OffOn);
        public static readonly Setting Facing = new Setting("Facing", "Say the direction after turning", 1, OffOn);
        public static readonly Setting Names = new Setting("Names", "Say who speaks before every line", 0, OffOn);
        public static readonly Setting Directions = new Setting("Directions", "How directions are given", 0, "clock, like 2 o'clock", "compass, like north-east", "words, like ahead on your right");
        public static readonly Setting Beacon = new Setting("Beacon", "Guide beacon volume", 2, "quiet", "medium", "loud");
        public static readonly Setting PadNames = new Setting("PadNames", "Controller button names", 0, "automatic", "Xbox", "PlayStation");
        public static readonly Setting KeyLayout = new Setting("KeyLayout", "Key layout", 0, "standard, with Page Down and Page Up", "laptop, with apostrophe and semicolon");
        public static readonly Setting UpdateCheck = new Setting("UpdateCheck", "Announce available updates", 1, OffOn);

        public static readonly List<Setting> All = new List<Setting> { Places, People, Happenings, Nearby, Names, Walls, Facing, Directions, Beacon, KeyLayout, PadNames, UpdateCheck };

        // Portraits already described, so each is described once.
        public static readonly HashSet<string> Met = new HashSet<string>();

        // Speech off (test runs only; not in the list).
        public static bool Muted = false;

        // Kept outside the plugin folder, so reinstalling keeps it, and apart from the game's saves.
        private static string SettingsFile => Path.Combine(BepInEx.Paths.ConfigPath, "WideOceanBigJacketAccess-settings.txt");

        // The installer's answer to "which key layout?", as a file it puts next to the mod
        // ("standard" or "laptop"); none for a manual install.
        private static string InstallerFile => Path.Combine(Path.GetDirectoryName(typeof(Settings).Assembly.Location), "keyboard-layout.txt");
        // The installer's answer the last time the mod started, so a new answer (a fresh install,
        // or the installer run again with the other layout) is used, and otherwise the setting chosen in the game stays.
        private static string _installerSeen = "";

        public static void Load()
        {
            try { ReadFile(); }
            catch (Exception e) { Plugin.Log.LogWarning("Settings: can't read " + SettingsFile + ": " + e.Message); }
            try
            {
                string answer = File.Exists(InstallerFile) ? File.ReadAllText(InstallerFile).Trim().ToLowerInvariant() : "";
                if ((answer == "standard" || answer == "laptop") && answer != _installerSeen)
                {
                    KeyLayout.Index = answer == "laptop" ? 1 : 0;
                    _installerSeen = answer;
                    Plugin.Log.LogInfo("Settings: key layout from the installer: " + answer);
                    Save();
                }
            }
            catch (Exception e) { Plugin.Log.LogWarning("Settings: can't read " + InstallerFile + ": " + e.Message); }
        }

        public static bool Laptop => KeyLayout.Index == 1;

        private static void ReadFile()
        {
            {
                if (!File.Exists(SettingsFile)) return;
                foreach (string line in File.ReadAllLines(SettingsFile))
                {
                    int eq = line.IndexOf('=');
                    if (eq < 0) continue;
                    if (line.StartsWith("Installer=")) { _installerSeen = line.Substring(10).Trim(); continue; }
                    if (line.StartsWith("Met=")) { Met.UnionWith(line.Substring(4).Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)); continue; }
                    Setting s = All.Find(x => x.Key == line.Substring(0, eq).Trim());
                    if (s != null && int.TryParse(line.Substring(eq + 1).Trim(), out int v) && v >= 0 && v < s.Values.Length) s.Index = v;
                }
            }
        }

        public static void Save()
        {
#if DEV_TOOLS
            if (Dev.Sandbox.On) return;   // tests never change the player's settings
#endif
            try { File.WriteAllLines(SettingsFile, All.ConvertAll(s => s.Key + "=" + s.Index).Concat(new[] { "Installer=" + _installerSeen, "Met=" + string.Join(",", Met.ToArray()) }).ToArray()); }
            catch (Exception e) { Plugin.Log.LogWarning("Settings: can't write " + SettingsFile + ": " + e.Message); }
        }
    }

    // The settings list, opened with m. Up/Down move, Left/Right/Enter/Space change the value,
    // Escape or m closes. The game stands still and gets no keys while it's open.
    internal class SettingsMenu : MonoBehaviour
    {
        public static bool Open { get; private set; }
        private static int _closedOn = -10;
        private int _at;
        private float _timeScale = 1f;

        // Also true just after closing, so the closing key does nothing else.
        public static bool HoldsKeys => Open || Time.frameCount - _closedOn < 3;

        private void Update()
        {
            try
            {
                if (!Open)
                {
                    if (In.Down(KeyCode.M) && !HoldsKeys) Show();
                    return;
                }
                if (_glossary >= 0) { Glossary(); return; }
                if (In.Down(KeyCode.Escape) || In.Down(KeyCode.M)) Close();
                else if (In.Down(KeyCode.Home) || (Keys.Ctrl && In.Down(KeyCode.UpArrow))) { _at = 0; Read(); }
                else if (In.Down(KeyCode.End) || (Keys.Ctrl && In.Down(KeyCode.DownArrow))) { _at = Settings.All.Count + 1; Read(); }
                else if (In.Down(KeyCode.DownArrow)) Move(1);
                else if (In.Down(KeyCode.UpArrow)) Move(-1);
                else if (In.Down(KeyCode.LeftArrow)) Change(-1);
                else if (In.Down(KeyCode.RightArrow) || In.Down(KeyCode.Return)
                         || In.Down(KeyCode.KeypadEnter) || In.Down(KeyCode.Space)) Change(1);
            }
            catch (Exception e) { Plugin.Log.LogError("SettingsMenu: " + e); }
        }

        private void Show()
        {
            Open = true;
            _at = 0;
            _timeScale = Time.timeScale;
            Time.timeScale = 0f;
            Tell.Now("Mod settings, game paused. " + Describe(0));
        }

        private void Close()
        {
            Open = false; _glossary = -1; Sounds.Quiet();
            _closedOn = Time.frameCount;
            Time.timeScale = _timeScale;
            Settings.Save();
            Tell.Now("Settings closed.");
        }

        private void Move(int by)
        {
            int n = Settings.All.Count + 2;   // then the sound glossary, and last "Close"
            _at = (_at + by + n) % n;
            Read();
        }

        private void Change(int by)
        {
            if (_at == Settings.All.Count) { if (by > 0) OpenGlossary(); return; }
            if (_at > Settings.All.Count) { Close(); return; }
            Settings.All[_at].Step(by);
            Settings.Save();
            Tell.Now(Settings.All[_at].Value);
        }

        private void Read() { Tell.Now(Describe(_at)); }

        private static string Describe(int i) { return i > Settings.All.Count ? "Close" : i == Settings.All.Count ? "Sound glossary: hear each of the mod's sounds and what it means" : Settings.All[i].Name + ", " + Settings.All[i].Value; }

        // ---- The sound glossary: up and down go through the sounds, each played as it's read ----
        private int _glossary = -1;

        private void OpenGlossary()
        {
            _glossary = 0;
            Tell.Now(Controls.F("Sound glossary, " + Sounds.Names.Length + " sounds. Up and Down go through them; {glossaryplay} plays one again; {glossaryback} goes back to the settings. ") + Entry(0));
            Sounds.Example(0);
        }

        private void Glossary()
        {
            int n = Sounds.Names.Length, was = _glossary;
            if (In.Down(KeyCode.M)) { _glossary = -1; Sounds.Quiet(); Close(); return; }
            if (In.Down(KeyCode.Escape) || In.Down(KeyCode.LeftArrow) || In.Down(KeyCode.Backspace)) { _glossary = -1; Sounds.Quiet(); Read(); return; }
            if (In.Down(KeyCode.Home) || (Keys.Ctrl && In.Down(KeyCode.UpArrow))) _glossary = 0;
            else if (In.Down(KeyCode.End) || (Keys.Ctrl && In.Down(KeyCode.DownArrow))) _glossary = n - 1;
            else if (In.Down(KeyCode.DownArrow)) _glossary = (_glossary + 1) % n;
            else if (In.Down(KeyCode.UpArrow)) _glossary = (_glossary + n - 1) % n;
            else if (In.Down(KeyCode.RightArrow) || In.Down(KeyCode.Return) || In.Down(KeyCode.KeypadEnter) || In.Down(KeyCode.Space)) { Sounds.Example(_glossary); return; }
            else return;
            if (_glossary == was && n > 1) return;
            Tell.Now(Entry(_glossary));
            Sounds.Example(_glossary);
        }

        private static string Entry(int i) { return Sounds.Names[i] + ". " + Sounds.Meanings[i] + " " + (i + 1) + " of " + Sounds.Names.Length + "."; }
    }
}
