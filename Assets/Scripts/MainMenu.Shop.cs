using System;
using UnityEngine;
using UnityEngine.UI;
using static Ui;

// 상점과, 화면 위쪽의 재화 표시.
public partial class MainMenu
{
    void DrawShop()
    {
        var sheet = Drawing("Sheet", screen, "Sheet", new Vector2(0f, -20f), new Vector2(1500f, 860f), Color.white);
        Tag(sheet, new Vector2(-600f, 345f), "로비로", () => Show(Page.Lobby), true, 200f, 70f, 28);
        Write(sheet, "상점", new Vector2(0f, 340f), new Vector2(500f, 80f), 54, Ink);

        DrawGoods(sheet, -440f, "Film", "필름 1개", $"지금 {save.films}개", Economy.FilmPrice, true, () => save.films++);
        DrawGoods(sheet, 0f, "Deploy", "함께 출전하기", $"지금 {save.squadSize}명", Economy.SquadPrice(save), save.squadSize < Economy.MaxSquad, () => save.squadSize++);
        DrawGoods(sheet, 440f, "Book", "요정 보관", $"지금 {save.storage}명까지", Economy.StoragePrice(save), save.storage < Economy.MaxStorage, () => save.storage += Economy.StorageStep);
    }

    void DrawGoods(Transform sheet, float x, string picture, string title, string now, int price, bool more, Action give)
    {
        var card = Drawing(title, sheet, "FairyCard", new Vector2(x, -30f), new Vector2(400f, 560f), Color.white);
        Drawing("Blot", card, "Blot", new Vector2(0f, 110f), new Vector2(270f, 250f), new Color(0.9f, 0.74f, 0.45f));
        bool colored = picture == "Film";
        Drawing("Picture", card, picture, new Vector2(0f, 110f), Vector2.one * (colored ? 150f : 200f), colored ? Color.white : Ink);
        Write(card, title, new Vector2(0f, -45f), new Vector2(350f, 60f), 42, Ink);
        Write(card, now, new Vector2(0f, -95f), new Vector2(350f, 44f), 28, FadedInk);
        if (!more)
        {
            Write(card, "더 늘릴 수 없어요", new Vector2(0f, -185f), new Vector2(350f, 50f), 30, StampRed);
            return;
        }
        PriceTag(card, new Vector2(0f, -185f), "사기", "Coin", price, save.coins >= price, () =>
        {
            save.coins -= price;
            give();
            SaveAndRedraw();
        }).name = title + " 사기";
    }

    // 값이 적힌 버튼. 모자라면 흐려진다
    static Button PriceTag(Transform parent, Vector2 place, string text, string currency, int price, bool usable, Action onClick, float width = 280f)
    {
        var button = Tag(parent, place, "", onClick, usable, width, 76f);
        float right = width / 2f;
        Write(button.transform, text, new Vector2(-68f, 0f), new Vector2(width - 160f, 50f), 30, Ink);
        Drawing("Currency", button.transform, currency, new Vector2(right - 128f, 0f), new Vector2(40f, 40f), Color.white);
        Write(button.transform, price.ToString("N0"), new Vector2(right - 60f, 0f), new Vector2(100f, 50f), 30, Ink);
        return button;
    }

    void DrawCurrencies()
    {
        DrawCurrency(850f, "Film", save.films);
        DrawCurrency(655f, "Gem", save.gems);
        DrawCurrency(440f, "Coin", save.coins);
    }

    void DrawCurrency(float right, string picture, int amount)
    {
        var strip = Drawing(picture, screen, "Strip", new Vector2(right - 15f, 490f), new Vector2(picture == "Coin" ? 210f : 170f, 62f), Color.white);
        float half = strip.sizeDelta.x / 2f;
        Drawing("Picture", strip, picture, new Vector2(-half + 38f, 0f), new Vector2(44f, 44f), Color.white);
        Write(strip, amount.ToString("N0"), new Vector2(22f, 0f), new Vector2(half * 2f - 80f, 44f), 30, Ink);
    }
}
