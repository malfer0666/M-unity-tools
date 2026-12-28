using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public class AnimatorControllerInspectorWindow : EditorWindow
{
    private AnimatorController animatorController;
    private int selectedLayerIndex;
    private string parameterName = "";
    private Vector2 scrollPosition;

    private const string SelectedControllerKey = "IntsCreator.SelectedAnimatorController";
    private const string SelectedParameterKey = "IntsCreator.SelectedParameter";

    [MenuItem("M <3 Menu/Ints Creator/iNTS Creator", false, 200)]
    [MenuItem("M <3 Menu/iNTS Creator", false, 201)]
    [MenuItem("M Unity Tools/Ints Creator/iNTS Creator", false, 201)]
    public static void ShowWindow()
    {
        AnimatorControllerInspectorWindow window =
            GetWindow<AnimatorControllerInspectorWindow>("Ints Creator");
        window.minSize = new Vector2(480f, 560f);
    }

    private void OnEnable()
    {
        string controllerPath = EditorPrefs.GetString(SelectedControllerKey);
        if (!string.IsNullOrEmpty(controllerPath))
        {
            animatorController =
                AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        }

        parameterName = EditorPrefs.GetString(SelectedParameterKey);
    }

    private void OnDisable()
    {
        if (animatorController != null)
        {
            EditorPrefs.SetString(
                SelectedControllerKey,
                AssetDatabase.GetAssetPath(animatorController));
        }

        EditorPrefs.SetString(SelectedParameterKey, parameterName);
    }

    private void OnGUI()
    {
        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

        GUILayout.Label("Ints Creator", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Crea estados numerados controlados por un parámetro Int.",
            MessageType.Info);

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        GUILayout.Label("1. Recursos", EditorStyles.boldLabel);

        AnimatorController newController = EditorGUILayout.ObjectField(
            "Animator Controller",
            animatorController,
            typeof(AnimatorController),
            false) as AnimatorController;

        if (newController != animatorController)
        {
            animatorController = newController;
            selectedLayerIndex = 0;
            DetectParameterFromSelectedLayer();
        }

        if (animatorController == null)
        {
            EditorGUILayout.HelpBox(
                "Selecciona un Animator Controller.",
                MessageType.Warning);
            EditorGUILayout.EndVertical();
            EditorGUILayout.EndScrollView();
            return;
        }

        if (animatorController.layers.Length == 0)
        {
            EditorGUILayout.HelpBox(
                "El Animator Controller no tiene layers.",
                MessageType.Warning);
            EditorGUILayout.EndVertical();
            EditorGUILayout.EndScrollView();
            return;
        }

        string[] layerNames = new string[animatorController.layers.Length];
        for (int i = 0; i < animatorController.layers.Length; i++)
        {
            layerNames[i] = animatorController.layers[i].name;
        }

        selectedLayerIndex = Mathf.Clamp(
            selectedLayerIndex,
            0,
            layerNames.Length - 1);

        int previousLayer = selectedLayerIndex;
        selectedLayerIndex = EditorGUILayout.Popup(
            "Layer",
            selectedLayerIndex,
            layerNames);

        if (previousLayer != selectedLayerIndex)
        {
            DetectParameterFromSelectedLayer();
        }

        EditorGUILayout.EndVertical();
        EditorGUILayout.Space(6f);

        AnimatorControllerLayer selectedLayer =
            animatorController.layers[selectedLayerIndex];

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        GUILayout.Label("2. Parámetro Int", EditorStyles.boldLabel);

        parameterName = EditorGUILayout.TextField(
            "Nombre del parámetro",
            parameterName);

        string[] intParameters = GetIntParameterNames();
        if (intParameters.Length > 0)
        {
            int parameterIndex = System.Array.IndexOf(
                intParameters,
                parameterName);

            int newParameterIndex = EditorGUILayout.Popup(
                "Parámetros Int existentes",
                parameterIndex < 0 ? 0 : parameterIndex,
                intParameters);

            if (parameterIndex != newParameterIndex)
            {
                parameterName = intParameters[newParameterIndex];
            }
        }

        AnimatorControllerParameter existingParameter =
            GetParameter(parameterName);
        if (!string.IsNullOrWhiteSpace(parameterName))
        {
            if (existingParameter != null &&
                existingParameter.type !=
                    AnimatorControllerParameterType.Int)
            {
                EditorGUILayout.HelpBox(
                    "Ya existe un parámetro con ese nombre, pero no es Int.",
                    MessageType.Error);
            }
            else
            {
                EditorGUILayout.HelpBox(
                    existingParameter == null
                        ? "El parámetro Int se creará junto con el siguiente estado."
                        : "El parámetro Int ya existe y será reutilizado.",
                    MessageType.Info);
            }
        }

        EditorGUILayout.EndVertical();
        EditorGUILayout.Space(6f);

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        GUILayout.Label("3. Estados numerados", EditorStyles.boldLabel);

        if (selectedLayer.stateMachine == null)
        {
            EditorGUILayout.HelpBox(
                "El Layer seleccionado no tiene una State Machine.",
                MessageType.Error);
        }
        else
        {
            AnimatorStateMachine stateMachine =
                selectedLayer.stateMachine;
            int nextNumber = GetNextAvailableNumber(stateMachine);

            EditorGUILayout.LabelField(
                "Siguiente estado",
                nextNumber.ToString(),
                EditorStyles.boldLabel);

            GUI.enabled =
                !string.IsNullOrWhiteSpace(parameterName) &&
                CanUseParameter(parameterName);
            if (GUILayout.Button(
                    "Crear estado " + nextNumber,
                    GUILayout.Height(32f)))
            {
                CreateNumberedState(nextNumber);
            }
            GUI.enabled = true;

            EditorGUILayout.Space(4f);

            if (GUILayout.Button("Usar nombres de las animaciones"))
            {
                AssignAnimationNamesToStates(stateMachine);
            }

            EditorGUILayout.Space(4f);
            EditorGUILayout.LabelField(
                "Estados del Layer",
                EditorStyles.boldLabel);

            foreach (ChildAnimatorState state in stateMachine.states)
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField(
                    state.state.name,
                    GUILayout.MinWidth(100f));

                AnimationClip selectedAnimation =
                    EditorGUILayout.ObjectField(
                        state.state.motion,
                        typeof(AnimationClip),
                        false,
                        GUILayout.MinWidth(180f)) as AnimationClip;

                if (selectedAnimation != state.state.motion)
                {
                    state.state.motion = selectedAnimation;
                    EditorUtility.SetDirty(animatorController);
                }

                EditorGUILayout.EndHorizontal();
            }
        }

        EditorGUILayout.EndVertical();
        EditorGUILayout.EndScrollView();
    }

    private string[] GetIntParameterNames()
    {
        if (animatorController == null)
        {
            return new string[0];
        }

        List<string> names = new List<string>();
        foreach (AnimatorControllerParameter parameter
                 in animatorController.parameters)
        {
            if (parameter.type == AnimatorControllerParameterType.Int)
            {
                names.Add(parameter.name);
            }
        }

        return names.ToArray();
    }

    private AnimatorControllerParameter GetParameter(string name)
    {
        if (animatorController == null ||
            string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        foreach (AnimatorControllerParameter parameter
                 in animatorController.parameters)
        {
            if (parameter.name == name)
            {
                return parameter;
            }
        }

        return null;
    }

    private bool CanUseParameter(string name)
    {
        AnimatorControllerParameter parameter = GetParameter(name);
        return parameter == null ||
            parameter.type == AnimatorControllerParameterType.Int;
    }

    private void DetectParameterFromSelectedLayer()
    {
        if (animatorController == null ||
            selectedLayerIndex < 0 ||
            selectedLayerIndex >= animatorController.layers.Length)
        {
            return;
        }

        AnimatorStateMachine stateMachine =
            animatorController.layers[selectedLayerIndex].stateMachine;
        if (stateMachine == null)
        {
            parameterName = "";
            return;
        }

        foreach (ChildAnimatorState state in stateMachine.states)
        {
            foreach (AnimatorStateTransition transition
                     in state.state.transitions)
            {
                foreach (AnimatorCondition condition
                         in transition.conditions)
                {
                    AnimatorControllerParameter parameter =
                        GetParameter(condition.parameter);
                    if (parameter != null &&
                        parameter.type ==
                            AnimatorControllerParameterType.Int)
                    {
                        parameterName = parameter.name;
                        return;
                    }
                }
            }
        }

        parameterName = "";
    }

    private void CreateNumberedState(int number)
    {
        if (animatorController == null ||
            selectedLayerIndex < 0 ||
            selectedLayerIndex >= animatorController.layers.Length)
        {
            EditorUtility.DisplayDialog(
                "Ints Creator",
                "Selecciona un Animator Controller y un Layer válidos.",
                "Aceptar");
            return;
        }

        AnimatorControllerLayer layer =
            animatorController.layers[selectedLayerIndex];
        AnimatorStateMachine stateMachine = layer.stateMachine;
        if (stateMachine == null)
        {
            EditorUtility.DisplayDialog(
                "Ints Creator",
                "El Layer seleccionado no tiene una State Machine.",
                "Aceptar");
            return;
        }

        AnimatorControllerParameter intParameter =
            GetParameter(parameterName);
        if (intParameter != null &&
            intParameter.type !=
                AnimatorControllerParameterType.Int)
        {
            EditorUtility.DisplayDialog(
                "Ints Creator",
                "El nombre seleccionado pertenece a un parámetro que no es Int.",
                "Aceptar");
            return;
        }

        if (intParameter == null)
        {
            animatorController.AddParameter(
                parameterName,
                AnimatorControllerParameterType.Int);
            intParameter = GetParameter(parameterName);
        }

        AnimatorState defaultState = stateMachine.defaultState;
        if (defaultState == null)
        {
            defaultState = stateMachine.AddState("0");
        }

        AnimatorState state =
            stateMachine.AddState(number.ToString());
        state.motion = defaultState.motion;

        AnimatorStateTransition forward =
            defaultState.AddTransition(state);
        forward.AddCondition(
            AnimatorConditionMode.Equals,
            number,
            parameterName);
        forward.duration = 0f;
        forward.hasExitTime = false;

        AnimatorStateTransition backward =
            state.AddTransition(defaultState);
        backward.AddCondition(
            AnimatorConditionMode.NotEqual,
            number,
            parameterName);
        backward.duration = 0f;
        backward.hasExitTime = false;

        EditorUtility.SetDirty(animatorController);
        AssetDatabase.SaveAssets();

        EditorUtility.DisplayDialog(
            "Ints Creator",
            "Se creó el estado " + number + " en el Layer '" +
            layer.name + "'.",
            "Aceptar");
    }

    private int GetNextAvailableNumber(
        AnimatorStateMachine stateMachine)
    {
        HashSet<int> usedNumbers = new HashSet<int>();

        foreach (ChildAnimatorState childState
                 in stateMachine.states)
        {
            int stateNumber;
            if (int.TryParse(childState.state.name, out stateNumber))
            {
                usedNumbers.Add(stateNumber);
            }

            foreach (AnimatorStateTransition transition
                     in childState.state.transitions)
            {
                foreach (AnimatorCondition condition
                         in transition.conditions)
                {
                    if (condition.parameter == parameterName &&
                        condition.mode ==
                            AnimatorConditionMode.Equals)
                    {
                        usedNumbers.Add((int)condition.threshold);
                    }
                }
            }
        }

        int nextNumber = 1;
        while (usedNumbers.Contains(nextNumber))
        {
            nextNumber++;
        }

        return nextNumber;
    }

    private void AssignAnimationNamesToStates(
        AnimatorStateMachine stateMachine)
    {
        int renamed = 0;
        foreach (ChildAnimatorState state in stateMachine.states)
        {
            AnimationClip animation =
                state.state.motion as AnimationClip;
            if (animation != null &&
                state.state.name != animation.name)
            {
                state.state.name = animation.name;
                renamed++;
            }
        }

        EditorUtility.SetDirty(animatorController);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog(
            "Ints Creator",
            renamed == 1
                ? "Se renombró 1 estado."
                : "Se renombraron " + renamed + " estados.",
            "Aceptar");
    }
}
