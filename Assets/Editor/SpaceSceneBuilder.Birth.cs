using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

// 요정 탄생 화면(도감 한 쪽)을 만든다.
public static partial class SpaceSceneBuilder
{
    public static readonly Color Ink = new Color(0.29f, 0.18f, 0.09f);
    public static readonly Color FadedInk = new Color(0.29f, 0.18f, 0.09f, 0.5f);
    public static readonly Color StampRed = new Color(0.66f, 0.25f, 0.18f);

    static FairyBirth BuildBirthUI(Transform canvas)
    {
        var root = new GameObject("Fairy Birth", typeof(RectTransform), typeof(FairyBirth));
        root.transform.SetParent(canvas, false);
        var birth = root.GetComponent<FairyBirth>();

        var page = Drawing("Page", root.transform, "Page", new Vector2(450f, 0f), new Vector2(860f, 1000f), Color.white);
        page.localRotation = Quaternion.Euler(0f, 0f, -1.2f);
        birth.page = page;

        birth.fairyName = Field(page, "Fairy Name", new Vector2(0f, 365f), 54, "요정 이름");
        birth.constellationName = Field(page, "Constellation Name", new Vector2(0f, 268f), 34, "별자리 이름");

        birth.ring = Drawing("Ring", page, "Ring", Vector2.zero, new Vector2(190f, 190f), StampRed);
        birth.ring.gameObject.SetActive(false);
        birth.roles = new Button[4];
        for (int i = 0; i < 4; i++)
        {
            var role = Drawing(((Role)i).ToString(), page, ((Role)i).ToString(), new Vector2(-270f + 180f * i, 110f), new Vector2(150f, 150f), Ink);
            role.GetComponent<Image>().raycastTarget = true;
            birth.roles[i] = role.gameObject.AddComponent<Button>();
            var label = Write(role, Skills.RoleNames[i], new Vector2(0f, -106f), new Vector2(180f, 50f), 32, Ink);
            label.raycastTarget = true; // 글씨를 눌러도 고를 수 있게
        }

        birth.prompt = Write(page, "어떤 요정으로 태어날까요?", new Vector2(0f, -150f), new Vector2(700f, 60f), 34, FadedInk).gameObject;

        birth.stamps = new RectTransform[5];
        for (int i = 0; i < 5; i++)
        {
            birth.stamps[i] = Drawing("Stamp " + (i + 1), page, "Stamp", new Vector2(-204f + 102f * i, -105f), new Vector2(92f, 92f), StampRed);
            birth.stamps[i].gameObject.SetActive(false);
        }

        var abilities = new GameObject("Abilities", typeof(RectTransform));
        abilities.transform.SetParent(page, false);
        birth.abilities = abilities;
        birth.stats = Write(abilities.transform, "", new Vector2(0f, -200f), new Vector2(700f, 60f), 42, Ink);
        birth.skillName = Write(abilities.transform, "", new Vector2(0f, -268f), new Vector2(700f, 60f), 38, StampRed);
        birth.skillDescription = Write(abilities.transform, "", new Vector2(0f, -314f), new Vector2(700f, 50f), 28, Ink);
        birth.confirm = PushButton("Confirm", abilities.transform, new Vector2(0f, -392f), "이 요정으로 확정");
        abilities.SetActive(false);

        birth.dust = new GameObject("Star Dust", typeof(ParticleSystem)).GetComponent<ParticleSystem>();
        var main = birth.dust.main;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 5000;
        var emission = birth.dust.emission;
        emission.enabled = false;
        birth.dust.GetComponent<ParticleSystemRenderer>().sharedMaterial = GraphicsSettings.currentRenderPipeline.defaultParticleMaterial;

        root.SetActive(false);
        return birth;
    }

    static InputField Field(Transform parent, string name, Vector2 position, int size, string hint)
    {
        var box = Box(name, parent, position, new Vector2(560f, size + 26f), Color.clear);
        Drawing("Underline", box, "Underline", new Vector2(0f, -size / 2f - 12f), new Vector2(560f, 12f), Ink);
        var area = new Vector2(540f, size + 20f);
        var placeholder = Write(box, hint, Vector2.zero, area, size, FadedInk);
        var text = Write(box, "", Vector2.zero, area, size, Ink);
        text.supportRichText = false;

        var field = box.gameObject.AddComponent<InputField>();
        field.textComponent = text;
        field.placeholder = placeholder;
        field.characterLimit = 10; // 임시 값: 글자 수 제한은 기획서에서 [미정]
        field.customCaretColor = true;
        field.caretColor = Ink;
        field.caretWidth = 3;
        field.selectionColor = new Color(0.66f, 0.25f, 0.18f, 0.25f);
        return field;
    }

    public static Text Write(Transform parent, string text, Vector2 position, Vector2 area, int size, Color color)
    {
        var box = new GameObject("Text", typeof(RectTransform)).GetComponent<RectTransform>();
        box.sizeDelta = area + new Vector2(40f, 40f); // Label이 안쪽 여백으로 40을 뺀다
        var label = Label(box, text, size, color);
        label.rectTransform.SetParent(parent, false);
        label.rectTransform.anchoredPosition = position;
        Object.DestroyImmediate(box.gameObject);
        return label;
    }

    public static RectTransform Drawing(string name, Transform parent, string art, Vector2 position, Vector2 size, Color color)
    {
        var box = Box(name, parent, position, size, color);
        var image = box.GetComponent<Image>();
        image.sprite = Art(art);
        image.raycastTarget = false;
        return box;
    }

    public static Sprite Art(string name)
    {
        string path = $"Assets/Art/Atlas/{name}.png";
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer.textureType != TextureImporterType.Sprite)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
