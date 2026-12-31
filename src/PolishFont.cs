using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TMProOld;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SilksongPL
{
    /// <summary>
    /// Krój dialogów (Perpetua) nie ma większości polskich liter, więc gra brała je z grubszego kroju.
    /// Tu powstają z części tego samego fontu: litera + kreska, kropka albo ogonek. Trafiają do osobnego,
    /// zapasowego fontu, a oryginalny zostaje bez zmian.
    /// </summary>
    public static class PolishFont
    {
        private const char Acute = '´', Dot = '˙', Ogonek = '˛';
        private const string Letters = "ąęĄĘćńśźĆŃŚŹżŻ";
        private const string Bases = "aeAEcnszCNSZzZ";
        private const int AtlasWidth = 512;

        private static readonly Dictionary<TMP_FontAsset, TMP_FontAsset> added = new Dictionary<TMP_FontAsset, TMP_FontAsset>();

        private class Piece { public int[] Sdf; public int W, H; public float X, Top; }

        public static void Install(Harmony harmony)
        {
            SceneManager.sceneLoaded += (a, b) => AddMissing();
            AddMissing();
            // Bez tej łatki polskie litery psują się dopiero po zmianie języka gry i wracają po jej ponownym uruchomieniu.
            try { harmony.PatchAll(typeof(FontsReplaced)); }
            catch (Exception e) { Log.Error("po zmianie języka gry polskie litery wrócą dopiero po jej ponownym uruchomieniu: " + e.Message); }
        }

        /// <summary>Przy każdej zmianie języka gra układa listy zapasowych czcionek od nowa, więc nasze litery trzeba dopisać jeszcze raz.</summary>
        [HarmonyPatch(typeof(FontManager), nameof(FontManager.ChangedLanguage))]
        private static class FontsReplaced
        {
            private static void Postfix() => AddMissing();
        }

        /// <summary>Uzupełnia każdy wczytany font, który ma polskie znaki diakrytyczne osobno, ale nie ma gotowych liter.</summary>
        public static void AddMissing()
        {
            FixMenuFont();
            foreach (var font in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
            {
                if (added.TryGetValue(font, out TMP_FontAsset ready)) { AddFallback(font, ready); continue; }
                if (!font.atlas || !font.material || font.characterDictionary == null) continue;
                var has = font.characterDictionary;
                if (has.ContainsKey('ę') || new[] { Acute, Dot, Ogonek, 'é', 'É' }.Concat(Bases).Any(c => !has.ContainsKey(c))) continue;
                try
                {
                    added[font] = Build(font);
                    AddFallback(font, added[font]);
                    Log.Info("polskie litery dodane do fontu " + font.name);
                }
                catch (Exception e)
                {
                    added[font] = null;
                    Log.Error("nie da się dodać polskich liter do fontu " + font.name + ": " + e);
                }
            }
        }

        private static void AddFallback(TMP_FontAsset font, TMP_FontAsset letters)
        {
            if (!letters) return;
            if (font.fallbackFontAssets == null) font.fallbackFontAssets = new List<TMP_FontAsset>();
            if (!font.fallbackFontAssets.Contains(letters)) font.fallbackFontAssets.Insert(0, letters);
        }

        /// <summary>Menu używa Perpetui jako zwykłego fontu. Brakujące litery brał gruby zamiennik, a szeryfowy pasuje dużo lepiej.</summary>
        private static void FixMenuFont()
        {
            foreach (var font in Resources.FindObjectsOfTypeAll<Font>())
            {
                if (font.name != "Perpetua" || font.fontNames.Contains(Serif[0])) continue;
                font.fontNames = font.fontNames.Take(1).Concat(Serif).Concat(font.fontNames.Skip(1)).ToArray();
            }
        }

        private static readonly string[] Serif = { "Garamond", "Times New Roman", "Liberation Serif" };

        private static TMP_FontAsset Build(TMP_FontAsset font)
        {
            var chars = font.characterDictionary;
            int pad = Mathf.RoundToInt(font.fontInfo.Padding);
            byte[] atlas = ReadAlpha(font.atlas);
            int aw = font.atlas.width, ah = font.atlas.height;

            Piece Cut(TMP_Glyph g)
            {
                int w = Mathf.RoundToInt(g.width), h = Mathf.RoundToInt(g.height), gx = Mathf.RoundToInt(g.x), gy = Mathf.RoundToInt(g.y);
                var p = new Piece { W = w, H = h, X = g.xOffset, Top = g.yOffset, Sdf = new int[(w + 2 * pad) * (h + 2 * pad)] };
                for (int y = 0; y < h + 2 * pad; y++)
                    for (int x = 0; x < w + 2 * pad; x++)
                    {
                        int ax = gx - pad + x, ay = gy - pad + y; // y liczone od góry atlasu
                        if (ax >= 0 && ay >= 0 && ax < aw && ay < ah) p.Sdf[y * (w + 2 * pad) + x] = atlas[(ah - 1 - ay) * aw + ax];
                    }
                return p;
            }

            float acuteLow = chars['é'].yOffset - chars[Acute].yOffset, acuteCap = chars['É'].yOffset - chars[Acute].yOffset;
            var pieces = new List<Piece>();
            for (int i = 0; i < Letters.Length; i++)
            {
                char mark = i < 4 ? Ogonek : i < 12 ? Acute : Dot;
                TMP_Glyph g = chars[Bases[i]];
                bool cap = char.IsUpper(Bases[i]);
                Piece letter = Cut(g), sign = Cut(chars[mark]);
                if (mark == Ogonek) sign.X = g.xOffset + g.width - chars[mark].width * (char.ToLower(Bases[i]) == 'a' ? 0.95f : 1.12f);
                else sign.X = g.xOffset + g.width / 2 - chars[mark].width / 2 + (mark == Acute ? g.width * 0.05f : 0);
                if (mark == Acute) sign.Top += cap ? acuteCap : acuteLow;
                if (mark == Dot && cap) sign.Top += acuteCap;
                pieces.Add(Merge(letter, sign, pad));
            }

            // układ w rzędach
            var at = new Vector2Int[pieces.Count];
            int cx = 0, cy = 0, row = 0;
            for (int i = 0; i < pieces.Count; i++)
            {
                int w = pieces[i].W + 2 * pad + 2, h = pieces[i].H + 2 * pad + 2;
                if (cx + w > AtlasWidth) { cx = 0; cy += row; row = 0; }
                at[i] = new Vector2Int(cx, cy);
                cx += w;
                row = Mathf.Max(row, h);
            }
            int height = Mathf.NextPowerOfTwo(cy + row);
            var data = new byte[AtlasWidth * height];
            var glyphs = new TMP_Glyph[pieces.Count];
            for (int i = 0; i < pieces.Count; i++)
            {
                Piece p = pieces[i];
                int w = p.W + 2 * pad, h = p.H + 2 * pad;
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                        data[(height - 1 - at[i].y - y) * AtlasWidth + at[i].x + x] = (byte)p.Sdf[y * w + x];
                TMP_Glyph g = chars[Bases[i]];
                glyphs[i] = new TMP_Glyph
                {
                    id = Letters[i], x = at[i].x + pad, y = at[i].y + pad, width = p.W, height = p.H,
                    xOffset = p.X, yOffset = p.Top, xAdvance = g.xAdvance, scale = g.scale
                };
            }

            var texture = new Texture2D(AtlasWidth, height, TextureFormat.Alpha8, false, true) { name = font.name + " PL", hideFlags = HideFlags.HideAndDontSave };
            texture.LoadRawTextureData(data);
            texture.Apply(false, false);
            FaceInfo f = font.fontInfo;
            var result = ScriptableObject.CreateInstance<TMP_FontAsset>();
            result.name = font.name + " PL";
            result.hideFlags = HideFlags.HideAndDontSave;
            result.fontAssetType = font.fontAssetType;
            result.AddFaceInfo(new FaceInfo
            {
                Name = f.Name, PointSize = f.PointSize, Scale = f.Scale, CharacterCount = glyphs.Length, LineHeight = f.LineHeight,
                Baseline = f.Baseline, Ascender = f.Ascender, CapHeight = f.CapHeight, Descender = f.Descender, CenterLine = f.CenterLine,
                SuperscriptOffset = f.SuperscriptOffset, SubscriptOffset = f.SubscriptOffset, SubSize = f.SubSize, Underline = f.Underline,
                UnderlineThickness = f.UnderlineThickness, TabWidth = f.TabWidth, Padding = f.Padding, AtlasWidth = AtlasWidth, AtlasHeight = height
            });
            result.AddGlyphInfo(glyphs);
            result.AddKerningInfo(new KerningTable());
            result.normalStyle = font.normalStyle;
            result.normalSpacingOffset = font.normalSpacingOffset;
            result.boldStyle = font.boldStyle;
            result.boldSpacing = font.boldSpacing;
            result.italicStyle = font.italicStyle;
            result.tabSize = font.tabSize;
            result.fontWeights = new TMP_FontWeights[10];
            result.fallbackFontAssets = new List<TMP_FontAsset>();
            result.atlas = texture;
            result.material = new Material(font.material) { name = font.name + " PL", hideFlags = HideFlags.HideAndDontSave, mainTexture = texture };
            result.material.SetFloat("_TextureWidth", AtlasWidth);
            result.material.SetFloat("_TextureHeight", height);
            result.ReadFontDefinition();
            return result;
        }

        /// <summary>Większa z dwóch wartości SDF w każdym punkcie to suma obu kształtów.</summary>
        private static Piece Merge(Piece a, Piece b, int pad)
        {
            float left = Mathf.Min(a.X, b.X), top = Mathf.Max(a.Top, b.Top);
            float right = Mathf.Max(a.X + a.W, b.X + b.W), bottom = Mathf.Min(a.Top - a.H, b.Top - b.H);
            var r = new Piece { X = left, Top = top, W = Mathf.CeilToInt(right - left), H = Mathf.CeilToInt(top - bottom) };
            int rw = r.W + 2 * pad, rh = r.H + 2 * pad;
            r.Sdf = new int[rw * rh];
            foreach (Piece p in new[] { a, b })
            {
                int ox = Mathf.RoundToInt(p.X - left), oy = Mathf.RoundToInt(top - p.Top), w = p.W + 2 * pad, h = p.H + 2 * pad;
                for (int y = 0; y < h && oy + y < rh; y++)
                    for (int x = 0; x < w && ox + x < rw; x++)
                        r.Sdf[(oy + y) * rw + ox + x] = Mathf.Max(r.Sdf[(oy + y) * rw + ox + x], p.Sdf[y * w + x]);
            }
            return r;
        }

        /// <summary>Atlas nie jest dostępny dla procesora, więc idzie przez kartę graficzną. Wiersze od dołu.</summary>
        private static byte[] ReadAlpha(Texture2D source)
        {
            var rt = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
            RenderTexture was = RenderTexture.active;
            Graphics.Blit(source, rt);
            RenderTexture.active = rt;
            var copy = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false, true);
            copy.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
            RenderTexture.active = was;
            RenderTexture.ReleaseTemporary(rt);
            byte[] alpha = copy.GetPixels32().Select(c => c.a).ToArray();
            UnityEngine.Object.Destroy(copy);
            return alpha;
        }
    }
}
