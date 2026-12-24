using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 이은 별자리를 요정 위에 그린 모양 그대로 띄우고, 항상 카메라를 향하게 한다.
public class ConstellationView : MonoBehaviour
{
    // 임시 값: 별자리의 긴 쪽 길이, 선 굵기
    [SerializeField] float size = 1.6f;
    [SerializeField] float lineWidth = 0.03f;

    public GameObject starPrefab;
    public Material lineMaterial;

    public void Draw(StarPhoto photo)
    {
        IEnumerable<int> shown = photo.LinkedStars();
        if (!shown.Any()) shown = Enumerable.Range(0, photo.stars.Count); // 별이 하나뿐인 사진
        if (!shown.Any()) return;

        var points = shown.Select(i => photo.stars[i]).ToList();
        var min = new Vector2(points.Min(p => p.x), points.Min(p => p.y));
        var max = new Vector2(points.Max(p => p.x), points.Max(p => p.y));
        float longSide = Mathf.Max(max.x - min.x, max.y - min.y);
        float scale = longSide > 0f ? size / longSide : 1f;
        Vector3 Place(int star) => (photo.stars[star] - (min + max) / 2f) * scale;

        foreach (int star in shown)
            Instantiate(starPrefab, transform).transform.localPosition = Place(star);

        foreach (var link in photo.lines)
        {
            var line = new GameObject("Line", typeof(LineRenderer)).GetComponent<LineRenderer>();
            line.transform.SetParent(transform, false);
            line.useWorldSpace = false;
            line.sharedMaterial = lineMaterial;
            line.widthMultiplier = lineWidth;
            line.SetPositions(new[] { Place(link.x), Place(link.y) });
        }
    }

    void LateUpdate() => transform.rotation = Camera.main.transform.rotation;
}
