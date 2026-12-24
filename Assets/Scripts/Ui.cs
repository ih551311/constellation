using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

// 도감 종이 위에 그림, 글씨, 버튼을 놓는 도구. 좌표는 1920x1080 화면의 가운데가 (0, 0)이다.
public static class Ui
{
    public static readonly Color Ink = new Color(0.29f, 0.18f, 0.09f);
    public static readonly Color FadedInk = new Color(0.29f, 0.18f, 0.09f, 0.5f);
    public static readonly Color StampRed = new Color(0.66f, 0.25f, 0.18f);
    public static readonly Color Cream = new Color(1f, 0.96f, 0.84f);
    public static readonly Color Night = new Color(0.04f, 0.06f, 0.15f);
    public static readonly Color StarGold = new Color(1f, 0.85f, 0.48f);

    // 별자리 선 색. 0번은 처음부터 가진 기본 색이다
    public static readonly Color[] LineColors =
    {
        Ink, new Color(0.84f, 0.36f, 0.3f), new Color(0.18f, 0.45f, 0.74f), new Color(0.22f, 0.54f, 0.34f), new Color(0.52f, 0.3f, 0.64f), new Color(0.85f, 0.5f, 0.12f),
    };

    static AtlasKit kit;

    static AtlasKit Kit => kit != null ? kit : kit = Resources.Load<AtlasKit>("AtlasKit");

    public static Sprite Art(string name) => Kit.sprites.First(s => s.name == name);

    public static GameObject NewCanvas(string name)
    {
        var canvas = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 1f;
        return canvas;
    }

    public static RectTransform Box(string name, Transform parent, Vector2 position, Vector2 size, Color color)
    {
        var image = new GameObject(name, typeof(Image)).GetComponent<Image>();
        image.color = color;
        image.rectTransform.SetParent(parent, false);
        image.rectTransform.anchoredPosition = position;
        image.rectTransform.sizeDelta = size;
        return image.rectTransform;
    }

    public static RectTransform Drawing(string name, Transform parent, string art, Vector2 position, Vector2 size, Color color)
    {
        var box = Box(name, parent, position, size, color);
        var image = box.GetComponent<Image>();
        image.sprite = Art(art);
        image.raycastTarget = false;
        return box;
    }

    public static Text Write(Transform parent, string text, Vector2 position, Vector2 area, int size, Color color)
    {
        var label = new GameObject("Text", typeof(Text)).GetComponent<Text>();
        label.rectTransform.SetParent(parent, false);
        label.rectTransform.anchoredPosition = position;
        label.rectTransform.sizeDelta = area;
        label.verticalOverflow = VerticalWrapMode.Overflow;
        label.font = Kit.font;
        label.fontSize = size;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = color;
        label.raycastTarget = false;
        label.text = text;
        return label;
    }

    public static RectTransform PaperTag(string name, Transform parent, Vector2 position, string text, float width = 380f, float height = 84f, int size = 34)
    {
        var box = Box(name, parent, position, new Vector2(width, height), Color.white);
        box.GetComponent<Image>().sprite = Art("Tag");
        Write(box, text, Vector2.zero, box.sizeDelta - new Vector2(24f, 24f), size, Ink);
        return box;
    }

    public static Button PushButton(string name, Transform parent, Vector2 position, string text, float width = 380f, float height = 84f, int size = 34) =>
        PaperTag(name, parent, position, text, width, height, size).gameObject.AddComponent<Button>();

    // 게임 도중에 만드는 버튼. 쓸 수 없으면 흐려진다
    public static Button Tag(Transform parent, Vector2 position, string text, Action onClick, bool usable = true, float width = 380f, float height = 84f, int size = 34)
    {
        var button = PushButton(text, parent, position, text, width, height, size);
        button.onClick.AddListener(() => onClick());
        Enable(button, usable);
        return button;
    }

    public static void Enable(Button button, bool usable)
    {
        button.interactable = usable;
        button.transition = Selectable.Transition.None;
        var look = button.GetComponent<CanvasGroup>();
        if (look == null) look = button.gameObject.AddComponent<CanvasGroup>();
        look.alpha = usable ? 1f : 0.45f;
    }

    public static Image Line(Transform parent, Vector2 a, Vector2 b, float width, Color color)
    {
        var line = Box("Line", parent, (a + b) / 2f, new Vector2(Vector2.Distance(a, b), width), color).GetComponent<Image>();
        line.rectTransform.localRotation = Quaternion.FromToRotation(Vector3.right, b - a);
        line.raycastTarget = false;
        return line;
    }

    // 요정의 별자리를 정한 크기 안에 그린다
    public static RectTransform Constellation(Transform parent, StarPhoto photo, Vector2 position, Vector2 area, Color line, Color star, float starSize)
    {
        var root = new GameObject("Constellation", typeof(RectTransform)).GetComponent<RectTransform>();
        root.SetParent(parent, false);
        root.anchoredPosition = position;
        root.sizeDelta = area;

        var points = photo.Fit(area - Vector2.one * starSize);
        foreach (var link in photo.lines) Line(root, points[link.x], points[link.y], Mathf.Max(2.5f, starSize * 0.12f), line);
        foreach (var point in points.Values) Drawing("Star", root, "SkyStar", point, Vector2.one * starSize, star);
        return root;
    }
}
