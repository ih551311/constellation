using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 요정이 카드로 쓰는 스킬 17종. 수치는 모두 임시 값이고 21번에서 맞춘다.
public partial class Unit
{
    const float ShieldTaken = 0.5f, ShieldSeconds = 6f;
    const float TauntSeconds = 5f;
    const float WhirlRadius = 2.6f, WhirlPower = 1.6f;
    const int OrbitCount = 2;
    const float OrbitRadius = 1.6f, OrbitSeconds = 3f, OrbitTurns = 1.1f, OrbitPower = 0.4f, OrbitEvery = 0.4f; // 1초에 도는 바퀴 수, 같은 적을 다시 때리기까지
    const float FlurrySpeed = 0.55f, FlurrySeconds = 6f;
    const float SweepRadius = 2.4f, SweepAngle = 100f, SweepPower = 0.5f; // 노린 적 말고 앞에 있던 적이 받는 피해
    const float MeteorRadius = 2.4f, MeteorPower = 0.8f;
    const int MeteorCount = 5;
    const float MeteorLead = 1.2f; // 별이 떨어지는 동안 적이 걸어올 시간
    const float StrikePower = 5.5f, ChargeSeconds = 0.8f;
    const float BigHealPower = 5f;
    const float CheerPower = 1.4f, CheerSeconds = 7f;
    const float WaveRadius = 3f, WavePower = 2f, WavePush = 3f;
    const float SturdyTaken = 0.3f, SturdySeconds = 7f;
    const float EmbraceSeconds = 7f;
    const float PierceLength = 10f, PierceHalfWidth = 0.9f, PiercePower = 2.5f;
    const int RapidVolleys = 3, RapidArrows = 3;
    const float RapidAngle = 16f, RapidLength = 8f, RapidPower = 1.6f;
    const float MarkTaken = 1.5f, MarkSeconds = 8f;
    const float HopRange = 7f, HopSeconds = 5f; // 표식이 다음 적에게 옮겨 가는 거리와 옮긴 뒤 남는 시간
    const float BurstPower = 2.8f, ShardPower = 2f, ShardLength = 3.2f;
    const int ShardCount = 8;
    const float StunSeconds = 2.5f;
    const float WindSpeed = 0.65f, WindSeconds = 6f;

    static readonly Color MeteorInk = new Color(0.66f, 0.25f, 0.18f);

    static Unit taunter;
    static float tauntUntil;

    public InkMark ink;
    public GameObject fallingStar;
    public Projectile starShot;

    float shieldUntil, flurryUntil, cheerUntil, sturdyUntil, guardedUntil, markedUntil, stunnedUntil, windUntil;
    Unit guardian; // 대신 맞아 주는 요정
    Unit marker;   // 표식을 남긴 요정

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
                var big = Instantiate(starShot, Center, Quaternion.identity);
                big.StartCoroutine(Charge(big, Mathf.RoundToInt(Power * StrikePower)));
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
                StartCoroutine(StarWave(color));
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
                light.transform.localScale = Vector3.one * 2f;
                light.StartCoroutine(Fly(light, Nearest().transform.position - transform.position, PierceLength, PierceHalfWidth, Alive(false).ToList(), Mathf.RoundToInt(Power * PiercePower), true));
                break;
            case "RapidStars":
                StartCoroutine(RapidStars());
                break;
            case "StarMark":
                PutMark(Nearest(), MarkSeconds);
                break;
            case "BurstingStar":
                var bomb = Instantiate(starShot, Center + transform.forward * 0.3f, transform.rotation);
                bomb.transform.localScale *= 1.6f;
                int blast = Mathf.RoundToInt(Power * BurstPower), shard = Mathf.RoundToInt(Power * ShardPower);
                bomb.Launch(Nearest(), u =>
                {
                    var others = Alive(false).Where(e => e != u).ToList(); // 조각이 여럿 닿아도 한 번만 맞는다
                    for (int i = 0; i < ShardCount; i++)
                    {
                        var piece = Instantiate(starShot, u.Center, Quaternion.identity);
                        piece.transform.localScale *= 0.7f;
                        piece.StartCoroutine(Fly(piece, Quaternion.Euler(0f, 360f / ShardCount * i, 0f) * Vector3.forward, ShardLength, 0.8f, others, shard, true));
                    }
                    u.TakeDamage(blast, heavy: true);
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

    // 별이 요정 앞에서 점점 커졌다가 날아간다. 그사이에 요정이 쓰러지면 별도 사라진다
    IEnumerator Charge(Projectile star, int damage)
    {
        star.enabled = false;
        var full = star.transform.localScale * 2.8f;
        for (float t = 0f; t < 1f; t += Time.deltaTime / ChargeSeconds)
        {
            if (this == null || !enabled)
            {
                Destroy(star.gameObject);
                yield break;
            }
            star.transform.localScale = full * Mathf.Lerp(0.15f, 1f, t);
            star.transform.position = Center + Vector3.up * 0.9f;
            star.Turn(transform.forward);
            yield return null;
        }
        var target = Nearest();
        if (target != null) star.Launch(target, u => u.TakeDamage(damage, heavy: true));
        else Destroy(star.gameObject);
    }

    // 물결이 세 번 퍼지며 닿는 적을 밀쳐낸다
    IEnumerator StarWave(Color color)
    {
        int damage = Mathf.RoundToInt(Power * WavePower);
        var waiting = Alive(false).ToList();
        for (int i = 1; i <= 3; i++)
        {
            float reach = WaveRadius * i / 3f;
            Instantiate(ink).Show(transform.position, reach, color, 0.6f);
            foreach (var enemy in waiting.Where(e => e != null && e.enabled && Distance(e) <= reach).ToList())
            {
                waiting.Remove(enemy);
                enemy.Push((enemy.transform.position - transform.position).normalized * WavePush);
                enemy.TakeDamage(damage, heavy: true);
            }
            yield return new WaitForSeconds(0.12f);
        }
    }

    void PutMark(Unit prey, float seconds)
    {
        prey.marker = this;
        prey.markedUntil = Time.time + seconds;
        Mark(prey, 0.8f * prey.transform.localScale.x, MeteorInk, seconds);
    }

    // 표식이 찍힌 적이 쓰러지면 별이 되어 가까운 적에게 옮겨 간다
    void PassMark()
    {
        if (Time.time >= markedUntil || marker == null || !marker.enabled) return;
        var next = Alive(false).Where(e => e != this && Distance(e) <= HopRange && Time.time >= e.markedUntil).OrderBy(Distance).FirstOrDefault();
        if (next != null) Instantiate(marker.starShot, Center, Quaternion.identity).Launch(next, u => marker.PutMark(u, HopSeconds));
    }

    // 별이 앞을 휩쓸며 노린 적 옆의 적까지 벤다
    void Sweep(Unit target)
    {
        var star = Instantiate(starShot, Center, Quaternion.identity);
        star.transform.localScale *= 1.4f;
        star.StartCoroutine(SweepArc(star, transform.position, transform.rotation));
        foreach (var enemy in Alive(false).Where(e => e != target && Distance(e) <= SweepRadius && Vector3.Angle(transform.forward, e.transform.position - transform.position) <= SweepAngle).ToList())
            enemy.TakeDamage(Mathf.RoundToInt(Power * SweepPower), this);
    }

    static IEnumerator SweepArc(Projectile star, Vector3 center, Quaternion facing)
    {
        star.enabled = false;
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.22f)
        {
            var way = facing * Quaternion.Euler(0f, Mathf.Lerp(-SweepAngle, SweepAngle, t), 0f) * Vector3.forward;
            star.transform.position = center + way * 1.3f + Vector3.up * 0.6f;
            star.Turn(way);
            yield return null;
        }
        Destroy(star.gameObject);
    }

    // 몸을 한 바퀴 돌리며 주변의 적을 모두 베고, 별이 한동안 둘레를 돌며 닿는 적을 때린다
    IEnumerator Whirl(Color color)
    {
        Instantiate(ink).Show(transform.position, WhirlRadius, color, 0.7f);
        foreach (var enemy in Alive(false).Where(e => Distance(e) <= WhirlRadius).ToList())
            enemy.TakeDamage(Mathf.RoundToInt(Power * WhirlPower), heavy: true);
        var nextHit = new Dictionary<Unit, float>();
        for (int i = 0; i < OrbitCount; i++)
        {
            var star = Instantiate(starShot, Center, Quaternion.identity);
            star.StartCoroutine(Orbit(star, 360f / OrbitCount * i, nextHit, Mathf.RoundToInt(Power * OrbitPower)));
        }
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.4f)
        {
            body.localRotation = Quaternion.Euler(0f, 360f * (1f - (1f - t) * (1f - t)), 0f);
            yield return null;
        }
        body.localRotation = Quaternion.identity;
    }

    // 요정이 쓰러지면 도는 별도 사라진다
    IEnumerator Orbit(Projectile star, float angle, Dictionary<Unit, float> nextHit, int damage)
    {
        star.enabled = false;
        for (float t = 0f; t < OrbitSeconds && this != null && enabled; t += Time.deltaTime)
        {
            var way = Quaternion.Euler(0f, angle + 360f * OrbitTurns * t, 0f) * Vector3.forward;
            var place = transform.position + way * (OrbitRadius * Mathf.Min(1f, t / 0.25f));
            star.transform.position = place + Vector3.up * 0.6f;
            star.Turn(way);
            foreach (var enemy in Alive(false).Where(e => Vector3.Distance(e.transform.position, place) <= 0.4f + 0.5f * e.transform.localScale.x).ToList())
            {
                if (nextHit.TryGetValue(enemy, out float free) && Time.time < free) continue;
                nextHit[enemy] = Time.time + OrbitEvery;
                enemy.TakeDamage(damage, this);
            }
            yield return null;
        }
        Destroy(star.gameObject);
    }

    // 표적을 따라가지 않고 곧게 날며 닿는 적을 맞힌다. 꿰뚫지 않으면 처음 맞힌 적에서 멈춘다
    static IEnumerator Fly(Projectile shot, Vector3 way, float length, float halfWidth, List<Unit> waiting, int damage, bool pierces)
    {
        shot.enabled = false;
        way = new Vector3(way.x, 0f, way.z).normalized;
        Vector3 from = shot.transform.position;
        for (float gone = 0f; gone < length; gone += 16f * Time.deltaTime)
        {
            shot.transform.position = from + way * gone;
            shot.Turn(way);
            foreach (var enemy in waiting.Where(e => e != null && e.enabled).ToList())
            {
                Vector3 to = enemy.Center - from;
                float along = Vector3.Dot(to, way);
                if (along < 0f || along > gone || Vector3.Cross(way, new Vector3(to.x, 0f, to.z)).magnitude > halfWidth * Mathf.Max(1f, enemy.transform.localScale.x)) continue;
                waiting.Remove(enemy);
                enemy.TakeDamage(damage, heavy: pierces);
                if (pierces) continue;
                Destroy(shot.gameObject);
                yield break;
            }
            yield return null;
        }
        Destroy(shot.gameObject);
    }

    IEnumerator RapidStars()
    {
        int damage = Mathf.RoundToInt(Power * RapidPower);
        for (int i = 0; i < RapidVolleys; i++)
        {
            var enemy = Nearest();
            if (enemy == null) yield break;
            for (int k = 0; k < RapidArrows; k++)
            {
                var way = Quaternion.Euler(0f, (k - (RapidArrows - 1) / 2f) * RapidAngle, 0f) * (enemy.transform.position - transform.position);
                var shot = Instantiate(arrow, Center + transform.forward * 0.3f, transform.rotation);
                shot.transform.localScale *= 1.4f;
                shot.StartCoroutine(Fly(shot, way, RapidLength, 0.6f, Alive(false).ToList(), damage, false));
            }
            yield return new WaitForSeconds(0.3f);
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
