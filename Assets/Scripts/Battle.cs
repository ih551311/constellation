using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 웨이브 하나나 끝없는 모드를 진행한다. 대형을 갖춰 걸어가고, 적 무리를 만나 싸우기를 되풀이한다.
public class Battle : MonoBehaviour
{
    // 탱커, 근접, 원거리, 회복이 서는 앞뒤 자리 (임시 값)
    static readonly float[] RoleDepth = { -0.2f, -1f, -2.9f, -3.7f };
    // 돌담이 놓인 좌우 자리. 앞줄은 탱커와 근접, 뒷줄은 원거리와 회복이 쓴다
    static readonly float[] FrontWalls = { -1.5f, 1.5f };
    static readonly float[] BackWalls = { -3f, 0f, 3f };
    public const float GroupGap = 8f;      // 적 무리마다 앞으로 걸어가는 거리
    const float EnemyDistance = 7f; // 요정이 다음 자리에 닿을 때쯤 적이 이만큼 앞까지 와 있다
    const float MarchSeconds = 2.4f; // 다음 자리까지 걸어가는 데 걸리는 시간
    const float GroupHeal = 0.15f;  // 무리를 물리칠 때마다 회복하는 체력 비율 (임시 값)
    const float ReviveHealth = 0.3f; // 다시 일어날 때의 체력 비율 (임시 값)
    const float HoverPixels = 70f;  // 1080p 기준

    const float RetreatSeconds = 3f; // 쓰러진 요정이 있으면 이 안에 한 번 더 눌러야 돌아간다

    const float DarkSeconds = 0.4f;
    const float FastSpeed = 2f;

    public static int wave = 1; // 웨이브 고르기에서 고른 웨이브
    public static bool endless;
    public static int[] squad; // 출전 편성에서 고른 요정의 번호
    public static int[] guarded = new int[0]; // 보석으로 지키기로 한 요정의 번호
    public static bool bossFell;
    static bool fast; // 2배속. 게임을 끄기 전까지는 다음 출전에도 이어진다

    public Unit fairyPrefab;
    public Unit enemyPrefab;
    public Unit bossPrefab;
    public Text progress;
    public Slider journey; // 스테이지 10개 가운데 어디까지 왔는지
    public Transform flag; // 끝없는 모드의 최고 기록 자리
    public BattleMap[] maps; // 구름 위, 달, 외계 행성, 은하 끝
    public Renderer ground;
    public Light sun;
    public Image dark;     // 처음 자리로 돌아갈 때 화면을 가린다
    public Text coinCount;
    public GameObject progressPanel; // 결과가 나오면 숨긴다
    public GameObject coinPanel;
    public Button retreat;
    public GameObject retreatLabel;
    public Text retreatSureLabel;
    public Button speed;
    public Text speedLabel;
    public Button pause;
    public GameObject pausePanel;
    public Button resume;
    public SkillDeck deck;
    public BossBar[] bossBars; // 20-10에는 보스가 둘이다
    public GameObject result;
    public Text resultTitle;
    public Text resultReached;
    public Text resultKept;
    public Text resultLost;
    public Text resultCoins;
    public Button again;
    public Button lobby;

    static int earned; // 이번 출전에서 번 코인

    bool clean; // 아직 아무도 쓰러지지 않았다
    SaveData save;
    int groups; // 스테이지 하나에 나오는 무리 수
    int firstStage; // 지난번에 돌아온 스테이지부터 이어서 한다
    int stage;
    int best; // 출전하기 전의 최고 기록
    int cleared; // 이번 스테이지 묶음에서 물리친 무리 수
    float retreatUntil; // 이때까지 한 번 더 누르면 돌아간다
    readonly List<Unit> team = new List<Unit>();
    readonly Dictionary<Unit, FairyData> fairyOf = new Dictionary<Unit, FairyData>();

    void Start()
    {
        save = SaveData.Load();
        earned = 0;
        bossFell = false;
        result.SetActive(false); // 에디터에서 켜 둔 채 저장했어도
        HideBossBars();
        Pause(false);
        dark.canvasRenderer.SetAlpha(0f);
        best = save.bestStage;
        groups = Stages.Groups(endless ? 1 : wave);
        ShowMap(endless ? 1 : wave);
        PlaceFlag(0);
        firstStage = endless ? 1 : save.ResumeStage(wave);
        clean = firstStage == 1; // 이어서 하면 처음부터 깬 것이 아니다
        cleared = (firstStage - 1) * groups;
        journey.value = Progress;
        Camera.main.transform.position += Vector3.right * (cleared * GroupGap);
        foreach (var sameRole in Team().GroupBy(f => f.role))
        {
            var fairies = sameRole.ToList();
            for (int i = 0; i < fairies.Count; i++)
            {
                float side = (i - (fairies.Count - 1) / 2f) * 1.3f;
                var place = new Vector3(cleared * GroupGap + RoleDepth[(int)sameRole.Key], 0f, side);
                var unit = Instantiate(fairyPrefab, place, Quaternion.Euler(0f, 90f, 0f));
                unit.Setup(fairies[i]);
                fairyOf[unit] = fairies[i];
                team.Add(unit);
            }
        }
        retreat.onClick.AddListener(Retreat);
        speed.onClick.AddListener(() => { fast = !fast; Pause(false); });
        pause.onClick.AddListener(() => Pause(true));
        resume.onClick.AddListener(() => Pause(false));
        again.onClick.AddListener(() => MainMenu.Open(MainMenu.Page.Waves));
        lobby.onClick.AddListener(() => MainMenu.Open(MainMenu.Page.Lobby));
        StartCoroutine(Advance());
    }

    float Progress => (float)cleared / (groups * Stages.PerWave);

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
        float front = cleared * GroupGap;
        for (stage = firstStage; endless || stage <= Stages.PerWave; stage++)
        {
            int part = (stage - 1) % Stages.PerWave + 1; // 웨이브 안에서 몇 번째 스테이지인지
            int lap = (stage - 1) / Stages.PerWave;
            int now = endless ? lap % Stages.WaveCount + 1 : wave;
            if (part == 1 && lap > 0)
            {
                groups = Stages.Groups(now);
                yield return GoBack(lap, front, now);
                front = 0f;
            }

            if (endless && stage > save.bestStage)
            {
                save.bestStage = stage; // 도중에 게임을 꺼도 기록은 남는다
                save.Save();
            }

            for (int group = 1; group <= groups; group++)
            {
                cleared = (part - 1) * groups + group - 1;
                progress.text = (endless ? $"끝없는 모드 {stage}" : $"스테이지 {Stages.Label(wave, stage)}") + (Stages.HasBoss(now, part, group) ? "   보스" : "");
                front += GroupGap;
                SpreadOut(front);
                Spawn(Stages.Enemies(now, part, group), endless ? Stages.EndlessPower(stage) : Stages.Power(wave, stage), front + EnemyDistance, Stages.Map(now)); // 걸어가는 동안 적도 다가온다
                yield return null; // 적이 목록에 들어갈 때까지
                while (Unit.Alive(false).Any() && Unit.Alive(true).Any()) yield return null;

                if (!Unit.Alive(true).Any())
                {
                    retreat.interactable = false;
                    yield return new WaitForSeconds(1.2f); // 마지막 요정이 쓰러지는 것을 보여준다
                    if (!endless) save.SetResumeStage(wave, 1);
                    Finish("모두 쓰러졌어요", team);
                    yield break;
                }
                foreach (var unit in Unit.Alive(true)) unit.HealRatio(GroupHeal);
            }

            cleared++;
            Earn(Economy.StageClear(part, endless ? lap + 1 : wave));
            if (team.Any(u => !u.enabled)) clean = false;
            foreach (var unit in team.Where(u => !u.enabled))
                unit.Revive(unit.Rally, ReviveHealth);
        }

        stage = Stages.PerWave;
        string opened = wave == Stages.WaveCount ? "모든 스테이지를 깼어요. 업데이트 준비 중이에요"
            : wave <= save.clearedBundles ? ""
            : wave == 1 ? "다음 스테이지와 끝없는 모드가 열렸어요"
            : Stages.Map(wave + 1) != Stages.Map(wave) ? $"{Stages.MapNames[Stages.Map(wave + 1)]} 맵이 열렸어요" : "다음 스테이지가 열렸어요";
        save.SetResumeStage(wave, 1);
        save.clearedBundles = Mathf.Max(save.clearedBundles, wave);
        if (clean) save.cleanClears++;
        retreat.interactable = false;
        yield return new WaitForSeconds(1.2f);
        Finish($"{Stages.Label(wave, Stages.PerWave)} 완료", Enumerable.Empty<Unit>(), opened);
    }

    // 끝없는 모드: 화면이 어두운 사이에 팀을 전장의 처음 자리로 옮긴다
    IEnumerator GoBack(int lap, float walked, int next)
    {
        dark.CrossFadeAlpha(1f, DarkSeconds, false);
        yield return new WaitForSeconds(DarkSeconds);
        foreach (var shot in FindObjectsByType<Projectile>(FindObjectsSortMode.None)) Destroy(shot.gameObject); // 두고 가면 팀을 쫓아온다
        foreach (var unit in team) unit.Shift(-walked);
        Camera.main.transform.position += Vector3.left * walked;
        ShowMap(next);
        PlaceFlag(lap);
        cleared = 0;
        journey.value = 0f;
        dark.CrossFadeAlpha(0f, DarkSeconds, false);
    }

    void ShowMap(int shown)
    {
        var map = maps[Stages.Map(shown)];
        foreach (var other in maps) if (other != map) other.Hide();
        map.Show(ground, sun);
    }

    // 최고 기록 스테이지가 끝나는 자리에 세운다. 지나가면 새 기록이다
    void PlaceFlag(int lap)
    {
        flag.gameObject.SetActive(endless && best > 0 && best / Stages.PerWave == lap);
        var place = flag.position;
        place.x = (best % Stages.PerWave * groups + 0.5f) * GroupGap;
        flag.position = place;
    }

    // 살아 있는 요정은 지키고, 그때 쓰러져 있던 요정은 사라진다. 끝없는 모드에서는 모두 돌아온다
    void Retreat()
    {
        if (Time.unscaledTime >= retreatUntil && Left().Any())
        {
            retreatUntil = Time.unscaledTime + RetreatSeconds;
            return;
        }
        StopAllCoroutines();
        if (!endless) save.SetResumeStage(wave, stage);
        Finish("돌아왔어요", Left(), endless || stage == 1 ? "" : $"다음에는 {Stages.Label(wave, stage)}부터 이어 가요");
    }

    // 지금 돌아가면 사라지는 요정
    IEnumerable<Unit> Left() => endless ? Enumerable.Empty<Unit>() : team.Where(u => !u.enabled && !IsGuarded(u));

    bool IsGuarded(Unit unit) => guarded.Contains(save.fairies.IndexOf(fairyOf[unit]));

    void Pause(bool on)
    {
        pausePanel.SetActive(on);
        Time.timeScale = on ? 0f : fast ? FastSpeed : 1f;
        speedLabel.text = fast ? "2배" : "1배";
    }

    void Finish(string title, IEnumerable<Unit> lostUnits, string note = "")
    {
        Time.timeScale = 0f;
        if (endless) lostUnits = Enumerable.Empty<Unit>();
        var lost = lostUnits.Where(u => !IsGuarded(u)).Select(u => fairyOf[u]).ToList();
        var kept = team.Select(u => fairyOf[u]).Except(lost);
        save.fairies.RemoveAll(lost.Contains);
        save.coins += earned;
        if (bossFell) save.bossKills++;
        if (note == "") note = $"{(endless ? $"스테이지 {stage}" : Stages.Label(wave, stage))}까지 갔어요";
        if (endless) note = stage > best ? $"새 기록, {note}" : $"{note} (최고 기록 {best})";
        save.Save();

        dark.gameObject.SetActive(false);
        progressPanel.SetActive(false);
        coinPanel.SetActive(false);
        resultCoins.text = earned.ToString("N0");
        retreat.gameObject.SetActive(false);
        speed.gameObject.SetActive(false);
        pause.gameObject.SetActive(false);
        pausePanel.SetActive(false); // 끝나는 순간에 멈췄더라도
        deck.gameObject.SetActive(false);
        HideBossBars();
        resultTitle.text = title;
        resultReached.text = note;
        resultKept.text = Names(kept);
        resultLost.text = Names(lost);
        result.SetActive(true);
    }

    void HideBossBars()
    {
        foreach (var bar in bossBars) bar.gameObject.SetActive(false);
    }

    public static void Earn(int coins) => earned += coins;

    static string Names(IEnumerable<FairyData> fairies)
    {
        string names = string.Join(", ", fairies.Select(f => f.name));
        return names == "" ? "없어요" : names;
    }

    // 저마다 다른 담 뒤로 보낸다. 무리마다 길을 새로 고르되, 반대쪽 끝까지 가로지르지는 않는다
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

    void Spawn(EnemyKind[] kinds, float power, float x, int map)
    {
        int bosses = 0;
        // 단단한 적과 근접형이 앞, 원거리형이 뒤에 오도록 세운다
        var order = kinds.OrderBy(k => k == EnemyKind.Ranged).ToArray();
        for (int i = 0; i < order.Length; i++)
        {
            int row = i / 3, inRow = Mathf.Min(3, order.Length - row * 3);
            var place = new Vector3(x + row * 1.8f + Unit.Speed(order[i]) * MarchSeconds, 0f, (i % 3 - (inRow - 1) / 2f) * 1.9f);
            bool boss = order[i] == EnemyKind.Boss;
            var enemy = Instantiate(boss ? bossPrefab : enemyPrefab, place, Quaternion.Euler(0f, -90f, 0f));
            enemy.Setup(order[i], power, map);
            if (boss) bossBars[bosses++].Show(enemy, Stages.MapNames[map] + " 보스");
        }
    }

    void Update()
    {
        coinCount.text = earned.ToString("N0");
        if (result.activeSelf) return;
        journey.value = Mathf.MoveTowards(journey.value, Progress, Time.deltaTime * 0.05f);
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Pause(!pausePanel.activeSelf);
        bool sure = Time.unscaledTime < retreatUntil && Left().Any();
        retreatLabel.SetActive(!sure);
        retreatSureLabel.gameObject.SetActive(sure);
        if (sure) retreatSureLabel.text = $"{Left().Count()}명 두고 돌아가기";
        if (Mouse.current == null || pausePanel.activeSelf) return;
        Vector2 cursor = Mouse.current.position.ReadValue();
        float reach = HoverPixels * Screen.height / 1080f;
        float Gap(Unit u) => Vector2.Distance(cursor, Camera.main.WorldToScreenPoint(u.Center));

        var hovered = team.Where(u => u.enabled && Gap(u) < reach).OrderBy(Gap).FirstOrDefault();
        foreach (var unit in team) unit.Constellation.gameObject.SetActive(unit == hovered);
    }
}
