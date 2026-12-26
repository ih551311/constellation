using System;
using UnityEngine;

// 화살과 별, 별가루. 표적을 따라 포물선으로 날아가서 닿으면 효과를 낸다.
public class Projectile : MonoBehaviour
{
    [SerializeField] float speed = 11f;
    [SerializeField] bool spins; // 별은 늘 카메라를 보며 빙글빙글 돈다
    [SerializeField] GameObject puff; // 던지는 순간 몸 앞에 피어나는 구름

    Unit target;
    Action<Unit> onHit;
    Vector3 goal;
    Vector3 path; // 솟아오른 높이를 뺀 자리
    float gone, height;

    public void Launch(Unit at, Action<Unit> hit)
    {
        target = at;
        onHit = hit;
        goal = at.Center;
        enabled = true;
        path = transform.position;
        height = Mathf.Min(1.1f, 0.18f * Vector3.Distance(path, goal));
        Puff();
        Turn(goal - path);
    }

    public void Puff()
    {
        if (puff != null) Instantiate(puff, transform.position - Camera.main.transform.forward * 0.6f, puff.transform.rotation);
    }

    // 별은 손으로 그린 만화처럼 1초에 열두 번만 뚝뚝 끊어서 돈다
    public void Turn(Vector3 way) =>
        transform.rotation = spins ? Camera.main.transform.rotation * Quaternion.Euler(0f, 0f, -24f * Mathf.Floor(12f * Time.time)) : Quaternion.LookRotation(way);

    void Update()
    {
        if (target != null && target.enabled) goal = target.Center; // 도중에 쓰러지면 있던 자리로 날아간다

        path = Vector3.MoveTowards(path, goal, speed * Time.deltaTime);
        gone += speed * Time.deltaTime;
        if (path != goal)
        {
            var from = transform.position;
            transform.position = path + Vector3.up * (height * Mathf.Sin(Mathf.PI * gone / (gone + Vector3.Distance(path, goal))));
            if (transform.position != from) Turn(transform.position - from);
            return;
        }

        if (target != null && target.enabled) onHit(target);
        Destroy(gameObject);
    }
}
