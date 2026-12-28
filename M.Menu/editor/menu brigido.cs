using UnityEditor;
using UnityEngine;
using UnityEditor.Animations;
using System.IO;
using System.Collections.Generic;
using System;
using VRC.SDK3.Avatars.ScriptableObjects;
using System.Linq;
using VRC.SDK3.Avatars.Components;



public class ObjectManager : MonoBehaviour
{
    public static List<GameObject> selectedObjects = new List<GameObject>();
    
    public static void AgregarObjeto(GameObject objeto)
    {
        if (!selectedObjects.Contains(objeto))
        {
            selectedObjects.Add(objeto);
        }
        else
        {
            Debug.LogError("Object '" + objeto.name + "' is already in the list.");
        }
    }
}
// Clase para gestionar la selección del Animator Controller
public static class MyAnimatorControllerManager
{
    private static AnimatorController selectedController;

    public static AnimatorController SelectedController
    {
        get { return selectedController; }
        set { selectedController = value; }
    }
}



public class AnimationMenu : EditorWindow
{
    private string animationFolderPath = "Assets/Animations";
    private AnimatorController animatorController;
    private void AgregarObjetosSeleccionados()
    {
        GameObject[] selection = Selection.gameObjects;

        foreach (var obj in selection)
        {
            ObjectManager.AgregarObjeto(obj);
        }
    }
    
    private List<GameObject> selectedObjects = new List<GameObject>();
    private Vector2 scrollPosition;

    private const string SelectedControllerKey = "SelectedAnimatorController";

    [MenuItem("M <3 Menu/Main Menu Creation")]
    static void Init()
    {
        GetWindow<AnimationMenu>("Main Menu Creation");
    }

    private void OnEnable()
    {
        // Cargar la selección del Animator Controller desde las preferencias del editor
        string controllerPath = EditorPrefs.GetString(SelectedControllerKey);
        if (!string.IsNullOrEmpty(controllerPath))
        {
            animatorController = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        }
    }

    private void OnDisable()
    {
        // Guardar la selección del Animator Controller en las preferencias del editor
        if (animatorController != null)
        {
            string controllerPath = AssetDatabase.GetAssetPath(animatorController);
            EditorPrefs.SetString(SelectedControllerKey, controllerPath);
        }
    }

    public void OnGUI()
    {
        GUILayout.Label("Animation Menu", EditorStyles.boldLabel);

        AnimatorController newController = EditorGUILayout.ObjectField("Animator Controller", animatorController, typeof(AnimatorController), false) as AnimatorController;

        if (newController != animatorController)
        {
            animatorController = newController;
        }
        if (GUILayout.Button("Asignar animaciones automáticamente"))
        {
            AutoAssignAnimations();
        }


        if (GUILayout.Button("Crear parámetros y layers"))
        {
            CreateLayers(selectedObjects);
        }
        if (GUILayout.Button("Parametros Menu"))
        {
            ParametersGenerator();
        }
        GUILayout.Space(10);
        if (GUILayout.Button("Crear Todo Y Asignar"))
        {
            CreateAnimations(selectedObjects, true);
            CreateAnimations(selectedObjects, false);
            CreateLayers(selectedObjects);
            AutoAssignAnimations();
        }

        GUILayout.Space(10);

        GUILayout.Label("Selected Objects:", EditorStyles.boldLabel);

    if (GUILayout.Button("Add Selected Objects"))
    {
        AgregarObjetosSeleccionados();
    }
   

    if (GUILayout.Button("Remove All"))
    {
        ObjectManager.selectedObjects.Clear();
    }

    scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

    for (int i = ObjectManager.selectedObjects.Count - 1; i >= 0; i--)
    {
        GameObject obj = ObjectManager.selectedObjects[i];

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.ObjectField(obj, typeof(GameObject), true);

        if (GUILayout.Button("Remove", GUILayout.Width(80)))
        {
            ObjectManager.selectedObjects.RemoveAt(i);
        }

        EditorGUILayout.EndHorizontal();
    }


        EditorGUILayout.EndScrollView();

        if (GUILayout.Button("Create On Animations"))
        {
            CreateAnimations(selectedObjects, true);
        }

        if (GUILayout.Button("Create Off Animations"))
        {
            CreateAnimations(selectedObjects, false);
        }
    }

    void ParametersGenerator()
    {
        GetWindow<ParametersGenerator>("ParametersGenerator");
    }

    void AutoAssignAnimations()
    {
        // Asegurarse de que haya un Animator Controller seleccionado
        if (animatorController == null)
        {
            Debug.LogError("Por favor, selecciona un Animator Controller.");
            return;
        }

        string[] animationFiles = Directory.GetFiles(animationFolderPath, "*.anim");

        AnimatorControllerLayer[] layers = animatorController.layers;
        foreach (var layer in layers)
        {
            AnimatorStateMachine stateMachine = layer.stateMachine;
            if (stateMachine != null)
            {
                foreach (ChildAnimatorState state in stateMachine.states)
                {
                    string stateName = state.state.name;
                    string matchingAnimationFile = Array.Find(animationFiles, file =>
                        Path.GetFileNameWithoutExtension(file) == stateName);

                    if (matchingAnimationFile != null)
                    {
                        AnimationClip animationClip = AssetDatabase.LoadAssetAtPath<AnimationClip>(matchingAnimationFile);
                        state.state.motion = animationClip;
                        EditorUtility.SetDirty(animatorController);
                        Debug.Log("Assigned animation '" + animationClip.name + "' to state '" + stateName + "'");
                    }
                }
            }
        }
    }


    void CreateLayers(List<GameObject> objects)
    {
        if (animatorController == null)
        {
            Debug.LogError("No se ha seleccionado un Animator Controller");
            return;
        }

        ObjectManager.selectedObjects.RemoveAll(obj => obj == null);
        foreach (GameObject obj in ObjectManager.selectedObjects)
        {
            // Verificamos si el parámetro ya existe en el Animator Controller
            string newParameterName = obj.name;
            AnimatorControllerParameter[] parameters = animatorController.parameters;
            bool parameterExists = Array.Exists(parameters, p => p.name == newParameterName);

            if (!parameterExists)
            {
                // Crea un nuevo parámetro de tipo Bool con el nombre del objeto.
                animatorController.AddParameter(newParameterName, AnimatorControllerParameterType.Bool);
            }

            // Verificamos si la capa ya existe en el Animator Controller
            string newLayerName = obj.name;
            AnimatorControllerLayer[] layers = animatorController.layers;
            bool layerExists = Array.Exists(layers, l => l.name == newLayerName);

            if (!layerExists)
            {
                // Crea un nuevo layer
                AnimatorControllerLayer newLayer = new AnimatorControllerLayer();
                newLayer.name = newLayerName;
                newLayer.blendingMode = AnimatorLayerBlendingMode.Override;
                newLayer.defaultWeight = 1.0f;

                // Crea dos estados (On y Off) para el layer
                var state1 = new ChildAnimatorState { state = new AnimatorState { name = obj.name + " On" } };
                var state2 = new ChildAnimatorState { state = new AnimatorState { name = obj.name + " Off" } };

                // Crea una nueva stateMachine para el layer
                var layerStateMachine = new AnimatorStateMachine { name = obj.name + " State Machine" };
                layerStateMachine.hideFlags = HideFlags.HideInHierarchy;
                newLayer.stateMachine = layerStateMachine;

                // Agrega los estados a la stateMachine
                layerStateMachine.AddState(state1.state, new Vector3(30, 190));
                layerStateMachine.AddState(state2.state, new Vector3(30, 290));

                // Crea transiciones entre los estados
                var transitionForward = state1.state.AddTransition(state2.state);
                transitionForward.AddCondition(AnimatorConditionMode.IfNot, 0, newParameterName);
                transitionForward.duration = 0;

                var transitionBackward = state2.state.AddTransition(state1.state);
                transitionBackward.AddCondition(AnimatorConditionMode.If, 0, newParameterName);
                transitionBackward.duration = 0;

                // Agrega el nuevo layer al Animator Controller
                animatorController.AddLayer(newLayer);

                // Asegura que los cambios se guarden correctamente
                EditorUtility.SetDirty(animatorController);

                // Agrega los objetos de estados y transiciones al Animator Controller
                AssetDatabase.AddObjectToAsset(newLayer.stateMachine, animatorController);
                AssetDatabase.AddObjectToAsset(state1.state, animatorController);
                AssetDatabase.AddObjectToAsset(state2.state, animatorController);
                AssetDatabase.AddObjectToAsset(transitionForward, animatorController);
                AssetDatabase.AddObjectToAsset(transitionBackward, animatorController);
            }
        }

        // Asegura que los cambios se guarden correctamente
        EditorUtility.SetDirty(animatorController);
    }



    void CreateAnimations(List<GameObject> objects, bool hide)
    {
        ObjectManager.selectedObjects.RemoveAll(obj => obj == null);
        foreach (GameObject obj in ObjectManager.selectedObjects)
        {
            AnimationClip newClip = new AnimationClip();

            string hierarchyPath = GetHierarchyPath(obj.transform);

            int index = hierarchyPath.IndexOf('/');
            string trimmedPath = index >= 0 ? hierarchyPath.Substring(index + 1) : hierarchyPath;

            AnimationCurve hideCurve = new AnimationCurve();
            hideCurve.AddKey(0.0f, hide ? 1.0f : 0.0f);

            EditorCurveBinding curveBinding = new EditorCurveBinding();
            curveBinding.type = typeof(GameObject);
            curveBinding.path = trimmedPath;
            curveBinding.propertyName = "m_IsActive";

            AnimationUtility.SetEditorCurve(newClip, curveBinding, hideCurve);

            string folderPath = "Assets/Animations";
            if (!AssetDatabase.IsValidFolder(folderPath))
            {
                AssetDatabase.CreateFolder("Assets", "Animations");
            }
            string animationName = obj.name + (hide ? " On" : " Off") + ".anim";
            string animationPath = AssetDatabase.GenerateUniqueAssetPath(
                Path.Combine(folderPath, animationName).Replace('\\', '/'));
            AssetDatabase.CreateAsset(newClip, animationPath);
            AssetDatabase.SaveAssets();

            Debug.Log("Created " + (hide ? "On" : "Off") + " Animation for: " + obj.name);
        }

        AssetDatabase.Refresh();   // Código para crear animaciones On/Off
    }

    string GetHierarchyPath(Transform transform)
    {
        if (transform == null)
        {
            return string.Empty;
        }

        List<string> parts = new List<string>();
        Transform current = transform;
        while (current != null)
        {
            if (current.parent != null)
            {
                parts.Insert(0, current.name);
            }
            current = current.parent;
        }

        return string.Join("/", parts);
    }
}



public class ParametersGenerator : EditorWindow
{
    private VRCExpressionParameters Change_Parameters;

    private const string ChangeParametersKey = "SelectedChangeParameters";

    [MenuItem("M <3 Menu/Parameters Generator")]
    public static void ShowWindow()
    {
        GetWindow<ParametersGenerator>("Parameters Generator");
    }

    private void OnGUI()
    {
        // Cargar la selección anterior de Change_Parameters desde las preferencias del Editor
        string selectedParametersPath = EditorPrefs.GetString(ChangeParametersKey);
        Change_Parameters = AssetDatabase.LoadAssetAtPath<VRCExpressionParameters>(selectedParametersPath);

        Change_Parameters = EditorGUILayout.ObjectField("Expression Parameters", Change_Parameters, typeof(VRCExpressionParameters), true) as VRCExpressionParameters;

        // Guardar la selección actual de Change_Parameters en las preferencias del Editor
        if (Change_Parameters != null)
        {
            string selectedExpressionParametersPath = AssetDatabase.GetAssetPath(Change_Parameters);
            EditorPrefs.SetString(ChangeParametersKey, selectedExpressionParametersPath);
        }

        if (Change_Parameters == null)
        {
            EditorGUILayout.HelpBox("Expression Parameters not found. Please select or create one in the Avatar Descriptor.", MessageType.Error);
            return;
        }

        if (GUILayout.Button("Capture Object Names"))
        {
            CaptureObjectNames();
        }

        EditorGUILayout.Space();

        GUILayout.Label("Object Names Captured:");

        for (int i = ObjectManager.selectedObjects.Count - 1; i >= 0; i--)
        {
            GameObject obj = ObjectManager.selectedObjects[i];

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.ObjectField(obj, typeof(GameObject), true);

            if (GUILayout.Button("Remove", GUILayout.Width(80)))
            {
                ObjectManager.selectedObjects.RemoveAt(i);
            }

            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.Space();

        if (GUILayout.Button("Create Parameters from Captured Names"))
        {
            CreateParametersFromCapturedNames();
        }
    }

    public void CaptureObjectNames()
    {
        GameObject[] selectedObjects = Selection.gameObjects;

        if (selectedObjects == null || selectedObjects.Length == 0)
        {
            Debug.LogWarning("No objects selected in the hierarchy to assign to the animations.");
            return;
        }

        foreach (var selectedObject in selectedObjects)
        {
            ObjectManager.AgregarObjeto(selectedObject);
        }
    }

    public void CreateParametersFromCapturedNames()
    {
        foreach (var obj in ObjectManager.selectedObjects)
        {
            AddExpressionParameter(Change_Parameters, obj.name);
        }
    }

    public VRCExpressionParameters.Parameter AddExpressionParameter(VRCExpressionParameters target, string name)
    {
        if (target == null)
        {
            Debug.LogError("No VRC Expression Parameters asset selected.");
            return null;
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            Debug.LogError("Cannot create an expression parameter with an empty name.");
            return null;
        }

        foreach (var param in target.parameters)
        {
            if (param.name == name)
            {
                Debug.LogError("Parameter with name " + name + " already exists.");
                return param;
            }
        }

        VRCExpressionParameters.Parameter newParam = new VRCExpressionParameters.Parameter
        {
            name = name,
            valueType = VRCExpressionParameters.ValueType.Bool,
            defaultValue = 0
        };

        List<VRCExpressionParameters.Parameter> newParams = new List<VRCExpressionParameters.Parameter>(target.parameters);
        newParams.Add(newParam);
        target.parameters = newParams.ToArray();

        EditorUtility.SetDirty(target);
        AssetDatabase.SaveAssets();

        return newParam;
    }
}