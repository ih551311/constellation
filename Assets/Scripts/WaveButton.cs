using UnityEngine;
using UnityEngine.UI;

// 웨이브 고르기의 칸 하나.
public class WaveButton : MonoBehaviour
{
    public Button button;
    public Text number;
    public Text title;
    public GameObject done; // 깬 웨이브
    public GameObject next; // 이번에 도전할 웨이브

    public void Show(int wave, int cleared)
    {
        number.text = wave.ToString();
        title.text = Stages.WaveNames[wave - 1];
        done.SetActive(wave <= cleared);
        next.SetActive(wave == cleared + 1);
        Ui.Enable(button, wave <= cleared + 1);
    }
}
