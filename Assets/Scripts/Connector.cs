using UnityEngine;

// 두 오브젝트를 잇는 선. 에디터에서 한쪽을 옮겨도 따라간다.
[ExecuteAlways]
public class Connector : MonoBehaviour
{
    public RectTransform from;
    public RectTransform to;

#if UNITY_EDITOR
    // 플레이하지 않을 때는 LateUpdate가 제때 불리지 않는다
    void OnEnable()
    {
        if (!Application.isPlaying) UnityEditor.EditorApplication.update += LateUpdate;
    }

    void OnDisable() => UnityEditor.EditorApplication.update -= LateUpdate;
#endif

    void LateUpdate()
    {
        if (from == null || to == null) return;
        var line = (RectTransform)transform;
        Vector2 a = line.parent.InverseTransformPoint(from.position), b = line.parent.InverseTransformPoint(to.position);
        var middle = (Vector3)((a + b) / 2f);
        float length = Vector2.Distance(a, b);
        if (line.localPosition == middle && Mathf.Approximately(line.sizeDelta.x, length)) return;
        line.localPosition = middle;
        line.sizeDelta = new Vector2(length, line.sizeDelta.y);
        line.localRotation = Quaternion.FromToRotation(Vector3.right, b - a);
    }
}
