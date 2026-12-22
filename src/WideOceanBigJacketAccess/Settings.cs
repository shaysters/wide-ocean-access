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
        public static readonly Setting Beacon = new Setting("Beacon", "Guide beacon volume", 2, "quiet", "medium", "loud");
        public static readonly Setting PadNames = new Setting("PadNames", "Controller button names", 0, "automatic", "Xbox", "PlayStation");
        public static readonly Setting UpdateCheck = new Setting("UpdateCheck", "Announce available updates", 1, OffOn);

        public static readonly List<Setting> All = new List<Setting> { Places, People, Happenings, Nearby, Names, Walls, Facing, Beacon, PadNames, UpdateCheck };

        // Portraits already described, so each is described once.
        public static readonly HashSet<string> Met = new HashSet<string>();

        // Speech off (test runs only; not in the list).
        public static bool Muted = false;

        // Kept outside the plugin folder, so reinstalling keeps it, and apart from the game's saves.
        private static string SettingsFile => Path.Combine(BepInEx.Paths.ConfigPath, "WideOceanBigJacketAccess-settings.txt");

        public static void Load()
        {
            try
            {
                if (!File.Exists(SettingsFile)) return;
                foreach (string line in File.ReadAllLines(SettingsFile))
                {
                    int eq = line.IndexOf('=');
                    if (eq < 0) continue;
                    if (line.StartsWith("Met=")) { Met.UnionWith(line.Substring(4).Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)); continue; }
                    Setting s = All.Find(x => x.Key == line.Substring(0, eq).Trim());
                    if (s != null && int.TryParse(line.Substring(eq + 1).Trim(), out int v) && v >= 0 && v < s.Values.Length) s.Index = v;
                }
            }
            catch (Exception e) { Plugin.Log.LogWarning("Settings: can't read " + SettingsFile + ": " + e.Message); }
        }

        public static void Save()
        {
#if DEV_TOOLS
            if (Dev.Sandbox.On) return;   // tests never change the player's settings
#endif
            try { File.WriteAllLines(SettingsFile, All.ConvertAll(s => s.Key + "=" + s.Index).Concat(new[] { "Met=" + string.Join(",", Met.ToArray()) }).ToArray()); }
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
                if (In.Down(KeyCode.Escape) || In.Down(KeyCode.M)) Close();
                else if (In.Down(KeyCode.DownArrow)) Move(1);
                else if (In.Down(KeyCode.UpArrow)) Move(-1);
                else if (In.Down(KeyCode.Home)) { _at = 0; Read(); }
                else if (In.Down(KeyCode.End)) { _at = Settings.All.Count; Read(); }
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
            Open = false;
            _closedOn = Time.frameCount;
            Time.timeScale = _timeScale;
            Settings.Save();
            Tell.Now("Settings closed.");
        }

        private void Move(int by)
        {
            int n = Settings.All.Count + 1;   // the last item is "Close"
            _at = (_at + by + n) % n;
            Read();
        }

        private void Change(int by)
        {
            if (_at >= Settings.All.Count) { Close(); return; }
            Settings.All[_at].Step(by);
            Settings.Save();
            Tell.Now(Settings.All[_at].Value);
        }

        private void Read() { Tell.Now(Describe(_at)); }

        private static string Describe(int i) { return i >= Settings.All.Count ? "Close" : Settings.All[i].Name + ", " + Settings.All[i].Value; }
    }
}
