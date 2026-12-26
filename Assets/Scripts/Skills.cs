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
}

// 기획서 6.3의 스킬 17종. 효과는 Unit.Skills.cs에 있다.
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
        New("StarWave", Role.Tank, "별 파동", "물결을 세 번 일으켜 적을 밀쳐내요", 3),
        New("SturdyStar", Role.Tank, "굳센 별", "자기가 받는 피해를 크게 줄여요", 2),
        New("Embrace", Role.Tank, "감싸기", "가장 다친 아군 대신 맞아 줘요", 2),
        New("Whirl", Role.Melee, "회전 베기", "한 바퀴 베고, 별이 둘레를 돌며 때려요", 3),
        New("Flurry", Role.Melee, "연속 베기", "잠시 동안 앞의 적들을 빠르게 휩쓸어요", 3),
        New("MeteorShower", Role.Ranged, "유성우", "넓은 곳에 별똥별을 떨어뜨려요", 5),
        New("StarStrike", Role.Ranged, "별빛 일격", "별을 크게 키워 적 하나를 세게 맞혀요", 4),
        New("PiercingLight", Role.Ranged, "꿰뚫는 별빛", "한 줄로 선 적을 모두 꿰뚫어요", 4),
        New("RapidStars", Role.Ranged, "별빛 연사", "화살 세 발씩 부채꼴로 세 번 쏴요", 3),
        New("StarMark", Role.Ranged, "별 표식", "더 아프게 맞는 표식이 옆 적에게 옮아가요", 2),
        New("BurstingStar", Role.Ranged, "터지는 별", "적에게 닿으면 별 조각이 사방으로 튀어요", 4),
        New("StardustHeal", Role.Healer, "별가루 치유", "아군 모두의 체력을 채워요", 4),
        New("TwinkleCheer", Role.Healer, "반짝 응원", "아군 모두의 공격력을 올려요", 3),
        New("DazzlingLight", Role.Healer, "눈부신 빛", "적들을 잠시 멈추게 해요", 4),
        New("StarWind", Role.Healer, "별바람", "아군 모두가 더 빨리 공격해요", 3),
    };

    // 역할마다 몸 모델이 생기기 전까지 몸 색으로 구분한다
    public static void PaintBody(Component body, Color color)
    {
        var paint = new MaterialPropertyBlock();
        paint.SetColor("_BaseColor", color);
        body.GetComponentInChildren<MeshRenderer>().SetPropertyBlock(paint);
    }

    public static Skill Find(string id) => All.First(s => s.id == id);

    static Skill New(string id, Role role, string name, string description, int cost) =>
        new Skill { id = id, role = role, name = name, description = description, cost = cost };
}
