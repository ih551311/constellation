using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

// 전장의 요정과 적. 상대에게 다가가 자동으로 공격한다. 요정은 역할마다 싸우는 방법이 다르다.
[RequireComponent(typeof(NavMeshAgent))]
public partial class Unit : MonoBehaviour
{
    static readonly List<Unit> alive = new List<Unit>();

    // 임시 값: 21번에서 맞춘다. 순서는 탱커, 근접, 원거리, 회복
    static readonly float[] RoleRange = { 1.4f, 1.4f, 5.5f, 6.5f };
    static readonly float[] RoleInterval = { 1.3f, 0.7f, 1.2f, 1.4f };
    const float TankBlock = 0.7f; // 탱커는 방패로 막아 피해를 이만큼만 받는다
    const float TankPush = 0.8f;
    const float MeleePush = 0.25f;
    const float HealPower = 2f; // 회복량 = 공격력의 몇 배
    const float ChargeRange = 7f; // 적이 이보다 멀면 엄폐물 뒤 자기 자리를 거쳐 간다. 닿으면 기다리지 않고 싸우러 간다
    const float HealBelow = 0.85f; // 살짝 다친 것은 두고 공격한다. 혼자 출전해도 이길 수 있게

    // 맞았을 때의 반응. 센 공격은 스킬과 보스의 내리찍기다 (임시 값)
    const float HitStop = 0.07f, HeavyStop = 0.15f; // 때린 쪽과 맞은 쪽만 멈칫한다
    const float HitSquash = 0.25f, HeavySquash = 0.42f;
    const float HitTilt = 14f, HeavyTilt = 28f; // 뒤로 젖혀지는 각도
    const float HitFling = 1.4f, HeavyFling = 2.6f; // 마지막 한 대를 맞은 적이 날아가는 거리
    const float FlashSeconds = 0.08f, FlashEvery = 0.4f; // 여럿이 때려도 계속 깜빡이지 않게 사이를 둔다
    const float HitBurstEvery = 0.15f;
    const float HitFlash = 0.55f, HeavyFlash = 0.85f; // 하얘지는 정도
    const float FallShake = 0.07f, HeavyShake = 0.2f, SlamShake = 0.42f;

    // 순서는 근접형, 원거리형, 빠른 적, 단단한 적, 보스
    static readonly int[] EnemyHealth = { 150, 90, 70, 420, 1300 };
    static readonly int[] EnemyAttack = { 10, 12, 7, 18, 20 };
    static readonly float[] EnemyRange = { 1.5f, 5.5f, 1.4f, 1.8f, 2.2f };
    static readonly float[] EnemyInterval = { 1f, 1.6f, 0.6f, 1.8f, 1.8f };
    static readonly float[] EnemySpeed = { 2.5f, 2.2f, 5f, 1.3f, 1.5f };
    static readonly float[] EnemySize = { 1f, 0.85f, 0.65f, 1.5f, 2.3f };
    static readonly Color[] EnemyColor =
    {
        new Color(0.13f, 0.11f, 0.2f), new Color(0.12f, 0.2f, 0.3f), new Color(0.3f, 0.12f, 0.2f), new Color(0.1f, 0.1f, 0.11f), Color.black, // 보스는 맵마다 다르다
    };

    public bool isFairy;
    public Transform body;
    public Transform healthBar;
    public Transform healthFill;
    public Projectile arrow;
    public Projectile stardust;
    public DamageNumber damageNumber;

    [Header("이펙트")]
    public GameObject meleeHit;
    public GameObject arrowHit;
    public GameObject heavyHit;
    public GameObject fallPoof;
    public GameObject slamDust;

    public Role Role { get; private set; }
    public int Health { get; private set; }
    public float HealthRatio => (float)Health / maxHealth;
    public Vector3 Rally { get; private set; } // 싸울 상대가 없을 때 가서 서는 자리
    public ConstellationView Constellation { get; private set; }
    public Vector3 Center => transform.position + Vector3.up * (0.5f * transform.localScale.y);

    Vector3 InFront => Center - Camera.main.transform.forward * transform.localScale.y; // 몸에 파묻히지 않게 카메라 쪽으로 꺼낸 자리

    int maxHealth;
    int attack;
    float range;
    float interval;
    bool shoots;
    int coins; // 쓰러뜨리면 주는 코인
    NavMeshAgent agent;
    float nextAttack;
    float nextFlash, nextHitBurst;
    Color bodyColor;
    Coroutine flinch;

    public static float Speed(EnemyKind kind) => EnemySpeed[(int)kind];

    public static IEnumerable<Unit> Alive(bool fairies) => alive.Where(u => u.isFairy == fairies);

    void OnEnable() => alive.Add(this);

    void OnDisable() => alive.Remove(this);

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.avoidancePriority = alive.Count % 100; // 저마다 달라야 좁은 틈에서 서로 양보하다 멈추지 않는다
        Rally = transform.position;
    }

    // 걸음 빠르기를 조금씩 달리해서 발맞춰 걷는 것처럼 보이지 않게 한다
    public void Head(Vector3 place)
    {
        Rally = place;
        agent.speed = UnityEngine.Random.Range(2.3f, 2.8f);
    }

    // 전장의 다른 자리로 한 번에 옮긴다
    public void Shift(float x)
    {
        Rally += Vector3.right * x;
        if (agent.enabled) agent.Warp(transform.position + Vector3.right * x);
        else transform.position += Vector3.right * x; // 쓰러져 있을 때
    }

    public void Setup(FairyData fairy)
    {
        Role = fairy.role;
        Health = maxHealth = fairy.Health;
        attack = fairy.Attack;
        name = fairy.name;
        Skill = Skills.Find(fairy.skill);
        range = RoleRange[(int)Role];
        interval = RoleInterval[(int)Role];
        shoots = Role == Role.Ranged || Role == Role.Healer;
        agent.acceleration = 9f; // 모퉁이를 둥글게 돈다

        Paint(Skills.RoleColors[(int)Role]);

        Constellation = GetComponentInChildren<ConstellationView>();
        Constellation.transform.localPosition = Vector3.up * 2.1f; // 체력 막대를 가리지 않고 화면 위로 잘리지 않게
        Constellation.transform.localScale = Vector3.one * 0.6f;
        Constellation.Draw(fairy.constellation, fairy.lineColor);
        Constellation.gameObject.SetActive(false);
    }

    public void Setup(EnemyKind kind, float power, int map = 0)
    {
        int i = (int)kind;
        Health = maxHealth = Mathf.RoundToInt(EnemyHealth[i] * power);
        attack = Mathf.RoundToInt(EnemyAttack[i] * power);
        range = EnemyRange[i];
        interval = EnemyInterval[i];
        shoots = kind == EnemyKind.Ranged;
        coins = Economy.Kill(kind, power);
        agent.speed = EnemySpeed[i];
        transform.localScale = Vector3.one * EnemySize[i];
        Paint(EnemyColor[i]);
        if (kind == EnemyKind.Boss) StartBoss(map, power);
    }

    void Paint(Color color)
    {
        bodyColor = color;
        Skills.PaintBody(body, color);
    }

    void Update()
    {
        var target = (IsHealer ? MostWounded(HealBelow) : null) ?? (isFairy ? null : Taunter) ?? Nearest();
        if (Time.time < stunnedUntil)
        {
            agent.ResetPath();
            return;
        }
        if (target == null)
        {
            agent.stoppingDistance = 0.1f;
            agent.SetDestination(Rally);
            return;
        }
        if (isBoss && ActAsBoss(target)) return;

        if (Distance(target) > range)
        {
            if (isFairy && !target.isFairy && transform.position.x < Rally.x - 0.5f && Alive(true).All(u => u.Distance(target) > ChargeRange))
            {
                agent.stoppingDistance = 0.1f;
                agent.SetDestination(Rally);
                return;
            }
            if (isFairy && shoots && Cover.FindSpot(transform.position, target.transform.position, range * 0.95f, out var spot))
            {
                agent.stoppingDistance = 0.1f;
                agent.SetDestination(spot);
                return;
            }
            agent.stoppingDistance = range * 0.9f;
            agent.SetDestination(target.transform.position);
            return;
        }

        agent.ResetPath();
        if (target != this)
        {
            var facing = Quaternion.LookRotation(target.transform.position - transform.position);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, 540f * Time.deltaTime);
        }
        if (Time.time < nextAttack) return;
        nextAttack = Time.time + Interval;
        StartCoroutine(shoots ? Shoot(target) : Strike(target));
    }

    void LateUpdate() => healthBar.rotation = Camera.main.transform.rotation;

    bool IsTank => isFairy && Role == Role.Tank;
    bool IsHealer => isFairy && Role == Role.Healer;

    Unit Nearest() => Alive(!isFairy).OrderBy(Distance).FirstOrDefault();

    Unit MostWounded(float below) => Alive(true).Where(u => u.Health < u.maxHealth * below).OrderBy(u => (float)u.Health / u.maxHealth).FirstOrDefault();

    // 덩치가 큰 상대와는 몸이 겹치지 않게 그만큼 떨어져서 싸운다
    float Distance(Unit other) => Vector3.Distance(transform.position, other.transform.position)
        - Mathf.Max(0f, transform.localScale.x - 1f) * 0.5f - Mathf.Max(0f, other.transform.localScale.x - 1f) * 0.5f;

    // 몸을 뒤로 뺐다가 들이받고 제자리로 돌아온다
    IEnumerator Strike(Unit target)
    {
        yield return Slide(0f, -0.3f, 0.12f);
        yield return Slide(-0.3f, 0.65f, 0.07f);
        if (target != null && target.enabled)
        {
            target.Push((target.transform.position - transform.position).normalized * (IsTank ? TankPush : MeleePush));
            target.TakeDamage(Power, this);
            if (Time.time < flurryUntil) Sweep(target);
            yield return new WaitForSeconds(HitStop);
        }
        yield return Slide(0.65f, 0f, 0.2f);
    }

    // 몸을 뒤로 젖혔다가 화살이나 별가루를 날린다
    IEnumerator Shoot(Unit target)
    {
        yield return Slide(0f, -0.2f, 0.18f);
        var shot = Instantiate(IsHealer ? stardust : arrow, Center + transform.forward * 0.3f, transform.rotation);
        if (target.isFairy == isFairy) shot.Launch(target, u =>
        {
            u.Heal(Mathf.RoundToInt(Power * HealPower));
            u.RisingStars(3);
        });
        else shot.Launch(target, u => u.TakeDamage(Power, this));
        yield return Slide(-0.2f, 0f, 0.15f);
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

    void Push(Vector3 offset)
    {
        if (!isBoss) StartCoroutine(PushBack(offset)); // 보스는 밀리지 않는다
    }

    IEnumerator PushBack(Vector3 offset)
    {
        for (float t = 0f; t < 0.15f; t += Time.deltaTime)
        {
            agent.Move(offset * (Time.deltaTime / 0.15f));
            yield return null;
        }
    }

    void TakeDamage(int damage, Unit from = null, bool heavy = false)
    {
        if (isFairy && from != null && Cover.Between(transform.position, from.transform.position)) damage = Mathf.CeilToInt(damage * Cover.DamageTaken);
        if (Time.time < guardedUntil && guardian.enabled)
        {
            guardian.TakeDamage(damage, from, heavy);
            return;
        }
        if (Time.time < markedUntil) damage = Mathf.CeilToInt(damage * MarkTaken);
        if (Time.time < sturdyUntil) damage = Mathf.CeilToInt(damage * SturdyTaken);
        if (IsTank) damage = Mathf.CeilToInt(damage * TankBlock);
        if (Time.time < shieldUntil) damage = Mathf.CeilToInt(damage * ShieldTaken);
        SetHealth(Health - damage);
        if (heavy) CameraFollow.Shake(HeavyShake);
        bool byArrow = from == null || from.isFairy && from.shoots;
        if (Time.time >= nextHitBurst) // 연달아 맞아도 이펙트가 몸을 가리지 않게
        {
            nextHitBurst = Time.time + HitBurstEvery;
            Burst(heavy ? heavyHit : byArrow ? arrowHit : meleeHit, InFront);
        }
        if (!isFairy) Instantiate(damageNumber).Show(InFront, damage, heavy);
        if (Health <= 0)
        {
            Fall(from, heavy);
            return;
        }
        if (heavy || Time.time >= nextFlash) StartCoroutine(Flash(heavy));
        if (flinch != null) StopCoroutine(flinch);
        flinch = StartCoroutine(Flinch(heavy));
        RageIfHurt();
    }

    void Heal(int amount) => SetHealth(Health + amount);

    public void HealRatio(float ratio) => Heal(Mathf.CeilToInt(maxHealth * ratio));

    // 쓰러진 요정이 대형의 제자리에서 다시 일어난다
    public void Revive(Vector3 place, float ratio)
    {
        StopAllCoroutines();
        Skills.PaintBody(body, bodyColor);
        transform.SetPositionAndRotation(place, Quaternion.Euler(0f, 90f, 0f));
        SetForward(0f);
        body.localRotation = Quaternion.identity;
        agent.enabled = true;
        healthBar.gameObject.SetActive(true);
        HealRatio(ratio);
        enabled = true;
        StartCoroutine(Rise());
        RisingStars(5);
    }

    IEnumerator Rise()
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.4f)
        {
            body.localScale = Vector3.one * Mathf.Sin(t * Mathf.PI * 0.5f);
            yield return null;
        }
        body.localScale = Vector3.one;
    }

    void SetHealth(int value)
    {
        Health = Mathf.Clamp(value, 0, maxHealth);
        healthFill.localScale = new Vector3(HealthRatio, 1f, 1f);
    }

    // 큰 몸에는 크게 터지되, 보스만큼 커지면 화면을 가리므로 끝을 둔다. 에셋 스토어의 이펙트는 깃허브에 없어서, 다른 컴퓨터에서는 비어 있을 수 있다
    void Burst(GameObject effect, Vector3 place, float size = 1f)
    {
        if (effect == null) return;
        Instantiate(effect, place, effect.transform.rotation).transform.localScale *= size * Mathf.Min(1.5f, transform.localScale.y);
    }

    IEnumerator Flash(bool heavy)
    {
        nextFlash = Time.time + FlashEvery;
        Skills.PaintBody(body, Color.Lerp(bodyColor, Color.white, heavy ? HeavyFlash : HitFlash));
        yield return new WaitForSeconds(FlashSeconds);
        Skills.PaintBody(body, bodyColor);
    }

    // 맞는 순간 확 찌그러진 채로 멈칫했다가 펴진다
    IEnumerator Flinch(bool heavy)
    {
        float hold = heavy ? HeavyStop : HitStop;
        for (float t = -hold / 0.15f; t < 1f && !casting; t += Time.deltaTime / 0.15f) // 특기를 쓰는 몸짓은 건드리지 않는다
        {
            float squash = (heavy ? HeavySquash : HitSquash) * (1f - Mathf.Clamp01(t));
            body.localScale = new Vector3(1f + squash, 1f - squash, 1f + squash);
            body.localRotation = Quaternion.Euler(-(heavy ? HeavyTilt : HitTilt) * (1f - Mathf.Clamp01(t)), 0f, 0f);
            yield return null;
        }
        body.localRotation = Quaternion.identity;
        if (!casting) body.localScale = Vector3.one;
    }

    void Fall(Unit from, bool heavy)
    {
        if (!isFairy)
        {
            Battle.Earn(coins);
            Burst(fallPoof, Center);
            CameraFollow.Shake(FallShake);
        }
        if (isBoss) Battle.bossFell = true;
        if (!isFairy) PassMark();
        body.localPosition = Vector3.zero;
        StopAllCoroutines();
        ClearMarks();
        enabled = false; // 살아 있는 목록에서 빠져서 더는 표적이 되지 않는다
        agent.enabled = false;
        healthBar.gameObject.SetActive(false);
        body.localScale = Vector3.one;
        StartCoroutine(Flash(true));
        StartCoroutine(Topple());
        if (isFairy || isBoss) return;
        var away = from != null ? transform.position - from.transform.position : -transform.forward;
        away.y = 0f;
        StartCoroutine(Fling(away.normalized * (heavy ? HeavyFling : HitFling)));
    }

    // 맞은 쪽 반대로 붕 떠서 날아간다
    IEnumerator Fling(Vector3 offset)
    {
        var start = transform.position;
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.4f)
        {
            transform.position = start + offset * (1f - (1f - t) * (1f - t)) + Vector3.up * (0.9f * Mathf.Sin(t * Mathf.PI));
            yield return null;
        }
        transform.position = start + offset;
    }

    IEnumerator Topple()
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.45f)
        {
            body.localRotation = Quaternion.Euler(-88f * t * t, 0f, 0f);
            yield return null;
        }
        body.localRotation = Quaternion.Euler(-88f, 0f, 0f);
        Burst(slamDust, transform.position + Vector3.up * 0.1f, 0.35f); // 바닥에 닿는 먼지
        if (isFairy) yield break;

        // 쓰러진 적은 바닥으로 스며들어 사라진다
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.8f)
        {
            body.localScale = new Vector3(1f + t * 0.3f, 1f + t * 0.3f, 1f - t);
            yield return null;
        }
        Destroy(gameObject);
    }
}
