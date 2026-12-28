using UnityEditor;
using UnityEngine;
using UnityEditor.Animations;
using VRC.SDK3.Avatars.ScriptableObjects;
using System.Collections.Generic;
using System.Linq;

public class AnimatorParameterTransfer : EditorWindow
{
    private AnimatorController sourceController;
    private VRCExpressionParameters destinationParameters;
    private readonly List<ParameterInfo> detectedParameters = new List<ParameterInfo>();
    private readonly List<string> parametersToTransfer = new List<string>();

    [MenuItem("M Unity Tools/Parámetros/FX To Menu Parameter")]
    public static void ShowWindow()
    {
        EditorWindow.GetWindow<AnimatorParameterTransfer>("Animator Parameter Transfer");
    }

    private class ParameterInfo
    {
        public string name;
        public VRCExpressionParameters.ValueType type;
    }

    private void OnGUI()
    {
        sourceController = EditorGUILayout.ObjectField("Source Animator Controller", sourceController, typeof(AnimatorController), false) as AnimatorController;
        destinationParameters = EditorGUILayout.ObjectField("Destination Expression Parameters", destinationParameters, typeof(VRCExpressionParameters), false) as VRCExpressionParameters;

        if (GUILayout.Button("Detect Parameters"))
        {
            detectedParameters.Clear();
            if (sourceController == null)
            {
                EditorGUILayout.HelpBox("Select a source Animator Controller.", MessageType.Warning);
                return;
            }

            HashSet<string> names = new HashSet<string>();
            foreach (AnimatorControllerParameter sourceParameter in sourceController.parameters)
            {
                if (names.Add(sourceParameter.name))
                {
                    detectedParameters.Add(new ParameterInfo
                    {
                        name = sourceParameter.name,
                        type = GetExpressionParameterType(sourceParameter)
                    });
                }
            }
        }

        EditorGUILayout.LabelField("Detected Parameters:");
        for (int i = 0; i < detectedParameters.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(detectedParameters[i].name, GUILayout.Width(120));
            GUILayout.Space(20);
            EditorGUILayout.LabelField(detectedParameters[i].type.ToString(), GUILayout.Width(120));
            if (GUILayout.Button("Remove", GUILayout.Width(60)))
            {
                detectedParameters.RemoveAt(i);
                i--;
            }
            EditorGUILayout.EndHorizontal();
        }

        if (destinationParameters != null && GUILayout.Button("Transfer Parameters"))
        {
            parametersToTransfer.Clear();
            parametersToTransfer.AddRange(detectedParameters.Select(parameter => parameter.name));
            TransferParameters();
        }
    }

    private void TransferParameters()
    {
        if (destinationParameters == null)
        {
            Debug.LogError("Destination Expression Parameters not set.");
            return;
        }

        foreach (var paramName in parametersToTransfer)
        {
            VRCExpressionParameters.Parameter newParameter = destinationParameters.FindParameter(paramName);

            if (newParameter == null)
            {
                ParameterInfo detectedParameter = detectedParameters.Find(parameter => parameter.name == paramName);
                VRCExpressionParameters.ValueType paramType = detectedParameter != null
                    ? detectedParameter.type
                    : VRCExpressionParameters.ValueType.Int;
                newParameter = new VRCExpressionParameters.Parameter
                {
                    name = paramName,
                    valueType = paramType
                };
                destinationParameters.parameters = AddParameterToArray(destinationParameters.parameters, newParameter);
            }
        }

        EditorUtility.SetDirty(destinationParameters);
        AssetDatabase.SaveAssets();
    }

    private static VRCExpressionParameters.Parameter[] AddParameterToArray(
        VRCExpressionParameters.Parameter[] parameters,
        VRCExpressionParameters.Parameter newParameter)
    {
        List<VRCExpressionParameters.Parameter> parameterList =
            parameters == null
                ? new List<VRCExpressionParameters.Parameter>()
                : new List<VRCExpressionParameters.Parameter>(parameters);
        parameterList.Add(newParameter);
        return parameterList.ToArray();
    }

    private static VRCExpressionParameters.ValueType GetExpressionParameterType(
        AnimatorControllerParameter sourceParameter)
    {
        switch (sourceParameter.type)
        {
            case AnimatorControllerParameterType.Bool:
                return VRCExpressionParameters.ValueType.Bool;
            case AnimatorControllerParameterType.Float:
                return VRCExpressionParameters.ValueType.Float;
            default:
                return VRCExpressionParameters.ValueType.Int;
        }
    }
}
