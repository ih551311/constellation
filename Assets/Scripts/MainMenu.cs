using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 제목 화면과 로비, 로비에서 여는 화면들 중 하나를 켜서 보여준다.
public class MainMenu : MonoBehaviour
{
    public enum Page { Title, Lobby, Squad, Fairies, Shop, Achievements, Options, Waves }

    static Page current = Page.Title;

    public MenuPage[] pages; // Page와 같은 순서
    public GameObject currencies;
    public Text coins;
    public Text gems;
    public Text films;

    public SaveData Data { get; private set; }
    public Page Previous { get; private set; } // 옵션에서 돌아갈 화면

    // 다른 씬에서 원하는 화면으로 돌아온다
    public static void Open(Page page)
    {
        Time.timeScale = 1f;
        current = page;
        SceneManager.LoadScene("Main");
    }

    void Start()
    {
        Data = SaveData.Load();
        Achievements.Check(Data);
        foreach (var page in pages) page.Open(this);
        Show(current);
    }

    void Update()
    {
        var back = pages[(int)current].back;
        if (back != null && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) back.onClick.Invoke();
    }

    public void Show(Page page)
    {
        if (page != current) Previous = current;
        current = page;
        Refresh();
    }

    public void Refresh()
    {
        for (int i = 0; i < pages.Length; i++) pages[i].gameObject.SetActive(i == (int)current);
        pages[(int)current].Refresh();
        currencies.SetActive(current != Page.Title && current != Page.Squad && current != Page.Options && current != Page.Waves);
        coins.text = Data.coins.ToString("N0");
        gems.text = Data.gems.ToString("N0");
        films.text = Data.films.ToString("N0");
    }

    public void SaveAndRefresh()
    {
        Data.Save();
        Refresh();
    }

    // 찍어 둔 사진이 있으면 이어서 하고, 필름이 없으면 사러 간다
    public void TakePhoto()
    {
        if (Data.films > 0 || StarPhoto.Load() != null) SceneManager.LoadScene("Space");
        else Show(Page.Shop);
    }
}
