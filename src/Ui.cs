using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PhilsToolbarSorter
{
    // Small helpers for building the window out of plain Unity UI pieces.
    static class Ui
    {
        public static RectTransform Node(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        // Placed from the parent's top-left corner, y down, in the parent's units.
        public static RectTransform At(this RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w, h);
            return rt;
        }

        // Fills the parent, less the given margins.
        public static RectTransform Stretch(this RectTransform rt, float left = 0, float top = 0, float right = 0, float bottom = 0)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
            return rt;
        }

        public static Image Box(RectTransform rt, Sprite sprite, bool raycast = false)
        {
            Image img = rt.gameObject.AddComponent<Image>();
            SetSprite(img, sprite);
            img.raycastTarget = raycast;
            return img;
        }

        public static void SetSprite(Image img, Sprite sprite)
        {
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
            img.color = sprite != null ? Color.white : Color.clear;
        }

        public static Image Solid(RectTransform rt, Color color, bool raycast = false)
        {
            Image img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = raycast;
            return img;
        }

        // Text in KSP's own font: one line, cut off with "…" where it doesn't fit. Wrap makes it a paragraph.
        public static TextMeshProUGUI Label(RectTransform rt, string text, int size, Color color,
            TextAlignmentOptions align = TextAlignmentOptions.Left, bool bold = false)
        {
            // TextMesh Pro sets the object's size to its own default (200 x 50) when it's added,
            // so the size it was given is put back.
            Vector2 size0 = rt.sizeDelta, place = rt.anchoredPosition;
            TextMeshProUGUI t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            rt.sizeDelta = size0;
            rt.anchoredPosition = place;
            if (Look.Font != null) t.font = Look.Font;
            t.fontSize = size;
            t.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            t.color = color;
            t.alignment = align;
            t.richText = true;
            t.enableWordWrapping = false;
            t.overflowMode = TextOverflowModes.Ellipsis;
            t.margin = new Vector4(0, -4, 0, -4);   // a line taller than its box would be left out altogether
            t.raycastTarget = false;
            t.text = text ?? "";
            return t;
        }

        public static TextMeshProUGUI Wrap(this TextMeshProUGUI t)
        {
            t.enableWordWrapping = true;
            t.overflowMode = TextOverflowModes.Overflow;
            t.margin = Vector4.zero;
            return t;
        }

        // Shown as typed, never read as formatting.
        public static TextMeshProUGUI Plain(this TextMeshProUGUI t)
        {
            t.richText = false;
            return t;
        }

        public static float TextWidth(TextMeshProUGUI t) => Mathf.Ceil(t.GetPreferredValues(t.text, 9999, 9999).x);

        // Sets a wrapped label's height to its text's; returns it.
        public static float Fit(TextMeshProUGUI t)
        {
            float w = t.rectTransform.sizeDelta.x, h = Mathf.Ceil(t.GetPreferredValues(t.text, w, 9999).y);
            t.rectTransform.sizeDelta = new Vector2(w, h);
            return h;
        }

        public static RawImage Picture(RectTransform rt, Texture texture, Color color)
        {
            RawImage r = rt.gameObject.AddComponent<RawImage>();
            r.texture = texture;
            r.color = color;
            r.raycastTarget = false;
            return r;
        }

        // ---- The window ------------------------------------------------------------------

        public const float TitleH = 36;

        // A stock window's frame, title and close button on `root`; the title bar drags it.
        public static DragMove Frame(RectTransform root, string title, float w, Action close, out Btn closeButton)
        {
            // The stock window graphic is see-through; a dark sheet behind it keeps the text readable.
            Box(root, Look.Backing, raycast: true);
            Box(Node(root, "Frame").Stretch(), Look.Window);
            RectTransform handle = Node(root, "Drag").At(0, 0, w, TitleH);
            Solid(handle, Color.clear, raycast: true);
            DragMove drag = handle.gameObject.AddComponent<DragMove>();
            drag.Target = root;
            Label(Node(root, "Title").At(40, 7, w - 80, 24), title, 16, Look.Accent, TextAlignmentOptions.Center, true);
            closeButton = Btn.Make(root, "Close", w - 34, 8, 24, 22, close).WithGlyph(Look.Cross, 10);
            return drag;
        }

        // ---- Scrolling -------------------------------------------------------------------

        public const float BarW = 14;

        // A vertical scroll area filling `area`; children go into `content`, from its top-left with At.
        public static ScrollRect Scroll(RectTransform area, out RectTransform viewport, out RectTransform content)
        {
            ScrollRect scroll = area.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.inertia = false;
            scroll.scrollSensitivity = 40;

            viewport = Node(area, "Viewport").Stretch(0, 0, BarW + 2, 0);
            Solid(viewport, Color.clear, raycast: true);    // so the wheel scrolls over gaps too
            viewport.gameObject.AddComponent<RectMask2D>();
            content = Node(viewport, "Content");
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = Vector2.zero;

            RectTransform bar = Node(area, "Scrollbar");
            bar.anchorMin = new Vector2(1, 0);
            bar.anchorMax = new Vector2(1, 1);
            bar.pivot = new Vector2(1, 0.5f);
            bar.offsetMin = new Vector2(-BarW, 0);
            bar.offsetMax = Vector2.zero;
            Box(bar, Look.Track, raycast: true);
            RectTransform handle = Node(bar, "Handle");
            handle.offsetMin = handle.offsetMax = Vector2.zero;
            Image handleImg = Box(handle, Look.Thumb, raycast: true);
            Scrollbar sb = bar.gameObject.AddComponent<Scrollbar>();
            sb.transition = Selectable.Transition.None;
            sb.targetGraphic = handleImg;
            sb.handleRect = handle;
            sb.direction = Scrollbar.Direction.BottomToTop;
            var nav = sb.navigation;
            nav.mode = Navigation.Mode.None;
            sb.navigation = nav;

            scroll.viewport = viewport;
            scroll.content = content;
            scroll.verticalScrollbar = sb;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
            return scroll;
        }

        // ---- Text fields -------------------------------------------------------------------

        // One line of typing in KSP's text field. `left`: room for a symbol before the text.
        public static TMP_InputField Field(RectTransform box, string text, string placeholder, int limit, float left = 9)
        {
            box.gameObject.SetActive(false);    // a field must be set up before it wakes, or it never makes a caret
            Image bg = Box(box, Look.Field, raycast: true);
            RectTransform view = Node(box, "View").Stretch(left, 0, 8, 0);
            view.gameObject.AddComponent<RectMask2D>();
            TextMeshProUGUI hint = Label(Node(view, "Placeholder").Stretch(), placeholder, 13, Look.Ink3);
            TextMeshProUGUI label = Label(Node(view, "Text").Stretch(), "", 14, Look.Ink2).Plain();
            label.overflowMode = TextOverflowModes.Overflow;
            label.margin = hint.margin = Vector4.zero;

            TMP_InputField input = box.gameObject.AddComponent<TMP_InputField>();
            input.textViewport = view;
            input.textComponent = label;
            input.placeholder = hint;
            if (Look.Font != null) input.fontAsset = Look.Font;
            input.pointSize = 14;
            hint.fontSize = 13;
            input.targetGraphic = bg;
            input.transition = Selectable.Transition.None;
            input.richText = false;
            input.lineType = TMP_InputField.LineType.SingleLine;
            input.characterLimit = limit;
            input.customCaretColor = true;
            input.caretColor = Look.Ink;
            input.selectionColor = Look.Fade(Look.Accent, 0.35f);
            var nav = input.navigation;
            nav.mode = Navigation.Mode.None;
            input.navigation = nav;
            input.text = text ?? "";
            box.gameObject.SetActive(true);
            label.alignment = hint.alignment = TextAlignmentOptions.Left;    // the field sets these to top-left as it's set up
            return input;
        }
    }

    // Where a window was, clicks stay blocked for a third of a second after it closes. The second half of a double click, or a click made while KSP was
    // busy saving, would otherwise land on the ship. Long frames count as short ones, since
    // the clicks made during one all arrive after it.
    public class Linger : MonoBehaviour
    {
        float left = 0.35f;
        void LateUpdate()
        {
            left -= Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            if (left <= 0 && !Input.GetMouseButton(0) && !Input.GetMouseButtonUp(0)) Destroy(gameObject);
        }

        // Leaves an unseen sheet where `window` is.
        public static void Behind(RectTransform window)
        {
            RectTransform rt = Ui.Node(window.parent, "PhilsToolbarSorterLinger");
            rt.anchorMin = window.anchorMin;
            rt.anchorMax = window.anchorMax;
            rt.pivot = window.pivot;
            rt.anchoredPosition = window.anchoredPosition;
            rt.sizeDelta = window.sizeDelta;
            Ui.Solid(rt, Color.clear, raycast: true);
            rt.gameObject.AddComponent<Linger>();
        }
    }

    // Tells its owner when the pointer goes over it or leaves. Unity sends these
    // to every parent of the hovered object, so it also sees children's hovers.
    public class HoverRelay : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public Action<bool> Changed;
        public bool Over { get; private set; }

        public void OnPointerEnter(PointerEventData e) => Set(true);
        public void OnPointerExit(PointerEventData e) => Set(false);
        void OnDisable() => Set(false);

        void Set(bool over)
        {
            if (over == Over) return;
            Over = over;
            Changed?.Invoke(over);
        }
    }

    // Drags a window around by the object it sits on (the title bar).
    public class DragMove : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public RectTransform Target;
        public bool Dragging { get; private set; }
        Vector2 startPointer, startPosition;

        public void OnBeginDrag(PointerEventData e)
        {
            if (Target == null || !Local(e, out startPointer)) return;
            startPosition = Target.anchoredPosition;
            Dragging = true;
        }

        public void OnDrag(PointerEventData e)
        {
            if (Dragging && Local(e, out Vector2 p)) Target.anchoredPosition = startPosition + (p - startPointer);
        }

        public void OnEndDrag(PointerEventData e) => Dragging = false;

        bool Local(PointerEventData e, out Vector2 p) =>
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)Target.parent, e.position, e.pressEventCamera, out p);
    }

    // A stock-looking button: KSP's button graphics, with a label and/or a symbol.
    public class Btn
    {
        public RectTransform Rt;
        public Image Bg;
        public TextMeshProUGUI Label;
        public RawImage Glyph;
        public Button Button;
        public HoverRelay Hover;

        internal Look.Skin Skin = Look.Button;
        public Color Ink = Look.ButtonInk, InkOn = Look.ButtonOnInk, InkOff = Look.Ink3;
        public bool On, Enabled = true;

        public static Btn Make(RectTransform parent, string name, float x, float y, float w, float h, Action onClick)
        {
            var b = new Btn { Rt = Ui.Node(parent, name).At(x, y, w, h) };
            b.Bg = Ui.Box(b.Rt, Look.Button.Normal, raycast: true);
            b.Button = b.Rt.gameObject.AddComponent<Button>();
            b.Button.transition = Selectable.Transition.None;
            b.Button.targetGraphic = b.Bg;
            var nav = b.Button.navigation;
            nav.mode = Navigation.Mode.None;
            b.Button.navigation = nav;
            b.Button.onClick.AddListener(() => { if (b.Enabled) onClick?.Invoke(); });
            b.Hover = b.Rt.gameObject.AddComponent<HoverRelay>();
            b.Hover.Changed = _ => b.Refresh();
            return b;
        }

        // Nothing behind it until it's pointed at or switched on.
        public Btn AsFlat() { Skin = Look.Flat; Refresh(); return this; }

        // Never anything behind it.
        public Btn AsBare() { Skin = Look.Bare; Refresh(); return this; }

        public Btn WithLabel(string text, int size = 13, TextAlignmentOptions align = TextAlignmentOptions.Center, float left = 6, float right = 6)
        {
            Label = Ui.Label(Ui.Node(Rt, "Label").Stretch(left, 0, right, 0), text, size, Ink, align);
            Refresh();
            return this;
        }

        public Btn WithGlyph(Texture texture, float size)
        {
            Glyph = Ui.Picture(Ui.Node(Rt, "Glyph"), texture, Ink);
            Glyph.rectTransform.anchorMin = Glyph.rectTransform.anchorMax = Glyph.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            Glyph.rectTransform.sizeDelta = new Vector2(size, size);
            Refresh();
            return this;
        }

        public void Refresh()
        {
            bool hover = Hover != null && Hover.Over;
            Sprite s = !Enabled ? Skin.Off : On ? Skin.On : hover ? Skin.Hover : Skin.Normal;
            if (Bg.sprite != s || s == null) Ui.SetSprite(Bg, s);
            Color ink = !Enabled ? InkOff : On ? InkOn : Ink;
            if (Label != null)
            {
                Label.color = ink;
                Label.fontStyle = Skin == Look.Button ? FontStyles.Bold : FontStyles.Normal;    // KSP's buttons are bold
            }
            if (Glyph != null) Glyph.color = ink;
            Button.interactable = Enabled;
        }
    }
}
