using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 왼쪽 클릭으로 촬영 버튼을 눌러 틀 안에 들어온 별을 사진으로 찍고, 별자리가 완성되면 요정을 보여준다.
public class StarCamera : MonoBehaviour
{
    public StarSky sky;
    public SkyLook look;
    public RectTransform frame;
    public GameObject shutter;
    public Button leave;
    public ConstellationEditor editor;
    public GameObject fairyPrefab;
    public FairyBirth birth;
    public Material birthSky; // 별빛이 있는 우주

    StarPhoto shot; // 지금 잇고 있는 사진

    void Start()
    {
        // 에디터에서 켜 둔 채 저장했어도 처음에는 숨긴다
        editor.gameObject.SetActive(false);
        birth.gameObject.SetActive(false);
        leave.onClick.AddListener(Leave);
        editor.retake.onClick.AddListener(Retake);
        editor.finish.onClick.AddListener(ShowFairy);
        var saved = StarPhoto.Load();
        if (saved != null) Show(saved);
    }

    void Update()
    {
        // 둘러보는 동안에는 커서가 숨겨져 있어서, 어디를 클릭해도 촬영 버튼을 누른 것으로 본다
        if (look.enabled && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            Shoot();

        if (!birth.gameObject.activeSelf && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Leave();
    }

    // 요정이 태어나는 동안에는 나가기를 숨긴다. 보관함이 꽉 찼을 때 나갈 수 있게 능력이 나온 뒤에는 다시 보인다
    void LateUpdate() => leave.gameObject.SetActive(!birth.gameObject.activeSelf || birth.abilities.activeSelf && !birth.farewell.gameObject.activeSelf);

    // 찍은 사진과 이은 선은 저장되어 있어서, 언제 나가도 이어서 할 수 있다
    static void Leave() => MainMenu.Open(MainMenu.Page.Lobby);

    void Shoot()
    {
        var save = SaveData.Load();
        if (save.films <= 0) return;

        var cam = look.GetComponent<Camera>();
        var shot = new StarPhoto { seed = Random.Range(int.MinValue, int.MaxValue) };
        for (int i = 0; i < sky.Positions.Length; i++)
        {
            Vector3 screen = cam.WorldToScreenPoint(sky.Positions[i]);
            if (screen.z <= 0f) continue; // 등 뒤의 별

            RectTransformUtility.ScreenPointToLocalPointInRectangle(frame, screen, null, out var point);
            if (!frame.rect.Contains(point)) continue;
            shot.stars.Add(point / (frame.rect.height / 2f));
            shot.ids.Add(sky.Ids[i]);
        }

        shot.Save();
        save.films--;
        save.Save();
        Show(shot);
    }

    // 쓴 필름을 돌려받고, 보던 하늘에서 새로 찍는다
    void Retake()
    {
        var save = SaveData.Load();
        save.films++;
        save.Save();
        StarPhoto.Delete();
        editor.gameObject.SetActive(false);
        shutter.SetActive(true);
        look.enabled = true;
    }

    void Show(StarPhoto photo)
    {
        shot = photo;
        look.enabled = false;
        shutter.SetActive(false);
        editor.Open(shot);
    }

    void ShowFairy()
    {
        shot.revealed = true;
        shot.Save();
        editor.gameObject.SetActive(false);
        frame.gameObject.SetActive(false);

        sky.gameObject.SetActive(false); // 내 별자리만 돋보이게

        // 은하와 성운이 보이는 쪽을 배경으로 한다. 조금 좁게 봐야 왼쪽의 요정이 찌그러지지 않는다
        if (birthSky != null) RenderSettings.skybox = birthSky;
        look.transform.rotation = Quaternion.Euler(60f, 20f, 0f);
        look.GetComponent<Camera>().fieldOfView = 45f;
        var fairy = Instantiate(fairyPrefab, look.transform);
        fairy.transform.localPosition = new Vector3(-2.3f, -1.5f, 7f);
        fairy.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        birth.Open(shot, fairy);
    }
}
