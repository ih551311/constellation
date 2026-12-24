using System.IO;
using UnityEditor;
using UnityEngine;

// 임시 요정 프리팹을 만든다. 이미 있는 것은 건드리지 않는다.
// 5단계에서 Star 프리팹은 별 모양 모델로, Fairy의 Body는 Tripo 모델로 바꾼다.
public static class FairyPrefabBuilder
{
    const string StarPath = "Assets/Prefabs/Star.prefab";
    const string FairyPath = "Assets/Prefabs/Fairy.prefab";
    const string GlowPath = "Assets/Materials/StarGlow.mat";
    const string BodyPath = "Assets/Materials/FairyBody.mat";

    [MenuItem("별자리/임시 요정 프리팹 만들기")]
    static void Build() => GetOrBuild();

    public static GameObject GetOrBuild()
    {
        var fairy = AssetDatabase.LoadAssetAtPath<GameObject>(FairyPath);
        if (fairy != null) return fairy;

        Directory.CreateDirectory("Assets/Prefabs");
        Directory.CreateDirectory("Assets/Materials");
        AssetDatabase.Refresh();

        var glow = GetOrCreate(GlowPath, "Universal Render Pipeline/Unlit", new Color(1f, 0.82f, 0.4f));
        var bodyMaterial = GetOrCreate(BodyPath, "Universal Render Pipeline/Lit", new Color(1f, 0.93f, 0.85f));

        var star = AssetDatabase.LoadAssetAtPath<GameObject>(StarPath);
        if (star == null)
        {
            var ball = Shape(PrimitiveType.Sphere, "Star", glow, null);
            ball.transform.localScale = Vector3.one * 0.08f;
            star = PrefabUtility.SaveAsPrefabAsset(ball, StarPath);
            Object.DestroyImmediate(ball);
        }

        var root = new GameObject("Fairy");
        var body = Shape(PrimitiveType.Capsule, "Body", bodyMaterial, root.transform);
        body.transform.localScale = Vector3.one * 0.5f;
        body.transform.localPosition = Vector3.up * 0.5f;

        var view = new GameObject("Constellation", typeof(ConstellationView)).GetComponent<ConstellationView>();
        view.transform.SetParent(root.transform, false);
        view.transform.localPosition = Vector3.up * 2f;
        view.starPrefab = star;
        view.lineMaterial = glow;

        fairy = PrefabUtility.SaveAsPrefabAsset(root, FairyPath);
        Object.DestroyImmediate(root);
        return fairy;
    }

    public static GameObject Shape(PrimitiveType type, string name, Material material, Transform parent)
    {
        var shape = GameObject.CreatePrimitive(type);
        shape.name = name;
        shape.transform.SetParent(parent, false);
        shape.GetComponent<Renderer>().sharedMaterial = material;
        Object.DestroyImmediate(shape.GetComponent<Collider>());
        return shape;
    }

    public static Material GetOrCreate(string path, string shader, Color color)
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null) return material;
        material = new Material(Shader.Find(shader)) { color = color };
        AssetDatabase.CreateAsset(material, path);
        return material;
    }
}
