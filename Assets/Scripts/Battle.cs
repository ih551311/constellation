using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 묶음 하나를 진행한다. 대형을 갖춰 걸어가고, 적 무리를 만나 싸우기를 되풀이한다.
public class Battle : MonoBehaviour
{
    // 탱커, 근접, 원거리, 회복이 서는 앞뒤 자리 (임시 값)
    static readonly float[] RoleDepth = { -0.2f, -1f, -2.9f, -3.7f };
    // 돌담이 놓인 좌우 자리. 앞줄은 탱커와 근접, 뒷줄은 원거리와 회복이 쓴다
    static readonly float[] FrontWalls = { -1.5f, 1.5f };
    static readonly float[] BackWalls = { -3f, 0f, 3f };
    public const float WaveGap = 8f;       // 웨이브마다 앞으로 걸어가는 거리
    const float EnemyDistance = 7f; // 요정이 다음 자리에 닿을 때쯤 적이 이만큼 앞까지 와 있다
    const float MarchSeconds = 2.4f; // 다음 자리까지 걸어가는 데 걸리는 시간
    const float WaveHeal = 0.15f;   // 웨이브를 끝낼 때마다 회복하는 체력 비율 (임시 값)
    const float ReviveHealth = 0.3f; // 다시 일어날 때의 체력 비율 (임시 값)
    const float HoverPixels = 70f;  // 1080p 기준

    const float RetreatSeconds = 3f; // 이 안에 한 번 더 눌러야 후퇴한다

    public static int[] squad; // 출전 편성에서 고른 요정의 번호
    public static int[] guarded = new int[0]; // 보석으로 지키기로 한 요정의 번호
    public static bool bossFell;

    public Unit fairyPrefab;
    public Unit enemyPrefab;
    public Unit bossPrefab;
    public Text progress;
    public Text coinCount;
    public GameObject progressPanel; // 결과가 나오면 숨긴다
    public GameObject coinPanel;
    public Button retreat;
    public GameObject retreatLabel;
    public GameObject retreatSureLabel;
    public Button pause;
    public GameObject pausePanel;
    public Button resume;
    public SkillDeck deck;
    public GameObject result;
    public Text resultTitle;
    public Text resultReached;
    public Text resultKept;
    public Text resultLost;
    public Text resultCoins;
    public Button again;
    public Button lobby;

    static int earned; // 이번 출전에서 번 코인

    bool clean = true; // 아직 아무도 쓰러지지 않았다
    SaveData save;
    int stage;
    float retreatUntil; // 이때까지 한 번 더 누르면 후퇴한다
    readonly List<Unit> team = new List<Unit>();
    readonly Dictionary<Unit, FairyData> fairyOf = new Dictionary<Unit, FairyData>();

    void Start()
    {
        save = SaveData.Load();
        earned = 0;
        bossFell = false;
        result.SetActive(false); // 에디터에서 켜 둔 채 저장했어도
        Pause(false);
        foreach (var sameRole in Team().GroupBy(f => f.role))
        {
            var fairies = sameRole.ToList();
            for (int i = 0; i < fairies.Count; i++)
            {
                float side = (i - (fairies.Count - 1) / 2f) * 1.3f;
                var place = new Vector3(RoleDepth[(int)sameRole.Key], 0f, side);
                var unit = Instantiate(fairyPrefab, place, Quaternion.Euler(0f, 90f, 0f));
                unit.Setup(fairies[i]);
                fairyOf[unit] = fairies[i];
                team.Add(unit);
            }
        }
        retreat.onClick.AddListener(Retreat);
        pause.onClick.AddListener(() => Pause(true));
        resume.onClick.AddListener(() => Pause(false));
        again.onClick.AddListener(() => MainMenu.Open(MainMenu.Page.Squad));
        lobby.onClick.AddListener(() => MainMenu.Open(MainMenu.Page.Lobby));
        StartCoroutine(Advance());
    }

    IEnumerable<FairyData> Team() => squad != null ? squad.Select(i => save.fairies[i]) : TestTeam();

    // 유니티에서 전투 씬만 바로 재생했을 때: 역할마다 마지막에 만든 요정이 나가고, 없는 역할은 시험용 요정이 채운다
    IEnumerable<FairyData> TestTeam()
    {
        foreach (Role role in Enum.GetValues(typeof(Role)))
        {
            var fairy = save.fairies.LastOrDefault(f => f.role == role);
            if (fairy == null)
            {
                fairy = FairyData.Roll(new StarPhoto(), role);
                fairy.name = "시험용 " + Skills.RoleNames[(int)role];
            }
            yield return fairy;
        }
    }

    IEnumerator Advance()
    {
        float front = 0f;
        for (stage = 1; stage <= Stages.Count; stage++)
        {
            for (int wave = 1; wave <= Stages.WaveCount(stage); wave++)
            {
                progress.text = $"스테이지 {stage}    " + (Stages.HasBoss(stage, wave) ? "보스" : $"{wave} / {Stages.WaveCount(stage)}");
                front += WaveGap;
                SpreadOut(front);
                Spawn(Stages.Enemies(stage, wave), stage, front + EnemyDistance); // 걸어가는 동안 적도 다가온다
                yield return null; // 적이 목록에 들어갈 때까지
                while (Unit.Alive(false).Any() && Unit.Alive(true).Any()) yield return null;

                if (!Unit.Alive(true).Any())
                {
                    retreat.interactable = false;
                    yield return new WaitForSeconds(1.2f); // 마지막 요정이 쓰러지는 것을 보여준다
                    earned = 0; // 지면 코인도 잃는다
                    Finish("모두 쓰러졌어요", team);
                    yield break;
                }
                foreach (var unit in Unit.Alive(true)) unit.HealRatio(WaveHeal);
            }

            Earn(Economy.StageClear(stage));
            if (team.Any(u => !u.enabled)) clean = false;
            foreach (var unit in team.Where(u => !u.enabled))
                unit.Revive(unit.Rally, ReviveHealth);
        }

        stage = Stages.Count;
        save.clearedBundles = Mathf.Max(save.clearedBundles, 1);
        if (clean) save.cleanClears++;
        retreat.interactable = false;
        yield return new WaitForSeconds(1.2f);
        Finish("첫째 묶음을 깼어요", Enumerable.Empty<Unit>());
    }

    // 살아 있는 요정은 지키고, 그때 쓰러져 있던 요정은 사라진다
    void Retreat()
    {
        if (Time.time >= retreatUntil)
        {
            retreatUntil = Time.time + RetreatSeconds;
            return;
        }
        StopAllCoroutines();
        Finish("후퇴했어요", team.Where(u => !u.enabled));
    }

    void Pause(bool on)
    {
        pausePanel.SetActive(on);
        Time.timeScale = on ? 0f : 1f;
    }

    void Finish(string title, IEnumerable<Unit> lostUnits)
    {
        Time.timeScale = 0f;
        var lost = lostUnits.Select(u => fairyOf[u]).Where(f => !guarded.Contains(save.fairies.IndexOf(f))).ToList();
        var kept = team.Select(u => fairyOf[u]).Except(lost);
        save.fairies.RemoveAll(lost.Contains);
        save.coins += earned;
        if (bossFell) save.bossKills++;
        save.Save();

        progressPanel.SetActive(false);
        coinPanel.SetActive(false);
        resultCoins.text = earned.ToString("N0");
        retreat.gameObject.SetActive(false);
        pause.gameObject.SetActive(false);
        pausePanel.SetActive(false); // 끝나는 순간에 멈췄더라도
        deck.gameObject.SetActive(false);
        resultTitle.text = title;
        resultReached.text = $"스테이지 {stage}까지 갔어요";
        resultKept.text = Names(kept);
        resultLost.text = Names(lost);
        result.SetActive(true);
    }

    public static void Earn(int coins) => earned += coins;

    static string Names(IEnumerable<FairyData> fairies)
    {
        string names = string.Join(", ", fairies.Select(f => f.name));
        return names == "" ? "없어요" : names;
    }

    // 저마다 다른 담 뒤로 보낸다. 웨이브마다 길을 새로 고르되, 반대쪽 끝까지 가로지르지는 않는다
    void SpreadOut(float front)
    {
        foreach (var row in team.GroupBy(u => u.Role == Role.Ranged || u.Role == Role.Healer))
        {
            var walls = row.Key ? BackWalls : FrontWalls;
            int count = row.Count(), perWall = (count + walls.Length - 1) / walls.Length;
            float middle = row.Average(u => u.Rally.z);
            var lanes = walls.SelectMany(z => Enumerable.Range(0, perWall).Select(i => z + (i - (perWall - 1) / 2f) * 3f / perWall))
                .OrderBy(z => UnityEngine.Random.value + (Mathf.Abs(z - middle) > 4f ? 1f : 0f)).Take(count).OrderBy(z => z).ToList();
            var units = row.OrderBy(u => u.Rally.z + UnityEngine.Random.Range(-1.5f, 1.5f)).ToList();
            for (int i = 0; i < count; i++)
                units[i].Head(new Vector3(front + RoleDepth[(int)units[i].Role], 0f, lanes[i] + UnityEngine.Random.Range(-0.3f, 0.3f)));
        }
    }

    void Spawn(EnemyKind[] kinds, int stage, float x)
    {
        // 단단한 적과 근접형이 앞, 원거리형이 뒤에 오도록 세운다
        var order = kinds.OrderBy(k => k == EnemyKind.Ranged).ToArray();
        for (int i = 0; i < order.Length; i++)
        {
            int row = i / 3, inRow = Mathf.Min(3, order.Length - row * 3);
            var place = new Vector3(x + row * 1.8f + Unit.Speed(order[i]) * MarchSeconds, 0f, (i % 3 - (inRow - 1) / 2f) * 1.9f);
            Instantiate(order[i] == EnemyKind.Boss ? bossPrefab : enemyPrefab, place, Quaternion.Euler(0f, -90f, 0f)).Setup(order[i], Stages.Power(stage));
        }
    }

    void Update()
    {
        coinCount.text = earned.ToString("N0");
        if (result.activeSelf) return;
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Pause(!pausePanel.activeSelf);
        bool sure = Time.time < retreatUntil;
        retreatLabel.SetActive(!sure);
        retreatSureLabel.SetActive(sure);
        if (Mouse.current == null || pausePanel.activeSelf) return;
        Vector2 cursor = Mouse.current.position.ReadValue();
        float reach = HoverPixels * Screen.height / 1080f;
        float Gap(Unit u) => Vector2.Distance(cursor, Camera.main.WorldToScreenPoint(u.Center));

        var hovered = team.Where(u => u.enabled && Gap(u) < reach).OrderBy(Gap).FirstOrDefault();
        foreach (var unit in team) unit.Constellation.gameObject.SetActive(unit == hovered);
    }
}
