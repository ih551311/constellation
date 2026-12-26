using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

// 별자리에서 요정이 태어나고, 도감 한 쪽에 역할과 이름을 적어 저장한다.
public class FairyBirth : MonoBehaviour
{
    public RectTransform page;
    public Button[] roles;
    public RectTransform ring;
    public RectTransform[] stamps;
    public GameObject prompt;
    public GameObject abilities;
    public Text stats;
    public Text skillName;
    public Text skillDescription;
    public InputField constellationName; // 요정도 이 이름으로 부른다
    public Button confirm;
    public FarewellPage farewell;

    Vector2 pagePlace;
    StarPhoto photo;
    SaveData save;
    FairyData fairy;
    Transform fairyBody;
    Vector3 fullBody;
    Color bodyColor = new Color(1f, 0.93f, 0.85f); // 역할을 고르기 전의 몸 색
    Coroutine dyeing;

    public void Open(StarPhoto source, GameObject body)
    {
        photo = source;
        save = SaveData.Load();
        pagePlace = page.anchoredPosition;
        page.anchoredPosition = pagePlace + Vector2.right * 1200f;
        gameObject.SetActive(true);

        // 에디터에서 켜 둔 채 저장했어도 처음에는 숨긴다
        ring.gameObject.SetActive(false);
        abilities.SetActive(false);
        farewell.gameObject.SetActive(false);
        prompt.SetActive(true);
        foreach (var stamp in stamps) stamp.gameObject.SetActive(false);

        for (int i = 0; i < roles.Length; i++)
        {
            var role = (Role)i;
            roles[i].onClick.AddListener(() => Choose(role));
        }
        foreach (int sign in Zodiac.Found(photo)) constellationName.text = Zodiac.All[sign].name; // 찾은 별자리의 이름을 미리 적어 준다
        confirm.onClick.AddListener(Confirm);
        farewell.Connect(save, Confirm);
        fairyBody = body.transform.Find("Body");
        fullBody = fairyBody.localScale;
        StartCoroutine(BeBorn(body.GetComponentInChildren<ConstellationView>(), fairyBody));
    }

    IEnumerator BeBorn(ConstellationView view, Transform body)
    {
        var eyes = body.Cast<Transform>().Where(part => part.name == "Eye").ToArray();
        Vector3 open = eyes[0].localScale, shut = Vector3.Scale(open, new Vector3(1.15f, 0.12f, 1f));
        foreach (var eye in eyes) eye.localScale = shut;

        Vector3 full = body.localScale;
        body.localScale = Vector3.zero;
        view.Draw(photo);
        yield return view.Trace();
        yield return new WaitForSeconds(0.3f);
        yield return Shape(view, body, full);

        // 눈을 뜨고, 자기를 만든 별자리를 올려다본다
        yield return new WaitForSeconds(0.25f);
        yield return Ease(0.12f, t => { foreach (var eye in eyes) eye.localScale = Vector3.Lerp(shut, open, t); });
        yield return new WaitForSeconds(0.3f);
        yield return Ease(0.35f, t => body.localRotation = Quaternion.Euler(-26f * t, 0f, 0f));
        yield return new WaitForSeconds(0.4f);

        // 도감이 들어오는 쪽을 돌아본다
        StartCoroutine(Ease(0.4f, t => body.localRotation = Quaternion.Euler(-26f * (1f - t), -20f * t, 0f)));
        yield return Ease(0.45f, t => page.anchoredPosition = pagePlace + Vector2.right * (1200f * (1f - t)));
    }

    // 이은 별이 하나씩 떨어지고, 닿을 때마다 몸이 조금씩 빚어진다
    IEnumerator Shape(ConstellationView view, Transform body, Vector3 full)
    {
        var sources = view.StarPositions.ToArray();
        float gap = Mathf.Min(0.2f, 1.4f / sources.Length);
        int landed = 0;
        float size = 0f, dent = 0f;

        IEnumerator Fall(Vector3 from, float wait)
        {
            yield return new WaitForSeconds(wait);
            var star = Instantiate(view.starPrefab, from, view.transform.rotation).transform;
            star.localScale *= 1.5f;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.5f)
            {
                Vector3 place = Vector3.Lerp(from, body.position, t);
                place += view.transform.up * (Vector3.Dot(from - body.position, view.transform.up) * (t - t * t)); // 점점 빨리 떨어진다
                star.position = place;
                yield return null;
            }
            Destroy(star.gameObject);
            landed++;
            dent = 0.16f;
        }

        // 첫 별과 마지막 별은 뜸을 들인다
        for (int i = 0; i < sources.Length; i++)
            StartCoroutine(Fall(sources[i], gap * i + (i > 0 ? 0.35f : 0f) + (i > 1 && i == sources.Length - 1 ? 0.4f : 0f)));

        while (landed < sources.Length || dent > 0.005f)
        {
            float goal = landed == 0 ? 0f : Mathf.Lerp(0.35f, 1f, (float)landed / sources.Length);
            size = Mathf.Lerp(size, goal, 1f - Mathf.Exp(-16f * Time.deltaTime));
            dent *= Mathf.Exp(-9f * Time.deltaTime);
            body.localScale = Vector3.Scale(full, new Vector3(1f + dent * 0.6f, 1f - dent, 1f + dent * 0.6f)) * size;
            yield return null;
        }
        body.localScale = full;
    }

    // 빠르게 시작해서 천천히 멈춘다
    static IEnumerator Ease(float seconds, System.Action<float> move)
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / seconds)
        {
            move(1f - Mathf.Pow(1f - t, 3f));
            yield return null;
        }
        move(1f);
    }

    void Choose(Role role)
    {
        bool first = fairy == null;
        fairy = FairyData.Roll(photo, role);

        prompt.SetActive(false);
        if (dyeing != null) StopCoroutine(dyeing);
        dyeing = StartCoroutine(Dye(Skills.RoleColors[(int)role]));
        ring.gameObject.SetActive(true);
        ring.position = roles[(int)role].transform.position;
        var skill = Skills.Find(fairy.skill);
        stats.text = $"체력 {fairy.health}     공격력 {fairy.attack}";
        skillName.text = skill.name;
        skillDescription.text = skill.description;

        if (first) StartCoroutine(StampGrade()); // 등급은 역할을 바꿔도 그대로라서 한 번만 찍는다
    }

    // 몸을 한 번 움츠렸다 펴며 역할의 색으로 물든다
    IEnumerator Dye(Color color)
    {
        var from = bodyColor;
        yield return Ease(0.35f, t =>
        {
            bodyColor = Color.Lerp(from, color, t);
            Skills.PaintBody(fairyBody, bodyColor);
            float squash = 0.18f * Mathf.Sin(t * Mathf.PI);
            fairyBody.localScale = Vector3.Scale(fullBody, new Vector3(1f + squash * 0.6f, 1f - squash, 1f + squash * 0.6f));
        });
    }

    // 등급만큼 별 도장을 찍는다. 뒤로 갈수록 뜸을 들인다
    IEnumerator StampGrade()
    {
        // 찍은 도장들이 종이 가운데에 오게 한다
        Vector2 shift = (stamps[stamps.Length - 1].anchoredPosition - stamps[fairy.grade - 1].anchoredPosition) / 2f;
        for (int i = 0; i < fairy.grade; i++)
        {
            yield return new WaitForSeconds(0.25f + 0.12f * i);
            var stamp = stamps[i];
            Vector3 full = stamp.localScale;
            stamp.anchoredPosition += shift;
            stamp.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-14f, 14f));
            stamp.gameObject.SetActive(true);
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.1f)
            {
                stamp.localScale = full * Mathf.Lerp(1.9f, 1f, t * t);
                yield return null;
            }
            stamp.localScale = full;

            // 도장이 닿는 순간 종이가 살짝 밀린다
            page.anchoredPosition = pagePlace + new Vector2(Random.Range(-2f, 2f), -5f);
            yield return new WaitForSeconds(0.05f);
            page.anchoredPosition = pagePlace;
        }
        yield return new WaitForSeconds(0.35f);
        abilities.SetActive(true);
    }

    void Confirm()
    {
        if (save.fairies.Count >= save.storage)
        {
            farewell.Open();
            return;
        }

        fairy.name = constellationName.text.Trim();
        save.Add(fairy);
        save.foundSigns = save.foundSigns.Union(Zodiac.Found(photo)).ToList();
        save.Save();
        StarPhoto.Delete();
        MainMenu.Open(MainMenu.Page.Lobby);
    }
}
