using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Ui;

// 출전할 요정 고르기. 지난 편성은 기억하지 않는다.
public partial class MainMenu
{
    readonly List<FairyData> squad = new List<FairyData>();
    int firstCard;

    void Turn(int cards)
    {
        firstCard += cards;
        Redraw();
    }

    void DrawSquad()
    {
        var sheet = Drawing("Sheet", screen, "Sheet", new Vector2(0f, 10f), new Vector2(1500f, 960f), Color.white);
        Write(sheet, "누구와 떠날까요?", new Vector2(0f, 385f), new Vector2(900f, 80f), 54, Ink);
        Tag(sheet, new Vector2(-590f, 390f), "로비로", () => Show(Page.Lobby), true, 220f, 70f, 28);

        if (save.fairies.Count == 0)
        {
            Write(sheet, "아직 요정이 없어요", new Vector2(0f, 60f), new Vector2(900f, 80f), 44, FadedInk);
            Tag(sheet, new Vector2(0f, -80f), "별 찍으러 가기", () => SceneManager.LoadScene("Space"));
            return;
        }

        DrawFairyCards(sheet, save.fairies, 105f, ref firstCard, squad.Contains, Pick);
        Write(sheet, $"{squad.Count} / {save.squadSize}명", new Vector2(0f, -265f), new Vector2(400f, 60f), 44, StampRed);
        Tag(sheet, new Vector2(0f, -355f), "출전하기", Deploy, squad.Count > 0, 420f, 96f, 42);
        Write(sheet, "지면 함께 떠난 요정이 모두 사라져요", new Vector2(0f, -425f), new Vector2(900f, 40f), 26, StampRed);
    }

    void Pick(FairyData fairy)
    {
        if (!squad.Remove(fairy))
        {
            if (squad.Count >= save.squadSize) squad.RemoveAt(0); // 꽉 찼으면 먼저 고른 요정과 바꾼다
            squad.Add(fairy);
        }
        Redraw();
    }

    void Deploy()
    {
        Battle.squad = squad.Select(f => save.fairies.IndexOf(f)).ToArray();
        SceneManager.LoadScene("Battle");
    }
}
