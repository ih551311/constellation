using System;
using System.Collections;
using UnityEngine;

// 유닛 곁에 잠시 떠 있는 별들. 별자리처럼 선으로 이을 수도 있다.
public class StarFigure : MonoBehaviour
{
    public enum Line { None, Open, Closed }

    [SerializeField] SpriteRenderer star;
    [SerializeField] LineRenderer line;

    // place는 몇 번째 별이 몇 초 뒤에 있을 자리. stays가 거짓이 되면 바로 사라진다
    public void Show(int count, float size, Line link, float seconds, Func<int, float, Vector3> place, Func<bool> stays) =>
        StartCoroutine(Draw(count, size, link, seconds, place, stays));

    IEnumerator Draw(int count, float size, Line link, float seconds, Func<int, float, Vector3> place, Func<bool> stays)
    {
        var stars = new Transform[count];
        for (int i = 0; i < count; i++) stars[i] = i == 0 ? star.transform : Instantiate(star, transform).transform;
        line.loop = link == Line.Closed;
        line.positionCount = link == Line.None ? 0 : count;
        float width = line.widthMultiplier;

        for (float t = 0f; t < seconds && stays(); t += Time.deltaTime)
        {
            float leave = Mathf.Clamp01((seconds - t) / 0.2f);
            for (int i = 0; i < count; i++)
            {
                var at = place(i, t);
                stars[i].SetPositionAndRotation(at, Camera.main.transform.rotation);
                stars[i].localScale = Vector3.one * (size * leave * Mathf.SmoothStep(0f, 1f, (t - 0.04f * i) / 0.15f)); // 하나씩 켜진다
                if (link != Line.None) line.SetPosition(i, at);
            }
            line.widthMultiplier = width * leave * Mathf.Clamp01((t - 0.04f * count) / 0.15f); // 별이 다 켜지면 잇는다
            yield return null;
        }
        Destroy(gameObject);
    }
}
