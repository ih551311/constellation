using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

// 옵션. 소리는 여기서 저장하고, 해상도와 전체 화면은 유니티가 스스로 기억한다.
public class OptionsPage : MenuPage
{
    const string VolumeKey = "volume";

    public Button back;
    public Button toTitle;
    public Slider volume; // 0~100
    public Text volumeNumber;
    public Button smaller;
    public Button bigger;
    public Text size;
    public Toggle fullScreen;

    List<Vector2Int> sizes; // 작은 것부터. 마지막은 늘 모니터 크기
    int chosen;
    bool full;
    bool seenFull; // 지금 화면의 실제 상태

    int Biggest => full ? sizes.Count - 1 : sizes.Count - 2; // 창은 모니터보다 작아야 제목 줄이 보인다

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void LoadVolume() => AudioListener.volume = PlayerPrefs.GetFloat(VolumeKey, 1f);

    protected override void Connect()
    {
        sizes = Sizes(new Vector2Int(Display.main.systemWidth, Display.main.systemHeight), Screen.resolutions.Select(r => new Vector2Int(r.width, r.height)));
        back.onClick.AddListener(() => menu.Show(menu.Previous));
        toTitle.onClick.AddListener(() => menu.Show(MainMenu.Page.Title));
        volume.onValueChanged.AddListener(SetVolume);
        smaller.onClick.AddListener(() => Apply(chosen - 1, full));
        bigger.onClick.AddListener(() => Apply(chosen + 1, full));
        fullScreen.onValueChanged.AddListener(on => Apply(sizes.Count - 1, on));
    }

    // 모니터와 비율이 같고 모니터보다 크지 않은 크기만 고른다
    public static List<Vector2Int> Sizes(Vector2Int monitor, IEnumerable<Vector2Int> offered)
    {
        float shape = (float)monitor.x / monitor.y;
        var fit = offered.Distinct()
            .Where(s => s.x < monitor.x && s.y < monitor.y && s.y >= 720 && Mathf.Abs((float)s.x / s.y / shape - 1f) < 0.01f)
            .OrderBy(s => s.x).ToList();
        if (fit.Count == 0) fit.Add(monitor * 3 / 4); // 창으로 쓸 크기가 하나는 있어야 한다
        fit.Add(monitor);
        return fit;
    }

    public override void Refresh()
    {
        toTitle.gameObject.SetActive(menu.Previous != MainMenu.Page.Title);
        volume.SetValueWithoutNotify(Mathf.Round(AudioListener.volume * 100f));
        full = seenFull = Screen.fullScreen;
        chosen = Mathf.Min(Biggest, sizes.IndexOf(sizes.OrderBy(s => Mathf.Abs(s.x - Screen.width)).First()));
        Draw();
    }

    // Alt+Enter로 바꿨을 때
    void Update()
    {
        if (Screen.fullScreen != seenFull) Refresh();
    }

    void SetVolume(float value)
    {
        AudioListener.volume = value / 100f;
        PlayerPrefs.SetFloat(VolumeKey, AudioListener.volume);
        Draw();
    }

    void Apply(int index, bool on)
    {
        full = on;
        chosen = Mathf.Clamp(index, 0, Biggest);
        Screen.SetResolution(sizes[chosen].x, sizes[chosen].y, full ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
        Draw();
    }

    void Draw()
    {
        volumeNumber.text = volume.value.ToString("0");
        size.text = $"{sizes[chosen].x} x {sizes[chosen].y}";
        Ui.Enable(smaller, chosen > 0);
        Ui.Enable(bigger, chosen < Biggest);
        fullScreen.SetIsOnWithoutNotify(full);
    }

    void OnDisable() => PlayerPrefs.Save();
}
