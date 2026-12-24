using UnityEngine.UI;

// 옵션 화면. 바꾸는 줄들은 OptionsRows에 있다.
public class OptionsPage : MenuPage
{
    public Button back;
    public Button toTitle;

    protected override void Connect()
    {
        back.onClick.AddListener(() => menu.Show(menu.Previous));
        toTitle.onClick.AddListener(() => menu.Show(MainMenu.Page.Title));
    }

    public override void Refresh() => toTitle.gameObject.SetActive(menu.Previous != MainMenu.Page.Title);
}
