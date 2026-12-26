using System.IO;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace SilksongPL
{
    [BepInPlugin(Id, "Silksong po polsku", "2.0.1")]
    public class Plugin : BaseUnityPlugin
    {
        public const string Id = "pikselyt.silksong.pl";

        private void Awake()
        {
            var on = Config.Bind("Spolszczenie", "Wlaczone", true, "Polskie teksty całej gry i dodatku Sea of Sorrow (gra musi być ustawiona na angielski).");
            var names = Config.Bind("Spolszczenie", "OryginalneNazwy", false, "Nazwy własne (miejsca, postacie, przedmioty) zostają po angielsku, reszta tekstu jest po polsku.");
            PolishText.Enabled = on.Value;
            PolishText.EnabledChanged = v => on.Value = v;
            PolishText.OriginalNames = names.Value;
            PolishText.OriginalNamesChanged = v => names.Value = v;
            PolishText.Load(Path.Combine(Path.GetDirectoryName(typeof(Plugin).Assembly.Location), "spolszczenie.txt"));
            var harmony = new Harmony(Id);
            harmony.PatchAll(typeof(PolishText.GetFromSheet));
            PolishFont.Install();
            ModsMenu.AddOption("Spolszczenie", "Cała gra i dodatek Sea of Sorrow po polsku. Wymaga angielskiej wersji gry.",
                new[] { "Wyłączone", "Włączone" }, () => PolishText.Enabled ? 1 : 0, i => PolishText.SetEnabled(i == 1));
            ModsMenu.AddOption("Nazwy własne", "Miejsca, postacie i przedmioty, na przykład Muszlowy Las albo Shellwood.",
                new[] { "Po polsku", "Oryginalne" }, () => PolishText.OriginalNames ? 1 : 0, i => PolishText.SetOriginalNames(i == 1));
            ModsMenu.Title = () => PolishText.Enabled ? "Mody" : "Mods";
            ModsMenu.Install(harmony);
            Log.Info("wczytano tekstów: " + PolishText.Count);
        }
    }

    internal static class Log
    {
        public static void Info(string s) => Debug.Log("[SilksongPL] " + s);
        public static void Error(string s) => Debug.LogError("[SilksongPL] " + s);
    }
}
