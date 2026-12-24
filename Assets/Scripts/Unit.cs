using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

// 전장의 요정과 적. 가장 가까운 상대에게 다가가 자동으로 공격한다.
[RequireComponent(typeof(NavMeshAgent))]
public class Unit : MonoBehaviour
{
    static readonly List<Unit> alive = new List<Unit>();

    // 임시 값: 21번에서 맞춘다
    public bool isFairy;
    public int maxHealth = 150;
    public int attack = 10;
    public float range = 1.5f;
    public float interval = 1f;

    public Transform body;
    public Transform healthBar;
    public Transform healthFill;

    public int Health { get; private set; }

    NavMeshAgent agent;
    float nextAttack;

    public static IEnumerable<Unit> Alive(bool fairies) => alive.Where(u => u.isFairy == fairies);

    void OnEnable() => alive.Add(this);

    void OnDisable() => alive.Remove(this);

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.stoppingDistance = range * 0.9f;
        Health = maxHealth;
    }

    void Update()
    {
        var target = Nearest();
        if (target == null)
        {
            agent.ResetPath();
            return;
        }

        if (Distance(target) > range)
        {
            agent.SetDestination(target.transform.position);
            return;
        }

        agent.ResetPath();
        var facing = Quaternion.LookRotation(target.transform.position - transform.position);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, 540f * Time.deltaTime);
        if (Time.time < nextAttack) return;
        nextAttack = Time.time + interval;
        StartCoroutine(Strike(target));
    }

    void LateUpdate() => healthBar.rotation = Camera.main.transform.rotation;

    Unit Nearest() => Alive(!isFairy).OrderBy(Distance).FirstOrDefault();

    float Distance(Unit other) => Vector3.Distance(transform.position, other.transform.position);

    // 몸을 뒤로 뺐다가 들이받고 제자리로 돌아온다
    IEnumerator Strike(Unit target)
    {
        yield return Slide(0f, -0.15f, 0.12f);
        yield return Slide(-0.15f, 0.5f, 0.07f);
        if (target != null && target.enabled) target.TakeDamage(attack);
        yield return Slide(0.5f, 0f, 0.2f);
    }

    IEnumerator Slide(float from, float to, float seconds)
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / seconds)
        {
            SetForward(Mathf.Lerp(from, to, t));
            yield return null;
        }
        SetForward(to);
    }

    void SetForward(float z) => body.localPosition = new Vector3(0f, body.localPosition.y, z);

    void TakeDamage(int damage)
    {
        Health = Mathf.Max(0, Health - damage);
        healthFill.localScale = new Vector3((float)Health / maxHealth, 1f, 1f);
        if (Health > 0) StartCoroutine(Flinch());
        else Fall();
    }

    IEnumerator Flinch()
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.18f)
        {
            float squash = Mathf.Sin(t * Mathf.PI) * 0.18f;
            body.localScale = new Vector3(1f + squash, 1f - squash, 1f + squash);
            yield return null;
        }
        body.localScale = Vector3.one;
    }

    void Fall()
    {
        StopAllCoroutines();
        enabled = false; // 살아 있는 목록에서 빠져서 더는 표적이 되지 않는다
        agent.enabled = false;
        healthBar.gameObject.SetActive(false);
        body.localScale = Vector3.one;
        StartCoroutine(Topple());
    }

    IEnumerator Topple()
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.45f)
        {
            body.localRotation = Quaternion.Euler(-88f * t * t, 0f, 0f);
            yield return null;
        }
        body.localRotation = Quaternion.Euler(-88f, 0f, 0f);
    }
}
