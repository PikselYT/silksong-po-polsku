using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace SilksongPL
{
    /// <summary>
    /// Tytuł przed walką z Wielką Matką Jedwab jest po angielsku obrazkiem, a w pozostałych językach zwykłym napisem.
    /// Spolszczenie działa na angielskiej wersji gry, więc samo tłumaczenie by się nie pokazało: trzeba włączyć napis zamiast obrazka.
    /// </summary>
    [HarmonyPatch(typeof(ActivatePerLanguage), nameof(ActivatePerLanguage.UpdateLanguage))]
    internal static class ImageTitle
    {
        private static bool installed;

        public static void Install(Harmony harmony)
        {
            harmony.PatchAll(typeof(ImageTitle));
            installed = true;
        }

        private static void Postfix(ActivatePerLanguage __instance)
        {
            // z oryginalnymi nazwami zostaje oryginalny obrazek
            if (PolishText.OriginalNames || !__instance.target || !__instance.alt) return;
            var texts = __instance.alt.GetComponentsInChildren<SetTextMeshProGameText>(true);
            if (texts.Length == 0 || !texts.All(t => PolishText.TryGet(t.Text.Key, out _))) return;
            __instance.target.SetActive(false);
            __instance.alt.SetActive(true);
        }

        /// <summary>Po zmianie ustawień gra wybiera od nowa, a łatka wyżej poprawia ten wybór.</summary>
        public static void Refresh()
        {
            if (!installed) return;
            foreach (var choice in Object.FindObjectsByType<ActivatePerLanguage>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                choice.UpdateLanguage();
        }
    }
}
