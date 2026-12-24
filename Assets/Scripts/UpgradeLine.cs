using UnityEngine;
using UnityEngine.UI;

// 요정 목록의 강화 한 줄.
public class UpgradeLine : MonoBehaviour
{
    public Text value;
    public string valueFormat = "체력 {0}";
    public Text gain; // 한 번 더 강화하면 늘어나는 양
    public Text level;
    public PriceButton buy;
    public GameObject full; // 끝까지 키웠을 때

    public void Show(int amount, int more, int now, int coins)
    {
        value.text = string.Format(valueFormat, amount);
        level.text = $"{now} / {Economy.MaxLevel}";
        bool open = now < Economy.MaxLevel;
        gain.text = open ? $"+{more}" : "";
        buy.gameObject.SetActive(open);
        full.SetActive(!open);
        int price = Economy.UpgradePrice(now);
        buy.Show(price, coins >= price);
    }
}
