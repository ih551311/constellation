using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 출전할 요정 고르기. 지난 편성은 기억하지 않는다.
public class SquadPage : MenuPage
{
    public GameObject noFairies; // 요정이 없을 때 보이는 것
    public Button takePhoto;
    public GameObject content;   // 요정이 있을 때 보이는 것
    public CardRow cards;
    public SortButton sort;
    public Text gems;
    public Text count;
    public Text heading;
    public Text warning;
    public Button deploy;

    readonly List<FairyData> squad = new List<FairyData>();
    readonly List<FairyData> guarded = new List<FairyData>();

    // 끝없는 모드에서는 요정을 잃지 않으므로 지킬 필요가 없다
    int GuardCost => Battle.endless ? 0 : guarded.Count * Economy.GuardGems;

    // 화면을 열 때마다 새로 고른다
    void OnEnable()
    {
        squad.Clear();
        guarded.Clear();
    }

    protected override void Connect()
    {
        back.onClick.AddListener(() => menu.Show(MainMenu.Page.Waves));
        takePhoto.onClick.AddListener(menu.TakePhoto);
        deploy.onClick.AddListener(Deploy);
        cards.Connect(Pick, menu.Refresh);
        sort.Connect(() =>
        {
            cards.pager.ToFirst();
            menu.Refresh();
        });
        foreach (var card in cards.cards) card.guard.onClick.AddListener(() => Guard(card.Fairy));
    }

    public override void Refresh()
    {
        squad.RemoveAll(f => !Data.fairies.Contains(f)); // 그사이에 떠나보낸 요정
        guarded.RemoveAll(f => !squad.Contains(f));

        bool any = Data.fairies.Count > 0;
        int from = Data.ResumeStage(Battle.wave);
        heading.text = Battle.endless ? "끝없는 모드" : from > 1 ? $"스테이지 {Stages.Label(Battle.wave, from)}부터" : $"스테이지 {Stages.Label(Battle.wave, 1)}   {Stages.WaveNames[Battle.wave - 1]}";
        warning.text = Battle.endless ? "" : "지키지 않은 요정은 쓰러진 채 돌아가거나 지면 사라져요";
        noFairies.SetActive(!any);
        content.SetActive(any);
        if (!any) return;

        cards.Show(sort.Sorted(Data.fairies), squad.Contains);
        foreach (var card in cards.cards)
        {
            bool on = guarded.Contains(card.Fairy);
            card.ShowGuard(!Battle.endless && squad.Contains(card.Fairy), on, on || Data.gems >= GuardCost + Economy.GuardGems);
        }
        gems.text = (Data.gems - GuardCost).ToString("N0");
        count.text = $"{squad.Count} / {Data.squadSize}명";
        Ui.Enable(deploy, squad.Count > 0);
    }

    void Pick(FairyData fairy)
    {
        if (!squad.Remove(fairy))
        {
            if (squad.Count >= Data.squadSize) squad.RemoveAt(0); // 꽉 찼으면 먼저 고른 요정과 바꾼다
            squad.Add(fairy);
        }
        menu.Refresh();
    }

    // 보석은 출전할 때 낸다
    void Guard(FairyData fairy)
    {
        if (!guarded.Remove(fairy)) guarded.Add(fairy);
        menu.Refresh();
    }

    void Deploy()
    {
        Battle.squad = squad.Select(f => Data.fairies.IndexOf(f)).ToArray();
        Battle.guarded = guarded.Select(f => Data.fairies.IndexOf(f)).ToArray();
        Data.gems -= GuardCost;
        Data.Save();
        SceneManager.LoadScene("Battle");
    }
}
