using System.Linq;
using UnityEngine;
using UnityEngine.UI;

// 화면의 자리와 모양은 모두 캔버스와 프리팹에 있다. 여기에는 여러 곳에서 함께 쓰는 색과 그림 찾기만 둔다.
public static class Ui
{
    public static readonly Color Ink = new Color(0.29f, 0.18f, 0.09f);

    // 별자리 선 색. 0번은 처음부터 가진 기본 색이다
    public static readonly Color[] LineColors =
    {
        Ink, new Color(0.84f, 0.36f, 0.3f), new Color(0.18f, 0.45f, 0.74f), new Color(0.22f, 0.54f, 0.34f), new Color(0.52f, 0.3f, 0.64f), new Color(0.85f, 0.5f, 0.12f),
    };

    static AtlasKit kit;

    static AtlasKit Kit => kit != null ? kit : kit = Resources.Load<AtlasKit>("AtlasKit");

    public static Sprite Art(string name) => Kit.sprites.First(s => s.name == name);

    // 쓸 수 없는 버튼은 흐려진다
    public static void Enable(Button button, bool usable)
    {
        button.interactable = usable;
        button.GetComponent<CanvasGroup>().alpha = usable ? 1f : 0.45f;
    }
}
