using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

// 보스의 특기. 바닥에 표시를 남기고 웅크렸다가 뛰어올라 쓴다. 맵마다 쓰는 특기가 다르고, 체력이 절반 아래로 내려가면 모두 화를 낸다.
// 수치는 모두 임시 값이다 (docs/Boss_Design.md)
public partial class Unit
{
    enum BossSkill { Slam, Summon, Steal }

    // 순서는 맵과 같이 구름 위, 달, 외계 행성, 은하 끝
    static readonly BossSkill[][] BossSkills =
    {
        new[] { BossSkill.Slam }, new[] { BossSkill.Summon }, new[] { BossSkill.Steal }, new[] { BossSkill.Slam, BossSkill.Summon, BossSkill.Steal },
    };
    static readonly Color[] BossColors =
    {
        new Color(0.17f, 0.1f, 0.24f), new Color(0.2f, 0.2f, 0.22f), new Color(0.05f, 0.22f, 0.22f), new Color(0.07f, 0.1f, 0.3f),
    };

    // 내리찍기를 쓰지 않는 보스는 체력과 공격력을 늘려 세기를 맞춘다. 맵 순서
    static readonly float[] BossToughness = { 1f, 1.25f, 1.75f, 1f };
    static readonly float[] BossAttack = { 1f, 1f, 1.6f, 1f };

    static readonly float[] SkillEvery = { 8f, 8f, 7f }; // BossSkill 순서
    const float ManySkillsSpeed = 0.7f; // 특기가 여럿인 보스는 혼자일 때 더 자주 써서, 쓰러지기 전에 골고루 보여 준다
    const float CastWarning = 1.8f, CastRange = 3.6f;
    const float SlamPower = 2.2f;
    const int SummonCount = 3, MostMinions = 6;
    const float SummonSide = 2.4f;
    const int StealCost = 3;
    const float RageBelow = 0.5f, RageSpeed = 0.7f, RagePower = 1.3f;

    static readonly Color RageColor = new Color(0.42f, 0.1f, 0.13f);

    [Header("보스만")]
    public Unit minion;

    readonly List<InkMark> marks = new List<InkMark>(); // 예고하는 표시. 그만두거나 쓰러지면 지운다
    readonly List<Unit> minions = new List<Unit>();
    BossSkill[] skills;
    int casts;
    float strength; // 부하도 보스와 같은 세기로 나온다
    bool isBoss;
    bool raging;
    bool casting;
    float nextCast;

    void StartBoss(int map, float power)
    {
        isBoss = true;
        skills = BossSkills[map];
        strength = power;
        Paint(BossColors[map]);
        Health = maxHealth = Mathf.RoundToInt(maxHealth * BossToughness[map]);
        attack = Mathf.RoundToInt(attack * BossAttack[map]);
        casts = Alive(false).Count(u => u.isBoss && u != this); // 둘이 나오면 특기의 순서와 때를 어긋나게 한다
        nextCast = Time.time + Wait * (0.6f + 0.5f * casts);
        healthBar.localPosition = Vector3.up * 1.3f; // 몸집이 커서 막대가 화면 위로 나가지 않게
    }

    BossSkill NextSkill => skills[casts % skills.Length];
    float Wait => SkillEvery[(int)NextSkill] * (skills.Length > 1 && Alive(false).Count(u => u.isBoss) == 1 ? ManySkillsSpeed : 1f) * (raging ? RageSpeed : 1f);

    // 특기를 쓰는 동안에는 다른 행동을 하지 않는다
    bool ActAsBoss(Unit target)
    {
        if (casting) return true;
        if (Time.time < nextCast || Distance(target) > CastRange) return false;
        minions.RemoveAll(m => m == null || !m.enabled);
        if (NextSkill == BossSkill.Summon && minions.Count >= MostMinions)
        {
            FinishCast(); // 부하가 많으면 건너뛴다
            return false;
        }
        agent.ResetPath();
        StartCoroutine(Cast(NextSkill));
        return true;
    }

    IEnumerator Cast(BossSkill skill)
    {
        casting = true;
        var doors = new List<Vector3>(); // 부하가 나올 자리
        if (skill == BossSkill.Summon)
        {
            for (int i = 0; i < SummonCount; i++)
            {
                doors.Add(Door((i - (SummonCount - 1) / 2f) * 2f * SummonSide));
                Warn(doors[i], 1f);
            }
        }
        else Warn(transform.position, skill == BossSkill.Slam ? CastRange : 2f);

        // 잔뜩 웅크렸다가 뛰어오른다
        for (float t = 0f; t < 1f; t += Time.deltaTime / (CastWarning - 0.4f))
        {
            if (Time.time < stunnedUntil) // 눈부신 빛을 맞으면 그만둔다
            {
                ClearMarks();
                body.localScale = Vector3.one;
                FinishCast();
                yield break;
            }
            float crouch = 0.28f * Mathf.Sin(t * Mathf.PI * 0.5f);
            body.localScale = new Vector3(1f + crouch, 1f - crouch, 1f + crouch);
            yield return null;
        }
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.4f)
        {
            body.localScale = Vector3.one;
            body.localPosition = Vector3.up * (0.9f * Mathf.Sin(t * Mathf.PI));
            yield return null;
        }
        body.localPosition = Vector3.zero;

        CameraFollow.Shake(skill == BossSkill.Slam ? SlamShake : HeavyShake);
        if (skill == BossSkill.Slam) Slam();
        else if (skill == BossSkill.Summon) foreach (var door in doors) Summon(door);
        else Steal();
        yield return new WaitForSeconds(HeavyStop);
        FinishCast();
    }

    void FinishCast()
    {
        nextCast = Time.time + Wait;
        casts++;
        casting = false;
    }

    void Warn(Vector3 place, float radius)
    {
        var mark = Instantiate(ink);
        mark.Show(place, radius, MeteorInk, CastWarning + 0.4f);
        marks.Add(mark);
    }

    void ClearMarks()
    {
        foreach (var mark in marks) if (mark != null) Destroy(mark.gameObject);
        marks.Clear();
    }

    void Slam()
    {
        Instantiate(ink).Show(transform.position, CastRange * 0.7f, MeteorInk, 0.5f);
        int damage = Mathf.RoundToInt(Power * SlamPower);
        foreach (var fairy in Alive(true).Where(f => Vector3.Distance(f.transform.position, transform.position) <= CastRange).ToList()) fairy.TakeDamage(damage, heavy: true);
        Burst(slamDust, transform.position + Vector3.up * 0.2f);
    }

    // 전장 끝이나 담 속이면 걸을 수 있는 가까운 자리로 옮긴다
    Vector3 Door(float side) =>
        NavMesh.SamplePosition(transform.position + Vector3.forward * side, out var hit, SummonSide, NavMesh.AllAreas) ? hit.position : transform.position;

    void Summon(Vector3 place)
    {
        var small = Instantiate(minion, place, transform.rotation);
        small.Setup(EnemyKind.Fast, strength);
        small.coins = 0; // 일부러 오래 끌며 코인을 벌지 못하게
        small.StartCoroutine(small.Rise());
        minions.Add(small);
        Burst(slamDust, small.transform.position + Vector3.up * 0.2f, 0.4f);
    }

    // 요정들에게서 별가루가 빠져나와 보스에게 날아간다
    void Steal()
    {
        FindFirstObjectByType<SkillDeck>().Steal(StealCost);
        foreach (var fairy in Alive(true)) Instantiate(fairy.stardust, fairy.Center, Quaternion.identity).Launch(this, _ => { });
    }

    void RageIfHurt()
    {
        if (!isBoss || raging || Health > maxHealth * RageBelow) return;
        raging = true;
        Paint(RageColor);
        Instantiate(ink).Show(transform.position, 2f, MeteorInk, 0.8f, this);
    }
}
