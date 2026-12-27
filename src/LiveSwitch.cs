using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TeamCherry.Localization;
using TMProOld; // gra trzyma własną, starszą kopię TextMeshPro w Assembly-CSharp
using UnityEngine;
using UnityEngine.InputSystem;

namespace SilksongPL
{
    /// <summary>
    /// Klawisz, który w każdej chwili przełącza polski i oryginalny tekst. Napisy interfejsu odświeża sama gra,
    /// a otwarte okno dialogu dostaje nową wersję kwestii, która jest na ekranie, i wszystkich następnych.
    /// </summary>
    public class LiveSwitch : MonoBehaviour
    {
        private struct Place { public string Sheet, Key; }

        private static readonly FieldInfo boxField = AccessTools.Field(typeof(DialogueBox), "_instance");
        private static readonly FieldInfo meshField = AccessTools.Field(typeof(DialogueBox), "textMesh");
        private static readonly FieldInfo openField = AccessTools.Field(typeof(DialogueBox), "isBoxOpen");

        /// <summary>Każdy tekst gry w każdej wersji językowej i miejsce w arkuszach, z którego pochodzi.</summary>
        private static Dictionary<string, Place> places;
        /// <summary>Teksty, o które gra już prosiła. Ten sam napis bywa pod kilkoma kluczami, więc liczy się ostatnio użyty.</summary>
        private static readonly Dictionary<string, Place> seen = new Dictionary<string, Place>();
        private static bool findingPlaces;

        /// <summary>Ile napisów poza oknem dialogu zmieniło język przy ostatnim przełączeniu.</summary>
        public static int LastSwitchedTexts { get; private set; }
        private static string shownConversation;
        private static List<DialogueBox.DialogueLine> shownLines;

        public static bool HotkeyEnabled = true;
        public static Action<bool> HotkeyEnabledChanged;
        public static Key Hotkey = Key.F3;
        /// <summary>Klawisz zmienił ustawienie: zakładka Mody musi pokazać nową wartość.</summary>
        public static Action Toggled;
        /// <summary>Ekran zakładki Mody: jego napisy odświeża sama zakładka.</summary>
        public static Func<Transform> OwnScreen;

        public static void SetHotkeyEnabled(bool on)
        {
            HotkeyEnabled = on;
            HotkeyEnabledChanged?.Invoke(on);
        }

        public static void Remember(string text, string sheet, string key)
        {
            if (!findingPlaces) seen[text] = new Place { Sheet = sheet, Key = key };
        }

        public static void Install(Harmony harmony)
        {
            PolishText.Shown = Remember;
            var go = new GameObject("SilksongPL") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(go);
            go.AddComponent<LiveSwitch>();
            // Bez tej łatki klawisz dalej przełącza napisy, tylko otwarty dialog zmieni język od następnej rozmowy.
            try { harmony.PatchAll(typeof(ConversationShown)); }
            catch (Exception e) { Log.Error("otwarty dialog nie przełączy się z tą wersją gry: " + e.Message); }
        }

        /// <summary>Okno dialogu dzieli rozmowę na kwestie i czyta je z tej listy po kolei, więc wystarczy ją zapamiętać.</summary>
        [HarmonyPatch(typeof(DialogueBox), "ShowShared")]
        public static class ConversationShown
        {
            private static void Postfix(string text, List<DialogueBox.DialogueLine> lines)
            {
                shownConversation = text;
                shownLines = lines;
            }
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (HotkeyEnabled && keyboard != null && keyboard[Hotkey].wasPressedThisFrame) Toggle();
        }

        /// <summary>Przełącza spolszczenie i od razu odświeża to, co jest na ekranie.</summary>
        public static void Toggle()
        {
            PolishText.SetEnabled(!PolishText.Enabled);
            Toggled?.Invoke();
            RefreshShown();
        }

        /// <summary>
        /// Po każdej zmianie ustawień (klawiszem albo w zakładce Mody) doprowadza napisy na ekranie do nowego stanu:
        /// to, co gra odświeża sama, potem wszystkie pozostałe napisy na scenie i otwarte okno dialogu.
        /// </summary>
        public static void RefreshShown()
        {
            var box = boxField?.GetValue(null) as DialogueBox;
            var mesh = box && meshField != null ? meshField.GetValue(box) as TMP_Text : null;
            bool open = box && openField != null && (bool)openField.GetValue(box);
            string shown = mesh ? mesh.text : null;

            if (GameManager.SilentInstance) GameManager.SilentInstance.RefreshLocalization();
            try { LastSwitchedTexts = SwitchTexts(mesh); }
            catch (Exception e) { Log.Error("nie da się przełączyć napisów na ekranie: " + e); }
            if (!open || !mesh) return;
            try { SwitchConversation(mesh, shown); }
            catch (Exception e) { Log.Error("nie da się przełączyć otwartego dialogu: " + e); }
        }

        /// <summary>
        /// Gra odświeża sama tylko część interfejsu. Podpowiedzi nad postaciami, tabliczki z imionami czy nazwy bossów
        /// dostają tekst raz, więc trzeba przejść po wszystkich napisach na scenie i podmienić te, które pochodzą z arkuszy gry.
        /// </summary>
        private static int SwitchTexts(TMP_Text dialogue)
        {
            if (places == null) FindPlaces();
            // wiersze zakładki Mody mają własne napisy, których nie wolno brać za teksty gry
            Transform own = OwnScreen?.Invoke();
            int switched = 0;
            foreach (TMP_Text t in FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (t != dialogue && InOtherLanguage(t.text, out string text)) { t.text = text; switched++; }
            foreach (TMPro.TMP_Text t in FindObjectsByType<TMPro.TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (InOtherLanguage(t.text, out string text)) { t.text = text; switched++; }
            foreach (UnityEngine.UI.Text t in FindObjectsByType<UnityEngine.UI.Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (!(own && t.transform.IsChildOf(own)) && InOtherLanguage(t.text, out string text)) { t.text = text; switched++; }
            return switched;
        }

        private static bool InOtherLanguage(string shown, out string text)
        {
            text = null;
            if (string.IsNullOrEmpty(shown)) return false;
            // część napisów ma w grze doklejony na końcu znak nowej linii albo spację (skrypt wyrównujący tekst w pionie)
            string core = shown.TrimEnd();
            if (core.Length == 0) return false;
            bool ownLines = core.IndexOf('\n') >= 0;
            if (!seen.TryGetValue(core, out Place place) && !(ownLines && seen.TryGetValue(core.Replace("\n", "<br>"), out place))
                && !places.TryGetValue(core, out place)) return false;
            text = Language.Get(place.Key, place.Sheet);
            if (string.IsNullOrEmpty(text)) return false;
            if (!core.Contains("<br>")) text = LocalisedString.ReplaceTags(text);
            text = text.TrimEnd() + shown.Substring(core.Length);
            return text != shown;
        }

        private static void SwitchConversation(TMP_Text mesh, string shown)
        {
            if (shownConversation == null || shownLines == null) return;
            if (places == null) FindPlaces();
            if (!places.TryGetValue(shownConversation, out Place place)) return;

            string conversation = new LocalisedString(place.Sheet, place.Key).ToString(false);
            List<DialogueBox.DialogueLine> lines = DialogueBox.ParseTextForDialogueLines(conversation);
            if (lines.Count != shownLines.Count) return;
            int current = shownLines.FindIndex(l => l.Text == shown);
            for (int i = 0; i < lines.Count; i++) shownLines[i] = lines[i];
            shownConversation = conversation;
            if (current < 0) return;

            // okno liczy strony kwestii raz, na jej początku: przy innej liczbie stron bieżąca kwestia zostaje do końca
            int pages = mesh.textInfo.pageCount, page = mesh.pageToDisplay, visible = mesh.maxVisibleCharacters;
            if (mesh.GetTextInfo(lines[current].Text).pageCount != pages)
            {
                mesh.GetTextInfo(shown);
                return;
            }
            mesh.text = lines[current].Text;
            mesh.pageToDisplay = page;
            mesh.maxVisibleCharacters = visible;
        }

        /// <summary>Gra przekazuje oknu gotowy tekst bez klucza, więc klucz trzeba odnaleźć po treści.</summary>
        private static void FindPlaces()
        {
            places = new Dictionary<string, Place>();
            bool enabled = PolishText.Enabled, originalNames = PolishText.OriginalNames;
            findingPlaces = true;
            try
            {
                foreach (bool[] version in new[] { new[] { false, false }, new[] { true, false }, new[] { true, true } })
                {
                    PolishText.Enabled = version[0];
                    PolishText.OriginalNames = version[1];
                    foreach (string sheet in Language.GetSheets())
                        foreach (string key in Language.GetKeys(sheet))
                        {
                            string text = new LocalisedString(sheet, key).ToString(false);
                            if (!places.ContainsKey(text)) places[text] = new Place { Sheet = sheet, Key = key };
                        }
                }
            }
            finally
            {
                findingPlaces = false;
                PolishText.Enabled = enabled;
                PolishText.OriginalNames = originalNames;
            }
        }
    }
}
