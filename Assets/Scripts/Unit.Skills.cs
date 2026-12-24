using System.Collections;
using System.Linq;
using UnityEngine;

// 요정이 카드로 쓰는 스킬 8종. 수치는 모두 임시 값이고 21번에서 맞춘다.
public partial class Unit
{
    const float ShieldTaken = 0.5f, ShieldSeconds = 6f;
    const float TauntSeconds = 5f;
    const float WhirlRadius = 2.6f, WhirlPower = 3f;
    const float FlurrySpeed = 0.55f, FlurrySeconds = 6f;
    const float MeteorRadius = 2.4f, MeteorPower = 0.8f;
    const int MeteorCount = 5;
    const float StrikePower = 5f;
    const float BigHealPower = 5f;
    const float CheerPower = 1.4f, CheerSeconds = 7f;

    static readonly Color MeteorInk = new Color(0.66f, 0.25f, 0.18f);

    static Unit taunter;
    static float tauntUntil;

    public InkMark ink;
    public GameObject fallingStar;

    float shieldUntil, flurryUntil, cheerUntil;

    public Skill Skill { get; private set; }
    public int Attack => attack;

    int Power => Mathf.RoundToInt(attack * (Time.time < cheerUntil ? CheerPower : 1f) * (raging ? RagePower : 1f));
    float Interval => interval * (Time.time < flurryUntil ? FlurrySpeed : 1f) * (raging ? RageSpeed : 1f);
    static Unit Taunter => Time.time < tauntUntil && taunter != null && taunter.enabled ? taunter : null;

    // 써도 아무 일이 없을 때는 카드를 누를 수 없게 한다
    public bool CanCast()
    {
        switch (Skill.id)
        {
            case "StardustHeal": return MostWounded(1f) != null;
            case "Whirl": return Alive(false).Any(e => Distance(e) <= WhirlRadius);
            default: return Alive(false).Any();
        }
    }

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
                StartCoroutine(MeteorShower(Nearest().transform.position));
                break;
            case "StarStrike":
                var shot = Instantiate(arrow, Center + transform.forward * 0.3f, transform.rotation);
                shot.transform.localScale = Vector3.one * 2.6f;
                int damage = Mathf.RoundToInt(Power * StrikePower);
                shot.Launch(Nearest(), u => u.TakeDamage(damage));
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
            enemy.TakeDamage(Mathf.RoundToInt(Power * WhirlPower));
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.4f)
        {
            body.localRotation = Quaternion.Euler(0f, 360f * (1f - (1f - t) * (1f - t)), 0f);
            yield return null;
        }
        body.localRotation = Quaternion.identity;
    }

    // 붉은 원 안으로 별이 하나씩 떨어진다. 별 하나마다 원 안의 적이 모두 피해를 받는다
    IEnumerator MeteorShower(Vector3 center)
    {
        int damage = Mathf.RoundToInt(Power * MeteorPower);
        Instantiate(ink).Show(center, MeteorRadius, MeteorInk, 2.2f);
        yield return new WaitForSeconds(0.35f);
        for (int i = 0; i < MeteorCount; i++)
        {
            var spot = Random.insideUnitCircle * (MeteorRadius * 0.7f);
            StartCoroutine(DropStar(center + new Vector3(spot.x, 0f, spot.y), center, damage));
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
            enemy.TakeDamage(damage);
    }
}
