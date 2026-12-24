using UnityEngine;
using UnityEngine.UI;

// 요정 목록의 한 줄. 고르면 종이가 옆으로 조금 나온다.
public class FairyRow : MonoBehaviour
{
    public Button button;
    public RectTransform body;
    public Image blot;
    public Image role;
    public Sprite[] roleIcons; // 탱커, 근접, 원거리, 회복
    public Text fairyName;
    public GradeStars grade;
    public float chosenShift = 25f;
    public Color nameColor = Color.white;
    public Color chosenNameColor = Color.white;

    public FairyData Fairy { get; private set; }

    public void Show(FairyData fairy, bool chosen)
    {
        Fairy = fairy;
        body.anchoredPosition = new Vector2(chosen ? chosenShift : 0f, 0f);
        blot.color = Skills.RoleColors[(int)fairy.role];
        role.sprite = roleIcons[(int)fairy.role];
        fairyName.text = fairy.name;
        fairyName.color = chosen ? chosenNameColor : nameColor;
        grade.Show(fairy.grade);
    }
}
