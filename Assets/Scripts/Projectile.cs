using System;
using UnityEngine;

// 화살과 별가루. 표적을 따라 날아가서 닿으면 효과를 낸다.
public class Projectile : MonoBehaviour
{
    [SerializeField] float speed = 11f;

    Unit target;
    Action<Unit> onHit;
    Vector3 goal;

    public void Launch(Unit at, Action<Unit> hit)
    {
        target = at;
        onHit = hit;
        goal = at.Center;
        transform.rotation = Quaternion.LookRotation(goal - transform.position);
    }

    void Update()
    {
        if (target != null && target.enabled) goal = target.Center; // 도중에 쓰러지면 있던 자리로 날아간다

        transform.position = Vector3.MoveTowards(transform.position, goal, speed * Time.deltaTime);
        if (transform.position != goal)
        {
            transform.rotation = Quaternion.LookRotation(goal - transform.position);
            return;
        }

        if (target != null && target.enabled) onHit(target);
        Destroy(gameObject);
    }
}
