using UnityEngine;
using UnityEditor;

[InitializeOnLoad]
public static class FolderInspectorDetector
{
    private const string EnabledPreferenceKey = "MUnityTools.FolderInspectorDetection";
    private static Object lastClickedObject;
    private static bool isClickDetectionEnabled;

    static FolderInspectorDetector()
    {
        isClickDetectionEnabled = EditorPrefs.GetBool(EnabledPreferenceKey, false);
        EditorApplication.projectWindowItemOnGUI += ProjectWindowItemOnGUI;
    }

    private static void ProjectWindowItemOnGUI(string guid, Rect selectionRect)
    {
        if (!isClickDetectionEnabled ||
            Event.current.type != EventType.MouseDown ||
            Event.current.button != 0 ||
            !selectionRect.Contains(Event.current.mousePosition))
        {
            return;
        }

        string path = AssetDatabase.GUIDToAssetPath(guid);
        Object clickedObject = AssetDatabase.LoadAssetAtPath(path, typeof(Object));
        if (clickedObject == null)
        {
            return;
        }

        bool clickedFolder = AssetDatabase.IsValidFolder(path);
        if (clickedFolder)
        {
            ActiveEditorTracker.sharedTracker.isLocked = true;
        }
        else if (lastClickedObject is DefaultAsset &&
                 ActiveEditorTracker.sharedTracker.isLocked)
        {
            ActiveEditorTracker.sharedTracker.isLocked = false;
        }

        lastClickedObject = clickedObject;
    }

    [MenuItem("M Unity Tools/Editor/Folder Inspector Detection")]
    private static void ToggleClickDetection()
    {
        isClickDetectionEnabled = !isClickDetectionEnabled;
        EditorPrefs.SetBool(EnabledPreferenceKey, isClickDetectionEnabled);
        Debug.Log($"[M Unity Tools] Folder inspector detection is {(isClickDetectionEnabled ? "enabled" : "disabled")}.");
    }

    [MenuItem("M Unity Tools/Editor/Folder Inspector Detection", true)]
    private static bool ToggleClickDetectionValidate()
    {
        Menu.SetChecked("M Unity Tools/Editor/Folder Inspector Detection", isClickDetectionEnabled);
        return true;
    }
}
