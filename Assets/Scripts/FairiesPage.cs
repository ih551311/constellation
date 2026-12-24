using UnityEngine;
using UnityEngine.UI;

// 요정 목록: 왼쪽에서 고르고 오른쪽에서 강화하거나 떠나보낸다.
public class FairiesPage : MenuPage
{
    public Button back;
    public Text count;
    public GameObject noFairies;
    public GameObject content;

    [Header("왼쪽 목록")]
    public FairyRow[] rows;
    public Pager pager;

    [Header("오른쪽 자세히")]
    public Image blot;
    public ConstellationArea constellation;
    public GradeStars grade;
    public Text fairyName;
    public Text constellationName;
    public Text role;
    public Text description;
    public UpgradeLine health;
    public UpgradeLine attack;
    public Button release;
    public GameObject releaseLabel;
    public GameObject releaseSureLabel; // 떠나보내기는 한 번 더 물어본다
    public PriceButton reroll;
    public LineColorDot[] lineColors;

    FairyData chosen;
    bool askRelease;

    protected override void Connect()
    {
        back.onClick.AddListener(() => menu.Show(MainMenu.Page.Lobby));
        pager.Connect(rows.Length, menu.Refresh);
        foreach (var row in rows)
            row.button.onClick.AddListener(() =>
            {
                chosen = row.Fairy;
                askRelease = false;
                menu.Refresh();
            });
        health.buy.button.onClick.AddListener(() =>
        {
            Data.coins -= Economy.UpgradePrice(chosen.healthLevel);
            chosen.healthLevel++;
            menu.SaveAndRefresh();
        });
        attack.buy.button.onClick.AddListener(() =>
        {
            Data.coins -= Economy.UpgradePrice(chosen.attackLevel);
            chosen.attackLevel++;
            menu.SaveAndRefresh();
        });
        release.onClick.AddListener(Release);
        reroll.button.onClick.AddListener(() =>
        {
            Data.gems -= Economy.RerollGems;
            chosen.Reroll();
            menu.SaveAndRefresh();
        });
        for (int i = 0; i < lineColors.Length; i++)
        {
            int color = i;
            lineColors[i].button.onClick.AddListener(() => Paint(color));
        }
    }

    public override void Refresh()
    {
        count.text = $"{Data.fairies.Count} / {Data.storage}";
        bool any = Data.fairies.Count > 0;
        noFairies.SetActive(!any);
        content.SetActive(any);
        if (!any) return;

        if (!Data.fairies.Contains(chosen)) chosen = Data.fairies[0];
        int first = pager.Show(Data.fairies.Count);
        for (int i = 0; i < rows.Length; i++)
        {
            bool used = first + i < Data.fairies.Count;
            rows[i].gameObject.SetActive(used);
            if (used) rows[i].Show(Data.fairies[first + i], Data.fairies[first + i] == chosen);
        }

        var skill = Skills.Find(chosen.skill);
        blot.color = Skills.RoleColors[(int)chosen.role];
        constellation.Draw(chosen.constellation, Ui.LineColors[chosen.lineColor]);
        grade.Show(chosen.grade);
        fairyName.text = chosen.name;
        constellationName.text = chosen.constellationName;
        role.text = $"{Skills.RoleNames[(int)chosen.role]}, {skill.name}";
        description.text = skill.description;
        health.Show(chosen.Health, chosen.HealthGain, chosen.healthLevel, Data.coins);
        attack.Show(chosen.Attack, chosen.AttackGain, chosen.attackLevel, Data.coins);
        releaseLabel.SetActive(!askRelease);
        releaseSureLabel.SetActive(askRelease);
        reroll.Show(Economy.RerollGems, Data.gems >= Economy.RerollGems);
        for (int i = 0; i < lineColors.Length; i++)
            lineColors[i].Show(i, Data.lineColors.Contains(i), chosen.lineColor == i, Data.gems >= Economy.LineColorGems);
    }

    // 별자리 선 색. 한 번 사면 모든 요정에게 쓸 수 있다
    void Paint(int color)
    {
        if (!Data.lineColors.Contains(color))
        {
            Data.gems -= Economy.LineColorGems;
            Data.lineColors.Add(color);
        }
        chosen.lineColor = color;
        menu.SaveAndRefresh();
    }

    void Release()
    {
        askRelease = !askRelease;
        if (askRelease)
        {
            menu.Refresh();
            return;
        }
        Data.fairies.Remove(chosen);
        menu.SaveAndRefresh();
    }
}
