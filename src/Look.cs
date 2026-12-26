using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PhilsToolbarSorter
{
    // The symbols this mod draws for itself, and its toolbar icon. KSP's own graphics, the colors and
    // the font are in Skin.cs.
    static partial class Look
    {
        public static Texture2D Eye, EyeSlash, Cross, Grip, ToolbarIcon, Dash, Pencil, ChevronRight, ChevronDown, Plus, TakeOut, FolderGlyph;

        // KSP's toolbar button grey, for the icon tiles in the list.
        public static readonly Color KspButton = Hex(0x404040);
        // The divider's red, as on KSP's own bar.
        public static readonly Color DividerRed = Hex(0xd8562e);

        // Folder colors, by the names the setup file uses.
        static readonly Dictionary<string, Color> folderColors = new Dictionary<string, Color>
        {
            { "Orange", Hex(0xffa62b) }, { "Blue", Hex(0x4aa3ff) }, { "Green", Hex(0x62d595) }, { "Red", Hex(0xff6b6b) },
            { "Purple", Hex(0xb48cff) }, { "Teal", Hex(0x3fd0c9) }, { "Pink", Hex(0xff86c8) }, { "Grey", Hex(0xa9b3c6) },
        };

        public static Color FolderColor(string name) => name != null && folderColors.TryGetValue(name, out Color c) ? c : folderColors["Orange"];

        static readonly Dictionary<string, Texture2D> folderIcons = new Dictionary<string, Texture2D>();

        // A folder in that color, 76 px like the mod's toolbar icon: a back with a tab, a front
        // a little lighter, and a dark line where the front's top edge meets the back.
        public static Texture2D FolderIcon(string name)
        {
            if (folderIcons.TryGetValue(name ?? "", out Texture2D t) && t != null) return t;
            Color front = FolderColor(name), back = Color.Lerp(front, Color.black, 0.28f), edge = Color.Lerp(front, Color.black, 0.55f);
            const int size = 76;
            float pixel = 2f / size;
            t = Make(size, size, (x, y) =>
            {
                var p = new Vector2((x + 0.5f) * pixel - 1, (y + 0.5f) * pixel - 1);
                float tab = RoundRect(p, new Vector2(-0.42f, 0.44f), 0.3f, 0.12f, 0.07f);
                float backBody = RoundRect(p, new Vector2(0, 0.02f), 0.78f, 0.44f, 0.09f);
                float frontBody = RoundRect(p, new Vector2(0, -0.12f), 0.8f, 0.36f, 0.09f);
                float aBack = Mathf.Clamp01(0.5f - Mathf.Min(tab, backBody) / pixel);
                float aFront = Mathf.Clamp01(0.5f - frontBody / pixel);
                float aEdge = Mathf.Clamp01(0.5f - (Mathf.Abs(frontBody) - 0.035f) / pixel) * (p.y > -0.12f ? 1 : 0);
                Color c = back;
                c = Color.Lerp(c, front, aFront);
                c = Color.Lerp(c, edge, aEdge * aFront);
                return new Color(c.r, c.g, c.b, Mathf.Max(aBack, aFront));
            });
            return folderIcons[name ?? ""] = t;
        }

        static float RoundRect(Vector2 p, Vector2 c, float hx, float hy, float r)
        {
            Vector2 q = new Vector2(Mathf.Abs(p.x - c.x) - (hx - r), Mathf.Abs(p.y - c.y) - (hy - r));
            return new Vector2(Mathf.Max(q.x, 0), Mathf.Max(q.y, 0)).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0) - r;
        }

        static bool ready;

        public static void Init()
        {
            if (ready && Window != null) return;
            ready = true;
            InitSkin();

            // Symbols, drawn at twice the size they're shown so they stay sharp at
            // larger UI scales. Coordinates run -1..1, y up.
            Eye = Glyph(48, p => Min(EyeOutline(p), Circle(p, Vector2.zero, 0.27f)));
            EyeSlash = Glyph(48, p =>
            {
                float slash = Segment(p, new Vector2(-0.66f, -0.66f), new Vector2(0.66f, 0.66f));
                float eye = Min(EyeOutline(p), Circle(p, Vector2.zero, 0.27f));
                return Min(Mathf.Max(eye, -(slash - 0.2f)), slash - 0.075f);
            });
            Cross = Glyph(32, p => Min(Segment(p, new Vector2(-0.62f, -0.62f), new Vector2(0.62f, 0.62f)),
                                       Segment(p, new Vector2(-0.62f, 0.62f), new Vector2(0.62f, -0.62f))) - 0.12f);
            // Six dots: the handle a row is dragged by.
            Grip = Glyph(32, p =>
            {
                float d = float.MaxValue;
                for (int c = 0; c < 2; c++)
                    for (int r = 0; r < 3; r++) d = Mathf.Min(d, Circle(p, new Vector2(c == 0 ? -0.3f : 0.3f, 0.6f - r * 0.6f), 0.17f));
                return d;
            });

            // Folder controls: edit, open/closed, new, take a button out of its folder.
            Pencil = Glyph(32, p => Min(Segment(p, new Vector2(-0.55f, -0.55f), new Vector2(0.45f, 0.45f)) - 0.14f,
                                        Segment(p, new Vector2(-0.72f, -0.72f), new Vector2(-0.6f, -0.6f)) - 0.08f));
            ChevronRight = Glyph(24, p => Min(Segment(p, new Vector2(-0.25f, 0.55f), new Vector2(0.3f, 0)), Segment(p, new Vector2(0.3f, 0), new Vector2(-0.25f, -0.55f))) - 0.11f);
            ChevronDown = Glyph(24, p => Min(Segment(p, new Vector2(-0.55f, 0.25f), new Vector2(0, -0.3f)), Segment(p, new Vector2(0, -0.3f), new Vector2(0.55f, 0.25f))) - 0.11f);
            Plus = Glyph(24, p => Min(Segment(p, new Vector2(-0.6f, 0), new Vector2(0.6f, 0)), Segment(p, new Vector2(0, -0.6f), new Vector2(0, 0.6f))) - 0.12f);
            TakeOut = Glyph(32, p => Min(Min(Segment(p, new Vector2(-0.5f, 0.5f), new Vector2(0.5f, -0.5f)),
                                             Segment(p, new Vector2(-0.5f, 0.5f), new Vector2(0.05f, 0.5f))),
                                         Segment(p, new Vector2(-0.5f, 0.5f), new Vector2(-0.5f, -0.05f))) - 0.11f);
            FolderGlyph = Glyph(32, p => Mathf.Min(RoundRect(p, new Vector2(-0.38f, 0.42f), 0.3f, 0.12f, 0.06f), RoundRect(p, new Vector2(0, -0.06f), 0.8f, 0.48f, 0.08f)));

            // The toolbar button: the look Phil's mods share (a small rocket P, orange up-and-down
            // arrows), from Textures/ToolbarIcon.png. Read straight from the file, not through KSP's
            // texture loader, so it isn't compressed. The drawn mark stands in if the file is missing.
            ToolbarIcon = IconFile("Textures/ToolbarIcon.png") ?? Mark(76, Hex(0xdfe3ea), folderColors["Orange"], true);

            // KSP's divider, as a dash to repeat along a line.
            Dash = new Texture2D(10, 2, TextureFormat.ARGB32, false) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point, hideFlags = HideFlags.HideAndDontSave };
            var dash = new Color[20];
            for (int i = 0; i < 20; i++) dash[i] = i % 10 < 6 ? DividerRed : Color.clear;
            Dash.SetPixels(dash);
            Dash.Apply(false, true);
        }

        // Three rounded squares, the middle one raised (and, on the toolbar, an arrow under it).
        static Texture2D Mark(int size, Color side, Color middle, bool arrow)
        {
            float pixel = 2f / size;
            return Make(size, size, (x, y) =>
            {
                var p = new Vector2((x + 0.5f) * pixel - 1, (y + 0.5f) * pixel - 1);
                float left = RoundBox(p, new Vector2(-0.6f, -0.08f), 0.22f, 0.07f);
                float right = RoundBox(p, new Vector2(0.6f, -0.08f), 0.22f, 0.07f);
                float mid = RoundBox(p, new Vector2(0f, 0.3f), 0.22f, 0.07f);
                float down = arrow
                    ? Mathf.Min(Segment(p, new Vector2(0, -0.05f), new Vector2(0, -0.55f)) - 0.07f,
                                Mathf.Min(Segment(p, new Vector2(-0.17f, -0.38f), new Vector2(0, -0.56f)), Segment(p, new Vector2(0.17f, -0.38f), new Vector2(0, -0.56f))) - 0.07f)
                    : float.MaxValue;
                float sides = Mathf.Min(left, right), amber = Mathf.Min(mid, down);
                float aSide = Mathf.Clamp01(0.5f - sides / pixel), aAmber = Mathf.Clamp01(0.5f - amber / pixel);
                Color c = aAmber > 0 ? middle : side;
                return new Color(c.r, c.g, c.b, Mathf.Max(aSide, aAmber));
            });
        }

        // A picture shipped in the mod's folder, full quality (no compression, no mipmaps).
        static Texture2D IconFile(string path)
        {
            string file = System.IO.Path.Combine(KSPUtil.ApplicationRootPath, "GameData/PhilsToolbarSorter/" + path);
            try
            {
                if (!System.IO.File.Exists(file)) return null;
                var t = new Texture2D(2, 2, TextureFormat.ARGB32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
                if (ImageConversion.LoadImage(t, System.IO.File.ReadAllBytes(file), true)) return t;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[PhilsToolbarSorter] Couldn't read {path}: {e.Message}");
            }
            return null;
        }

        // Signed distance to a square of half-size h with corner radius r.
        static float RoundBox(Vector2 p, Vector2 c, float h, float r)
        {
            Vector2 q = new Vector2(Mathf.Abs(p.x - c.x) - (h - r), Mathf.Abs(p.y - c.y) - (h - r));
            return new Vector2(Mathf.Max(q.x, 0), Mathf.Max(q.y, 0)).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0) - r;
        }

        #region Drawing

        static float Min(float a, float b) => Mathf.Min(a, b);

        // The eye's outline: a lens 1.8 wide and 1.04 tall, drawn as a ring.
        static float EyeOutline(Vector2 p)
        {
            const float w = 0.9f, h = 0.52f;
            const float d = (w * w - h * h) / (2 * h), r = d + h;
            float lens = Mathf.Max(Circle(p, new Vector2(0, -d), r), Circle(p, new Vector2(0, d), r));
            return Mathf.Abs(lens) - 0.08f;
        }

        // A filled triangle (corners in either order).
        static float Triangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            float sign = Mathf.Sign((b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x));
            float Edge(Vector2 u, Vector2 v)
            {
                Vector2 e = v - u;
                Vector2 n = new Vector2(e.y, -e.x).normalized * sign;
                return Vector2.Dot(p - u, n);
            }
            return Mathf.Max(Edge(a, b), Mathf.Max(Edge(b, c), Edge(c, a)));
        }

        #endregion
    }
}
