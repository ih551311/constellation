using UnityEngine;
using UnityEngine.UI;

// 로비. 설정 메달은 22번에서 연결한다.
public class LobbyPage : MenuPage
{
    public Button deploy;
    public Button photo;
    public Button fairies;
    public Button shop;
    public Button achievements;
    public Button title;
    public GameObject rewardMark;  // 받을 보상이 있을 때
    public GameObject freeFilmNote;

    bool freeFilm; // 방금 무료 필름을 받았는지

    protected override void Connect()
    {
        deploy.onClick.AddListener(() => menu.Show(MainMenu.Page.Squad));
        photo.onClick.AddListener(menu.TakePhoto);
        fairies.onClick.AddListener(() => menu.Show(MainMenu.Page.Fairies));
        shop.onClick.AddListener(() => menu.Show(MainMenu.Page.Shop));
        achievements.onClick.AddListener(() => menu.Show(MainMenu.Page.Achievements));
        title.onClick.AddListener(() => menu.Show(MainMenu.Page.Title));
    }

    public override void Refresh()
    {
        if (Economy.GiveFreeFilm(Data)) freeFilm = true;
        freeFilmNote.SetActive(freeFilm);
        rewardMark.SetActive(Achievements.AnyToClaim(Data));
    }
}
