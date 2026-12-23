using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TMPro;
using Turnfollow.LPEngine.MVC;
using Turnfollow.LPEngine.UI;
using UnityEngine;
using UnityEngine.UI;
using WideOceanBigJacketAccess.Speech;

namespace WideOceanBigJacketAccess
{
    // Reads the title screen, pause menu, options, chapter select, controls and credits: the
    // screen's name when it opens, then the focused item with its value, and each change.
    internal class Menus : MonoBehaviour
    {
        private static readonly List<BaseViewContext> Opened = new List<BaseViewContext>();

        // Any of the game's menus is on screen.
        public static bool Open { get; private set; }

        private BaseViewContext _context;
        private BaseView _view;
        private BaseViewSelectable _item;
        private string _value;
        private int _settle;   // frames to wait for a new screen to fill in
        private static Menus _me;   // the game can't find the mod's own objects by type

        private void Awake() { _me = this; }

        private void Update()
        {
            try
            {
                Opened.RemoveAll(c => c == null);
                BaseViewContext now = Opened.LastOrDefault(c => Field<bool>(c, "_isOpen"));
                Open = now != null;
                if (now == null)
                {
                    _context = null; _view = null; _item = null; _value = null;
                    return;
                }
                BaseView view = Field<BaseView>(now, "_activeView");
                BaseViewSelectable item = Field<BaseViewSelectable>(now, "_activeSelection");
                if (now != _context || view != _view)
                {
                    _context = now; _view = view; _item = null; _value = null; _settle = 2;
                    return;
                }
                if (view == null) return;
                if (_settle > 0)
                {
                    if (--_settle > 0) return;
                    _item = item; _value = Value(item);
                    Tell.Now(Join(ScreenName(now, view), Describe(item, _value, true)));
                    return;
                }
                string value = Value(item);
                if (item != _item)
                {
                    _item = item; _value = value;
                    Tell.Now(Describe(item, value, false));
                }
                else if (value != _value)
                {
                    _value = value;
                    if (value != null) Tell.Now(value);
                }
                else if (Keys.Down(KeyCode.X) && item is CarouselSelectable) Tell.Now(ChapterPicture(item) ?? "No picture.");
            }
            catch (Exception e) { Plugin.Log.LogError("Menus: " + e); }
        }

        // What r repeats while a menu is open.
        public static string Focused()
        {
            Menus m = _me;
            return m == null || m._item == null ? null : Describe(m._item, Value(m._item), true);
        }

        private static T Field<T>(object o, string name) { return Traverse.Create(o).Field(name).GetValue<T>(); }
        private static string Join(params string[] parts) { return string.Join(" ", parts.Where(p => !string.IsNullOrEmpty(p)).Select(Tell.Stop).ToArray()); }

        private static string ScreenName(BaseViewContext context, BaseView view)
        {
            string id = view.gameObject.name + " " + view.Key;
            if (Has(id, "chapter")) return Controls.F("Chapter select. Left and Right to browse, {interact} to start a chapter, {describe} to hear its picture, {back} to go back");
            if (Has(id, "option")) return Controls.F("Options. Up and Down to move, Left and Right to change, {back} to go back");
            if (Has(id, "control")) return Controls.F("Controls. Left and Right switch between keyboard and controller, {back} to go back");
            if (Has(id, "credit")) return Controls.F("Credits. Left and Right for the next page, {back} to go back");
            if (context.name.StartsWith("MainMenu") || Has(context.name, "MainMenu")) return "Wide Ocean Big Jacket" + (Has(Application.productName, "demo") ? " demo" : "") + Controls.F(", title screen. Left and Right to move, {interact} to select");
            if (Has(id, "landing")) return Controls.F("Paused. Up and Down to move, {interact} to select, {back} to go on playing");
            return Texts(view.transform);
        }

        private static bool Has(string s, string part) { return s != null && s.IndexOf(part, StringComparison.OrdinalIgnoreCase) >= 0; }

        // The game shows its controls as a picture of the keys.
        private const string ControlsText = "Move and turn, or select in menus: w, a, s and d, or the arrow keys. Interact, or accept: Space or e. " +
            "Quick turn: tap s twice to turn around, or a or d twice for a smaller turn. Open the menu, or cancel: Escape. " +
            "For the mod's own keys, press h";
        private const string PadControlsText = "Move and turn, or select in menus: the left stick or the d-pad. Interact, or accept: {interact}. " +
            "Quick turn: hold the stick back and press {back} to turn around, or left or right for a smaller turn. Open the menu: {menu}; cancel: {back}. " +
            "For the mod's own buttons, press {help}";

        // The Controls screen shows the keyboard or the controller; Left and Right switch.
        private static bool IsControlsSwitch(BaseViewSelectable item) { return item is ToggleSwitchSelectable && item.name == "SetUpSelectable"; }

        private static bool PadShown(BaseViewSelectable item)
        {
            BaseView view = item.GetComponentInParent<BaseView>();
            return (view != null ? view.transform : item.transform.root).GetComponentsInChildren<Image>().Any(i => i.name == "Icon_Controller");
        }

        // The keys the game shows as a picture beside each line of its Controls screen.
        private static string ControlKeys(BaseViewSelectable item)
        {
            if (!item.name.EndsWith("Info")) return null;
            bool pad = PadShown(item);
            switch (item.name)
            {
                case "MoveAndTurnInfo": return pad ? "the left stick or the d-pad" : "w, a, s and d, or the arrow keys";
                case "InteractInfo": return pad ? Controls.F("{interact}", true) : "Space or e";
                case "QuickTurnInfo": return pad ? Controls.F("hold the stick back and press {back}, or left or right for a smaller turn", true) : "tap s twice, or a or d twice for a smaller turn";
                case "OpenMenuInfo": return pad ? Controls.F("{menu}", true) : "Escape";
                default: return null;
            }
        }

        private static string Describe(BaseViewSelectable item, string value, bool full)
        {
            if (item == null) return null;
            if (IsControlsSwitch(item)) return value;
            string label = Label(item);
            if (item is CarouselSelectable) return value;
            // The one kind of option that Left and Right don't change.
            if (item is ToggleSelectable) return label + ", " + value + Controls.F(". {interact} changes it");
            return value == null ? label : label + ", " + value;
        }

        // The item's name: its own text, or the title beside it.
        private static string Label(BaseViewSelectable item)
        {
            if (item.name == "DemoButton") return "Meryl and Alan's story, a picture of a ranger in a wide hat. This is the demo's story, a separate day with the two camp hosts";
            string own = null;
            foreach (TMP_Text t in item.GetComponentsInChildren<TMP_Text>())
            {
                if (t.GetComponentInParent<BaseViewSelectable>() != item) continue;   // belongs to a nested button
                if (t.name.StartsWith("Title")) return Clean(t.text);
                if (own == null && Clean(t.text).Length > 1) own = Clean(t.text);
            }
            if (own != null) return own == "Chapterselect" ? "Chapter select" : own == "BACK" ? "Back" : own;
            foreach (Text t in item.GetComponentsInChildren<Text>()) if (Clean(t.text).Length > 1) return Clean(t.text);
            return Clean(item.transform.parent != null ? item.transform.parent.name : item.name);
        }

        private static string Clean(string s) { return Tell.Plain(s); }

        private static readonly string[] Colours = { "default", "white on black", "white on dark blue", "white on olive green", "black on white", "pink on cream" };

        private static string Value(BaseViewSelectable item)
        {
            switch (item)
            {
                case null: return null;
                case ToggleSelectable t: return Field<bool>(t, "_isToggled") ? "on" : "off";
                case SliderSelectable s:
                    {
                        Slider bar = Field<Slider>(s, "_slider");
                        return Mathf.RoundToInt(Mathf.InverseLerp(bar.minValue, bar.maxValue, bar.value) * 100f) + " percent";
                    }
                case PointArraySelectable p:
                    {
                        int at = Field<int>(p, "_currentPoint"), of = Field<RectTransform[]>(p, "_points").Length;
                        if (Has(Label(p), "color")) return at < Colours.Length ? Colours[at] : (at + 1) + " of " + of;
                        return (at + 1) + " of " + of + (at == 0 ? ", slowest" : at == of - 1 ? ", fastest" : "");
                    }
                case CarouselSelectable c: return Chapter(c);
                case ToggleSwitchSelectable c when IsControlsSwitch(c): return PadShown(c) ? "Controller. " + Controls.F(PadControlsText, true) : "Keyboard. " + ControlsText;
                case ToggleSwitchSelectable w: return ActiveText(Field<bool>(w, "_isToggled") ? Field<GameObject>(w, "_toggleObjTrue") : Field<GameObject>(w, "_toggleObjFalse"));
                default:
                    if (item.GetType().Name == "DisplayCardSelectable") return Card(item);
                    return ControlKeys(item);
            }
        }

        private static string ActiveText(GameObject g) { return g == null ? null : Texts(g.transform); }

        // All the texts under an object, top to bottom, left to right.
        private static string Texts(Transform root)
        {
            var texts = root.GetComponentsInChildren<TMP_Text>().Where(t => Clean(t.text).Length > 1 && !(t.GetComponentInParent<BaseViewSelectable>() is DoActionViewSelectable));
            return string.Join(" ", texts.OrderByDescending(t => Mathf.Round(t.transform.position.y * 4f)).ThenBy(t => t.transform.position.x).Select(t => Tell.Stop(Clean(t.text))).ToArray());
        }

        private static string Card(BaseViewSelectable item)
        {
            RectTransform[] cards = Field<RectTransform[]>(item, "_cards");
            int at = Field<int>(item, "_currentIndex");
            if (cards == null || at < 0 || at >= cards.Length) return null;
            return Texts(cards[at]) + " Page " + (at + 1) + " of " + cards.Length;
        }

        // ---- Chapter select ----

        private static ChapterSelectData ChapterData(BaseViewSelectable item, out int at, out int of)
        {
            CarouselUI carousel = Field<CarouselUI>(item, "_carousel");
            at = Field<int>(carousel, "_goalIndex"); of = Field<int>(carousel, "_maxItem");
            ChapterSelectDataObject all = Field<ChapterSelectDataObject>(Field<CarouselItem>(carousel, "_itemTemplate"), "_data");
            return all != null && at >= 0 && at < all.Datas.Length ? all.Datas[at] : null;
        }

        private static string Chapter(BaseViewSelectable item)
        {
            ChapterSelectData d = ChapterData(item, out int at, out int of);
            return d == null ? null : "Chapter " + ChapterName(d.ChapterTitle) + ", " + (at + 1) + " of " + of;
        }

        // "m+a 2. Wet Glory" is how the game numbers Meryl and Alan's chapters.
        public static string ChapterName(string title) { return title.StartsWith("m+a ") ? "Meryl and Alan " + title.Substring(4) : title; }

        private static string ChapterPicture(BaseViewSelectable item)
        {
            ChapterSelectData d = ChapterData(item, out _, out _);
            return d == null || d.ChapterImage == null ? null : DescriptionText.Chapter(d.ChapterImage.name);
        }

        // ---- Which menus exist ----

        [HarmonyPatch(typeof(BaseViewContext), nameof(BaseViewContext.EnterContext))]
        private static class Entered
        {
            private static void Prefix(BaseViewContext __instance) { Opened.Remove(__instance); Opened.Add(__instance); }
        }
    }
}
