using UnityEngine;
using UnityEngine.UI;

// 화면 위쪽의 보스 체력 막대. 보스가 쓰러지면 끝까지 줄어든 뒤 사라진다.
public class BossBar : MonoBehaviour
{
    const float DropPerSecond = 1.2f;

    public Slider bar;
    public Text label;

    Unit boss;

    public void Show(Unit unit, string title)
    {
        boss = unit;
        label.text = title;
        bar.value = 1f;
        gameObject.SetActive(true);
    }

    void Update()
    {
        float left = boss != null && boss.enabled ? boss.HealthRatio : 0f;
        bar.value = Mathf.MoveTowards(bar.value, left, DropPerSecond * Time.deltaTime);
        if (bar.value <= 0f) gameObject.SetActive(false);
    }
}
