using System;
using System.Linq;

// 업적 목록과 보상. 보상의 양은 모두 임시 값이다.
public class Achievement
{
    public string id; // 저장 파일에 들어가므로 바꾸지 않는다
    public string title;
    public int coins;
    public int gems;
    public int goal;
    public Func<SaveData, int> count;
}

public static class Achievements
{
    public static readonly Achievement[] Signs = Zodiac.All
        .Select((sign, i) => New("Sign" + i, sign.name, 100, 5, 1, s => s.foundSigns.Contains(i) ? 1 : 0)).ToArray();

    public static readonly Achievement[] Others =
    {
        New("Boss", "보스 물리치기", 150, 5, 1, s => s.bossKills),
        New("Bundle1", "1-10 깨기", 300, 10, 1, s => s.clearedBundles),
        New("CleanClear", "아무도 쓰러지지 않고 보스까지 깨기", 500, 20, 1, s => s.cleanClears),
        New("TenFairies", "요정 10명 만들기", 200, 10, 10, s => s.madeByRole.Sum()),
        New("AllRoles", "네 역할 모두 만들기", 200, 5, 4, s => s.madeByRole.Count(n => n > 0)),
        New("AllSkills", "스킬 17종 모두 만나기", 1000, 30, Skills.All.Length, s => s.metSkills.Count),
        New("FullUpgrade", "요정을 끝까지 강화하기", 500, 15, 2 * Economy.MaxLevel, s => s.fairies.Select(f => f.healthLevel + f.attackLevel).DefaultIfEmpty().Max()),
        New("FullSquad", "함께 출전하기 8명", 1000, 30, Economy.MaxSquad, s => s.squadSize),
    };

    // 요정이 사라지면 되돌아가는 조건도 있어서, 한 번 이룬 것은 적어 둔다
    public static void Check(SaveData save)
    {
        foreach (var fairy in save.fairies)
            if (!save.metSkills.Contains(fairy.skill)) save.metSkills.Add(fairy.skill);
        foreach (var one in Signs.Concat(Others))
            if (!save.achieved.Contains(one.id) && one.count(save) >= one.goal) save.achieved.Add(one.id);
    }

    public static bool CanClaim(SaveData save, Achievement one) => save.achieved.Contains(one.id) && !save.rewarded.Contains(one.id);

    public static bool AnyToClaim(SaveData save) => save.achieved.Count > save.rewarded.Count;

    public static void Claim(SaveData save, Achievement one)
    {
        if (!CanClaim(save, one)) return;
        save.rewarded.Add(one.id);
        save.coins += one.coins;
        save.gems += one.gems;
        save.Save();
    }

    static Achievement New(string id, string title, int coins, int gems, int goal, Func<SaveData, int> count) =>
        new Achievement { id = id, title = title, coins = coins, gems = gems, goal = goal, count = count };
}
