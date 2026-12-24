using System.Linq;
using UnityEngine;

// 비스듬히 내려다보며 팀 가운데를 따라간다.
public class CameraFollow : MonoBehaviour
{
    // 임시 값: 화면을 보면서 조절한다
    [SerializeField] float distance = 11f;
    [SerializeField] float smoothTime = 0.4f;

    Vector3 velocity;

    void LateUpdate()
    {
        var team = Unit.Alive(true).Select(u => u.transform.position).ToList();
        if (team.Count == 0) return;

        var center = team.Aggregate((a, b) => a + b) / team.Count;
        var place = center + transform.right * 1.8f - transform.forward * distance; // 앞쪽이 더 보이게
        transform.position = Vector3.SmoothDamp(transform.position, place, ref velocity, smoothTime);
    }
}
