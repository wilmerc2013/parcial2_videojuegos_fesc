using UnityEngine;
using UnityEditor;

public class CleanScene
{
    [MenuItem("Tools/Clean Scene")]
    public static void Execute()
    {
        // Destroy all root objects except Main Camera and Global Light 2D
        var roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (var go in roots)
        {
            if (go.name == "Main Camera" || go.name == "Global Light 2D")
                continue;
            Object.DestroyImmediate(go);
        }
        Debug.Log("Scene cleaned. Remaining objects: Main Camera, Global Light 2D");
    }
}
