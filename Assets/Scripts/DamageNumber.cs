using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// 맞은 적 위로 잠깐 떠오르는 피해 숫자.
public class DamageNumber : MonoBehaviour
{
    [SerializeField] Text number;
    [SerializeField] Color normal = Color.white;
    [SerializeField] Color heavyHit = Color.white;
    [SerializeField] float seconds = 0.6f;
    [SerializeField] float rise = 0.7f;
    [SerializeField] float heavySize = 1.5f;

    public void Show(Vector3 place, int damage, bool heavy)
    {
        number.text = damage.ToString();
        number.color = heavy ? heavyHit : normal;
        StartCoroutine(Float(place + Camera.main.transform.right * Random.Range(-0.35f, 0.35f), heavy ? heavySize : 1f)); // 겹쳐서 못 읽지 않게 흩는다
    }

    IEnumerator Float(Vector3 place, float size)
    {
        Vector3 full = transform.localScale * size;
        transform.rotation = Camera.main.transform.rotation;
        for (float t = 0f; t < 1f; t += Time.deltaTime / seconds)
        {
            float up = 1f - (1f - t) * (1f - t);
            transform.position = place + transform.up * (rise * up);
            transform.localScale = full * Mathf.Lerp(1.4f, 1f, t * 6f);
            number.canvasRenderer.SetAlpha(Mathf.Min(1f, (1f - t) * 3f));
            yield return null;
        }
        Destroy(gameObject);
    }
}
