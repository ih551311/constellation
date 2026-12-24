using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 별자리가 들어갈 자리. 별자리는 요정마다 달라서, 놓인 네모 안에 플레이 중에 그린다.
public class ConstellationArea : MonoBehaviour
{
    public Sprite star;
    public float starSize = 28f;
    public Color starColor = Color.white;

    readonly List<GameObject> drawn = new List<GameObject>();

    public void Draw(StarPhoto photo, Color line) => Draw(photo, line, starColor);

    public void Draw(StarPhoto photo, Color line, Color stars)
    {
        foreach (var old in drawn) Destroy(old);
        drawn.Clear();

        var points = photo.Fit(((RectTransform)transform).rect.size - Vector2.one * starSize);
        float width = Mathf.Max(2.5f, starSize * 0.12f);
        foreach (var link in photo.lines)
        {
            Vector2 a = points[link.x], b = points[link.y];
            var image = Add("Line", (a + b) / 2f, new Vector2(Vector2.Distance(a, b), width), line);
            image.rectTransform.localRotation = Quaternion.FromToRotation(Vector3.right, b - a);
        }
        foreach (var point in points.Values) Add("Star", point, Vector2.one * starSize, stars).sprite = star;
    }

    Image Add(string part, Vector2 place, Vector2 size, Color color)
    {
        var image = new GameObject(part, typeof(Image)).GetComponent<Image>();
        image.rectTransform.SetParent(transform, false);
        image.rectTransform.anchoredPosition = place;
        image.rectTransform.sizeDelta = size;
        image.color = color;
        image.raycastTarget = false;
        drawn.Add(image.gameObject);
        return image;
    }
}
