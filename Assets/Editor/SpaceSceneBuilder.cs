using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 우주 씬을 만든다. 이미 있으면 열어서 빠진 것만 채운다.
public static class SpaceSceneBuilder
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
            go.GetComponent<ParticleSystemRenderer>().sharedMaterial = GraphicsSettings.currentRenderPipeline.defaultParticleMaterial;
        }

        if (Object.FindFirstObjectByType<StarCamera>() == null)
            BuildCameraUI(look, sky);

        EditorSceneManager.SaveScene(scene, ScenePath);

        if (EditorBuildSettings.scenes.All(s => s.path != ScenePath))
            EditorBuildSettings.scenes = EditorBuildSettings.scenes.Append(new EditorBuildSettingsScene(ScenePath, true)).ToArray();

        AssetDatabase.SaveAssets(); // 빌드 목록은 이것을 불러야 파일로 저장된다
    }

    // 요정 만들기가 생기기 전까지, 다시 찍어 보려면 이 메뉴로 지운다
    [MenuItem("별자리/저장된 사진 지우기 (시험용)")]
    static void DeletePhoto() => StarPhoto.Delete();

    static void BuildCameraUI(SkyLook look, StarSky sky)
    {
        var canvas = new GameObject("Star Camera", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(StarCamera));
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 1f;

        var photo = Box("Photo", canvas.transform, Vector2.zero, FrameSize, Night);
        photo.gameObject.SetActive(false);

        var frame = new GameObject("Frame", typeof(RectTransform)).GetComponent<RectTransform>();
        frame.SetParent(canvas.transform, false);
        frame.sizeDelta = FrameSize;
        Box("Top", frame, new Vector2(0f, FrameSize.y / 2f), new Vector2(FrameSize.x, 4f), Cream);
        Box("Bottom", frame, new Vector2(0f, -FrameSize.y / 2f), new Vector2(FrameSize.x, 4f), Cream);
        Box("Left", frame, new Vector2(-FrameSize.x / 2f, 0f), new Vector2(4f, FrameSize.y), Cream);
        Box("Right", frame, new Vector2(FrameSize.x / 2f, 0f), new Vector2(4f, FrameSize.y), Cream);

        var shutter = Box("Shutter", canvas.transform, new Vector2(0f, -445f), new Vector2(380f, 80f), Cream);
        var label = new GameObject("Label", typeof(Text)).GetComponent<Text>();
        label.rectTransform.SetParent(shutter, false);
        label.rectTransform.sizeDelta = shutter.sizeDelta;
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = 32;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Night;
        label.text = "촬영 (필름 1개 사용)";

        var starCamera = canvas.GetComponent<StarCamera>();
        starCamera.look = look;
        starCamera.sky = sky;
        starCamera.frame = frame;
        starCamera.shutter = shutter.gameObject;
        starCamera.photo = photo;
        starCamera.starSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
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
