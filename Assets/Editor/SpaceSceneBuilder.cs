using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 우주 씬을 만든다. 이미 있으면 열어서 빠진 것만 채운다.
public static partial class SpaceSceneBuilder
{
    const string ScenePath = "Assets/Scenes/Space.unity";

    // 임시 모양: UI는 5단계에서 별자리 도감 스타일로 바꾼다
    static readonly Vector2 FrameSize = new Vector2(1100f, 700f);
    static readonly Color Cream = new Color(1f, 0.96f, 0.84f);
    static readonly Color Night = new Color(0.04f, 0.06f, 0.15f);

    [MenuItem("별자리/우주 씬 만들기")]
    static void Build()
    {
        if (SceneManager.GetActiveScene().isDirty)
        {
            Debug.LogError("열려 있는 씬에 저장하지 않은 변경이 있어서 멈췄습니다. 저장한 뒤 다시 실행해 주세요.");
            return;
        }

        var scene = File.Exists(ScenePath)
            ? EditorSceneManager.OpenScene(ScenePath)
            : EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);

        var look = Object.FindFirstObjectByType<SkyLook>();
        if (look == null)
        {
            var go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(SkyLook)) { tag = "MainCamera" };
            look = go.GetComponent<SkyLook>();
            var cam = go.GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Night;
        }

        var sky = Object.FindFirstObjectByType<StarSky>();
        if (sky == null)
        {
            var go = new GameObject("Star Sky", typeof(ParticleSystem), typeof(StarSky));
            sky = go.GetComponent<StarSky>();
            var particles = go.GetComponent<ParticleSystem>();
            var main = particles.main;
            main.playOnAwake = false;
            main.maxParticles = 5000;
            var emission = particles.emission;
            emission.enabled = false;
            go.GetComponent<ParticleSystemRenderer>().sharedMaterial = StarMaterial();
        }

        var starCamera = Object.FindFirstObjectByType<StarCamera>();
        if (starCamera == null) starCamera = BuildCameraUI(look, sky);
        if (starCamera.fairyPrefab == null) starCamera.fairyPrefab = FairyPrefabBuilder.GetOrBuild();

        if (starCamera.sky == null) starCamera.sky = sky;
        DressSky(look.GetComponent<Camera>());
        if (starCamera.birthSky == null) starCamera.birthSky = SkyMaterial("BirthSky", "_stars");
        if (starCamera.birth == null) starCamera.birth = BuildBirthUI(starCamera.transform);

        if (Object.FindFirstObjectByType<Light>() == null)
        {
            // 카메라에 붙여서, 어디를 보고 있든 요정이 앞에서 빛을 받게 한다
            var light = new GameObject("Light", typeof(Light)).GetComponent<Light>();
            light.type = LightType.Directional;
            light.transform.SetParent(look.transform, false);
            light.transform.localRotation = Quaternion.Euler(30f, 30f, 0f);
        }

        AddEventSystem();

        EditorSceneManager.SaveScene(scene, ScenePath);
        AddToBuild(ScenePath);
    }

    static void DressSky(Camera cam)
    {
        var sky = SkyMaterial("SpaceSky", "");
        if (sky == null) return;
        RenderSettings.skybox = sky;
        RenderSettings.ambientMode = AmbientMode.Flat; // 하늘 색이 요정에 물들지 않게
        RenderSettings.ambientLight = new Color(0.4f, 0.42f, 0.5f);
        cam.clearFlags = CameraClearFlags.Skybox;
    }

    // Tools/make_space_sky.py로 만든 우주 그림을 쓴다. 그림이 없으면 null이고, 배경은 남색 그대로 남는다
    static Material SkyMaterial(string name, string suffix)
    {
        string path = $"Assets/Materials/{name}.mat";
        var sky = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (sky != null) return sky;
        if (!Directory.Exists("Assets/SpaceSky")) return null;

        sky = new Material(Shader.Find("Skybox/6 Sided"));
        foreach (string face in new[] { "Front", "Back", "Left", "Right", "Up", "Down" })
        {
            string picture = $"Assets/SpaceSky/{face.ToLower()}{suffix}.png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(picture);
            importer.wrapMode = TextureWrapMode.Clamp; // 이음매가 보이지 않게
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            sky.SetTexture($"_{face}Tex", AssetDatabase.LoadAssetAtPath<Texture2D>(picture));
        }
        AssetDatabase.CreateAsset(sky, path);
        return sky;
    }

    static Material StarMaterial()
    {
        const string path = "Assets/Materials/SkyStar.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null) return material;
        material = new Material(GraphicsSettings.currentRenderPipeline.defaultParticleMaterial);
        material.SetTexture("_BaseMap", Art("SkyStar").texture);
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    public static void AddEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }

    public static void AddToBuild(string scenePath)
    {
        if (EditorBuildSettings.scenes.All(s => s.path != scenePath))
            EditorBuildSettings.scenes = EditorBuildSettings.scenes.Append(new EditorBuildSettingsScene(scenePath, true)).ToArray();

        AssetDatabase.SaveAssets(); // 빌드 목록은 이것을 불러야 파일로 저장된다
    }

    // 요정 만들기가 생기기 전까지, 다시 찍어 보려면 이 메뉴로 지운다
    [MenuItem("별자리/저장된 사진 지우기 (시험용)")]
    static void DeletePhoto() => StarPhoto.Delete();

    static StarCamera BuildCameraUI(SkyLook look, StarSky sky)
    {
        var canvas = NewCanvas("Star Camera");
        canvas.AddComponent<StarCamera>();

        var editor = BuildEditorUI(canvas.transform);

        var frame = new GameObject("Frame", typeof(RectTransform)).GetComponent<RectTransform>();
        frame.SetParent(canvas.transform, false);
        frame.sizeDelta = FrameSize;
        Box("Top", frame, new Vector2(0f, FrameSize.y / 2f), new Vector2(FrameSize.x, 4f), Cream);
        Box("Bottom", frame, new Vector2(0f, -FrameSize.y / 2f), new Vector2(FrameSize.x, 4f), Cream);
        Box("Left", frame, new Vector2(-FrameSize.x / 2f, 0f), new Vector2(4f, FrameSize.y), Cream);
        Box("Right", frame, new Vector2(FrameSize.x / 2f, 0f), new Vector2(4f, FrameSize.y), Cream);

        var shutter = Box("Shutter", canvas.transform, new Vector2(0f, -445f), new Vector2(380f, 84f), Color.white);
        shutter.GetComponent<Image>().sprite = Art("Tag");
        Label(shutter, "촬영 (필름 1개 사용)", 32, Ink);

        var starCamera = canvas.GetComponent<StarCamera>();
        starCamera.look = look;
        starCamera.sky = sky;
        starCamera.frame = frame;
        starCamera.shutter = shutter.gameObject;
        starCamera.editor = editor;
        return starCamera;
    }

    static ConstellationEditor BuildEditorUI(Transform canvas)
    {
        var root = new GameObject("Constellation Editor", typeof(RectTransform), typeof(ConstellationEditor));
        root.transform.SetParent(canvas, false);

        var editor = root.GetComponent<ConstellationEditor>();
        editor.photo = Box("Photo", root.transform, Vector2.zero, FrameSize, Night);
        editor.starSprite = Art("SkyStar");

        editor.undo = PushButton("Undo", root.transform, new Vector2(755f, -205f), "되돌리기");
        editor.finish = PushButton("Finish", root.transform, new Vector2(755f, -305f), "별자리 완성");

        var help = Box("Help", root.transform, new Vector2(0f, -400f), new Vector2(1100f, 60f), Night);
        Label(help, "별을 클릭하거나 끌어서 이어요. 선을 오른쪽 클릭하면 지워져요.", 28, Cream);

        root.SetActive(false);
        return editor;
    }

    public static Button PushButton(string name, Transform parent, Vector2 position, string text)
    {
        return PaperTag(name, parent, position, text).gameObject.AddComponent<Button>();
    }

    public static RectTransform PaperTag(string name, Transform parent, Vector2 position, string text)
    {
        var box = Box(name, parent, position, new Vector2(380f, 84f), Color.white);
        box.GetComponent<Image>().sprite = Art("Tag");
        Label(box, text, 34, Ink);
        return box;
    }

    public static GameObject NewCanvas(string name)
    {
        var canvas = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 1f;
        return canvas;
    }

    static Text Label(RectTransform box, string text, int size, Color color)
    {
        var label = new GameObject("Label", typeof(Text)).GetComponent<Text>();
        label.rectTransform.SetParent(box, false);
        label.rectTransform.sizeDelta = box.sizeDelta - new Vector2(40f, 40f);
        label.verticalOverflow = VerticalWrapMode.Overflow;
        label.font = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/GangwonEduAll-Bold.ttf");
        label.fontSize = size;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = color;
        label.raycastTarget = false;
        label.text = text;
        return label;
    }

    static RectTransform Box(string name, Transform parent, Vector2 position, Vector2 size, Color color)
    {
        var image = new GameObject(name, typeof(Image)).GetComponent<Image>();
        image.color = color;
        image.rectTransform.SetParent(parent, false);
        image.rectTransform.anchoredPosition = position;
        image.rectTransform.sizeDelta = size;
        return image.rectTransform;
    }
}
