using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// 우주 씬을 만든다. 이미 있으면 열어서 빠진 것만 채운다.
public static class SpaceSceneBuilder
{
    const string ScenePath = "Assets/Scenes/Space.unity";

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
            var cam = go.GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.04f, 0.06f, 0.15f);
        }

        var sky = Object.FindFirstObjectByType<StarSky>();
        if (sky == null)
        {
            var go = new GameObject("Star Sky", typeof(ParticleSystem), typeof(StarSky));
            var particles = go.GetComponent<ParticleSystem>();
            var main = particles.main;
            main.playOnAwake = false;
            main.maxParticles = 5000;
            var emission = particles.emission;
            emission.enabled = false;
            go.GetComponent<ParticleSystemRenderer>().sharedMaterial = GraphicsSettings.currentRenderPipeline.defaultParticleMaterial;
        }

        EditorSceneManager.SaveScene(scene, ScenePath);

        if (EditorBuildSettings.scenes.All(s => s.path != ScenePath))
            EditorBuildSettings.scenes = EditorBuildSettings.scenes.Append(new EditorBuildSettingsScene(ScenePath, true)).ToArray();

        AssetDatabase.SaveAssets(); // 빌드 목록은 이것을 불러야 파일로 저장된다
    }
}
