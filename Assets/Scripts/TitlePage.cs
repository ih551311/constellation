using UnityEngine;
using UnityEngine.UI;

// 제목 화면. 옵션 버튼은 22번에서 설정 화면을 만들 때 연결한다.
public class TitlePage : MenuPage
{
    public Button play;
    public Button quit;

    protected override void Connect()
    {
        play.onClick.AddListener(() => menu.Show(MainMenu.Page.Lobby));
        quit.onClick.AddListener(Quit);
    }

    public override void Refresh() { }

    static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
