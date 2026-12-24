using System.Collections;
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

    readonly Dictionary<int, Transform> stars = new Dictionary<int, Transform>();
    readonly List<LineRenderer> lines = new List<LineRenderer>();
    StarPhoto photo;

    public IEnumerable<Vector3> StarPositions => stars.Values.Select(s => s.position);

    public void Draw(StarPhoto source, int color = 0)
    {
        // 다시 그릴 때는 전에 그린 것을 치운다
        foreach (var star in stars.Values) Destroy(star.gameObject);
        foreach (var line in lines) Destroy(line.gameObject);
        stars.Clear();
        lines.Clear();

        photo = source;
        var paint = new MaterialPropertyBlock();
        paint.SetColor("_BaseColor", Ui.LineColors[color]);
        foreach (var place in photo.Fit(Vector2.one * size))
        {
            stars[place.Key] = Instantiate(starPrefab, transform).transform;
            stars[place.Key].localPosition = place.Value;
        }

        foreach (var link in photo.lines)
        {
            var line = new GameObject("Line", typeof(LineRenderer)).GetComponent<LineRenderer>();
            line.transform.SetParent(transform, false);
            line.transform.localPosition = Vector3.forward * 0.02f; // 별이 선보다 앞에 보이게
            line.useWorldSpace = false;
            line.sharedMaterial = lineMaterial;
            line.widthMultiplier = lineWidth;
            line.SetPositions(new[] { stars[link.x].localPosition, stars[link.y].localPosition });
            if (color > 0) line.SetPropertyBlock(paint); // 기본 색은 재질의 색을 그대로 쓴다
            lines.Add(line);
        }
    }

    // 플레이어가 그은 순서대로 다시 그린다
    public IEnumerator Trace()
    {
        Vector3 full = starPrefab.transform.localScale;
        var lit = new HashSet<int>();
        foreach (var star in stars.Values) star.localScale = Vector3.zero;
        foreach (var line in lines) line.enabled = false;

        if (lines.Count == 0)
            foreach (int star in stars.Keys) yield return Pop(star, full);

        // 손으로 긋듯, 긴 선은 오래 걸리고 짧은 선은 금방 긋는다
        float total = photo.lines.Sum(l => Vector3.Distance(stars[l.x].localPosition, stars[l.y].localPosition));
        float pace = Mathf.Min(0.32f * lines.Count, 2.8f) / Mathf.Max(0.01f, total);
        for (int i = 0; i < lines.Count; i++)
        {
            int from = photo.lines[i].x, to = photo.lines[i].y;
            if (!lit.Contains(from) && lit.Contains(to)) (from, to) = (to, from); // 이미 켜진 별에서 뻗어 나간다
            if (lit.Add(from)) yield return Pop(from, full);

            Vector3 a = stars[from].localPosition, b = stars[to].localPosition;
            float seconds = Mathf.Max(0.05f, pace * Vector3.Distance(a, b));
            lines[i].enabled = true;
            for (float t = 0f; t < 1f; t += Time.deltaTime / seconds)
            {
                lines[i].SetPositions(new[] { a, Vector3.Lerp(a, b, 1f - (1f - t) * (1f - t)) });
                yield return null;
            }
            lines[i].SetPositions(new[] { a, b });
            if (lit.Add(to)) StartCoroutine(Pop(to, full));
        }
    }

    IEnumerator Pop(int star, Vector3 full)
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.16f)
        {
            stars[star].localScale = full * (1f - (1f - t) * (1f - t));
            yield return null;
        }
        stars[star].localScale = full;
    }

    void LateUpdate() => transform.rotation = Camera.main.transform.rotation;
}
