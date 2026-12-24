using System.Collections;
using UnityEngine;

// 바닥에 잉크로 그린 원. 스킬의 범위나 걸린 효과를 보여준다.
public class InkMark : MonoBehaviour
{
    [SerializeField] SpriteRenderer drawing;

    // follow가 있으면 따라다니고, 그 유닛이 쓰러지면 사라진다
    public void Show(Vector3 place, float radius, Color color, float seconds, Unit follow = null) =>
        StartCoroutine(Draw(place, radius, color, seconds, follow));

    IEnumerator Draw(Vector3 place, float radius, Color color, float seconds, Unit follow)
    {
        float full = radius * 2f / drawing.sprite.bounds.size.x;
        float spin = Random.Range(0f, 360f);
        for (float t = 0f; t < seconds && (follow == null || follow.enabled); t += Time.deltaTime)
        {
            float drawn = 1f - Mathf.Pow(1f - Mathf.Clamp01(t / 0.18f), 2f);
            color.a = Mathf.Min(drawn, (seconds - t) / 0.3f);
            drawing.color = color;
            transform.localScale = Vector3.one * (full * Mathf.Lerp(0.6f, 1f, drawn));
            transform.SetPositionAndRotation((follow != null ? follow.transform.position : place) + Vector3.up * 0.03f, Quaternion.Euler(90f, spin, 0f));
            yield return null;
        }
        Destroy(gameObject);
    }
}
