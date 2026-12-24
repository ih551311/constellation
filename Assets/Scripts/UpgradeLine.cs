using UnityEngine;
using UnityEngine.UI;

// 요정 목록의 강화 한 줄.
public class UpgradeLine : MonoBehaviour
{
    public Text value;
    public string valueFormat = "체력 {0}";
    public Text level;
    public PriceButton buy;
    public GameObject full; // 끝까지 키웠을 때

    public void Show(int amount, int now, int coins)
    {
        value.text = string.Format(valueFormat, amount);
        level.text = $"{now} / {Economy.MaxLevel}";
        bool more = now < Economy.MaxLevel;
        buy.gameObject.SetActive(more);
        full.SetActive(!more);
        int price = Economy.UpgradePrice(now);
        buy.Show(price, coins >= price);
    }
}
