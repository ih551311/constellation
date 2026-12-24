using UnityEngine;

// 우주 씬에 들어올 때마다 일반 별을 사방에 새로 뿌린다.
[RequireComponent(typeof(ParticleSystem))]
public class StarSky : MonoBehaviour
{
    // 임시 값: 별 개수와 크기는 기획서에서 [미정]
    [SerializeField] int starCount = 600;
    [SerializeField] float distance = 100f;
    [SerializeField] float minSize = 1.8f;
    [SerializeField] float maxSize = 3.4f;

    public Vector3[] Positions { get; private set; }

    void Awake()
    {
        Positions = new Vector3[starCount];
        var stars = new ParticleSystem.Particle[starCount];
        for (int i = 0; i < starCount; i++)
        {
            Positions[i] = Random.onUnitSphere * distance;
            stars[i].position = Positions[i];
            stars[i].startSize = Random.Range(minSize, maxSize);
            stars[i].rotation = Random.Range(-20f, 20f);
            stars[i].startColor = Color.Lerp(new Color(1f, 0.82f, 0.45f), new Color(1f, 0.97f, 0.86f), Random.value);
            stars[i].startLifetime = stars[i].remainingLifetime = 1f;
        }

        var sky = GetComponent<ParticleSystem>();
        sky.SetParticles(stars);
        sky.Pause(); // 멈춰 두어야 별이 수명이 다해 사라지지 않는다
    }
}
