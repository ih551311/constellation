using UnityEngine;
using UnityEngine.UI;

// 로비. 내 요정들이 사는 밤하늘과 메달 버튼. 설정 메달은 22번에서 연결한다.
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
    public GameObject noFairies;
    public LobbyFairies sky;

    bool freeFilm; // 방금 무료 필름을 받았는지

    protected override void Connect()
    {
        sky.gameObject.SetActive(false); // 에디터에서 켜 둔 채 저장했어도 로비에서만 보인다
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
        noFairies.SetActive(Data.fairies.Count == 0);
        sky.gameObject.SetActive(true);
        sky.Show(Data.fairies);
        rewardMark.SetActive(Achievements.AnyToClaim(Data));
    }

    void OnDisable()
    {
        if (sky != null) sky.gameObject.SetActive(false); // 씬이 닫힐 때는 먼저 사라졌을 수 있다
    }
}
