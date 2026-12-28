using UnityEditor;
using UnityEngine;

public static class ActivationShortcuts
{
    [MenuItem("GameObject/Toggle Active &a")]
    private static void ToggleActivationSelection()
    {
        GameObject[] selectedObjects = Selection.gameObjects;
        if (selectedObjects == null || selectedObjects.Length == 0)
        {
            return;
        }

        Undo.RecordObjects(selectedObjects, "Toggle Active State");

        bool activate = false;
        foreach (GameObject gameObject in selectedObjects)
        {
            if (gameObject != null && !gameObject.activeSelf)
            {
                activate = true;
                break;
            }
        }

        foreach (GameObject gameObject in selectedObjects)
        {
            if (gameObject != null)
            {
                Undo.RecordObject(gameObject, "Toggle Active State");
                gameObject.SetActive(activate);
            }
        }
    }

    [MenuItem("GameObject/Toggle Active &a", true)]
    private static bool ToggleActivationSelectionValidate()
    {
        return Selection.gameObjects != null && Selection.gameObjects.Length > 0;
    }
}
