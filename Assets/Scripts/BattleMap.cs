using UnityEngine;

// 전투 맵 하나. 길가 장식은 자식으로, 하늘 그림은 카메라 밑에 씬에 놓여 있다.
// 걷는 땅과 담의 자리는 모든 맵이 같이 쓰고, 여기서는 겉모습만 바꾼다.
public class BattleMap : MonoBehaviour
{
    public Material ground;
    public Material wall;
    public Mesh[] wallShapes; // 비어 있으면 담의 모양을 그대로 둔다
    public GameObject backdrop; // 카메라 밑에 있는 하늘 그림. 구름 위에는 없다
    public Color sky;
    public Color ambient;
    public Color sun;

    public void Show(Renderer floor, Light sunLight)
    {
        gameObject.SetActive(true);
        floor.sharedMaterial = ground;
        int blocks = 0;
        foreach (var cover in FindObjectsByType<Cover>(FindObjectsSortMode.InstanceID))
            foreach (var block in cover.GetComponentsInChildren<MeshRenderer>())
            {
                block.sharedMaterial = wall;
                if (wallShapes.Length > 0) block.GetComponent<MeshFilter>().sharedMesh = wallShapes[blocks++ % wallShapes.Length];
            }
        sunLight.color = sun;
        RenderSettings.ambientLight = ambient;
        Camera.main.backgroundColor = sky;
        if (backdrop != null) backdrop.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        if (backdrop != null) backdrop.SetActive(false);
    }
}
