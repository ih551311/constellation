using UnityEngine;
using UnityEngine.UI;

// Main 씬 캔버스에 놓인 화면 하나. 놓인 자리와 모양은 바꾸지 않고, 글자와 켜고 끄기만 바꾼다.
public abstract class MenuPage : MonoBehaviour
{
    public Button back; // 제목 화면과 로비에는 없다

    protected MainMenu menu;

    protected SaveData Data => menu.Data;

    public void Open(MainMenu owner)
    {
        menu = owner;
        Connect();
    }

    // 버튼 연결. 한 번만 불린다
    protected abstract void Connect();

    // 저장 데이터에 맞게 화면을 고친다. 무언가 바뀔 때마다 불리므로 여기서 버튼을 연결하지 않는다
    public abstract void Refresh();
}
