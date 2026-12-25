using System.Collections;
using System.Linq;
using UnityEngine;

// 요정이 카드로 쓰는 스킬 17종. 수치는 모두 임시 값이고 21번에서 맞춘다.
public partial class Unit
{
    const float ShieldTaken = 0.5f, ShieldSeconds = 6f;
    const float TauntSeconds = 5f;
    const float WhirlRadius = 2.6f, WhirlPower = 3f;
    const float FlurrySpeed = 0.55f, FlurrySeconds = 6f;
    const float MeteorRadius = 2.4f, MeteorPower = 0.8f;
    const int MeteorCount = 5;
    const float MeteorLead = 1.2f; // 별이 떨어지는 동안 적이 걸어올 시간
    const float StrikePower = 5f;
    const float BigHealPower = 5f;
    const float CheerPower = 1.4f, CheerSeconds = 7f;
    const float WaveRadius = 3f, WavePower = 2f, WavePush = 3f;
    const float SturdyTaken = 0.3f, SturdySeconds = 7f;
    const float EmbraceSeconds = 7f;
    const float PierceLength = 10f, PierceHalfWidth = 0.9f, PiercePower = 2.5f;
    const int RapidCount = 8;
    const float RapidPower = 0.7f;
    const float MarkTaken = 1.5f, MarkSeconds = 8f;
    const float BurstRadius = 2.2f, BurstPower = 2.5f;
    const float StunSeconds = 2.5f;
    const float WindSpeed = 0.65f, WindSeconds = 6f;

    static readonly Color MeteorInk = new Color(0.66f, 0.25f, 0.18f);

    static Unit taunter;
    static float tauntUntil;

    public InkMark ink;
    public GameObject fallingStar;

    float shieldUntil, flurryUntil, cheerUntil, sturdyUntil, guardedUntil, markedUntil, stunnedUntil, windUntil;
    Unit guardian; // 대신 맞아 주는 요정

    public Skill Skill { get; private set; }
    public int Attack => attack;

    int Power => Mathf.RoundToInt(attack * (Time.time < cheerUntil ? CheerPower : 1f) * (raging ? RagePower : 1f));
    float Interval => interval * (Time.time < flurryUntil ? FlurrySpeed : 1f) * (Time.time < windUntil ? WindSpeed : 1f) * (raging ? RageSpeed : 1f);
    static Unit Taunter => Time.time < tauntUntil && taunter != null && taunter.enabled ? taunter : null;

    // 써도 아무 일이 없을 때는 카드를 누를 수 없게 한다
    public bool CanCast()
    {
        switch (Skill.id)
        {
            case "StardustHeal": return MostWounded(1f) != null;
            case "Whirl": return Alive(false).Any(e => Distance(e) <= WhirlRadius);
            case "StarWave": return Alive(false).Any(e => Distance(e) <= WaveRadius);
            case "PiercingLight": return Alive(false).Any(e => Distance(e) <= PierceLength - 1f);
            case "Embrace": return Alive(false).Any() && Alive(true).Any(u => u != this);
            default: return Alive(false).Any();
        }
    }

    // 걷고 있는 유닛이 잠시 뒤에 있을 자리
    Vector3 Ahead(float seconds) =>
        Vector3.MoveTowards(transform.position, agent.steeringTarget, agent.velocity.magnitude * seconds);

    public void Cast()
    {
        var color = InkOf(Role);
        switch (Skill.id)
        {
            case "StarShield":
                foreach (var ally in Alive(true))
                {
                    ally.shieldUntil = Time.time + ShieldSeconds;
                    Mark(ally, 0.75f, color, ShieldSeconds);
                }
                break;
            case "Taunt":
                taunter = this;
                tauntUntil = Time.time + TauntSeconds;
                Mark(this, 1.3f, MeteorInk, TauntSeconds);
                break;
            case "Whirl":
                StartCoroutine(Whirl(color));
                break;
            case "Flurry":
                flurryUntil = Time.time + FlurrySeconds;
                Mark(this, 0.8f, color, FlurrySeconds);
                break;
            case "MeteorShower":
                var ring = Instantiate(ink); // 쏜 요정이 쓰러져도 끝까지 떨어지게 원이 맡는다
                ring.StartCoroutine(MeteorShower(ring, Nearest().Ahead(MeteorLead)));
                break;
            case "StarStrike":
                var shot = Instantiate(arrow, Center + transform.forward * 0.3f, transform.rotation);
                shot.transform.localScale = Vector3.one * 2.6f;
                int damage = Mathf.RoundToInt(Power * StrikePower);
                shot.Launch(Nearest(), u => u.TakeDamage(damage, heavy: true));
                break;
            case "StardustHeal":
                foreach (var ally in Alive(true).ToList())
                {
                    ally.Heal(Mathf.RoundToInt(Power * BigHealPower));
                    Mark(ally, 0.75f, color, 1.2f);
                }
                break;
            case "TwinkleCheer":
                foreach (var ally in Alive(true))
                {
                    ally.cheerUntil = Time.time + CheerSeconds;
                    Mark(ally, 0.75f, InkOf(Role.Ranged), CheerSeconds);
                }
                break;
            case "StarWave":
                Instantiate(ink).Show(transform.position, WaveRadius, color, 0.7f);
                foreach (var enemy in Alive(false).Where(e => Distance(e) <= WaveRadius).ToList())
                {
                    enemy.Push((enemy.transform.position - transform.position).normalized * WavePush);
                    enemy.TakeDamage(Mathf.RoundToInt(Power * WavePower), heavy: true);
                }
                break;
            case "SturdyStar":
                sturdyUntil = Time.time + SturdySeconds;
                Mark(this, 0.9f, color, SturdySeconds);
                break;
            case "Embrace":
                var hurt = Alive(true).Where(u => u != this).OrderBy(u => (float)u.Health / u.maxHealth).First();
                guardedUntil = 0f; // 서로 감싸면 피해가 끝없이 오가므로, 감싸는 쪽은 남에게 기대지 않는다
                hurt.guardian = this;
                hurt.guardedUntil = Time.time + EmbraceSeconds;
                Mark(hurt, 0.75f, color, EmbraceSeconds);
                Mark(this, 0.9f, color, EmbraceSeconds);
                break;
            case "PiercingLight":
                var light = Instantiate(arrow, Center, transform.rotation);
                light.enabled = false; // 표적을 따라가지 않고 곧게 난다
                light.transform.localScale = Vector3.one * 2f;
                light.StartCoroutine(Pierce(light.transform, Nearest().transform.position - transform.position, Mathf.RoundToInt(Power * PiercePower)));
                break;
            case "RapidStars":
                StartCoroutine(RapidStars());
                break;
            case "StarMark":
                var prey = Nearest();
                prey.markedUntil = Time.time + MarkSeconds;
                Mark(prey, 0.8f * prey.transform.localScale.x, MeteorInk, MarkSeconds);
                break;
            case "BurstingStar":
                var bomb = Instantiate(arrow, Center + transform.forward * 0.3f, transform.rotation);
                bomb.transform.localScale = Vector3.one * 1.8f;
                int blast = Mathf.RoundToInt(Power * BurstPower);
                bomb.Launch(Nearest(), u =>
                {
                    Vector3 spot = u.transform.position;
                    Instantiate(ink).Show(spot, BurstRadius, MeteorInk, 0.7f);
                    foreach (var enemy in Alive(false).Where(e => Vector3.Distance(e.transform.position, spot) <= BurstRadius).ToList()) enemy.TakeDamage(blast, heavy: true);
                });
                break;
            case "DazzlingLight":
                foreach (var enemy in Alive(false))
                {
                    enemy.stunnedUntil = Time.time + StunSeconds;
                    Mark(enemy, 0.75f * enemy.transform.localScale.x, InkOf(Role.Ranged), StunSeconds);
                }
                break;
            case "StarWind":
                foreach (var ally in Alive(true))
                {
                    ally.windUntil = Time.time + WindSeconds;
                    Mark(ally, 0.75f, color, WindSeconds);
                }
                break;
        }
    }

    // 밝은 바닥에서도 보이게 역할 색을 진하게 쓴다
    static Color InkOf(Role role)
    {
        Color.RGBToHSV(Skills.RoleColors[(int)role], out float hue, out float saturation, out float value);
        return Color.HSVToRGB(hue, Mathf.Min(1f, saturation * 1.7f), value * 0.75f);
    }

    void Mark(Unit on, float radius, Color color, float seconds) =>
        Instantiate(ink).Show(on.transform.position, radius, color, seconds, on);

    // 몸을 한 바퀴 돌리며 주변의 적을 모두 벤다
    IEnumerator Whirl(Color color)
    {
        Instantiate(ink).Show(transform.position, WhirlRadius, color, 0.7f);
        foreach (var enemy in Alive(false).Where(e => Distance(e) <= WhirlRadius).ToList())
            enemy.TakeDamage(Mathf.RoundToInt(Power * WhirlPower), heavy: true);
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.4f)
        {
            body.localRotation = Quaternion.Euler(0f, 360f * (1f - (1f - t) * (1f - t)), 0f);
            yield return null;
        }
        body.localRotation = Quaternion.identity;
    }

    IEnumerator Pierce(Transform light, Vector3 way, int damage)
    {
        way = new Vector3(way.x, 0f, way.z).normalized;
        light.rotation = Quaternion.LookRotation(way);
        Vector3 from = light.position;
        var waiting = Alive(false).ToList();
        for (float gone = 0f; gone < PierceLength; gone += 16f * Time.deltaTime)
        {
            light.position = from + way * gone;
            foreach (var enemy in waiting.Where(e => e != null && e.enabled).ToList())
            {
                Vector3 to = enemy.Center - from;
                float along = Vector3.Dot(to, way);
                if (along < 0f || along > gone || Vector3.Cross(way, new Vector3(to.x, 0f, to.z)).magnitude > PierceHalfWidth * enemy.transform.localScale.x) continue;
                waiting.Remove(enemy);
                enemy.TakeDamage(damage, heavy: true);
            }
            yield return null;
        }
        Destroy(light.gameObject);
    }

    IEnumerator RapidStars()
    {
        int damage = Mathf.RoundToInt(Power * RapidPower);
        for (int i = 0; i < RapidCount; i++)
        {
            var enemy = Nearest();
            if (enemy == null) yield break;
            Instantiate(arrow, Center + transform.forward * 0.3f, transform.rotation).Launch(enemy, u => u.TakeDamage(damage));
            yield return new WaitForSeconds(0.13f);
        }
    }

    // 붉은 원 안으로 별이 하나씩 떨어진다. 별 하나마다 원 안의 적이 모두 피해를 받는다
    IEnumerator MeteorShower(InkMark ring, Vector3 center)
    {
        int damage = Mathf.RoundToInt(Power * MeteorPower);
        ring.Show(center, MeteorRadius, MeteorInk, 2.2f);
        yield return new WaitForSeconds(0.35f);
        for (int i = 0; i < MeteorCount; i++)
        {
            var spot = Random.insideUnitCircle * (MeteorRadius * 0.7f);
            ring.StartCoroutine(DropStar(center + new Vector3(spot.x, 0f, spot.y), center, damage));
            yield return new WaitForSeconds(0.22f);
        }
    }

    IEnumerator DropStar(Vector3 ground, Vector3 center, int damage)
    {
        var star = Instantiate(fallingStar).transform;
        Vector3 from = ground + new Vector3(-3.5f, 8f, 0f);
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.4f)
        {
            star.position = Vector3.Lerp(from, ground + Vector3.up * 0.3f, t * t);
            star.rotation = Camera.main.transform.rotation * Quaternion.Euler(0f, 0f, 420f * t);
            yield return null;
        }
        Destroy(star.gameObject);
        Instantiate(ink).Show(ground, 0.6f, MeteorInk, 0.45f);
        foreach (var enemy in Alive(false).Where(e => Vector3.Distance(e.transform.position, center) <= MeteorRadius).ToList())
            enemy.TakeDamage(damage, heavy: true);
    }
}
