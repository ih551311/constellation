using System.Collections.Generic;
using UnityEngine;

// 부서지지 않는 엄폐물. 요정만 쓴다. 적은 늘 오른쪽(+x)에서 오므로 왼쪽이 숨는 쪽이다.
public class Cover : MonoBehaviour
{
    public const float DamageTaken = 0.6f; // 숨은 요정이 받는 피해 (임시 값)
    const float HalfWidth = 1.5f;
    const float Depth = 2.4f; // 뒤로 이만큼까지 숨은 것으로 본다

    static readonly List<Cover> all = new List<Cover>();

    void OnEnable() => all.Add(this);

    void OnDisable() => all.Remove(this);

    bool Hides(Vector3 place)
    {
        Vector3 gap = transform.position - place;
        return gap.x > 0f && gap.x < Depth && Mathf.Abs(gap.z) <= HalfWidth;
    }

    // 엄폐물 너머에서 온 공격만 막는다
    public static bool Between(Vector3 fairy, Vector3 attacker) =>
        all.Exists(c => c.Hides(fairy) && attacker.x > c.transform.position.x);

    // 담에 붙으면 나올 때 옆으로 직각으로 꺾게 되어서 조금 떨어져 선다.
    // 표적이 사거리에 들어오면서 지금 자리에서 가장 가까운 숨을 자리
    public static bool FindSpot(Vector3 from, Vector3 target, float range, out Vector3 spot)
    {
        spot = default;
        float best = float.MaxValue;
        foreach (var cover in all)
        {
            Vector3 center = cover.transform.position;
            var place = new Vector3(center.x - 1.4f, from.y, Mathf.Clamp(from.z, center.z - 0.6f, center.z + 0.6f));
            float walk = Vector3.Distance(from, place);
            if (walk >= best || target.x <= center.x || Vector3.Distance(place, target) > range) continue;
            best = walk;
            spot = place;
        }
        return best < float.MaxValue;
    }
}
