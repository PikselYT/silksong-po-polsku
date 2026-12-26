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
    /// Zakładka „Mody" (po angielsku „Mods") w opcjach gry. Wiersze i ekran są kopiami tych z „Game Options", więc wyglądają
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
        private static MenuScreen gameOptions, optionsScreen;
        private static bool openingFromMain;
        private static readonly List<Text> titles = new List<Text>();

        /// <summary>Nazwa zakładki. Zależy od języka, więc jest sprawdzana po każdej zmianie ustawień.</summary>
        public static Func<string> Title = () => "Mods";

        /// <summary>Wołane po każdej zmianie opcji w zakładce, żeby napisy na ekranie od razu ją pokazały.</summary>
        public static Action Changed;

        /// <summary>Ekran zakładki, null dopóki menu gry się nie wczyta.</summary>
        public static MenuScreen Screen { get; private set; }
        /// <summary>Przycisk zakładki w opcjach.</summary>
        public static MenuButton Button { get; private set; }
        /// <summary>Przycisk zakładki w menu głównym.</summary>
        public static MenuButton MainButton { get; private set; }

        /// <summary>Dodaje wiersz do zakładki. Wołać z Awake pluginu, zanim wczyta się menu.</summary>
        public static void AddOption(string label, string description, string[] values, Func<int> get, Action<int> set) =>
            options.Add(new Option { Label = label, Description = description, Values = values, Get = get, Set = set });

        public static void Install(Harmony harmony)
        {
            harmony.PatchAll(typeof(MenuReady));
            harmony.PatchAll(typeof(OpenGameOptions));
            harmony.PatchAll(typeof(OpenOptions));
            harmony.PatchAll(typeof(OptionChanged));
        }

        [HarmonyPatch(typeof(UIManager), "Start")]
        public static class MenuReady
        {
            public static void Postfix(UIManager __instance)
            {
                if (builtFor == __instance || __instance != UIManager.instance) return;
                try { Build(__instance); }
                catch (Exception e) { Log.Error("nie da się dodać zakładki z modami: " + e); }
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

        /// <summary>To samo dla „Options", bo z menu głównego zakładka otwiera się w ich miejscu.</summary>
        [HarmonyPatch(typeof(UIManager), "GoToOptionsMenu")]
        public static class OpenOptions
        {
            public static void Prefix(UIManager __instance)
            {
                if (builtFor == __instance && optionsScreen && !openingFromMain) __instance.optionsMenuScreen = optionsScreen;
            }
        }

        [HarmonyPatch(typeof(MenuOptionHorizontal), "UpdateSetting")]
        public static class OptionChanged
        {
            public static void Postfix(MenuOptionHorizontal __instance)
            {
                if (!rows.TryGetValue(__instance, out Option o)) return;
                o.Set(__instance.selectedOptionIndex);
                RefreshTitles();
                if (Changed != null) Changed();
                else if (GameManager.SilentInstance) GameManager.SilentInstance.RefreshLocalization();
            }
        }

        private static void Open()
        {
            RefreshRows();
            builtFor.gameOptionsMenuScreen = Screen;
            builtFor.StartCoroutine(builtFor.GoToGameOptionsMenu());
        }

        private static void OpenFromMain()
        {
            RefreshRows();
            builtFor.optionsMenuScreen = Screen;
            openingFromMain = true;
            try { builtFor.UIGoToOptionsMenu(); }
            finally { openingFromMain = false; }
        }

        private static void Close()
        {
            if (builtFor.optionsMenuScreen == Screen) builtFor.UILeaveOptionsMenu();
            else builtFor.UIGoToOptionsMenu();
        }

        /// <summary>Po zmianie ustawień poza zakładką, na przykład klawiszem.</summary>
        public static void Refresh()
        {
            RefreshRows();
            RefreshTitles();
        }

        private static void RefreshRows()
        {
            foreach (var row in rows) if (row.Key) row.Key.selectedOptionIndex = row.Value.Get();
        }

        private static void RefreshTitles()
        {
            foreach (Text t in titles) if (t) t.text = Title();
        }

        private static void Build(UIManager ui)
        {
            rows.Clear();
            titles.Clear();
            builtFor = ui;
            gameOptions = ui.gameOptionsMenuScreen;
            optionsScreen = ui.optionsMenuScreen;
            BuildScreen(ui);
            BuildButton(ui);
            if (ui.mainMenuButtons && ui.mainMenuButtons.optionsButton) BuildMainButton(ui.mainMenuButtons);
            RefreshTitles();
            Log.Info("zakładka z modami dodana do opcji");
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
            Remove<AutoLocalizeTextUI>(screen.transform.Find("Title").gameObject);
            titles.Add(screen.transform.Find("Title").GetComponent<Text>());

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
            SetAction(Screen.backButton, Close);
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
            SetLabel(Button);
            SetAction(Button, Open);
            row.transform.SetParent(content, false);
            UnityEngine.Object.Destroy(workshop);

            InsertEntry(ui.optionsMenuScreen.GetComponent<MenuButtonList>(), Button, ui.optionsMenuScreen.backButton, after: false);
        }

        /// <summary>Lista przycisków ekranu ustala, dokąd prowadzą strzałki i pad.</summary>
        private static void InsertEntry(MenuButtonList list, Selectable added, Selectable next, bool after)
        {
            object[] entries = Entries(list).ToArray();
            int at = Array.FindIndex(entries, e => IsFor(e, next));
            at = at < 0 ? entries.Length : after ? at + 1 : at;
            SetEntries(list, entries.Take(at).Append(NewEntry(added)).Concat(entries.Skip(at)));
            if (list.isActiveAndEnabled) list.SetupActive();
        }

        private static void BuildMainButton(MainMenuOptions menu)
        {
            // wiersz to obiekt, który leży bezpośrednio w tym samym rodzicu co wiersz „Start Game"
            Transform row = menu.optionsButton.transform;
            while (row.parent && !menu.startButton.transform.IsChildOf(row.parent)) row = row.parent;
            var workshop = new GameObject("SilksongPL");
            workshop.SetActive(false);
            GameObject copy = UnityEngine.Object.Instantiate(row.gameObject, workshop.transform, false);
            copy.name = "ModsButton";
            MainButton = copy.GetComponentInChildren<MenuButton>(true);
            SetLabel(MainButton);
            SetAction(MainButton, OpenFromMain);
            copy.transform.SetParent(row.parent, false);
            copy.transform.SetSiblingIndex(row.GetSiblingIndex() + 1);
            UnityEngine.Object.Destroy(workshop);
            InsertEntry(menu.GetComponent<MenuButtonList>(), MainButton, menu.optionsButton, after: true);
        }

        private static void SetLabel(MenuButton button)
        {
            foreach (var localized in button.GetComponentsInChildren<AutoLocalizeTextUI>(true)) UnityEngine.Object.DestroyImmediate(localized);
            titles.Add(button.GetComponentInChildren<Text>(true));
        }

        /// <summary>Kopia przycisku ma jeszcze akcję oryginału, więc zostaje tylko nasza.</summary>
        private static void SetAction(MenuButton button, UnityAction action)
        {
            var trigger = button.GetComponent<EventTrigger>();
            if (trigger) trigger.triggers = trigger.triggers.Where(t => t.eventID == EventTriggerType.Cancel).ToList();
            button.OnSubmitPressed = new UnityEvent();
            button.OnSubmitPressed.AddListener(action);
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
