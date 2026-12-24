using UnityEngine;
using UnityEngine.InputSystem;

// 왼쪽 클릭으로 촬영 버튼을 눌러, 틀 안에 들어온 별을 사진으로 찍는다.
public class StarCamera : MonoBehaviour
{
    public StarSky sky;
    public SkyLook look;
    public RectTransform frame;
    public GameObject shutter;
    public ConstellationEditor editor;

    void Start()
    {
        var saved = StarPhoto.Load();
        if (saved != null) Show(saved);
    }

    void Update()
    {
        // 둘러보는 동안에는 커서가 숨겨져 있어서, 어디를 클릭해도 촬영 버튼을 누른 것으로 본다
        if (look.enabled && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            Shoot();
    }

    void Shoot()
    {
        var cam = look.GetComponent<Camera>();
        var shot = new StarPhoto();
        foreach (var star in sky.Positions)
        {
            Vector3 screen = cam.WorldToScreenPoint(star);
            if (screen.z <= 0f) continue; // 등 뒤의 별

            RectTransformUtility.ScreenPointToLocalPointInRectangle(frame, screen, null, out var point);
            if (frame.rect.Contains(point))
                shot.stars.Add(point / (frame.rect.height / 2f));
        }

        shot.Save();
        Show(shot);
    }

    void Show(StarPhoto shot)
    {
        look.enabled = false;
        shutter.SetActive(false);
        editor.Open(shot);
    }
}
