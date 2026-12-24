using System.Linq;
using UnityEngine;
using UnityEngine.UI;

// 제목 화면.
public class TitlePage : MenuPage
{
    public Button play;
    public Button options;
    public Button quit;

    protected override void Connect()
    {
        play.onClick.AddListener(Play);
        options.onClick.AddListener(() => menu.Show(MainMenu.Page.Options));
        quit.onClick.AddListener(Quit);
    }

    public override void Refresh() { }

    // 처음 하는 사람은 로비보다 별 찍기를 먼저 만난다
    void Play()
    {
        if (Data.madeByRole.Sum() == 0 && Data.fairies.Count == 0) menu.TakePhoto();
        else menu.Show(MainMenu.Page.Lobby);
    }

    static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
