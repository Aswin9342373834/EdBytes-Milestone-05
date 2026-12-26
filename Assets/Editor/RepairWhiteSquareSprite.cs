using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class RepairWhiteSquareSprite
{
    [MenuItem("EdBytes/Repair WhiteSquare Sprite")]
    public static void Run()
    {
        const string spritePath = "Assets/EdBytes/WhiteSquare.png";
        AssetDatabase.ImportAsset(spritePath, ImportAssetOptions.ForceUpdate);

        var importer = AssetImporter.GetAtPath(spritePath) as TextureImporter;
        if (importer == null)
        {
            Debug.LogError("RepairWhiteSquareSprite: TextureImporter not found for " + spritePath);
            EditorApplication.Exit(1);
            return;
        }

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 64f;
        importer.SaveAndReimport();

        var whiteSprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        if (whiteSprite == null || whiteSprite.texture == null)
        {
            Debug.LogError("RepairWhiteSquareSprite: Failed to load Sprite from " + spritePath);
            EditorApplication.Exit(1);
            return;
        }

        Debug.Log($"RepairWhiteSquareSprite: Loaded Sprite '{whiteSprite.name}' ({whiteSprite.rect.width}x{whiteSprite.rect.height}, PPU={whiteSprite.pixelsPerUnit}, tex={whiteSprite.texture.width}x{whiteSprite.texture.height})");

        var scene = EditorSceneManager.OpenScene("Assets/Practice.unity", OpenSceneMode.Single);
        string[] targetNames = { "Player", "Ground", "Coin0", "Coin1", "Coin2", "Hazard", "Goal" };
        bool modified = false;

        foreach (string objName in targetNames)
        {
            var go = GameObject.Find(objName);
            if (go == null)
            {
                Debug.LogError("RepairWhiteSquareSprite: Missing GameObject " + objName);
                continue;
            }

            var sr = go.GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                Debug.LogError("RepairWhiteSquareSprite: Missing SpriteRenderer on " + objName);
                continue;
            }

            bool needsRepair = sr.sprite == null || sr.sprite.texture == null || sr.sprite != whiteSprite;
            if (needsRepair)
            {
                sr.sprite = whiteSprite;
                EditorUtility.SetDirty(sr);
                modified = true;
                Debug.Log($"RepairWhiteSquareSprite: Repaired SpriteRenderer on {objName}");
            }
            else
            {
                Debug.Log($"RepairWhiteSquareSprite: {objName} already valid.");
            }
        }

        if (modified)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("RepairWhiteSquareSprite: Saved Assets/Practice.unity");
        }
    }
}
