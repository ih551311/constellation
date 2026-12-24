using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// 제목 화면과 로비가 있는 씬을 만든다. 게임을 켜면 이 씬이 가장 먼저 열린다.
public static class MainSceneBuilder
{
    const string ScenePath = "Assets/Scenes/Main.unity";

    [MenuItem("별자리/메인 씬 만들기")]
    static void Build()
    {
        if (SceneManager.GetActiveScene().isDirty)
        {
            Debug.LogError("열려 있는 씬에 저장하지 않은 변경이 있어서 멈췄습니다. 저장한 뒤 다시 실행해 주세요.");
            return;
        }
        AtlasKitBuilder.Refresh();

        var scene = File.Exists(ScenePath)
            ? EditorSceneManager.OpenScene(ScenePath)
            : EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);

        if (Object.FindFirstObjectByType<Camera>() == null)
        {
            var go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" };
            go.transform.rotation = Quaternion.Euler(60f, 20f, 0f); // 은하가 보이는 쪽
            go.GetComponent<Camera>().backgroundColor = Ui.Night;
        }
        SpaceSceneBuilder.DressSky(Camera.main, "BirthSky", "_stars");
        if (Object.FindFirstObjectByType<MainMenu>() == null) new GameObject("Main Menu", typeof(MainMenu));
        SpaceSceneBuilder.AddEventSystem();

        EditorSceneManager.SaveScene(scene, ScenePath);

        // 빌드 목록의 맨 앞에 두고, 유니티가 처음에 만들어 준 빈 씬은 목록에서 뺀다
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) }
            .Concat(EditorBuildSettings.scenes.Where(s => s.path != ScenePath && !s.path.EndsWith("SampleScene.unity"))).ToArray();
        AssetDatabase.SaveAssets();
    }
}
