using System.Linq;
using UnityEditor;
using UnityEngine;

// Assets/Art/Atlas의 그림을 모두 모아 게임이 쓸 수 있게 한다. 그림을 더하거나 바꾼 뒤에 누른다.
public static class AtlasKitBuilder
{
    [MenuItem("별자리/그림 모음 갱신")]
    public static void Refresh()
    {
        const string path = "Assets/Resources/AtlasKit.asset";
        var kit = AssetDatabase.LoadAssetAtPath<AtlasKit>(path);
        if (kit == null)
        {
            kit = ScriptableObject.CreateInstance<AtlasKit>();
            AssetDatabase.CreateAsset(kit, path);
        }

        var pictures = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art/Atlas" }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p).ToArray();
        foreach (string picture in pictures)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(picture);
            if (importer.textureType == TextureImporterType.Sprite) continue;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        kit.font = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/GangwonEduAll-Bold.ttf");
        kit.sprites = pictures.Select(AssetDatabase.LoadAssetAtPath<Sprite>).ToArray();
        EditorUtility.SetDirty(kit);
        AssetDatabase.SaveAssetIfDirty(kit);
    }
}
