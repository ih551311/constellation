using UnityEngine;
using UnityEngine.UI;
using static Ui;

// 업적: 왼쪽은 밤하늘에서 찾을 별자리의 밑그림, 오른쪽은 그 밖의 업적.
public partial class MainMenu
{
    void DrawAchievements()
    {
        var sheet = Drawing("Sheet", screen, "Sheet", new Vector2(0f, -20f), new Vector2(1780f, 960f), Color.white);
        Tag(sheet, new Vector2(-735f, 395f), "로비로", () => Show(Page.Lobby), true, 200f, 70f, 28);
        Write(sheet, "밤하늘에서 찾기", new Vector2(-440f, 395f), new Vector2(360f, 70f), 42, Ink);
        DrawReward(sheet, new Vector2(-150f, 393f), Achievements.Signs[0]);
        for (int i = 0; i < Achievements.Signs.Length; i++)
            DrawSign(sheet, i, new Vector2(-740f + 205f * (i % 4), 215f - 255f * (i / 4)));

        Line(sheet, new Vector2(0f, 400f), new Vector2(0f, -400f), 2.5f, FadedInk);
        for (int i = 0; i < Achievements.Others.Length; i++) DrawAchievement(sheet, Achievements.Others[i], 365f - 104f * i);
    }

    void DrawSign(Transform sheet, int sign, Vector2 place)
    {
        var one = Achievements.Signs[sign];
        bool found = save.achieved.Contains(one.id);
        if (found) Drawing("Blot", sheet, "Blot", place + Vector2.up * 30f, new Vector2(190f, 180f), new Color(0.98f, 0.82f, 0.42f));
        Constellation(sheet, Zodiac.Sketch(sign), place + Vector2.up * 30f, new Vector2(150f, 135f), found ? Ink : FadedInk, found ? StarGold : FadedInk, 22f);
        Write(sheet, one.title, place + Vector2.down * 62f, new Vector2(200f, 40f), 27, Ink);
        DrawClaim(sheet, one, place + Vector2.down * 104f, 150f);
    }

    void DrawAchievement(Transform sheet, Achievement one, float y)
    {
        Write(sheet, one.title, new Vector2(245f, y), new Vector2(420f, 50f), 28, Ink).alignment = TextAnchor.MiddleLeft;
        DrawReward(sheet, new Vector2(585f, y), one);
        if (save.achieved.Contains(one.id)) DrawClaim(sheet, one, new Vector2(770f, y), 140f);
        else Write(sheet, $"{one.count(save)} / {one.goal}", new Vector2(770f, y), new Vector2(140f, 44f), 28, FadedInk);
    }

    void DrawReward(Transform sheet, Vector2 place, Achievement one)
    {
        Drawing("Coin", sheet, "Coin", place + Vector2.left * 100f, new Vector2(36f, 36f), Color.white);
        Write(sheet, one.coins.ToString("N0"), place + Vector2.left * 42f, new Vector2(80f, 44f), 27, Ink);
        Drawing("Gem", sheet, "Gem", place + Vector2.right * 28f, new Vector2(36f, 36f), Color.white);
        Write(sheet, one.gems.ToString(), place + Vector2.right * 70f, new Vector2(50f, 44f), 27, Ink);
    }

    void DrawClaim(Transform sheet, Achievement one, Vector2 place, float width)
    {
        if (Achievements.CanClaim(save, one))
            Tag(sheet, place, "받기", () => { Achievements.Claim(save, one); Redraw(); }, true, width, 54f, 26).name = "받기 " + one.id;
        else if (save.achieved.Contains(one.id))
            Drawing("Done", sheet, "Stamp", place, new Vector2(40f, 40f), StampRed);
    }
}
