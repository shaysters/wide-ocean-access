using System.IO;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using WideOceanBigJacketAccess.Speech;

namespace WideOceanBigJacketAccess
{
    [BepInPlugin(Id, Title, Version)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Id = "shaysters.wideoceanbigjacket.access";
        public const string Title = "Wide Ocean Big Jacket Access";
        public const string Version = "1.2.2";

        internal static ManualLogSource Log;
        internal static string Folder;

        // How the version is spoken: "1.0.0" -> "1.0", "1.2.3" unchanged.
        internal static string SpokenVersion => Version.EndsWith(".0") ? Version.Substring(0, Version.Length - 2) : Version;

        private void Awake()
        {
            Log = Logger;
            Folder = Path.GetDirectoryName(typeof(Plugin).Assembly.Location);
            PrismOutput.Start(Folder);
#if DEV_TOOLS
            Dev.Sandbox.Start();   // before anything reads a save or the settings
#endif
            Settings.Load();

            // The mod's parts live on an object of their own, so a scene change can't take them away.
            var host = new GameObject("WideOceanBigJacketAccess") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(host);
#if DEV_TOOLS
            host.AddComponent<Dev.TestDriver>();
#endif
            SafePatch.All(new Harmony(Id), typeof(Plugin).Assembly, Log);
            host.AddComponent<Controls>();
            host.AddComponent<SettingsMenu>();
            host.AddComponent<Keys>();
            host.AddComponent<Menus>();
            host.AddComponent<Dialogue>();
            host.AddComponent<Prompts>();
            host.AddComponent<Sounds>();
            host.AddComponent<Walk>();
            host.AddComponent<Scanner>();
            host.AddComponent<Guide>();
            host.AddComponent<AutoWalk>();
            host.AddComponent<Describer>();
            host.AddComponent<Beats>();
            host.AddComponent<Who>();
            host.AddComponent<LookAround>();
            host.AddComponent<Birds>();
            host.AddComponent<Updates>();
            Log.LogInfo(Title + " " + Version + " loaded in " + Application.productName + " " + Application.version + ", Unity " + Application.unityVersion + ".");
            Tell.Queue(Title + " " + SpokenVersion + " loaded.");
        }
    }
}
