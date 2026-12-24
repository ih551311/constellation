using UnityEngine;
using UnityEngine.UI;

// 별자리 선 색 하나. 아직 사지 않았으면 값이 보인다.
public class LineColorDot : MonoBehaviour
{
    public Button button;
    public Image paint;
    public GameObject ring;
    public GameObject priceTag;
    public Text price;

    public void Show(int color, bool owned, bool chosen, bool affordable)
    {
        paint.color = Ui.LineColors[color];
        ring.SetActive(chosen);
        priceTag.SetActive(!owned);
        price.text = Economy.LineColorGems.ToString();
        Ui.Enable(button, owned || affordable);
    }
}
