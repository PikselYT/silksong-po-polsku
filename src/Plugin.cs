using System;
using System.IO;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SilksongPL
{
    [BepInPlugin(Id, "Silksong po polsku", "2.2.0")]
    public class Plugin : BaseUnityPlugin
    {
        public const string Id = "pikselyt.silksong.pl";

        private readonly Harmony harmony = new Harmony(Id);
        private bool liveSwitchWorks;

        /// <summary>
        /// Części moda startują osobno. Gdy aktualizacja gry zepsuje jedną (zwykle tę,
        /// która zagląda najgłębiej w interfejs), pozostałe działają dalej, a w logu jest powód.
        /// </summary>
        private void Awake()
        {
            bool texts = Start("tłumaczenie", StartTexts);
            Start("polskie znaki w czcionkach", () => PolishFont.Install(harmony));
            Start("szybkie przełączanie", StartLiveSwitch);
            Start("podpis na mapie", () => MapLabel.Install(harmony));
            Start("tytuł Wielkiej Matki", () => ImageTitle.Install(harmony));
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
            // Tagi mówią wspólnemu menu (PikselytMenu.dll), jak pokazać opcję. Zmiana z menu, klawisza albo kodu przychodzi przez SettingChanged.
            var on = Config.Bind("Spolszczenie", "Wlaczone", true, new ConfigDescription(
                "Cała gra i dodatek Sea of Sorrow po polsku. Wymaga angielskiej wersji gry.", null, "nazwa=Spolszczenie", "wlacznik", "zakladka=Mods|Mody",
                "mod.en=Polish Translation", "nazwa.en=Polish Translation", "opis.en=The whole game and Sea of Sorrow in Polish. Requires the game set to English."));
            var names = Config.Bind("Spolszczenie", "OryginalneNazwy", false, new ConfigDescription(
                "Miejsca, postacie i przedmioty, na przykład Skorupi Bór albo Shellwood.", null, "nazwa=Nazwy własne", "wartosci=Po polsku|Oryginalne",
                "nazwa.en=Proper Names", "wartosci.en=In Polish|Original", "opis.en=Places, characters and items, for example Skorupi Bór or Shellwood."));
            PolishText.Enabled = on.Value;
            PolishText.EnabledChanged = v => on.Value = v;
            on.SettingChanged += (s, e) => { PolishText.Enabled = on.Value; RefreshShown(); };
            PolishText.OriginalNames = names.Value;
            PolishText.OriginalNamesChanged = v => names.Value = v;
            names.SettingChanged += (s, e) => { PolishText.OriginalNames = names.Value; RefreshShown(); };
            string folder = Path.GetDirectoryName(typeof(Plugin).Assembly.Location);
            PolishText.Load(Path.Combine(folder, "spolszczenie.txt"));
            MissingTexts.File = Path.Combine(folder, "brakujace-teksty.txt");
            harmony.PatchAll(typeof(PolishText.GetFromSheet));
        }

        private void StartLiveSwitch()
        {
            Key hotkey = Config.Bind("Spolszczenie", "Klawisz", Key.F3, new ConfigDescription("Klawisz szybkiego przełączania.", null, "nazwa=Szybkie przełączanie")).Value;
            LiveSwitch.Hotkey = hotkey;
            LiveSwitch.Install(harmony);
            liveSwitchWorks = true;
            var hotkeyOn = Config.Bind("Spolszczenie", "PrzelaczanieKlawiszem", true, new ConfigDescription(
                "Klawisz w każdej chwili przełącza polski i oryginalny tekst, także w otwartym dialogu.", null, "nazwa=Szybkie przełączanie", "wartosci=Wyłączone|Klawisz " + hotkey,
                "nazwa.en=Quick Switch", "wartosci.en=Off|" + hotkey + " Key", "opis.en=A key that switches between Polish and the original text at any time, even in an open dialogue."));
            LiveSwitch.HotkeyEnabled = hotkeyOn.Value;
            hotkeyOn.SettingChanged += (s, e) => LiveSwitch.HotkeyEnabled = hotkeyOn.Value;
        }

        /// <summary>Po zmianie ustawień napisy na ekranie od razu pokazują nowy stan.</summary>
        private void RefreshShown()
        {
            ImageTitle.Refresh();
            if (liveSwitchWorks) LiveSwitch.RefreshShown();
            else if (GameManager.SilentInstance) GameManager.SilentInstance.RefreshLocalization();
        }
    }

    internal static class Log
    {
        public static void Info(string s) => Debug.Log("[SilksongPL] " + s);
        public static void Error(string s) => Debug.LogError("[SilksongPL] " + s);
    }
}
