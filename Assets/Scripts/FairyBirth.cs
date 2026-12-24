using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

// 별자리에서 요정이 태어나고, 도감 한 쪽에 역할과 이름을 적어 저장한다.
public class FairyBirth : MonoBehaviour
{
    public RectTransform page;
    public ParticleSystem dust;
    public Button[] roles;
    public RectTransform ring;
    public RectTransform[] stamps;
    public GameObject prompt;
    public GameObject abilities;
    public Text stats;
    public Text skillName;
    public Text skillDescription;
    public InputField fairyName;
    public InputField constellationName;
    public Button confirm;

    Vector2 pagePlace;
    StarPhoto photo;
    SaveData save;
    FairyData fairy;
    Transform fairyBody;
    RectTransform farewell;

    public void Open(StarPhoto source, GameObject body)
    {
        photo = source;
        save = SaveData.Load();
        pagePlace = page.anchoredPosition;
        page.anchoredPosition = pagePlace + Vector2.right * 1200f;
        gameObject.SetActive(true);

        for (int i = 0; i < roles.Length; i++)
        {
            var role = (Role)i;
            roles[i].onClick.AddListener(() => Choose(role));
        }
        foreach (int sign in Zodiac.Found(photo)) constellationName.text = Zodiac.All[sign].name; // 찾은 별자리의 이름을 미리 적어 준다
        confirm.onClick.AddListener(Confirm);
        fairyBody = body.transform.Find("Body");
        StartCoroutine(BeBorn(body.GetComponentInChildren<ConstellationView>(), fairyBody));
    }

    IEnumerator BeBorn(ConstellationView view, Transform body)
    {
        Vector3 full = body.localScale;
        body.localScale = Vector3.zero;
        view.Draw(photo);
        yield return view.Trace();
        yield return new WaitForSeconds(0.25f);
        yield return ShedDust(view, body);

        // 별가루가 모인 자리에서 말랑하게 부풀어 오른다
        for (float t = 0f; t < 0.9f; t += Time.deltaTime)
        {
            float tall = 1f - Mathf.Exp(-6f * t) * Mathf.Cos(15f * t);
            float wide = Mathf.Min(1f, t * 7f) * (1f + (1f - tall) * 0.45f);
            body.localScale = Vector3.Scale(full, new Vector3(wide, tall, wide));
            yield return null;
        }
        body.localScale = full;

        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.45f)
        {
            page.anchoredPosition = pagePlace + Vector2.right * (1200f * Mathf.Pow(1f - t, 3f));
            yield return null;
        }
        page.anchoredPosition = pagePlace;
    }

    IEnumerator ShedDust(ConstellationView view, Transform body)
    {
        var sources = view.StarPositions.ToArray();
        for (float t = 0f; t < 0.7f; t += 0.04f)
        {
            foreach (var source in sources)
            {
                float life = Random.Range(0.6f, 0.95f);
                Vector3 from = source + Random.insideUnitSphere * 0.05f;
                Vector3 to = body.position + Random.insideUnitSphere * 0.12f;
                dust.Emit(new ParticleSystem.EmitParams
                {
                    position = from,
                    velocity = (to - from) / life,
                    startLifetime = life,
                    startSize = Random.Range(0.025f, 0.07f),
                    startColor = Color.Lerp(new Color(1f, 0.82f, 0.4f), new Color(1f, 0.96f, 0.84f), Random.value),
                }, 1);
            }
            yield return new WaitForSeconds(0.04f);
        }
        yield return new WaitForSeconds(0.15f);
    }

    void Choose(Role role)
    {
        bool first = fairy == null;
        fairy = FairyData.Roll(photo, role);

        prompt.SetActive(false);
        Skills.PaintBody(fairyBody, Skills.RoleColors[(int)role]);
        ring.gameObject.SetActive(true);
        ring.anchoredPosition = ((RectTransform)roles[(int)role].transform).anchoredPosition;
        var skill = Skills.Find(fairy.skill);
        stats.text = $"체력 {fairy.health}     공격력 {fairy.attack}";
        skillName.text = skill.name;
        skillDescription.text = skill.description;
        ((Text)fairyName.placeholder).text = save.NextAutoName(role);

        if (first) StartCoroutine(StampGrade()); // 등급은 역할을 바꿔도 그대로라서 한 번만 찍는다
    }

    // 등급만큼 별 도장을 찍는다. 뒤로 갈수록 뜸을 들인다
    IEnumerator StampGrade()
    {
        for (int i = 0; i < fairy.grade; i++)
        {
            yield return new WaitForSeconds(0.25f + 0.12f * i);
            var stamp = stamps[i];
            stamp.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-14f, 14f));
            stamp.gameObject.SetActive(true);
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.1f)
            {
                stamp.localScale = Vector3.one * Mathf.Lerp(1.9f, 1f, t * t);
                yield return null;
            }
            stamp.localScale = Vector3.one;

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
            DrawFarewell(0, null);
            return;
        }

        fairy.name = fairyName.text.Trim();
        fairy.constellationName = constellationName.text.Trim();
        save.Add(fairy);
        save.foundSigns = save.foundSigns.Union(Zodiac.Found(photo)).ToList();
        save.Save();
        StarPhoto.Delete();
        MainMenu.Open(MainMenu.Page.Lobby);
    }

    // 보관할 자리가 없으면, 있던 요정 한 명을 떠나보내야 새 요정이 들어온다
    void DrawFarewell(int first, FairyData leaving)
    {
        if (farewell != null) Destroy(farewell.gameObject);
        farewell = Ui.Drawing("Farewell", transform, "Sheet", Vector2.zero, new Vector2(1500f, 900f), Color.white);
        farewell.GetComponent<Image>().raycastTarget = true; // 뒤의 버튼이 눌리지 않게
        Ui.Write(farewell, "요정이 머물 자리가 없어요. 누구를 떠나보낼까요?", new Vector2(0f, 345f), new Vector2(1300f, 70f), 42, Ui.Ink);
        first = FairyCard.DrawRow(farewell, save.fairies, 75f, first, f => f == leaving, f => DrawFarewell(first, f), to => DrawFarewell(to, leaving));
        Ui.Tag(farewell, new Vector2(-230f, -325f), "돌아가기", () => Destroy(farewell.gameObject));
        Ui.Tag(farewell, new Vector2(230f, -325f), "떠나보내기", () =>
        {
            save.fairies.Remove(leaving);
            Confirm();
        }, leaving != null);
    }
}
