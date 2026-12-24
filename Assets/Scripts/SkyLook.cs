using UnityEngine;
using UnityEngine.InputSystem;

// 제자리에서 마우스로 밤하늘을 둘러보고, 휠로 확대·축소한다.
[RequireComponent(typeof(Camera))]
public class SkyLook : MonoBehaviour
{
    // 임시 값: 확대·축소 범위는 기획서에서 [미정]
    [SerializeField] float degreesPerPixel = 0.1f;
    [SerializeField] float minFov = 20f;
    [SerializeField] float maxFov = 60f;
    [SerializeField] float fovPerNotch = 5f;

    Camera cam;
    float yaw;
    float pitch;

    void Awake()
    {
        cam = GetComponent<Camera>();
        cam.fieldOfView = maxFov;
        yaw = transform.eulerAngles.y;
    }

    void OnEnable() => Cursor.lockState = CursorLockMode.Locked;

    void OnDisable() => Cursor.lockState = CursorLockMode.None;

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        float scroll = mouse.scroll.ReadValue().y;
        if (scroll != 0f)
            cam.fieldOfView = Mathf.Clamp(cam.fieldOfView - Mathf.Sign(scroll) * fovPerNotch, minFov, maxFov);

        // 확대할수록 천천히 돌아야 별을 겨누기 쉽다
        Vector2 turn = mouse.delta.ReadValue() * (degreesPerPixel * cam.fieldOfView / maxFov);
        yaw += turn.x;
        pitch = Mathf.Clamp(pitch - turn.y, -89f, 89f);
        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }
}
