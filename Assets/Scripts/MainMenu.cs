using UnityEngine;
using UnityEngine.SceneManagement;
using static Ui;

// 제목 화면과 로비, 로비에서 여는 화면들. 무언가 바뀔 때마다 지금 화면을 처음부터 다시 그린다.
public partial class MainMenu : MonoBehaviour
{
    public enum Page { Title, Lobby, Squad, Fairies, Shop, Achievements }

    static Page current = Page.Title;

    SaveData save;
    Transform canvas;
    Transform screen;
    bool freeFilm; // 방금 무료 필름을 받았는지

    // 다른 씬에서 원하는 화면으로 돌아온다
    public static void Open(Page page)
    {
        Time.timeScale = 1f;
        current = page;
        SceneManager.LoadScene("Main");
    }

    void Start()
    {
        save = SaveData.Load();
        Achievements.Check(save);
        canvas = NewCanvas("Menu").transform;
        Show(current);
    }

    void Show(Page page)
    {
        current = page;
        Redraw();
    }

    void Redraw()
    {
        if (screen != null) Destroy(screen.gameObject);
        screen = new GameObject(current.ToString(), typeof(RectTransform)).transform;
        screen.SetParent(canvas, false);
        switch (current)
        {
            case Page.Title: DrawTitle(); break;
            case Page.Lobby: DrawLobby(); break;
            case Page.Squad: DrawSquad(); break;
            case Page.Fairies: DrawFairies(); break;
            case Page.Shop: DrawShop(); break;
            case Page.Achievements: DrawAchievements(); break;
        }
        if (current != Page.Title && current != Page.Squad) DrawCurrencies();
    }

    void DrawTitle()
    {
        // 제목 뒤를 지나가는 별자리
        var stars = new[]
        {
            new Vector2(-640f, 180f), new Vector2(-470f, 330f), new Vector2(-250f, 420f), new Vector2(20f, 380f),
            new Vector2(300f, 440f), new Vector2(520f, 300f), new Vector2(660f, 130f),
        };
        for (int i = 1; i < stars.Length; i++) Line(screen, stars[i - 1], stars[i], 4f, StarGold);
        for (int i = 0; i < stars.Length; i++) Drawing("Star", screen, "SkyStar", stars[i], Vector2.one * (i % 2 == 0 ? 58f : 42f), StarGold);

        Write(screen, "별자리 몬스터", new Vector2(0f, 190f), new Vector2(1400f, 240f), 180, Cream);
        Tag(screen, new Vector2(0f, -120f), "게임 시작", () => Show(Page.Lobby), true, 460f, 110f, 46);
        Tag(screen, new Vector2(0f, -250f), "옵션", () => { }, false); // 설정 화면은 22번에서 만든다
        Tag(screen, new Vector2(0f, -355f), "나가기", Quit);
    }

    static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void DrawLobby()
    {
        if (Economy.GiveFreeFilm(save)) freeFilm = true;
        if (freeFilm) Write(screen, "별똥별이 필름 한 통을 두고 갔어요", new Vector2(0f, -455f), new Vector2(1000f, 60f), 34, Cream);

        Vector2 photo = new Vector2(-640f, 20f), list = new Vector2(-330f, 235f), shop = new Vector2(-330f, -245f);
        Vector2 deploy = new Vector2(120f, 0f), trophy = new Vector2(610f, 215f), gear = new Vector2(560f, -250f);
        foreach (var (a, b) in new[] { (photo, list), (photo, shop), (list, deploy), (shop, deploy), (deploy, trophy), (deploy, gear), (trophy, gear) })
            Line(screen, a, b, 3f, new Color(StarGold.r, StarGold.g, StarGold.b, 0.6f));

        Medal(deploy, 460f, "Deploy", "출전", () => Show(Page.Squad), true);
        Medal(photo, 300f, "Camera", "별 찍기", TakePhoto, true);
        Medal(list, 300f, "Book", "요정 목록", () => Show(Page.Fairies), true);
        Medal(shop, 300f, "Shop", "상점", () => Show(Page.Shop), true);
        Medal(trophy, 260f, "Trophy", "업적", () => Show(Page.Achievements), true);
        if (Achievements.AnyToClaim(save)) Drawing("New", screen, "Stamp", trophy + new Vector2(88f, 92f), new Vector2(60f, 60f), StampRed); // 받을 보상이 있다
        Medal(gear, 260f, "Gear", "설정", () => { }, false);
        Tag(screen, new Vector2(-805f, 470f), "제목으로", () => Show(Page.Title), true, 230f, 72f, 28);
    }

    // 찍어 둔 사진이 있으면 이어서 하고, 필름이 없으면 사러 간다
    void TakePhoto()
    {
        if (save.films > 0 || StarPhoto.Load() != null) SceneManager.LoadScene("Space");
        else Show(Page.Shop);
    }

    void Medal(Vector2 place, float size, string icon, string text, System.Action onClick, bool usable)
    {
        var medal = Drawing(text, screen, "Medal", place, Vector2.one * size, Color.white);
        medal.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
        var button = medal.gameObject.AddComponent<UnityEngine.UI.Button>();
        button.onClick.AddListener(() => onClick());
        button.transition = UnityEngine.UI.Selectable.Transition.None;
        button.interactable = usable;
        if (!usable) medal.GetComponent<UnityEngine.UI.Image>().color = new Color(0.55f, 0.56f, 0.66f); // 흐리게 하면 뒤의 선이 비친다
        var ink = usable ? Ink : FadedInk;
        Drawing("Icon", medal, icon, new Vector2(0f, size * 0.09f), Vector2.one * (size * 0.4f), ink);
        Write(medal, text, new Vector2(0f, -size * 0.17f), new Vector2(size * 0.7f, size * 0.2f), Mathf.RoundToInt(size * 0.105f), ink);
    }
}
