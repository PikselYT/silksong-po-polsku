using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using HarmonyLib;
using TeamCherry.Localization;

namespace SilksongPL
{
    /// <summary>Spolszczenie: podmienia angielskie teksty na polskie z pliku spolszczenie.txt.</summary>
    public static class PolishText
    {
        /// <summary>W pliku nazwy własne mają obie wersje: {Fort Łupieżców=Scourer’s Fort}.</summary>
        private static readonly Regex Name = new Regex(@"\{([^{}=]*)=([^{}]*)\}");
        private static readonly Dictionary<string, string> texts = new Dictionary<string, string>();
        private static readonly Dictionary<string, string> textsWithOriginalNames = new Dictionary<string, string>();

        public static bool Enabled = true;
        public static System.Action<bool> EnabledChanged;
        public static bool OriginalNames;
        public static System.Action<bool> OriginalNamesChanged;
        public static int Count => texts.Count;
        /// <summary>Gra pokazała tekst: (tekst, arkusz, klucz). Słucha tego szybkie przełączanie.</summary>
        public static System.Action<string, string, string> Shown;

        public static bool Has(string key) => texts.ContainsKey(key);

        public static void SetEnabled(bool on)
        {
            Enabled = on;
            EnabledChanged?.Invoke(on);
        }

        public static void SetOriginalNames(bool on)
        {
            OriginalNames = on;
            OriginalNamesChanged?.Invoke(on);
        }

        /// <summary>Plik ma w każdym wierszu: KLUCZ|tekst. Wiersze z # to komentarze.</summary>
        public static void Load(string file)
        {
            texts.Clear();
            textsWithOriginalNames.Clear();
            if (!File.Exists(file)) return;
            foreach (string line in File.ReadAllLines(file))
            {
                int cut = line.IndexOf('|');
                if (cut <= 0 || line[0] == '#') continue;
                string key = line.Substring(0, cut), text = line.Substring(cut + 1).Replace("\\n", "\n");
                texts[key] = Name.Replace(text, "$1");
                textsWithOriginalNames[key] = Name.Replace(text, "$2");
            }
        }

        public static bool TryGet(string key, out string text)
        {
            text = null;
            return Enabled && key != null && Language.CurrentLanguage() == LanguageCode.EN 
                && (OriginalNames ? textsWithOriginalNames : texts).TryGetValue(key, out text);
        }

        [HarmonyPatch(typeof(Language), nameof(Language.Get), typeof(string), typeof(string))]
        public static class GetFromSheet
        {
            /// <summary>
            /// __0 to klucz, __1 to arkusz. Parametry są brane po pozycji, bo po nazwie
            /// przestałyby pasować, gdyby aktualizacja gry je przemianowała.
            /// </summary>
            private static void Postfix(string __0, string __1, ref string __result)
            {
                if (MissingTexts.Scanning || string.IsNullOrEmpty(__result)) return;
                MissingTexts.ScanOnce();
                Shown?.Invoke(__result, __1, __0);
                if (!TryGet(__0, out string text)) return;
                __result = text;
                Shown?.Invoke(text, __1, __0);
            }
        }
    }
}
