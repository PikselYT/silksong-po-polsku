using System;
using System.IO;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace SilksongPL
{
    [BepInPlugin(Id, "Silksong po polsku", "2.1.1")]
    public class Plugin : BaseUnityPlugin
    {
        public const string Id = "pikselyt.silksong.pl";

        private readonly Harmony harmony = new Harmony(Id);
        private UnityEngine.InputSystem.Key hotkey;

        /// <summary>
        /// Części moda startują osobno. Gdy aktualizacja gry zepsuje jedną (zwykle tę,
        /// która zagląda najgłębiej w interfejs), pozostałe działają dalej, a w logu jest powód.
        /// </summary>
        private void Awake()
        {
            bool texts = Start("tłumaczenie", StartTexts);
            Start("polskie znaki w czcionkach", PolishFont.Install);
            bool hotkeyWorks = Start("szybkie przełączanie", StartLiveSwitch);
            Start("zakładka Mody", () => StartModsMenu(hotkeyWorks));
            if (texts) Log.Info("wczytano tekstów: " + PolishText.Count);
        }

        private static bool Start(string part, Action start)
        {
            try { start(); return true; }
            catch (Exception e)
            {
                Log.Error("część „" + part + "” nie działa z tą wersją gry, reszta moda działa dalej: " + e);
                return false;
            }
        }

        private void StartTexts()
        {
            var on = Config.Bind("Spolszczenie", "Wlaczone", true, "Polskie teksty całej gry i dodatku Sea of Sorrow (gra musi być ustawiona na angielski).");
            var names = Config.Bind("Spolszczenie", "OryginalneNazwy", false, "Nazwy własne (miejsca, postacie, przedmioty) zostają po angielsku, reszta tekstu jest po polsku.");
            PolishText.Enabled = on.Value;
            PolishText.EnabledChanged = v => on.Value = v;
            PolishText.OriginalNames = names.Value;
            PolishText.OriginalNamesChanged = v => names.Value = v;
            string folder = Path.GetDirectoryName(typeof(Plugin).Assembly.Location);
            PolishText.Load(Path.Combine(folder, "spolszczenie.txt"));
            MissingTexts.File = Path.Combine(folder, "brakujace-teksty.txt");
            harmony.PatchAll(typeof(PolishText.GetFromSheet));
        }

        private void StartLiveSwitch()
        {
            var hotkeyOn = Config.Bind("Spolszczenie", "PrzelaczanieKlawiszem", true, "Klawisz, który w każdej chwili przełącza polski i oryginalny tekst, także w otwartym dialogu.");
            hotkey = Config.Bind("Spolszczenie", "Klawisz", UnityEngine.InputSystem.Key.F3, "Klawisz szybkiego przełączania.").Value;
            LiveSwitch.HotkeyEnabled = hotkeyOn.Value;
            LiveSwitch.HotkeyEnabledChanged = v => hotkeyOn.Value = v;
            LiveSwitch.Hotkey = hotkey;
            LiveSwitch.Install(harmony);
        }

        private void StartModsMenu(bool hotkeyWorks)
        {
            ModsMenu.AddOption("Spolszczenie", "Cała gra i dodatek Sea of Sorrow po polsku. Wymaga angielskiej wersji gry.",
                new[] { "Wyłączone", "Włączone" }, () => PolishText.Enabled ? 1 : 0, i => PolishText.SetEnabled(i == 1));
            ModsMenu.AddOption("Nazwy własne", "Miejsca, postacie i przedmioty, na przykład Skorupi Bór albo Shellwood.",
                new[] { "Po polsku", "Oryginalne" }, () => PolishText.OriginalNames ? 1 : 0, i => PolishText.SetOriginalNames(i == 1));
            ModsMenu.Title = () => PolishText.Enabled ? "Mody" : "Mods";
            if (hotkeyWorks)
            {
                ModsMenu.AddOption("Szybkie przełączanie", "Klawisz w każdej chwili przełącza polski i oryginalny tekst, także w otwartym dialogu.",
                    new[] { "Wyłączone", "Klawisz " + hotkey }, () => LiveSwitch.HotkeyEnabled ? 1 : 0, i => LiveSwitch.SetHotkeyEnabled(i == 1));
                ModsMenu.Changed = LiveSwitch.RefreshShown;
                LiveSwitch.Toggled = ModsMenu.Refresh;
                LiveSwitch.OwnScreen = () => ModsMenu.Screen ? ModsMenu.Screen.transform : null;
            }
            ModsMenu.Install(harmony);
        }
    }

    internal static class Log
    {
        public static void Info(string s) => Debug.Log("[SilksongPL] " + s);
        public static void Error(string s) => Debug.LogError("[SilksongPL] " + s);
    }
}
