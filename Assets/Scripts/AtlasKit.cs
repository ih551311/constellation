using UnityEngine;

// 도감 화면에 쓰는 글씨체와 그림 모음. 메뉴 "별자리 > 그림 모음 갱신"이 Assets/Art/Atlas의 그림을 모두 담는다.
public class AtlasKit : ScriptableObject
{
    public Font font;
    public Sprite[] sprites;
}
