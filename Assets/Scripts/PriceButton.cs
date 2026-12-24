using UnityEngine;
using UnityEngine.UI;

// 값이 적힌 버튼. 모자라면 흐려진다.
public class PriceButton : MonoBehaviour
{
    public Button button;
    public Text price;

    public void Show(int cost, bool usable)
    {
        price.text = cost.ToString("N0");
        Ui.Enable(button, usable);
    }
}
