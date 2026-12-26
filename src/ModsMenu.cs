using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SilksongPL
{
    /// <summary>
    /// Zakładka „Mods" w opcjach gry. Wiersze i ekran są kopiami tych z „Game Options", więc wyglądają
    /// i działają jak reszta menu (klawiatura, mysz, pad), także z menu pauzy.
    /// Na czas otwarcia zakładki jej ekran zastępuje w UIManager ekran „Game Options":
    /// dzięki temu gra sama obsługuje przejścia, cofanie i wznowienie rozgrywki.
    /// </summary>
    public static class ModsMenu
    {
        private class Option { public string Label, Description; public string[] Values; public Func<int> Get; public Action<int> Set; }

        private static readonly List<Option> options = new List<Option>();
        private static readonly Dictionary<MenuOptionHorizontal, Option> rows = new Dictionary<MenuOptionHorizontal, Option>();
        private static readonly FieldInfo entriesField = AccessTools.Field(typeof(MenuButtonList), "entries");
        private static readonly Type entryType = entriesField.FieldType.GetElementType();
        private static readonly FieldInfo entrySelectable = AccessTools.Field(entryType, "selectable");

        private static UIManager builtFor;
        private static MenuScreen gameOptions;

        /// <summary>Ekran zakładki, null dopóki menu gry się nie wczyta.</summary>
        public static MenuScreen Screen { get; private set; }
        /// <summary>Przycisk „Mods" w opcjach.</summary>
        public static MenuButton Button { get; private set; }

        /// <summary>Dodaje wiersz do zakładki. Wołać z Awake pluginu, zanim wczyta się menu.</summary>
        public static void AddOption(string label, string description, string[] values, Func<int> get, Action<int> set) =>
            options.Add(new Option { Label = label, Description = description, Values = values, Get = get, Set = set });

        public static void Install(Harmony harmony)
        {
            harmony.PatchAll(typeof(MenuReady));
            harmony.PatchAll(typeof(OpenGameOptions));
            harmony.PatchAll(typeof(OptionChanged));
        }

        [HarmonyPatch(typeof(UIManager), "Start")]
        public static class MenuReady
        {
            public static void Postfix(UIManager __instance)
            {
                if (builtFor == __instance || __instance != UIManager.instance) return;
                try { Build(__instance); }
                catch (Exception e) { Log.Error("nie da się dodać zakładki Mods: " + e); }
            }
        }

        /// <summary>Zwykłe „Game Options" dostaje z powrotem swój ekran.</summary>
        [HarmonyPatch(typeof(UIManager), "UIGoToGameOptionsMenu")]
        public static class OpenGameOptions
        {
            public static void Prefix(UIManager __instance)
            {
                if (builtFor == __instance && gameOptions) __instance.gameOptionsMenuScreen = gameOptions;
            }
        }

        [HarmonyPatch(typeof(MenuOptionHorizontal), "UpdateSetting")]
        public static class OptionChanged
        {
            public static void Postfix(MenuOptionHorizontal __instance)
            {
                if (!rows.TryGetValue(__instance, out Option o)) return;
                o.Set(__instance.selectedOptionIndex);
                if (GameManager.SilentInstance) GameManager.SilentInstance.RefreshLocalization();
            }
        }

        private static void Open()
        {
            builtFor.gameOptionsMenuScreen = Screen;
            foreach (var row in rows) if (row.Key) row.Key.selectedOptionIndex = row.Value.Get();
            builtFor.StartCoroutine(builtFor.GoToGameOptionsMenu());
        }

        private static void Build(UIManager ui)
        {
            rows.Clear();
            builtFor = ui;
            gameOptions = ui.gameOptionsMenuScreen;
            BuildScreen(ui);
            BuildButton(ui);
            Log.Info("zakładka Mods dodana do opcji");
        }

        private static void BuildScreen(UIManager ui)
        {
            // w wyłączonym obiekcie skrypty kopii nie ruszą, zanim nie zostanie przerobiona
            var workshop = new GameObject("SilksongPL");
            workshop.SetActive(false);
            GameObject screen = UnityEngine.Object.Instantiate(gameOptions.gameObject, workshop.transform, false);
            screen.name = "ModsMenuScreen";
            screen.SetActive(false);
            Remove<GameMenuOptions>(screen);
            SetText(screen.transform.Find("Title"), "Mods");

            Transform content = screen.transform.Find("Content");
            Transform pattern = content.Find("HudSetting");
            var optionRows = new List<Selectable>();
            foreach (Option option in options)
            {
                GameObject row = UnityEngine.Object.Instantiate(pattern.gameObject, content, false);
                row.name = option.Label;
                row.SetActive(true);
                var control = row.GetComponentInChildren<MenuOptionHorizontal>(true);
                control.menuSetting = null;
                Remove<MenuSetting>(control.gameObject);
                control.localizeText = false;
                control.optionList = option.Values;
                control.selectedOptionIndex = option.Get();
                SetText(control.transform.Find("Menu Option Label"), option.Label);
                SetText(control.transform.Find("Description"), option.Description);
                rows[control] = option;
                optionRows.Add(control);
            }
            foreach (Transform old in content.Cast<Transform>().Take(content.childCount - options.Count).ToArray())
                UnityEngine.Object.DestroyImmediate(old.gameObject);
            Transform defaults = screen.transform.Find("Controls/DefaultsButton");
            if (defaults) UnityEngine.Object.DestroyImmediate(defaults.gameObject);

            Screen = screen.GetComponent<MenuScreen>();
            var list = screen.GetComponent<MenuButtonList>();
            SetEntries(list, optionRows.Select(NewEntry).Concat(Entries(list).Where(e => IsFor(e, Screen.backButton))));

            screen.transform.SetParent(gameOptions.transform.parent, false);
            screen.transform.SetSiblingIndex(gameOptions.transform.GetSiblingIndex() + 1);
            UnityEngine.Object.Destroy(workshop);
        }

        private static void BuildButton(UIManager ui)
        {
            Transform content = ui.optionsMenuScreen.transform.Find("Content");
            var workshop = new GameObject("SilksongPL");
            workshop.SetActive(false);
            GameObject row = UnityEngine.Object.Instantiate(content.Find("GameOptions").gameObject, workshop.transform, false);
            row.name = "ModsOptions";
            Button = row.GetComponentInChildren<MenuButton>(true);
            Button.name = "ModsOptionsButton";
            Remove<AutoLocalizeTextUI>(Button.gameObject);
            SetText(Button.transform.Find("Menu Button Text"), "Mods");
            var trigger = Button.GetComponent<EventTrigger>();
            if (trigger) trigger.triggers = trigger.triggers.Where(t => t.eventID == EventTriggerType.Cancel).ToList();
            Button.OnSubmitPressed = new UnityEvent();
            Button.OnSubmitPressed.AddListener(Open);
            row.transform.SetParent(content, false);
            UnityEngine.Object.Destroy(workshop);

            var list = ui.optionsMenuScreen.GetComponent<MenuButtonList>();
            object[] entries = Entries(list).ToArray();
            int back = Array.FindIndex(entries, e => IsFor(e, ui.optionsMenuScreen.backButton));
            if (back < 0) back = entries.Length;
            SetEntries(list, entries.Take(back).Append(NewEntry(Button)).Concat(entries.Skip(back)));
        }

        private static IEnumerable<object> Entries(MenuButtonList list) => ((Array)entriesField.GetValue(list)).Cast<object>();

        private static bool IsFor(object entry, Selectable s) => s && entrySelectable.GetValue(entry) as Selectable == s;

        private static object NewEntry(Selectable s)
        {
            object entry = Activator.CreateInstance(entryType);
            entrySelectable.SetValue(entry, s);
            return entry;
        }

        private static void SetEntries(MenuButtonList list, IEnumerable<object> entries)
        {
            object[] all = entries.ToArray();
            Array typed = Array.CreateInstance(entryType, all.Length);
            for (int i = 0; i < all.Length; i++) typed.SetValue(all[i], i);
            entriesField.SetValue(list, typed);
        }

        private static void SetText(Transform t, string text)
        {
            Remove<AutoLocalizeTextUI>(t.gameObject);
            t.GetComponent<Text>().text = text;
        }

        private static void Remove<T>(GameObject from) where T : Component
        {
            foreach (T c in from.GetComponents<T>()) UnityEngine.Object.DestroyImmediate(c);
        }
    }
}
