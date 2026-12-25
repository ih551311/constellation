using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 사진 위에서 별을 클릭하거나 끌어서 잇고, 오른쪽 클릭이나 되돌리기(Ctrl+Z)로 지운다.
public class ConstellationEditor : MonoBehaviour
{
    const float StarHit = 24f;
    const float LineHit = 14f;
    const int None = -1;

    static readonly Color LinkedColor = new Color(1f, 0.82f, 0.4f);
    static readonly Color UnlinkedColor = new Color(0.78f, 0.77f, 0.72f);
    static readonly Color PreviewColor = new Color(1f, 0.82f, 0.4f, 0.4f);

    public RectTransform photo;
    public Sprite starSprite;
    public Button retake;
    public Button undo;
    public Button finish;

    readonly List<Image> stars = new List<Image>();
    readonly List<Image> lines = new List<Image>();
    StarPhoto shot;
    Image preview;
    int openedFrame;
    int pressed = None;  // 왼쪽 버튼을 누르고 있는 별
    int selected = None; // 클릭해서 골라 둔 별

    void Awake() => undo.onClick.AddListener(Undo);

    public void Open(StarPhoto photoToEdit)
    {
        // 다시 찍기 전 사진의 별을 치운다. 선은 Refresh가 치운다
        foreach (var star in stars) Destroy(star.gameObject);
        stars.Clear();
        if (preview != null) Destroy(preview.gameObject);
        pressed = selected = None;

        shot = photoToEdit;
        openedFrame = Time.frameCount;
        gameObject.SetActive(true);
        retake.gameObject.SetActive(!shot.revealed);

        preview = NewLine();
        preview.enabled = false;
        foreach (var star in shot.stars)
        {
            var image = NewImage("Star");
            image.sprite = starSprite;
            image.rectTransform.sizeDelta = new Vector2(28f, 28f);
            image.rectTransform.anchoredPosition = ToPhoto(star);
            stars.Add(image);
        }

        Refresh();
    }

    void Update()
    {
        var mouse = Mouse.current;
        // 사진을 찍은 클릭이 별을 고르는 클릭으로 이어지지 않게 한다
        if (mouse == null || Time.frameCount == openedFrame) return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(photo, mouse.position.ReadValue(), null, out var cursor);
        if (mouse.leftButton.wasPressedThisFrame) Press(StarAt(cursor));
        if (mouse.leftButton.wasReleasedThisFrame) Release(StarAt(cursor));
        if (mouse.rightButton.wasPressedThisFrame) EraseLineAt(cursor);

        var keyboard = Keyboard.current;
        if (keyboard != null && keyboard.ctrlKey.isPressed && keyboard.zKey.wasPressedThisFrame) Undo();

        int from = pressed != None ? pressed : selected;
        preview.enabled = from != None;
        if (from != None) Place(preview, ToPhoto(shot.stars[from]), cursor);
    }

    void Press(int star)
    {
        if (selected != None && star != None)
        {
            int first = selected;
            selected = None;
            Link(first, star);
            return;
        }
        selected = None;
        pressed = star;
    }

    void Release(int star)
    {
        if (pressed == None) return;
        int first = pressed;
        pressed = None;
        if (star == first) selected = star;
        else if (star != None) Link(first, star);
    }

    void Link(int a, int b)
    {
        shot.Link(a, b);
        SaveAndRefresh();
    }

    void EraseLineAt(Vector2 cursor)
    {
        int nearest = None;
        float best = LineHit;
        for (int i = 0; i < shot.lines.Count; i++)
        {
            float distance = DistanceToLine(cursor, ToPhoto(shot.stars[shot.lines[i].x]), ToPhoto(shot.stars[shot.lines[i].y]));
            if (distance > best) continue;
            best = distance;
            nearest = i;
        }
        if (nearest == None) return;
        shot.lines.RemoveAt(nearest);
        SaveAndRefresh();
    }

    void Undo()
    {
        if (shot.lines.Count == 0) return;
        shot.lines.RemoveAt(shot.lines.Count - 1);
        SaveAndRefresh();
    }

    void SaveAndRefresh()
    {
        shot.Save();
        Refresh();
    }

    void Refresh()
    {
        foreach (var line in lines) Destroy(line.gameObject);
        lines.Clear();
        foreach (var line in shot.lines)
        {
            var image = NewLine();
            image.color = LinkedColor;
            Place(image, ToPhoto(shot.stars[line.x]), ToPhoto(shot.stars[line.y]));
            lines.Add(image);
        }

        var linked = shot.LinkedStars();
        for (int i = 0; i < stars.Count; i++)
            stars[i].color = linked.Contains(i) ? LinkedColor : UnlinkedColor;

        Ui.Enable(undo, shot.lines.Count > 0);
        Ui.Enable(finish, shot.IsComplete());
    }

    int StarAt(Vector2 cursor)
    {
        int nearest = None;
        float best = StarHit;
        for (int i = 0; i < shot.stars.Count; i++)
        {
            float distance = Vector2.Distance(cursor, ToPhoto(shot.stars[i]));
            if (distance > best) continue;
            best = distance;
            nearest = i;
        }
        return nearest;
    }

    Vector2 ToPhoto(Vector2 star) => star * (photo.rect.height / 2f);

    static float DistanceToLine(Vector2 point, Vector2 a, Vector2 b)
    {
        float t = Mathf.Clamp01(Vector2.Dot(point - a, b - a) / (b - a).sqrMagnitude);
        return Vector2.Distance(point, a + t * (b - a));
    }

    Image NewLine()
    {
        var image = NewImage("Line");
        image.color = PreviewColor;
        image.transform.SetAsFirstSibling(); // 별이 선 위에 보이게
        return image;
    }

    Image NewImage(string objectName)
    {
        var image = new GameObject(objectName, typeof(Image)).GetComponent<Image>();
        image.raycastTarget = false;
        image.rectTransform.SetParent(photo, false);
        return image;
    }

    static void Place(Image line, Vector2 a, Vector2 b)
    {
        line.rectTransform.anchoredPosition = (a + b) / 2f;
        line.rectTransform.sizeDelta = new Vector2(Vector2.Distance(a, b), 4f);
        line.rectTransform.localRotation = Quaternion.FromToRotation(Vector3.right, b - a);
    }
}
