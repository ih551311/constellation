using System;
using System.Linq;

// 요정 한 명. 저장 파일에 그대로 들어간다.
[Serializable]
public class FairyData
{
    public string name;
    public string constellationName;
    public Role role;
    public int grade; // 1~5
    public int health;
    public int attack;
    public string skill;
    public StarPhoto constellation;
    public int healthLevel; // 강화 단계
    public int attackLevel;
    public int lineColor; // Ui.LineColors의 번호

    // 강화까지 더한 수치. health와 attack은 태어날 때의 수치 그대로 둔다
    public int Health => Grown(health, healthLevel);
    public int Attack => Grown(attack, attackLevel);
    public int HealthGain => Grown(health, healthLevel + 1) - Health; // 한 번 더 강화하면 늘어나는 양
    public int AttackGain => Grown(attack, attackLevel + 1) - Attack;

    static int Grown(int born, int level) => UnityEngine.Mathf.RoundToInt(born * (1f + Economy.LevelBonus * level));

    // 임시 값: 등급 확률과 배수. 확률은 사용자와 정했고 숫자 맞추기는 21번에서 한다
    static readonly int[] GradePercent = { 40, 30, 18, 9, 3 };
    static readonly double[] GradePower = { 1, 1.3, 1.7, 2.3, 3.2 };

    // 임시 값: 역할별 기본 체력과 공격력 (탱커, 근접, 원거리, 회복)
    static readonly int[] BaseHealth = { 200, 140, 100, 120 };
    static readonly int[] BaseAttack = { 15, 30, 35, 12 };

    // 사진마다 정해진 씨앗으로 뽑아서, 나갔다 들어와도 능력이 바뀌지 않는다
    public static FairyData Roll(StarPhoto photo, Role role)
    {
        var random = new Random(photo.seed);
        int grade = PickGrade(random.Next(100));
        double Spread() => GradePower[grade - 1] * (0.9 + 0.2 * random.NextDouble()); // 같은 등급끼리도 10%까지 차이

        int health = (int)Math.Round(BaseHealth[(int)role] * Spread());
        int attack = (int)Math.Round(BaseAttack[(int)role] * Spread());
        var skills = Skills.All.Where(s => s.role == role).ToArray();

        return new FairyData
        {
            role = role,
            grade = grade,
            health = health,
            attack = attack,
            skill = skills[random.Next(skills.Length)].id,
            constellation = photo,
        };
    }

    // 등급은 그대로 두고 수치와 스킬만 다시 뽑는다. 강화한 단계도 남는다
    public void Reroll()
    {
        FairyData other;
        do other = Roll(new StarPhoto { seed = UnityEngine.Random.Range(int.MinValue, int.MaxValue) }, role);
        while (other.grade != grade);
        health = other.health;
        attack = other.attack;
        skill = other.skill;
    }

    static int PickGrade(int percent)
    {
        int grade = 1;
        foreach (int chance in GradePercent)
        {
            if (percent < chance) return grade;
            percent -= chance;
            grade++;
        }
        return GradePercent.Length;
    }
}
