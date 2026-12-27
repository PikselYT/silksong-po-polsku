using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TeamCherry.Localization;

namespace SilksongPL
{
    /// <summary>
    /// Po aktualizacji gry dochodzą teksty, których spolszczenie jeszcze nie zna, i zostają po angielsku.
    /// Przy starcie gry ich lista trafia do pliku obok wtyczki, w tym samym zapisie co spolszczenie.txt.
    /// </summary>
    public static class MissingTexts
    {
        /// <summary>Arkusze, których się nie tłumaczy: teksty wycięte z gry i wewnętrzne nazwy zapisów.</summary>
        private static readonly HashSet<string> skippedSheets = new HashSet<string> { "Deprecated", "AutoSaveNames" };
        private static bool done;

        public static string File;
        /// <summary>W trakcie przeglądu gra jest pytana o każdy tekst, a to nie są teksty pokazane graczowi.</summary>
        public static bool Scanning { get; private set; }
        public static int Count { get; private set; }

        /// <summary>Wołane, gdy gra pierwszy raz poda tekst, bo dopiero wtedy arkusze są wczytane.</summary>
        public static void ScanOnce()
        {
            if (done || PolishText.Count == 0 || Language.CurrentLanguage() != LanguageCode.EN) return;
            done = true;
            Scanning = true;
            try { Write(Find()); }
            catch (Exception e) { Log.Error("nie udało się sprawdzić, których tekstów brakuje: " + e); }
            finally { Scanning = false; }
        }

        private static List<string> Find()
        {
            var lines = new List<string>();
            foreach (string sheet in Language.GetSheets().Where(s => !skippedSheets.Contains(s)).OrderBy(s => s))
            {
                var missing = Language.GetKeys(sheet).Where(key => !PolishText.Has(key))
                    .Select(key => new { key, text = Language.Get(key, sheet) })
                    .Where(t => !string.IsNullOrWhiteSpace(t.text)).OrderBy(t => t.key).ToList();
                if (missing.Count == 0) continue;
                lines.Add("# " + sheet);
                lines.AddRange(missing.Select(t => t.key + "|" + t.text.Replace("\r", "").Replace("\n", "\\n")));
                Count += missing.Count;
            }
            return lines;
        }

        private static void Write(List<string> lines)
        {
            if (Count == 0)
            {
                if (System.IO.File.Exists(File)) System.IO.File.Delete(File);
                Log.Info("wszystkie teksty gry mają tłumaczenie");
                return;
            }
            lines.Insert(0, "# Teksty gry, których spolszczenie jeszcze nie ma (zostają po angielsku). Zapis jak w spolszczenie.txt.");
            System.IO.File.WriteAllLines(File, lines);
            Log.Info("teksty gry bez tłumaczenia: " + Count + ", lista w " + Path.GetFileName(File));
        }
    }
}
