using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static Ui;

// 요정 한 명을 보여주는 종이 카드.
public static class FairyCard
{
    const int PerRow = 4;

    public static RectTransform Draw(Transform parent, FairyData fairy, Vector2 place, bool marked, Action onClick)
    {
        var card = Drawing(fairy.name, parent, "FairyCard", place, new Vector2(330f, 430f), Color.white);
        card.GetComponent<Image>().raycastTarget = true;
        var button = card.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.onClick.AddListener(() => onClick());

        Drawing("Blot", card, "Blot", new Vector2(0f, 95f), new Vector2(230f, 200f), Skills.RoleColors[(int)fairy.role]);
        Constellation(card, fairy.constellation, new Vector2(0f, 95f), new Vector2(210f, 150f), LineColors[fairy.lineColor], StarGold, 28f);
        DrawGrade(card, fairy.grade, new Vector2(0f, -18f), 26f);
        Write(card, fairy.name, new Vector2(0f, -58f), new Vector2(290f, 46f), 34, Ink);
        Write(card, $"{Skills.RoleNames[(int)fairy.role]}, {Skills.Find(fairy.skill).name}", new Vector2(0f, -98f), new Vector2(290f, 34f), 24, StampRed);
        Write(card, $"체력 {fairy.Health}   공격력 {fairy.Attack}", new Vector2(0f, -140f), new Vector2(290f, 34f), 25, Ink);
        if (marked) Drawing("Ring", card, "Ring", new Vector2(0f, 90f), new Vector2(285f, 270f), StampRed);
        return card;
    }

    // 카드를 네 장씩 보여주고, 넘치면 넘겨 본다. 보여준 첫 카드의 번호를 돌려준다
    public static int DrawRow(Transform sheet, List<FairyData> fairies, float y, int first, Func<FairyData, bool> marked, Action<FairyData> onClick, Action<int> turnTo, Action<Transform, FairyData> addTo = null)
    {
        first = Mathf.Clamp(first, 0, Mathf.Max(0, (fairies.Count - 1) / PerRow * PerRow));
        int count = Mathf.Min(PerRow, fairies.Count - first);
        for (int i = 0; i < count; i++)
        {
            var fairy = fairies[first + i];
            var card = Draw(sheet, fairy, new Vector2((i - (count - 1) / 2f) * 345f, y), marked(fairy), () => onClick(fairy));
            addTo?.Invoke(card, fairy);
        }
        DrawPager(sheet, new Vector2(0f, y - 265f), first, PerRow, fairies.Count, turnTo);
        return first;
    }

    public static void DrawPager(Transform sheet, Vector2 place, int first, int perPage, int total, Action<int> turnTo)
    {
        if (total <= perPage) return;
        Tag(sheet, place + Vector2.left * 150f, "이전", () => turnTo(first - perPage), first > 0, 200f, 66f, 28);
        Tag(sheet, place + Vector2.right * 150f, "다음", () => turnTo(first + perPage), first + perPage < total, 200f, 66f, 28);
        Write(sheet, $"{first / perPage + 1} / {(total - 1) / perPage + 1}", place, new Vector2(100f, 50f), 28, Ink);
    }

    public static void DrawGrade(Transform parent, int grade, Vector2 place, float size)
    {
        for (int i = 0; i < grade; i++)
            Drawing("Grade", parent, "Stamp", place + Vector2.right * ((i - (grade - 1) / 2f) * size * 1.15f), Vector2.one * size, StampRed);
    }
}
