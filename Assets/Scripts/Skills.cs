using System.Linq;
using UnityEngine;

public enum Role { Tank, Melee, Ranged, Healer }

public class Skill
{
    public string id; // 저장 파일에 들어가므로 바꾸지 않는다. 화면에 보이는 이름은 바꿔도 된다
    public Role role;
    public string name;
    public string description;
    public int cost;   // 임시 값
    public bool ready; // 전투에서 쓸 수 있는 스킬. 나머지는 15번에서 만든다
}

// 기획서 6.3의 스킬 17종. 코스트가 적힌 8종만 효과가 있다(Unit.Skills.cs).
public static class Skills
{
    public static readonly string[] RoleNames = { "탱커", "근접", "원거리", "회복" };

    // 하늘색, 연보라, 노랑, 민트
    public static readonly Color[] RoleColors =
    {
        new Color(0.55f, 0.75f, 0.95f), new Color(0.77f, 0.67f, 0.92f), new Color(0.98f, 0.82f, 0.42f), new Color(0.56f, 0.87f, 0.74f),
    };

    public static readonly Skill[] All =
    {
        New("StarShield", Role.Tank, "별 보호막", "아군 모두가 받는 피해를 줄여요", 3),
        New("Taunt", Role.Tank, "시선 끌기", "적들이 이 요정만 노리게 해요", 2),
        New("StarWave", Role.Tank, "별 파동", "방패를 내리쳐 적을 밀쳐내요"),
        New("SturdyStar", Role.Tank, "굳센 별", "자기가 받는 피해를 크게 줄여요"),
        New("Embrace", Role.Tank, "감싸기", "가장 다친 아군 대신 맞아 줘요"),
        New("Whirl", Role.Melee, "회전 베기", "한 바퀴 돌며 주변의 적을 베어요", 3),
        New("Flurry", Role.Melee, "연속 베기", "잠시 동안 아주 빠르게 베어요", 3),
        New("MeteorShower", Role.Ranged, "유성우", "넓은 곳에 별똥별을 떨어뜨려요", 5),
        New("StarStrike", Role.Ranged, "별빛 일격", "적 하나를 아주 세게 맞혀요", 4),
        New("PiercingLight", Role.Ranged, "꿰뚫는 별빛", "한 줄로 선 적을 모두 꿰뚫어요"),
        New("RapidStars", Role.Ranged, "별빛 연사", "화살을 빠르게 여러 발 쏴요"),
        New("StarMark", Role.Ranged, "별 표식", "표식을 남겨 더 아프게 맞게 해요"),
        New("BurstingStar", Role.Ranged, "터지는 별", "맞은 적 둘레까지 터져요"),
        New("StardustHeal", Role.Healer, "별가루 치유", "아군 모두의 체력을 채워요", 4),
        New("TwinkleCheer", Role.Healer, "반짝 응원", "아군 모두의 공격력을 올려요", 3),
        New("DazzlingLight", Role.Healer, "눈부신 빛", "적들을 잠시 멈추게 해요"),
        New("StarWind", Role.Healer, "별바람", "아군 모두가 더 빨리 공격해요"),
    };

    // 역할마다 몸 모델이 생기기 전까지 몸 색으로 구분한다
    public static void PaintBody(Component body, Color color)
    {
        var paint = new MaterialPropertyBlock();
        paint.SetColor("_BaseColor", color);
        body.GetComponentInChildren<MeshRenderer>().SetPropertyBlock(paint);
    }

    public static Skill Find(string id) => All.First(s => s.id == id);

    static Skill New(string id, Role role, string name, string description, int cost = 0) =>
        new Skill { id = id, role = role, name = name, description = description, cost = cost, ready = cost > 0 };
}
