using UnityEngine;
using UnityEngine.UI;

// 상점의 물건 한 칸.
public class Goods : MonoBehaviour
{
    public Text now;
    public string nowFormat = "지금 {0}개";
    public PriceButton buy;
    public GameObject soldOut; // 더 늘릴 수 없을 때

    public void Show(int have, int price, int coins, bool more)
    {
        now.text = string.Format(nowFormat, have);
        buy.gameObject.SetActive(more);
        soldOut.SetActive(!more);
        buy.Show(price, coins >= price);
    }
}
