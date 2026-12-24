using System.IO;
using UnityEditor;
using UnityEngine;

// 임시 요정 프리팹을 만든다. 이미 있는 것은 건드리지 않는다.
// 5단계에서 Fairy의 Body는 Tripo 모델로 바꾼다.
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
        BuildBody(root.transform, bodyMaterial);

        var view = new GameObject("Constellation", typeof(ConstellationView)).GetComponent<ConstellationView>();
        view.transform.SetParent(root.transform, false);
        view.transform.localPosition = Vector3.up * 2f;
        view.starPrefab = GetOrBuildFlatStar();
        view.lineMaterial = glow;

        fairy = PrefabUtility.SaveAsPrefabAsset(root, FairyPath);
        Object.DestroyImmediate(root);
        return fairy;
    }

    // 임시 요정: 둥근 몸에 눈과 작은 날개. 역할 색은 맨 앞의 Shape에 칠해진다
    static void BuildBody(Transform root, Material skin)
    {
        var body = new GameObject("Body").transform;
        body.SetParent(root, false);
        body.localPosition = Vector3.up * 0.45f;

        void Part(PrimitiveType type, string name, Material material, Vector3 place, Vector3 size, float tilt = 0f)
        {
            var part = Shape(type, name, material, body).transform;
            part.localPosition = place;
            part.localScale = size;
            part.localRotation = Quaternion.Euler(0f, 0f, tilt);
        }

        var eye = GetOrCreate("Assets/Materials/FairyEye.mat", "Universal Render Pipeline/Lit", new Color(0.2f, 0.14f, 0.16f));
        var blush = GetOrCreate("Assets/Materials/FairyBlush.mat", "Universal Render Pipeline/Unlit", new Color(0.96f, 0.62f, 0.56f));
        var wing = GetOrCreate("Assets/Materials/FairyWing.mat", "Universal Render Pipeline/Lit", new Color(1f, 0.97f, 0.88f));
        Part(PrimitiveType.Sphere, "Shape", skin, Vector3.zero, new Vector3(0.68f, 0.78f, 0.62f));
        foreach (float side in new[] { -1f, 1f })
        {
            Part(PrimitiveType.Sphere, "Eye", eye, new Vector3(0.12f * side, 0.05f, 0.285f), new Vector3(0.075f, 0.12f, 0.05f));
            Part(PrimitiveType.Sphere, "Blush", blush, new Vector3(0.21f * side, -0.05f, 0.24f), new Vector3(0.09f, 0.05f, 0.05f));
            Part(PrimitiveType.Sphere, "Upper Wing", wing, new Vector3(0.42f * side, 0.16f, -0.16f), new Vector3(0.26f, 0.5f, 0.05f), -48f * side);
            Part(PrimitiveType.Sphere, "Lower Wing", wing, new Vector3(0.37f * side, -0.14f, -0.16f), new Vector3(0.18f, 0.32f, 0.05f), -115f * side);
        }
    }

    // 별자리의 별: 하늘에서 찍은 것과 같은 별 모양
    static GameObject GetOrBuildFlatStar()
    {
        const string path = "Assets/Prefabs/ConstellationStar.prefab";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab != null) return prefab;
        var star = new GameObject("Star", typeof(SpriteRenderer));
        star.transform.localScale = Vector3.one * 0.15f;
        var sprite = star.GetComponent<SpriteRenderer>();
        sprite.sprite = SpaceSceneBuilder.Art("SkyStar");
        sprite.color = new Color(1f, 0.85f, 0.48f);
        prefab = PrefabUtility.SaveAsPrefabAsset(star, path);
        Object.DestroyImmediate(star);
        return prefab;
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
