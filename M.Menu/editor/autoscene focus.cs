using UnityEditor;

[InitializeOnLoad]
public static class PreventGameViewFocus
{
    private const string SceneWindowMenuPath = "Window/General/Scene";

    static PreventGameViewFocus()
    {
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode)
        {
            EditorApplication.delayCall += () =>
                EditorApplication.ExecuteMenuItem(SceneWindowMenuPath);
        }
    }
}
