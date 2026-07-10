using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class SetPlayModeStartScene
{
    [MenuItem("Tools/Set Boot As Start Scene")]
    static void SetBootScene()
    {
        var bootScene = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/DreamGarden/Scenes/Boot.unity");
        EditorSceneManager.playModeStartScene = bootScene;
        Debug.Log("Play Mode Start Scene set to Boot.unity");
    }
}