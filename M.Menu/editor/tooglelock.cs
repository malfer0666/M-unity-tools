using UnityEditor;

public static class InspectorLock
{
    [MenuItem("Edit/Block Inspector %e")]
    private static void ToggleInspectorLock()
    {
        ActiveEditorTracker.sharedTracker.isLocked = !ActiveEditorTracker.sharedTracker.isLocked;
    }

    [MenuItem("Edit/Block Inspector %e", true)]
    private static bool ToggleInspectorLockValidate()
    {
        return ActiveEditorTracker.sharedTracker != null;
    }
}

