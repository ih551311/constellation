using System.Linq;
using UnityEngine;

// 비스듬히 내려다보며 팀 가운데를 따라간다. 센 공격이 닿으면 짧게 흔들린다.
public class CameraFollow : MonoBehaviour
{
    // 임시 값: 화면을 보면서 조절한다
    [SerializeField] float distance = 11f;
    [SerializeField] float smoothTime = 0.4f;

    const float ShakeSeconds = 0.25f;

    static float shake; // 지금 흔들리는 폭
    static float shakeSpeed; // 잦아드는 빠르기

    Vector3 velocity;
    Vector3 offset; // 흔들려서 제자리에서 벗어난 만큼

    // 여러 번 겹쳐도 더해지지 않고, 가장 센 것만 따른다
    public static void Shake(float size)
    {
        if (size <= shake) return;
        shake = size;
        shakeSpeed = size / ShakeSeconds;
    }

    void Awake() => shake = 0f;

    void LateUpdate()
    {
        transform.position -= offset;

        var team = Unit.Alive(true).Select(u => u.transform.position).ToList();
        if (team.Count > 0)
        {
            var center = team.Aggregate((a, b) => a + b) / team.Count;
            var place = center + transform.right * 1.8f - transform.forward * distance; // 앞쪽이 더 보이게
            transform.position = Vector3.SmoothDamp(transform.position, place, ref velocity, smoothTime);
        }

        if (Time.deltaTime > 0f) offset = transform.rotation * (Random.insideUnitCircle * shake); // 멈춤 화면에서는 떨지 않는다
        transform.position += offset;
        shake = Mathf.MoveTowards(shake, 0f, shakeSpeed * Time.deltaTime);
    }
}
