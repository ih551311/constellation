using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 요정 목록: 왼쪽에서 고르고 오른쪽에서 강화하거나 떠나보낸다.
public class FairiesPage : MenuPage
{
    public Text count;
    public GameObject noFairies;
    public GameObject content;

    [Header("왼쪽 목록")]
    public FairyRow[] rows;
    public Pager pager;
    public SortButton sort;

    [Header("오른쪽 자세히")]
    public Image blot;
    public ConstellationArea constellation;
    public GradeStars grade;
    public Text fairyName;
    public Text role;
    public Text description;
    public UpgradeLine health;
    public UpgradeLine attack;
    const float SureSeconds = 3f;

    public Button release;
    public GameObject releaseLabel;
    public GameObject releaseSureLabel; // 떠나보내기는 한 번 더 물어본다
    public PriceButton reroll;
    public LineColorDot[] lineColors;

    List<FairyData> shown; // 강화하는 동안 줄이 움직이지 않게, 화면을 열거나 정렬을 누를 때만 다시 늘어놓는다
    FairyData chosen;
    float releaseUntil; // 이때까지 한 번 더 누르면 떠나보낸다

    void Update()
    {
        bool sure = Time.time < releaseUntil;
        releaseLabel.SetActive(!sure);
        releaseSureLabel.SetActive(sure);
    }

    void OnDisable()
    {
        releaseUntil = 0f;
        shown = null;
    }

    protected override void Connect()
    {
        back.onClick.AddListener(() => menu.Show(MainMenu.Page.Lobby));
        pager.Connect(rows.Length, menu.Refresh);
        sort.Connect(() =>
        {
            shown = null;
            pager.ToFirst();
            menu.Refresh();
        });
        foreach (var row in rows)
            row.button.onClick.AddListener(() =>
            {
                chosen = row.Fairy;
                releaseUntil = 0f;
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
        sort.gameObject.SetActive(any);
        noFairies.SetActive(!any);
        content.SetActive(any);
        if (!any) return;

        if (shown == null) shown = sort.Sorted(Data.fairies);
        shown.RemoveAll(f => !Data.fairies.Contains(f)); // 떠나보낸 요정
        if (!shown.Contains(chosen)) chosen = shown[0];
        int first = pager.Show(shown.Count);
        for (int i = 0; i < rows.Length; i++)
        {
            bool used = first + i < shown.Count;
            rows[i].gameObject.SetActive(used);
            if (used) rows[i].Show(shown[first + i], shown[first + i] == chosen);
        }

        var skill = Skills.Find(chosen.skill);
        blot.color = Skills.RoleColors[(int)chosen.role];
        constellation.Draw(chosen.constellation, Ui.LineColors[chosen.lineColor]);
        grade.Show(chosen.grade);
        fairyName.text = chosen.name;
        role.text = $"{Skills.RoleNames[(int)chosen.role]}, {skill.name}";
        description.text = skill.description;
        health.Show(chosen.Health, chosen.HealthGain, chosen.healthLevel, Data.coins);
        attack.Show(chosen.Attack, chosen.AttackGain, chosen.attackLevel, Data.coins);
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
        if (Time.time >= releaseUntil)
        {
            releaseUntil = Time.time + SureSeconds;
            return;
        }
        releaseUntil = 0f;
        Data.fairies.Remove(chosen);
        menu.SaveAndRefresh();
    }
}
