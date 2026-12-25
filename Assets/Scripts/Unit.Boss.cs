using System.Collections;
using System.Linq;
using UnityEngine;

// 보스의 특기. 바닥에 표시를 남긴 뒤 크게 내리찍고, 체력이 절반 아래로 내려가면 화를 낸다. 수치는 모두 임시 값이다.
public partial class Unit
{
    const float SlamEvery = 8f, SlamWarning = 1.8f, SlamRadius = 3.6f, SlamPower = 2.2f;
    const float RageBelow = 0.5f, RageSpeed = 0.7f, RagePower = 1.3f;

    static readonly Color RageColor = new Color(0.42f, 0.1f, 0.13f);

    bool isBoss;
    bool raging;
    bool slamming;
    float nextSlam;

    void StartBoss()
    {
        isBoss = true;
        nextSlam = Time.time + SlamEvery * 0.6f;
        healthBar.localPosition = Vector3.up * 1.3f; // 몸집이 커서 막대가 화면 위로 나가지 않게
    }

    // 내리찍는 동안에는 다른 행동을 하지 않는다
    bool ActAsBoss(Unit target)
    {
        if (slamming) return true;
        if (Time.time < nextSlam || Distance(target) > SlamRadius) return false;
        agent.ResetPath();
        StartCoroutine(Slam());
        return true;
    }

    IEnumerator Slam()
    {
        slamming = true;
        var warning = Instantiate(ink);
        warning.Show(transform.position, SlamRadius, MeteorInk, SlamWarning + 0.4f);

        // 잔뜩 웅크렸다가 뛰어올라 내리찍는다
        for (float t = 0f; t < 1f; t += Time.deltaTime / (SlamWarning - 0.4f))
        {
            if (Time.time < stunnedUntil) // 눈부신 빛을 맞으면 내리찍기를 그만둔다
            {
                Destroy(warning.gameObject);
                body.localScale = Vector3.one;
                nextSlam = Time.time + SlamEvery;
                slamming = false;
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

        Instantiate(ink).Show(transform.position, SlamRadius * 0.7f, MeteorInk, 0.5f);
        int damage = Mathf.RoundToInt(Power * SlamPower);
        foreach (var fairy in Alive(true).Where(f => Vector3.Distance(f.transform.position, transform.position) <= SlamRadius).ToList()) fairy.TakeDamage(damage, heavy: true);
        CameraFollow.Shake(SlamShake);
        Burst(slamDust, transform.position + Vector3.up * 0.2f);
        yield return new WaitForSeconds(HeavyStop);
        nextSlam = Time.time + SlamEvery * (raging ? RageSpeed : 1f);
        slamming = false;
    }

    void RageIfHurt()
    {
        if (!isBoss || raging || Health > maxHealth * RageBelow) return;
        raging = true;
        Paint(RageColor);
        Instantiate(ink).Show(transform.position, 2f, MeteorInk, 0.8f, this);
    }
}
