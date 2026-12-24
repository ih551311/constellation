using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Ui;

// 출전할 요정 고르기. 지난 편성은 기억하지 않는다.
public partial class MainMenu
{
    readonly List<FairyData> squad = new List<FairyData>();
    readonly List<FairyData> guarded = new List<FairyData>();
    int firstCard;

    void DrawSquad()
    {
        var sheet = Drawing("Sheet", screen, "Sheet", new Vector2(0f, 10f), new Vector2(1500f, 960f), Color.white);
        Write(sheet, "누구와 떠날까요?", new Vector2(0f, 385f), new Vector2(900f, 80f), 54, Ink);
        Tag(sheet, new Vector2(-590f, 390f), "로비로", () => Show(Page.Lobby), true, 220f, 70f, 28);

        if (save.fairies.Count == 0)
        {
            Write(sheet, "아직 요정이 없어요", new Vector2(0f, 60f), new Vector2(900f, 80f), 44, FadedInk);
            Tag(sheet, new Vector2(0f, -80f), "별 찍으러 가기", TakePhoto);
            return;
        }

        firstCard = FairyCard.DrawRow(sheet, save.fairies, 105f, firstCard, squad.Contains, Pick, first => { firstCard = first; Redraw(); }, DrawGuard);
        Drawing("Gem", sheet, "Gem", new Vector2(570f, 388f), new Vector2(44f, 44f), Color.white);
        Write(sheet, (save.gems - GuardCost).ToString("N0"), new Vector2(640f, 388f), new Vector2(90f, 44f), 30, Ink);
        Write(sheet, $"{squad.Count} / {save.squadSize}명", new Vector2(0f, -265f), new Vector2(400f, 60f), 44, StampRed);
        Tag(sheet, new Vector2(0f, -355f), "출전하기", Deploy, squad.Count > 0, 420f, 96f, 42);
        Write(sheet, "지면 지키지 않은 요정은 모두 사라져요", new Vector2(0f, -425f), new Vector2(900f, 40f), 26, StampRed);
    }

    void Pick(FairyData fairy)
    {
        if (!squad.Remove(fairy))
        {
            if (squad.Count >= save.squadSize) squad.RemoveAt(0); // 꽉 찼으면 먼저 고른 요정과 바꾼다
            squad.Add(fairy);
        }
        guarded.RemoveAll(f => !squad.Contains(f));
        Redraw();
    }

    int GuardCost => guarded.Count * Economy.GuardGems;

    // 고른 요정의 카드 아래에 붙는 지키기 버튼. 보석은 출전할 때 낸다
    void DrawGuard(Transform card, FairyData fairy)
    {
        if (!squad.Contains(fairy)) return;
        bool on = guarded.Contains(fairy);
        var button = Tag(card, new Vector2(0f, -200f), on ? "지키는 중" : "", () =>
        {
            if (!guarded.Remove(fairy)) guarded.Add(fairy);
            Redraw();
        }, on || save.gems >= GuardCost + Economy.GuardGems, 220f, 58f, 26);
        button.name = "지키기 " + fairy.name;
        if (on) return;
        Write(button.transform, "지키기", new Vector2(-42f, 0f), new Vector2(110f, 44f), 26, Ink);
        Drawing("Gem", button.transform, "Gem", new Vector2(32f, 0f), new Vector2(32f, 32f), Color.white);
        Write(button.transform, Economy.GuardGems.ToString(), new Vector2(68f, 0f), new Vector2(40f, 44f), 26, Ink);
    }

    void Deploy()
    {
        Battle.squad = squad.Select(f => save.fairies.IndexOf(f)).ToArray();
        Battle.guarded = guarded.Select(f => save.fairies.IndexOf(f)).ToArray();
        save.gems -= GuardCost;
        save.Save();
        SceneManager.LoadScene("Battle");
    }
}
