using System;
using UnityEngine;
using UnityEngine.UI;
using static Ui;

// 요정 한 명을 보여주는 종이 카드.
public static class FairyCard
{
    public static RectTransform Draw(Transform parent, FairyData fairy, Vector2 place, bool marked, Action onClick)
    {
        var card = Drawing(fairy.name, parent, "FairyCard", place, new Vector2(330f, 430f), Color.white);
        card.GetComponent<Image>().raycastTarget = true;
        var button = card.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.onClick.AddListener(() => onClick());

        Drawing("Blot", card, "Blot", new Vector2(0f, 95f), new Vector2(230f, 200f), Skills.RoleColors[(int)fairy.role]);
        Constellation(card, fairy.constellation, new Vector2(0f, 95f), new Vector2(210f, 150f), Ink, StarGold, 28f);
        DrawGrade(card, fairy.grade, new Vector2(0f, -18f), 26f);
        Write(card, fairy.name, new Vector2(0f, -58f), new Vector2(290f, 46f), 34, Ink);
        Write(card, $"{Skills.RoleNames[(int)fairy.role]}, {Skills.Find(fairy.skill).name}", new Vector2(0f, -98f), new Vector2(290f, 34f), 24, StampRed);
        Write(card, $"체력 {fairy.health}   공격력 {fairy.attack}", new Vector2(0f, -140f), new Vector2(290f, 34f), 25, Ink);
        if (marked) Drawing("Ring", card, "Ring", new Vector2(0f, 90f), new Vector2(285f, 270f), StampRed);
        return card;
    }

    public static void DrawGrade(Transform parent, int grade, Vector2 place, float size)
    {
        for (int i = 0; i < grade; i++)
            Drawing("Grade", parent, "Stamp", place + Vector2.right * ((i - (grade - 1) / 2f) * size * 1.15f), Vector2.one * size, StampRed);
    }
}
