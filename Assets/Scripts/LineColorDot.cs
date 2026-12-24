using UnityEngine;
using UnityEngine.UI;

// 별자리 선 색 하나. 아직 사지 않았으면 값이 보인다.
public class LineColorDot : MonoBehaviour
{
    public Button button;
    public CanvasGroup look;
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
        button.interactable = owned || affordable;
        look.alpha = button.interactable ? 1f : 0.45f; // 종이로 된 버튼이 아니라 물감이라 옅어지기만 한다
    }
}
