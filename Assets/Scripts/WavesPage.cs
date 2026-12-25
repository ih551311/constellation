using UnityEngine;
using UnityEngine.UI;

// 웨이브 고르기. 앞 웨이브를 깨야 다음 웨이브가 열린다.
public class WavesPage : MenuPage
{
    public Slider journey; // 웨이브 20개 가운데 몇 개를 깼는지
    public Text count;
    public WaveButton[] waves;
    public Text[] maps; // 줄마다 맵 이름. 아직 못 가는 맵은 흐리다
    public Button endless;
    public GameObject endlessNote; // 잠겨 있을 때 여는 법

    protected override void Connect()
    {
        back.onClick.AddListener(() => menu.Show(MainMenu.Page.Lobby));
        endless.onClick.AddListener(() => Pick(Battle.wave, true));
        for (int i = 0; i < waves.Length; i++)
        {
            int wave = i + 1;
            waves[i].button.onClick.AddListener(() => Pick(wave, false));
        }
    }

    public override void Refresh()
    {
        for (int i = 0; i < waves.Length; i++) waves[i].Show(i + 1, Data.clearedBundles);
        for (int i = 0; i < maps.Length; i++)
        {
            maps[i].text = Stages.MapNames[i];
            var ink = maps[i].color;
            ink.a = i <= Stages.Map(Mathf.Min(Data.clearedBundles + 1, Stages.WaveCount)) ? 1f : 0.4f;
            maps[i].color = ink;
        }
        journey.value = (float)Data.clearedBundles / Stages.WaveCount;
        count.text = $"{Data.clearedBundles} / {Stages.WaveCount}";
        endlessNote.SetActive(Data.clearedBundles == 0);
        Ui.Enable(endless, Data.clearedBundles > 0);
    }

    void Pick(int wave, bool forever)
    {
        Battle.wave = wave;
        Battle.endless = forever;
        menu.Show(MainMenu.Page.Squad);
    }
}
