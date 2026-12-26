using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace PhilsToolbarSorter
{
    // KSP's own look: the window, button, box, text field and scrollbar graphics and the font
    // come from the game's UI skin, so a theme that swaps those textures (HUDReplacer with ZTheme,
    // say) changes this mod's windows too. A plain drawn box stands in for any graphic the skin
    // doesn't have. This file and Ui.cs are the same in each of these mods; the symbols a mod
    // draws for itself are in Look.cs.
    static partial class Look
    {
        // The text colors in KSP's own skin: green labels and titles, white values, pale blue buttons.
        public static readonly Color Ink = Hex(0xe6e6e6), Ink2 = Hex(0xb7fe00), Ink3 = Hex(0xb1b1b1),
            Accent = Hex(0xb7fe00), Good = Hex(0xb7fe00), Warn = Hex(0xfdcf00), ButtonInk = Hex(0xd4f4fd), ButtonOnInk = Color.white, Line = new Color(1, 1, 1, 0.14f);

        // A button's graphics: as it is, pointed at, switched on, and switched off.
        public class Skin { public Sprite Normal, Hover, On, Off; }

        public static TMP_FontAsset Font;
        public static Sprite Backing, Window, Well, Field, Track, Thumb, Solid;
        // Button: KSP's own. Flat: nothing until it's pointed at or switched on (rows, small symbols).
        // Bare: never anything.
        public static Skin Button, Flat, Bare = new Skin();

        static readonly Dictionary<string, Sprite> rounds = new Dictionary<string, Sprite>();

        public static Color Fade(Color c, float alpha) { c.a *= alpha; return c; }
        public static string Html(Color c) => "#" + ColorUtility.ToHtmlStringRGB(c);

        static void InitSkin()
        {
            UISkinDef skin = UISkinManager.defaultSkin ?? HighLogic.UISkin;
            Font = UISkinManager.TMPFont;
            Color dark = Hex(0x23272b), mid = Hex(0x3b4046), light = Hex(0x565d65), edge = Hex(0x15181a), back = Fade(Hex(0x1b1d22), 0.55f);
            Backing = Round(back, back, 5);
            Solid = Round(mid, edge, 4);
            Window = Background(skin?.window?.normal) ?? Round(mid, light, 6);
            Well = Background(skin?.box?.normal) ?? Round(dark, edge, 4);
            Field = Background(skin?.textField?.normal) ?? Round(dark, edge, 4);
            Track = Background(skin?.verticalScrollbar?.normal) ?? Round(dark, edge, 4);
            Thumb = Background(skin?.verticalScrollbarThumb?.normal) ?? Round(light, edge, 4);
            Sprite normal = Background(skin?.button?.normal) ?? Round(light, edge, 4);
            Sprite hover = Background(skin?.button?.highlight) ?? normal;
            Sprite on = Background(skin?.button?.active) ?? Round(Hex(0x7a838c), edge, 4);
            Button = new Skin { Normal = normal, Hover = hover, On = on, Off = Background(skin?.button?.disabled) ?? normal };
            Flat = new Skin { Hover = hover, On = on };
        }

        static Sprite Background(UIStyleState state) => state != null && state.background != null ? state.background : null;

        // A rounded rectangle with a 1-pixel border, as a nine-sliced sprite.
        public static Sprite Round(Color fill, Color border, int radius)
        {
            string key = ColorUtility.ToHtmlStringRGBA(fill) + ColorUtility.ToHtmlStringRGBA(border) + radius;
            if (rounds.TryGetValue(key, out Sprite s) && s != null) return s;
            int size = 2 * radius + 3;
            Texture2D t = Make(size, size, (x, y) =>
            {
                float d = RoundDistance(x, y, size, radius);
                Color c = Color.Lerp(fill, border, Mathf.Clamp01(d + 1.5f));
                c.a *= Mathf.Clamp01(0.5f - d);
                return c;
            });
            float b = radius + 1;
            s = Sprite.Create(t, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(b, b, b, b));
            s.hideFlags = HideFlags.HideAndDontSave;
            return rounds[key] = s;
        }

        public static Color Hex(int rgb) => new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f);

        static Texture2D Make(int w, int h, Func<int, int, Color> pixel)
        {
            var t = new Texture2D(w, h, TextureFormat.ARGB32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++) px[y * w + x] = pixel(x, y);
            t.SetPixels(px);
            t.Apply(false, true);
            return t;
        }

        // Signed distance from a pixel centre to a rounded rectangle filling the texture.
        static float RoundDistance(int x, int y, int size, float radius)
        {
            float half = size / 2f;
            float qx = Mathf.Abs(x + 0.5f - half) - (half - radius), qy = Mathf.Abs(y + 0.5f - half) - (half - radius);
            float outside = new Vector2(Mathf.Max(qx, 0), Mathf.Max(qy, 0)).magnitude;
            return outside + Mathf.Min(Mathf.Max(qx, qy), 0) - radius;
        }

        // A white symbol on transparent, from a signed distance function in -1..1.
        static Texture2D Glyph(int size, Func<Vector2, float> distance)
        {
            float pixel = 2f / size;
            return Make(size, size, (x, y) =>
            {
                var p = new Vector2((x + 0.5f) * pixel - 1, (y + 0.5f) * pixel - 1);
                return new Color(1, 1, 1, Mathf.Clamp01(0.5f - distance(p) / pixel));
            });
        }

        static float Circle(Vector2 p, Vector2 c, float r) => (p - c).magnitude - r;

        static float Segment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            return (p - (a + t * ab)).magnitude;
        }
    }
}
