using UnityEngine;
using UnityEngine.UI;

// 요정 한 명을 보여주는 종이 카드.
public class FairyCard : MonoBehaviour
{
    public Button button;
    public Image blot;
    public ConstellationArea constellation;
    public GradeStars grade;
    public Text fairyName;
    public Text role;
    public Text stats;
    public GameObject ring; // 골랐을 때

    [Header("지키기 (출전 편성에서만 보인다)")]
    public Button guard;
    public GameObject guardOn;
    public GameObject guardOff;
    public Text guardPrice;

    public FairyData Fairy { get; private set; }

    public void Show(FairyData fairy, bool marked)
    {
        Fairy = fairy;
        blot.color = Skills.RoleColors[(int)fairy.role];
        constellation.Draw(fairy.constellation, Ui.LineColors[fairy.lineColor]);
        grade.Show(fairy.grade);
        fairyName.text = fairy.name;
        role.text = $"{Skills.RoleNames[(int)fairy.role]}, {Skills.Find(fairy.skill).name}";
        stats.text = $"체력 {fairy.Health}   공격력 {fairy.Attack}";
        ring.SetActive(marked);
        guard.gameObject.SetActive(false);
    }

    public void ShowGuard(bool visible, bool on, bool usable)
    {
        guard.gameObject.SetActive(visible);
        guardOn.SetActive(on);
        guardOff.SetActive(!on);
        guardPrice.text = Economy.GuardGems.ToString();
        Ui.Enable(guard, usable);
    }
}
