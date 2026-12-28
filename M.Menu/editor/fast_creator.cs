using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

public class AnimationCreator : MonoBehaviour
{
    [MenuItem("GameObject/Create On Animation", false, 10)]
    private static void CreateOnAnimation(MenuCommand menuCommand)
    {
        GameObject selectedObject = menuCommand.context as GameObject;

        if (selectedObject != null)
        {
            CreateAnimation(selectedObject, false);
        }
    }

    [MenuItem("GameObject/Create Off Animation", false, 11)]
    private static void CreateOffAnimation(MenuCommand menuCommand)
    {
        GameObject selectedObject = menuCommand.context as GameObject;

        if (selectedObject != null)
        {
            CreateAnimation(selectedObject, true);
        }
    }

    private static void CreateAnimation(GameObject obj, bool hide)
    {
        if (obj == null)
        {
            return;
        }

        AnimationClip newClip = new AnimationClip();
        string hierarchyPath = GetHierarchyPath(obj.transform);

        AnimationCurve hideCurve = new AnimationCurve();
        hideCurve.AddKey(0.0f, hide ? 0.0f : 1.0f);

        EditorCurveBinding curveBinding = new EditorCurveBinding();
        curveBinding.type = typeof(GameObject);
        curveBinding.path = hierarchyPath;
        curveBinding.propertyName = "m_IsActive";

        AnimationUtility.SetEditorCurve(newClip, curveBinding, hideCurve);

        string folderPath = "Assets/Animations";
        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            AssetDatabase.CreateFolder("Assets", "Animations");
        }

        string animationName = obj.name + (hide ? " Off" : " On") + ".anim";
        string animationPath = AssetDatabase.GenerateUniqueAssetPath(
            Path.Combine(folderPath, animationName).Replace('\\', '/'));
        AssetDatabase.CreateAsset(newClip, animationPath);
        AssetDatabase.SaveAssets();

        Debug.Log("Created " + (hide ? "Off" : "On") + " Animation for: " + obj.name);

        AssetDatabase.Refresh();
    }

    private static string GetHierarchyPath(Transform transform)
    {
        if (transform == null)
        {
            return string.Empty;
        }

        List<string> parts = new List<string>();
        Transform current = transform;
        while (current != null)
        {
            parts.Insert(0, current.name);
            if (current.parent == null)
            {
                break;
            }
            current = current.parent;
        }

        return string.Join("/", parts);
    }
}
