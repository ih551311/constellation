using System;
using UnityEngine;

// 화살과 별, 별가루. 표적을 따라 날아가서 닿으면 효과를 낸다.
public class Projectile : MonoBehaviour
{
    [SerializeField] float speed = 11f;
    [SerializeField] bool spins; // 별은 늘 카메라를 보며 빙글빙글 돈다

    Unit target;
    Action<Unit> onHit;
    Vector3 goal;

    public void Launch(Unit at, Action<Unit> hit)
    {
        target = at;
        onHit = hit;
        goal = at.Center;
        enabled = true;
        Turn(goal - transform.position);
    }

    public void Turn(Vector3 way) =>
        transform.rotation = spins ? Camera.main.transform.rotation * Quaternion.Euler(0f, 0f, -420f * Time.time) : Quaternion.LookRotation(way);

    void Update()
    {
        if (target != null && target.enabled) goal = target.Center; // 도중에 쓰러지면 있던 자리로 날아간다

        transform.position = Vector3.MoveTowards(transform.position, goal, speed * Time.deltaTime);
        if (transform.position != goal)
        {
            Turn(goal - transform.position);
            return;
        }

        if (target != null && target.enabled) onHit(target);
        Destroy(gameObject);
    }
}
