using UnityEngine;
using UnityEngine.UI;

// 업적 한 칸. 별자리 칸에는 그림이, 다른 업적 줄에는 보상과 진행이 있다. 없는 것은 비워 둔다.
public class AchievementSlot : MonoBehaviour
{
    public Text title;
    public Button claim;
    public GameObject done;

    [Header("업적 줄에만")]
    public Text coins;
    public Text gems;
    public Text progress;

    [Header("별자리 칸에만")]
    public GameObject blot;
    public ConstellationArea sketch;
    public Color foundLine = Color.white;
    public Color foundStar = Color.white;
    public Color hidden = Color.white;

    public void Show(SaveData save, Achievement one)
    {
        bool achieved = save.achieved.Contains(one.id), claimable = Achievements.CanClaim(save, one);
        title.text = one.title;
        claim.gameObject.SetActive(claimable);
        done.SetActive(achieved && !claimable);
        if (coins != null) coins.text = one.coins.ToString("N0");
        if (gems != null) gems.text = one.gems.ToString();
        if (progress == null) return;
        progress.gameObject.SetActive(!achieved);
        progress.text = $"{one.count(save)} / {one.goal}";
    }

    public void Sketch(StarPhoto sign, bool found)
    {
        blot.SetActive(found);
        sketch.Draw(sign, found ? foundLine : hidden, found ? foundStar : hidden);
    }
}
