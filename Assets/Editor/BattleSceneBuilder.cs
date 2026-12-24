using System.IO;
using System.Linq;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 전투 씬과 임시 유닛 프리팹을 만든다. 이미 있으면 빠진 것만 채운다.
public static class BattleSceneBuilder
{
    const string ScenePath = "Assets/Scenes/Battle.unity";
    const string NavMeshPath = "Assets/Scenes/Battle-NavMesh.asset";

    [MenuItem("별자리/전투 씬 만들기")]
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

        if (Object.FindFirstObjectByType<CameraFollow>() == null)
        {
            var go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(CameraFollow)) { tag = "MainCamera" };
            go.transform.rotation = Quaternion.Euler(45f, 0f, 0f);
            go.transform.position = new Vector3(-5f, 6.4f, -6.4f);
            var cam = go.GetComponent<Camera>();
            cam.fieldOfView = 40f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.16f, 0.21f, 0.38f);
        }

        if (Object.FindFirstObjectByType<Light>() == null)
        {
            var light = new GameObject("Light", typeof(Light)).GetComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.95f, 0.86f);
            light.shadows = LightShadows.Soft;
            light.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.42f, 0.47f, 0.62f);
        }

        if (Object.FindFirstObjectByType<NavMeshSurface>() == null)
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(320f, 1f, 14f); // 웨이브 30개를 걸어갈 길이
            ground.transform.position = new Vector3(140f, -0.5f, 0f);
            ground.GetComponent<Renderer>().sharedMaterial = Paint("Ground", new Color(0.66f, 0.72f, 0.83f));
            var surface = ground.AddComponent<NavMeshSurface>();
            surface.BuildNavMesh();
            AssetDatabase.CreateAsset(surface.navMeshData, NavMeshPath);
            BuildClouds(ground.transform);
        }

        if (Object.FindFirstObjectByType<Cover>() == null) BuildCovers();

        var battle = Object.FindFirstObjectByType<Battle>();
        if (battle == null) battle = new GameObject("Battle", typeof(Battle)).GetComponent<Battle>();
        if (battle.fairyPrefab == null) battle.fairyPrefab = GetOrBuildUnit("BattleFairy", true);
        if (battle.enemyPrefab == null) battle.enemyPrefab = GetOrBuildUnit("Enemy", false);
        if (battle.bossPrefab == null) battle.bossPrefab = GetOrBuildUnit("Boss", false);

        if (battle.result == null) BuildUI(battle);
        if (battle.deck == null) battle.deck = BuildDeck(battle.retreat.transform.parent);
        battle.deck.drawings = Skills.All.Select(s => Ui.Art(s.id)).ToArray();
        EditorUtility.SetDirty(battle.deck);
        SpaceSceneBuilder.AddEventSystem();

        EditorSceneManager.SaveScene(scene, ScenePath);
        SpaceSceneBuilder.AddToBuild(ScenePath);
    }

    static Unit GetOrBuildUnit(string name, bool isFairy)
    {
        string path = $"Assets/Prefabs/{name}.prefab";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null)
        {
            var root = new GameObject(name, typeof(NavMeshAgent), typeof(Unit));
            var agent = root.GetComponent<NavMeshAgent>();
            agent.radius = 0.35f;
            agent.height = 1f;
            agent.speed = 2.5f;
            agent.acceleration = 20f;
            agent.angularSpeed = 540f;

            var unit = root.GetComponent<Unit>();
            unit.isFairy = isFairy;
            unit.body = new GameObject("Body Pivot").transform;
            unit.body.SetParent(root.transform, false);
            if (isFairy)
            {
                PrefabUtility.InstantiatePrefab(FairyPrefabBuilder.GetOrBuild(), unit.body);
                unit.arrow = GetOrBuildShot("Arrow", 0.6f, new Vector3(0f, 0f, 0.3f));
                unit.ink = GetOrBuildInk();
                unit.fallingStar = GetOrBuildFallingStar();
                unit.stardust = GetOrBuildShot("Stardust", 0f, Vector3.zero, new Vector3(0.1f, 0.05f, -0.14f), new Vector3(-0.08f, 0.09f, -0.2f), new Vector3(0.02f, -0.09f, -0.28f));
            }
            else
            {
                BuildDarkLump(unit.body);
                if (name == "Boss") BuildSpikes(unit.body);
                unit.ink = GetOrBuildInk();
                unit.arrow = GetOrBuildShot("DarkShot", 0f);
            }

            unit.healthBar = new GameObject("Health Bar").transform;
            unit.healthBar.SetParent(root.transform, false);
            unit.healthBar.localPosition = Vector3.up * 1.45f;
            Bar(unit.healthBar, "Back", new Vector3(0.96f, 0.15f, 1f), 0.01f, Paint("BarBack", new Color(0.12f, 0.1f, 0.14f), true));
            unit.healthFill = new GameObject("Fill Pivot").transform; // 왼쪽 끝을 기준으로 줄어들게
            unit.healthFill.SetParent(unit.healthBar, false);
            unit.healthFill.localPosition = Vector3.left * 0.45f;
            var color = isFairy ? new Color(0.55f, 0.8f, 0.5f) : new Color(0.8f, 0.36f, 0.28f);
            var fill = Bar(unit.healthFill, "Fill", new Vector3(0.9f, 0.09f, 1f), 0f, Paint(isFairy ? "BarFairy" : "BarEnemy", color, true));
            fill.localPosition = Vector3.right * 0.45f;

            prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }
        return prefab.GetComponent<Unit>();
    }

    // 임시 구름: 걸어가는 것이 느껴지게 길 양쪽에 흩어 놓는다
    static void BuildClouds(Transform ground)
    {
        var clouds = new GameObject("Clouds").transform;
        var white = Paint("Cloud", new Color(0.9f, 0.93f, 0.98f));
        var random = new System.Random(3);
        float Between(float a, float b) => a + (b - a) * (float)random.NextDouble();
        for (float x = -18f; x < 296f; x += Between(2.5f, 5f))
        {
            float z = random.Next(2) == 0 ? Between(4.6f, 6.6f) : Between(-6.6f, -4.6f);
            for (int i = 0; i < 3; i++)
            {
                var puff = FairyPrefabBuilder.Shape(PrimitiveType.Sphere, "Puff", white, clouds).transform;
                float size = Between(0.9f, 1.9f);
                puff.position = new Vector3(x + i * 0.8f, 0f, z + Between(-0.4f, 0.4f));
                puff.localScale = new Vector3(size * 1.3f, size * 0.7f, size);
            }
        }
    }

    // 임시 엄폐물: 웨이브마다 싸우는 자리 앞에 낮은 돌담을 놓는다. 앞줄은 탱커와 근접, 뒷줄은 원거리와 회복이 쓴다.
    // 쉬는 자리가 담 사이 틈을 막지 않도록 줄을 엇갈리게 둔다
    static void BuildCovers()
    {
        var covers = new GameObject("Covers").transform;
        var stone = Paint("Stone", new Color(0.62f, 0.55f, 0.5f));
        var random = new System.Random(5);
        float Between(float a, float b) => a + (b - a) * (float)random.NextDouble();
        for (int wave = 1; wave <= Stages.TotalWaves; wave++)
        {
            float front = wave * Battle.WaveGap;
            foreach (var place in new[] { new Vector2(1f, -1.5f), new Vector2(1f, 1.5f), new Vector2(-1.6f, -3f), new Vector2(-1.6f, 0f), new Vector2(-1.6f, 3f) })
            {
                var cover = new GameObject("Cover", typeof(Cover), typeof(NavMeshObstacle));
                cover.transform.SetParent(covers, false);
                cover.transform.position = new Vector3(front + place.x, 0f, place.y);
                var obstacle = cover.GetComponent<NavMeshObstacle>();
                obstacle.center = Vector3.up * 0.3f;
                obstacle.size = new Vector3(0.6f, 0.6f, 1.4f);
                obstacle.carving = true;
                for (int i = 0; i < 3; i++)
                {
                    var block = FairyPrefabBuilder.Shape(PrimitiveType.Cube, "Block", stone, cover.transform).transform;
                    float height = Between(0.4f, 0.62f);
                    block.localPosition = new Vector3(Between(-0.06f, 0.06f), height * 0.5f, (i - 1) * 0.55f);
                    block.localRotation = Quaternion.Euler(0f, Between(-9f, 9f), 0f);
                    block.localScale = new Vector3(Between(0.45f, 0.58f), height, 0.52f);
                }
            }
        }
    }

    static void BuildUI(Battle battle)
    {
        var canvas = Ui.NewCanvas("Battle UI").transform;
        battle.progress = Ui.PaperTag("Progress", canvas, new Vector2(-740f, 470f), "").GetComponentInChildren<Text>();
        battle.retreat = Ui.PushButton("Retreat", canvas, new Vector2(815f, 470f), "후퇴");
        ((RectTransform)battle.retreat.transform).sizeDelta = new Vector2(230f, 72f);

        var coins = Ui.Drawing("Coins", canvas, "Strip", new Vector2(575f, 470f), new Vector2(200f, 62f), Color.white);
        Ui.Drawing("Picture", coins, "Coin", new Vector2(-62f, 0f), new Vector2(44f, 44f), Color.white);
        battle.coinCount = Ui.Write(coins, "", new Vector2(22f, 0f), new Vector2(120f, 44f), 30, Ui.Ink);

        var page = Ui.Drawing("Result", canvas, "Page", Vector2.zero, new Vector2(860f, 1000f), Color.white);
        page.localRotation = Quaternion.Euler(0f, 0f, 0.8f);
        battle.result = page.gameObject;
        battle.resultTitle = Line(page, "", 300f, 60, Ui.StampRed);
        battle.resultReached = Line(page, "", 210f, 36, Ui.Ink);
        Ui.Drawing("Picture", page, "Coin", new Vector2(-75f, 125f), new Vector2(56f, 56f), Color.white);
        battle.resultCoins = Ui.Write(page, "", new Vector2(35f, 125f), new Vector2(200f, 60f), 46, Ui.Ink);
        Line(page, "돌아온 요정", 40f, 30, Ui.FadedInk);
        battle.resultKept = Line(page, "", -20f, 38, Ui.Ink);
        Line(page, "사라진 요정", -120f, 30, Ui.FadedInk);
        battle.resultLost = Line(page, "", -180f, 38, Ui.Ink);
        battle.lobby = Ui.PushButton("Lobby", page, new Vector2(-175f, -345f), "로비로", 320f);
        battle.again = Ui.PushButton("Again", page, new Vector2(175f, -345f), "다시 출전", 320f);
        page.gameObject.SetActive(false);
    }

    static SkillDeck BuildDeck(Transform canvas)
    {
        var root = new GameObject("Skill Deck", typeof(RectTransform), typeof(SkillDeck));
        root.transform.SetParent(canvas, false);
        root.transform.SetSiblingIndex(0); // 결과 화면보다 뒤에
        var deck = root.GetComponent<SkillDeck>();

        var strip = Ui.Drawing("Cost", root.transform, "Strip", new Vector2(-620f, -478f), new Vector2(620f, 76f), Color.white);
        deck.costNumber = Ui.Write(strip, "", new Vector2(-262f, 0f), new Vector2(70f, 60f), 44, Ui.StampRed);
        deck.costStars = new Image[10];
        for (int i = 0; i < 10; i++)
        {
            var place = new Vector2(-202f + 49f * i, 0f);
            var empty = new Color(Ui.Ink.r, Ui.Ink.g, Ui.Ink.b, 0.16f);
            Ui.Drawing("Empty", strip, "Stamp", place, new Vector2(42f, 42f), empty);
            deck.costStars[i] = Ui.Drawing("Star", strip, "Stamp", place, new Vector2(42f, 42f), Ui.StampRed).GetComponent<Image>();
            deck.costStars[i].type = Image.Type.Filled;
            deck.costStars[i].fillMethod = Image.FillMethod.Vertical;
        }

        deck.cards = new SkillDeck.Card[3];
        for (int i = 0; i < 3; i++)
        {
            var paper = Ui.Drawing("Card " + (i + 1), root.transform, "Card", new Vector2(405f + 215f * i, -385f), new Vector2(200f, 270f), Color.white);
            paper.localRotation = Quaternion.Euler(0f, 0f, new[] { 1.5f, -0.6f, -2f }[i]);
            paper.GetComponent<Image>().raycastTarget = true;
            var card = deck.cards[i] = new SkillDeck.Card();
            card.button = paper.gameObject.AddComponent<Button>();
            card.button.transition = Selectable.Transition.None; // 흐리게 하는 것은 SkillDeck이 한다
            card.look = paper.gameObject.AddComponent<CanvasGroup>();
            card.blot = Ui.Drawing("Blot", paper, "Blot", new Vector2(0f, 28f), new Vector2(150f, 150f), Color.white).GetComponent<Image>();
            card.drawing = Ui.Drawing("Drawing", paper, "Whirl", new Vector2(0f, 28f), new Vector2(136f, 136f), Ui.Ink).GetComponent<Image>();
            card.cost = Ui.Write(paper, "", new Vector2(-64f, 98f), new Vector2(50f, 50f), 40, Ui.StampRed);
            card.skillName = Ui.Write(paper, "", new Vector2(0f, -64f), new Vector2(180f, 40f), 28, Ui.Ink);
            card.owner = Ui.Write(paper, "", new Vector2(0f, -95f), new Vector2(180f, 34f), 21, Ui.Ink);
        }
        return deck;
    }

    static InkMark GetOrBuildInk()
    {
        const string path = "Assets/Prefabs/InkMark.prefab";
        var prefab = AssetDatabase.LoadAssetAtPath<InkMark>(path);
        if (prefab != null) return prefab;
        var mark = new GameObject("InkMark", typeof(SpriteRenderer), typeof(InkMark));
        mark.GetComponent<SpriteRenderer>().sprite = Ui.Art("Ring");
        var fields = new SerializedObject(mark.GetComponent<InkMark>());
        fields.FindProperty("drawing").objectReferenceValue = mark.GetComponent<SpriteRenderer>();
        fields.ApplyModifiedPropertiesWithoutUndo();
        prefab = PrefabUtility.SaveAsPrefabAsset(mark, path).GetComponent<InkMark>();
        Object.DestroyImmediate(mark);
        return prefab;
    }

    static GameObject GetOrBuildFallingStar()
    {
        const string path = "Assets/Prefabs/FallingStar.prefab";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab != null) return prefab;
        var star = new GameObject("FallingStar", typeof(SpriteRenderer));
        star.transform.localScale = Vector3.one * 0.55f;
        star.GetComponent<SpriteRenderer>().sprite = Ui.Art("SkyStar");
        star.GetComponent<SpriteRenderer>().color = new Color(1f, 0.85f, 0.48f);
        prefab = PrefabUtility.SaveAsPrefabAsset(star, path);
        Object.DestroyImmediate(star);
        return prefab;
    }

    static Text Line(Transform page, string text, float y, int size, Color color) =>
        Ui.Write(page, text, new Vector2(0f, y), new Vector2(680f, size + 24f), size, color);

    // 임시 화살과 별가루: 별과 가는 자루
    static Projectile GetOrBuildShot(string name, float shaft, params Vector3[] stars)
    {
        string path = $"Assets/Prefabs/{name}.prefab";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null)
        {
            var root = new GameObject(name, typeof(Projectile));
            var star = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Star.prefab");
            foreach (var place in stars)
                ((GameObject)PrefabUtility.InstantiatePrefab(star, root.transform)).transform.localPosition = place;
            if (shaft > 0f)
            {
                var stick = FairyPrefabBuilder.Shape(PrimitiveType.Cube, "Shaft", star.GetComponent<Renderer>().sharedMaterial, root.transform);
                stick.transform.localScale = new Vector3(0.03f, 0.03f, shaft);
            }
            if (stars.Length == 0)
                FairyPrefabBuilder.Shape(PrimitiveType.Sphere, "Drop", Paint("Dark", Color.black), root.transform).transform.localScale = new Vector3(0.2f, 0.2f, 0.28f);
            prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }
        return prefab.GetComponent<Projectile>();
    }

    // 임시 적: 별빛을 먹는 어둠 덩어리
    static void BuildDarkLump(Transform body)
    {
        var lump = FairyPrefabBuilder.Shape(PrimitiveType.Sphere, "Lump", Paint("Dark", new Color(0.13f, 0.11f, 0.2f)), body);
        lump.transform.localPosition = Vector3.up * 0.45f;
        lump.transform.localScale = new Vector3(1f, 0.9f, 1f);
        foreach (float side in new[] { -1f, 1f })
        {
            var eye = FairyPrefabBuilder.Shape(PrimitiveType.Sphere, "Eye", Paint("Eye", new Color(1f, 0.88f, 0.55f), true), body);
            eye.transform.localPosition = new Vector3(0.17f * side, 0.55f, 0.43f);
            eye.transform.localScale = new Vector3(0.12f, 0.17f, 0.08f);
        }
    }

    // 임시 보스: 등과 머리에 뾰족한 돌기가 돋은 큰 덩어리
    static void BuildSpikes(Transform body)
    {
        var dark = Paint("Dark", Color.black);
        for (int i = 0; i < 7; i++)
        {
            float angle = (-75f + 25f * i) * Mathf.Deg2Rad;
            var way = new Vector3(Mathf.Sin(angle), Mathf.Cos(angle), -0.25f).normalized;
            var spike = FairyPrefabBuilder.Shape(PrimitiveType.Cube, "Spike", dark, body).transform;
            spike.localPosition = Vector3.up * 0.45f + way * 0.5f;
            spike.localRotation = Quaternion.FromToRotation(new Vector3(1f, 1f, 1f), way);
            spike.localScale = Vector3.one * (i % 2 == 0 ? 0.2f : 0.15f);
        }
    }

    static Transform Bar(Transform parent, string name, Vector3 size, float depth, Material material)
    {
        var quad = FairyPrefabBuilder.Shape(PrimitiveType.Quad, name, material, parent).transform;
        quad.localScale = size;
        quad.localPosition = Vector3.forward * depth;
        return quad;
    }

    static Material Paint(string name, Color color, bool unlit = false) =>
        FairyPrefabBuilder.GetOrCreate($"Assets/Materials/{name}.mat", "Universal Render Pipeline/" + (unlit ? "Unlit" : "Lit"), color);
}
