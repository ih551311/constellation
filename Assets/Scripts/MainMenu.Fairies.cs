using UnityEngine;
using UnityEngine.UI;
using static Ui;

// 요정 목록: 왼쪽에서 고르고 오른쪽에서 강화하거나 떠나보낸다.
public partial class MainMenu
{
    const int RowsPerPage = 6;

    FairyData chosen;
    int firstRow;
    bool askRelease; // 떠나보내기는 한 번 더 물어본다

    void DrawFairies()
    {
        var sheet = Drawing("Sheet", screen, "Sheet", new Vector2(0f, -20f), new Vector2(1600f, 960f), Color.white);
        Tag(sheet, new Vector2(-650f, 395f), "로비로", () => Show(Page.Lobby), true, 200f, 70f, 28);
        Write(sheet, "요정 목록", new Vector2(-390f, 395f), new Vector2(300f, 70f), 46, Ink);
        Write(sheet, $"{save.fairies.Count} / {save.storage}", new Vector2(-180f, 392f), new Vector2(160f, 50f), 32, StampRed);

        if (save.fairies.Count == 0)
        {
            Write(sheet, "아직 요정이 없어요", Vector2.zero, new Vector2(900f, 80f), 44, FadedInk);
            return;
        }
        if (!save.fairies.Contains(chosen)) chosen = save.fairies[0];

        firstRow = Mathf.Clamp(firstRow, 0, (save.fairies.Count - 1) / RowsPerPage * RowsPerPage);
        for (int i = 0; i < Mathf.Min(RowsPerPage, save.fairies.Count - firstRow); i++) DrawRow(sheet, save.fairies[firstRow + i], 295f - 98f * i);
        FairyCard.DrawPager(sheet, new Vector2(-440f, -330f), firstRow, RowsPerPage, save.fairies.Count, first => { firstRow = first; Redraw(); });

        Line(sheet, new Vector2(-60f, 390f), new Vector2(-60f, -390f), 2.5f, FadedInk);
        DrawDetail(sheet, chosen);
    }

    void DrawRow(Transform sheet, FairyData fairy, float y)
    {
        bool picked = fairy == chosen;
        var row = Tag(sheet, new Vector2(picked ? -415f : -440f, y), "", () => { chosen = fairy; askRelease = false; Redraw(); }, true, 620f, 90f).transform;
        row.name = "Row " + fairy.name;
        Drawing("Blot", row, "Blot", new Vector2(-255f, 0f), new Vector2(66f, 62f), Skills.RoleColors[(int)fairy.role]);
        Drawing("Role", row, fairy.role.ToString(), new Vector2(-255f, 0f), new Vector2(54f, 54f), Ink);
        Write(row, fairy.name, new Vector2(-70f, 0f), new Vector2(280f, 50f), 32, picked ? StampRed : Ink);
        FairyCard.DrawGrade(row, fairy.grade, new Vector2(195f, 0f), 26f);
    }

    void DrawDetail(Transform sheet, FairyData fairy)
    {
        const float X = 370f;
        var skill = Skills.Find(fairy.skill);
        Drawing("Blot", sheet, "Blot", new Vector2(X, 245f), new Vector2(520f, 330f), Skills.RoleColors[(int)fairy.role]);
        Constellation(sheet, fairy.constellation, new Vector2(X, 245f), new Vector2(440f, 240f), LineColors[fairy.lineColor], StarGold, 40f);
        FairyCard.DrawGrade(sheet, fairy.grade, new Vector2(X, 72f), 38f);
        Write(sheet, fairy.name, new Vector2(X, 18f), new Vector2(700f, 64f), 48, Ink);
        if (!string.IsNullOrEmpty(fairy.constellationName)) Write(sheet, fairy.constellationName, new Vector2(X, -28f), new Vector2(700f, 40f), 28, FadedInk);
        Write(sheet, $"{Skills.RoleNames[(int)fairy.role]}, {skill.name}", new Vector2(X, -72f), new Vector2(700f, 44f), 32, StampRed);
        Write(sheet, skill.description, new Vector2(X, -110f), new Vector2(700f, 40f), 25, Ink);

        DrawUpgrade(sheet, "체력", fairy.Health, fairy.healthLevel, -185f, () => fairy.healthLevel++);
        DrawUpgrade(sheet, "공격력", fairy.Attack, fairy.attackLevel, -270f, () => fairy.attackLevel++);
        Tag(sheet, new Vector2(150f, -375f), askRelease ? "정말 떠나보내기" : "떠나보내기", () => Release(fairy), true, 280f, 72f, 28);
        PriceTag(sheet, new Vector2(560f, -375f), "능력 다시 뽑기", "Gem", Economy.RerollGems, save.gems >= Economy.RerollGems, () =>
        {
            save.gems -= Economy.RerollGems;
            fairy.Reroll();
            SaveAndRedraw();
        }, 360f).name = "능력 다시 뽑기";
        DrawLineColors(sheet, fairy);
    }

    // 별자리 선 색. 한 번 사면 모든 요정에게 쓸 수 있다
    void DrawLineColors(Transform sheet, FairyData fairy)
    {
        for (int i = 0; i < LineColors.Length; i++)
        {
            int color = i;
            bool owned = save.lineColors.Contains(color);
            var dot = Drawing("선 색 " + color, sheet, "Blot", new Vector2(715f, 385f - 66f * i), new Vector2(60f, 58f), LineColors[color]);
            dot.GetComponent<Image>().raycastTarget = true;
            var button = dot.gameObject.AddComponent<Button>();
            button.onClick.AddListener(() =>
            {
                if (!owned)
                {
                    save.gems -= Economy.LineColorGems;
                    save.lineColors.Add(color);
                }
                fairy.lineColor = color;
                SaveAndRedraw();
            });
            Enable(button, owned || save.gems >= Economy.LineColorGems);
            if (fairy.lineColor == color) Drawing("Ring", dot, "Ring", Vector2.zero, new Vector2(70f, 66f), StampRed);
            if (owned) continue;
            Drawing("Gem", dot, "Gem", new Vector2(-58f, 0f), new Vector2(28f, 28f), Color.white);
            Write(dot, Economy.LineColorGems.ToString(), new Vector2(-84f, 0f), new Vector2(30f, 36f), 24, Ink);
        }
    }

    void DrawUpgrade(Transform sheet, string label, int value, int level, float y, System.Action raise)
    {
        Write(sheet, $"{label} {value}", new Vector2(145f, y), new Vector2(300f, 60f), 38, Ink);
        Write(sheet, $"{level} / {Economy.MaxLevel}", new Vector2(345f, y), new Vector2(110f, 50f), 26, FadedInk);
        if (level >= Economy.MaxLevel)
        {
            Write(sheet, "다 키웠어요", new Vector2(560f, y), new Vector2(280f, 50f), 28, StampRed);
            return;
        }
        int price = Economy.UpgradePrice(level);
        PriceTag(sheet, new Vector2(560f, y), "강화", "Coin", price, save.coins >= price, () =>
        {
            save.coins -= price;
            raise();
            SaveAndRedraw();
        }).name = label + " 강화";
    }

    void Release(FairyData fairy)
    {
        if (!askRelease)
        {
            askRelease = true;
            Redraw();
            return;
        }
        askRelease = false;
        save.fairies.Remove(fairy);
        SaveAndRedraw();
    }

    void SaveAndRedraw()
    {
        save.Save();
        Redraw();
    }
}
