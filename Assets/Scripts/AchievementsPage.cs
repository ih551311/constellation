using UnityEngine.UI;

// 업적: 왼쪽은 밤하늘에서 찾을 별자리, 오른쪽은 그 밖의 업적.
public class AchievementsPage : MenuPage
{
    public Button back;
    public Text signCoins; // 별자리 하나를 찾았을 때의 보상
    public Text signGems;
    public AchievementSlot[] signs;  // 황도 12궁 순서
    public AchievementSlot[] others; // Achievements.Others 순서

    protected override void Connect()
    {
        back.onClick.AddListener(() => menu.Show(MainMenu.Page.Lobby));
        signCoins.text = Achievements.Signs[0].coins.ToString("N0");
        signGems.text = Achievements.Signs[0].gems.ToString();
        for (int i = 0; i < signs.Length; i++) Connect(signs[i], Achievements.Signs[i]);
        for (int i = 0; i < others.Length; i++) Connect(others[i], Achievements.Others[i]);
    }

    void Connect(AchievementSlot slot, Achievement one) => slot.claim.onClick.AddListener(() =>
    {
        Achievements.Claim(Data, one);
        menu.Refresh();
    });

    public override void Refresh()
    {
        for (int i = 0; i < signs.Length; i++)
        {
            signs[i].Show(Data, Achievements.Signs[i]);
            signs[i].Sketch(Zodiac.Sketch(i), Data.achieved.Contains(Achievements.Signs[i].id));
        }
        for (int i = 0; i < others.Length; i++) others[i].Show(Data, Achievements.Others[i]);
    }
}
