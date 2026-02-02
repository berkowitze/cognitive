using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class GameManagerReloadFix
{
    static GameManagerReloadFix()
    {
        AssemblyReloadEvents.afterAssemblyReload += OnAfterAssemblyReload;
    }

    private static void OnAfterAssemblyReload()
    {
        // Attempt to restore the singleton reference
        var gm = Object.FindFirstObjectByType<GameManager>();
        if (gm != null)
        {
            GameManager.Instance = gm;
        }
    }
}
