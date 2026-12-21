using System;
using System.Collections.Generic;
using Turnfollow.LPEngine.Actions.Triggers;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WideOceanBigJacketAccess
{
    // Plain names for the scenery and for the unmarked places the story waits at.
    internal static class Landmarks
    {
        // Part of an object's name in the game, and what to call it. Used for what you bump into
        // and, where marked, as scenery the scanner lists. The first match counts.
        private class Known { public string Part, Name; public bool List; }

        private static Known K(string part, string name, bool list = false) { return new Known { Part = part, Name = name, List = list }; }

        private static readonly Known[] All =
        {
            K("checkin_booth", "Check-in booth", true), K("booth_collider", "Check-in booth"),
            K("information_board", "Notice board", true), K("board_collider", "Notice board"), K("board_pawprint", "Notice board"),
            K("money_slot", "Payment post", true),
            K("bearbox", "Bear safe", true), K("bearsafe", "Bear safe"), K("cutting_log", "Chopping stump", true),
            K("picnic table", "Picnic table", true), K("pf_Picnic_Table", "Picnic table"),
            K("firepit", "Fire pit", true),
            K("tent_collider", "Tent"), K("walls@Tent", "Tent", true), K("Tent Doors", "Tent door"), K("Tent", "Tent"),
            K("chassis", "Red car", true), K("convertible", "Red car"), K("Car", "Red car"),
            K("bathroom_building", "Toilet block", true), K("privacy walls", "Screen wall by the toilets"), K("bathroom", "Toilet block"),
            K("utility_door", "Toilet block"), K("hot_cereal", "Open bag of hot cereal", true), K("dad_hat", "Hat left on a rock", true),
            K("RV_mesh", "Camp host's trailer", true), K("RV_trailer", "Camp host's trailer"), K("canopytent", "Canopy with firewood", true), K("canopy", "Canopy"),
            K("post@scarecrow", "Scarecrow with a football for a head", true), K("scarecrow", "Scarecrow"),
            K("clothesline", "Clothes line", true), K("log_blocker", "Log edging"), K("site_marker", "Campsite marker post"),
            K("stump", "Tree stump", true), K("paintcan", "Paint can", true), K("firewood", "Firewood"), K("woodbundle", "Firewood"),
            K("golfcart", "Golf cart"), K("body@golfcart", "Golf cart", true), K("pf_Truck", "Pickup truck"), K("camping_chair", "Camping chair"),
            K("trail_stairs", "Trail steps", true), K("boardwalk", "Boardwalk railing"),
            K("driftwood", "Driftwood", true), K("WoodenBeachStructure", "Driftwood shelter"), K("beach_wall", "Cliff wall"), K("pipe", "Drain pipe", true),
            K("sanddollar", "Sand dollar", true), K("bridge", "Footbridge", true), K("big_bush", "Big bush", true),
            K("fence", "Fence", true), K("cactus", "Cactus"), K("cliff", "Cliff"), K("creek_walls", "Creek bank"), K("waterfall_fall", "Waterfall", true),
            K("cooler", "Cooler"), K("chair", "Camping chair"), K("backpack", "Backpack"), K("towel", "Towel"), K("nalgene", "Water bottle"),
            K("lantern", "Lantern"), K("log", "Log"), K("shrub", "Shrub"), K("bush", "Bush"), K("cactu", "Cactus"),
            K("rock", "Rock"), K("BOULDERS", "Boulder"), K("tree", "Tree"), K("pine", "Tree"), K("redwood", "Tree"), K("birch", "Tree"), K("madrone", "Tree"), K("tomato", "Plant"),
            K("rig_aunt", "Cloanne"), K("Cloanne", "Cloanne"), K("rig_uncle", "Brad"), K("Brad", "Brad"), K("rig_ben", "Ben"), K("Ben", "Ben"), K("rig_mord", "Mord"), K("Mord", "Mord"),
            K("Alan", "Alan"), K("Meryl", "Meryl"), K("WoodRanger", "Alan"), K("WoodGuy", "Alan"), K("RANGER", "Ranger"), K("Teen", "Teenager"), K("Esher", "Teenager"), K("Nona", "Teenager"), K("girls", "Teenagers"),
        };

        // Words that only name a folder in the scene, never a thing.
        private static bool Folder(string n) { return n.StartsWith("[") || n.EndsWith("BASE_LEVEL") || n.StartsWith("Cube") || n.StartsWith("Capsule") || n.StartsWith("Sphere") || n.StartsWith("col_"); }

        // What an object is, from its own name or those of the objects it belongs to.
        public static string NameFor(Transform t)
        {
            for (int up = 0; t != null && up < 7; t = t.parent, up++)
            {
                if (Folder(t.name)) continue;
                foreach (Known k in All)
                {
                    if (k.Part.IndexOf('@') >= 0) continue;
                    int at = t.name.IndexOf(k.Part, StringComparison.OrdinalIgnoreCase);
                    // Short names only count as whole words: "Ben" isn't in "bench".
                    if (at < 0 || (k.Part.Length < 5 && at + k.Part.Length < t.name.Length && char.IsLower(t.name[at + k.Part.Length]) && t.name[at + k.Part.Length] != 's')) continue;
                    return k.Name;
                }
            }
            return "";
        }

        // ---- Scenery the scanner lists ----

        private static readonly List<Target> Listed = new List<Target>();
        private static string _for = "";
        private static float _at;

        public static List<Target> Scenery()
        {
            string scenes = "";
            for (int i = 0; i < SceneManager.sceneCount; i++) scenes += SceneManager.GetSceneAt(i).name + ",";
            if (scenes == _for && Time.unscaledTime - _at < 20f) return Here();
            _for = scenes; _at = Time.unscaledTime;
            Listed.Clear();
            foreach (Renderer r in UnityEngine.Object.FindObjectsOfType<Renderer>())
            {
                if (r.GetType().Name == "ParticleSystemRenderer") continue;
                foreach (Known k in All)
                {
                    if (!k.List) continue;
                    int cut = k.Part.IndexOf('@');
                    string part = cut < 0 ? k.Part : k.Part.Substring(0, cut), parent = cut < 0 ? null : k.Part.Substring(cut + 1);
                    bool same = parent != null ? r.name == part && r.transform.parent != null && r.transform.parent.name.StartsWith(parent, StringComparison.OrdinalIgnoreCase) : r.name.StartsWith(part, StringComparison.OrdinalIgnoreCase);
                    if (!same) continue;
                    Vector3 c = r.bounds.center;
                    // One name for parts that lie together, such as a car's or a tent's.
                    if (!Listed.Exists(o => o.Name == k.Name && World.Flat(o.Position - c).magnitude < 4f))
                        Listed.Add(new Target { Name = k.Name, Kind = Kind.Scenery, At = r.transform, Look = r, About = k.Name });
                    break;
                }
            }
            return Here();
        }

        // Without another place loaded far below or above this one.
        private static List<Target> Here()
        {
            return World.Motor == null ? new List<Target>(Listed) : Listed.FindAll(t => t.At != null && Mathf.Abs(t.Position.y - World.Motor.transform.position.y) < 40f);
        }

        // ---- Places the story waits at without a label ----

        public static string Goal(OnTriggerEnterActionTrigger t)
        {
            string path = Path(t.transform);
            if (path.Contains("SceneEndTrigger")) return "Down to the beach";
            if (path.Contains("girls/girls0")) return "Voices on the sand";
            if (path.Contains("fight-state") || path.Contains("OTE")) return "Further along the trail";
            return null;
        }

        public static string Path(Transform t) { return t.parent == null ? t.name : Path(t.parent) + "/" + t.name; }

        // The same label twice in one place, told apart.
        public static string Clearer(string label, Transform t)
        {
            if (label == "Give up and use the toilet") return label + (t.position.x < 0 ? ", west door" : ", east door");
            // Three people, one label: say who gets it.
            if (label.StartsWith("Give the stick") && t.parent != null) return "Give the stick to " + t.parent.name + "?";
            return label;
        }

        // ---- Look-around scenes ----

        private static readonly string[][] Views =
        {
            new[] { "C&B", "Brad and Cloanne, over at the notice board" }, new[] { "Mord", "Mord, beside you" }, new[] { "Ben", "Ben" }, new[] { "Brad", "Brad" },
            new[] { "Book", "The book" }, new[] { "Forward", "The tent door" }, new[] { "LookTarget_Start", "Out through the tent window" },
            new[] { "Meryl", "Meryl" }, new[] { "Alan", "Alan" }, new[] { "FireWarning", "Fire danger sign" }, new[] { "Rattlesnakes", "Rattlesnake warning" },
            new[] { "Doily", "Fancy note" }, new[] { "OrangeFlyer", "Orange flyer" }, new[] { "Map", "Map of the park" }, new[] { "TornPaper", "Torn paper" }, new[] { "Pawprint", "Paw print poster" },
            new[] { "Ranger", "Meryl" }, new[] { "Cloanne", "Cloanne" }, new[] { "HEADBACK", "The way back" }, new[] { "Fire", "The fire" },
        };

        public static string View(Transform t)
        {
            for (int up = 0; t != null && up < 3; t = t.parent, up++)
                foreach (string[] v in Views) if (t.name.IndexOf(v[0], StringComparison.OrdinalIgnoreCase) >= 0) return v[1];
            return "";
        }
    }
}
