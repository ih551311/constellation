using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 업적 별은 늘 같은 자리에 두고, 일반 별은 우주 씬에 들어올 때마다 사방에 새로 뿌린다.
[RequireComponent(typeof(ParticleSystem))]
public class StarSky : MonoBehaviour
{
    // 임시 값: 별 개수와 크기는 기획서에서 [미정]
    [SerializeField] int starCount = 600;
    [SerializeField] float distance = 100f;
    [SerializeField] float minSize = 1.8f;
    [SerializeField] float maxSize = 3.4f;

    [SerializeField] float gap = 3.5f; // 일반 별이 업적 별에 겹치지 않게 띄우는 거리

    public Vector3[] Positions { get; private set; }
    public int[] Ids { get; private set; } // 업적 별의 번호. 일반 별은 -1

    void Awake()
    {
        var positions = new List<Vector3>();
        var ids = new List<int>();
        for (int sign = 0; sign < Zodiac.All.Length; sign++)
            for (int star = 0; star < Zodiac.All[sign].stars.Length; star++)
            {
                positions.Add(Zodiac.Direction(sign, star) * distance);
                ids.Add(sign * Zodiac.IdStep + star);
            }
        int fixedCount = positions.Count;
        while (positions.Count < fixedCount + starCount)
        {
            Vector3 place = Random.onUnitSphere * distance;
            if (positions.Take(fixedCount).Any(p => Vector3.Distance(p, place) < gap)) continue;
            positions.Add(place);
            ids.Add(-1);
        }
        Positions = positions.ToArray();
        Ids = ids.ToArray();

        var stars = new ParticleSystem.Particle[Positions.Length];
        for (int i = 0; i < stars.Length; i++)
        {
            bool isFixed = i < fixedCount; // 업적 별은 조금 크고 푸르스름하다 (임시)
            stars[i].position = Positions[i];
            stars[i].startSize = isFixed ? maxSize * 1.15f : Random.Range(minSize, maxSize);
            stars[i].rotation = Random.Range(-20f, 20f);
            stars[i].startColor = isFixed ? new Color(0.78f, 0.9f, 1f) : Color.Lerp(new Color(1f, 0.82f, 0.45f), new Color(1f, 0.97f, 0.86f), Random.value);
            stars[i].startLifetime = stars[i].remainingLifetime = 1f;
        }

        var sky = GetComponent<ParticleSystem>();
        sky.SetParticles(stars);
        sky.Pause(); // 멈춰 두어야 별이 수명이 다해 사라지지 않는다
    }
}
