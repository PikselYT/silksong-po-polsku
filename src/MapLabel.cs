using System.Collections;
using GlobalEnums;
using HarmonyLib;
using TMProOld;
using UnityEngine;

namespace SilksongPL
{
    /// <summary>
    /// Na dużej mapie „Dzwonny Gród” wystaje poza swoją krainę, bo „Bellhart” jest krótsze.
    /// Łamiemy ten jeden podpis na dwie linie. Sama nazwa w spolszczenie.txt zostaje bez zmian, bo gra używa jej też w innych miejscach.
    /// </summary>
    [HarmonyPatch(typeof(InventoryItemWideMapZone), "EvaluateUnlocked")]
    internal static class MapLabel
    {
        private const string Key = nameof(MapZone.BELLTOWN), Sheet = "Map Zones";
        private const float BelowBell = 0.08f; // żeby górna linia nie dotykała dzwonka na rysunku krainy
        private static TextMeshPro known;
        private static Vector3 original;

        public static void Install(Harmony harmony) => harmony.PatchAll(typeof(MapLabel));

        private static void Postfix(InventoryItemWideMapZone __instance, TMP_Text ___labelText)
        {
            if (__instance.ZoomToZone == MapZone.BELLTOWN && ___labelText is TextMeshPro label && __instance.isActiveAndEnabled)
                __instance.StartCoroutine(Fit(label));
        }

        /// <summary>Gra wpisuje podpis dopiero przy jego pierwszym pokazaniu, więc czekamy klatkę.</summary>
        private static IEnumerator Fit(TextMeshPro label)
        {
            yield return null;
            if (!label) yield break;
            if (label != known) { known = label; original = label.transform.localPosition; }
            label.transform.localPosition = original;
            if (!PolishText.TryGet(Key, out string name) || name.IndexOf(' ') < 0) yield break;
            string broken = name.Replace(' ', '\n');
            label.text = label.text.Replace(broken, name);
            float middle = Middle(label);
            label.text = label.text.Replace(name, broken);
            PolishText.Shown?.Invoke(broken, Sheet, Key); // dzięki temu szybkie przełączanie rozpozna podpis z enterem
            label.transform.position += new Vector3(0, middle - Middle(label) - BelowBell, 0);
        }

        private static float Middle(TextMeshPro label)
        {
            label.ForceMeshUpdate();
            return label.transform.TransformPoint(label.bounds.center).y;
        }
    }
}
