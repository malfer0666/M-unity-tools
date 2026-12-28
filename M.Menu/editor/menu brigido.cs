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
    private VRCExpressionParameters expressionParameters;
    private bool createExpressionParameters = true;
    private bool createAnimations = true;
    private bool createLayers = true;
    private bool assignAnimations = true;
    private Vector2 scrollPosition;

    private const string SelectedControllerKey = "SelectedAnimatorController";
    private const string SelectedExpressionParametersKey = "SelectedExpressionParameters";

    private void AgregarObjetosSeleccionados()
    {
        GameObject[] selection = Selection.gameObjects;

        foreach (var obj in selection)
        {
            ObjectManager.AgregarObjeto(obj);
        }
    }

    [MenuItem("M <3 Menu/Main Menu Creation")]
    [MenuItem("M <3 Menu/Bool Creators/Main Menu Creation", false, 301)]
    [MenuItem("M Unity Tools/Bool Creators/Main Menu Creation", false, 301)]
    public static void Init()
    {
        AnimationMenu window = GetWindow<AnimationMenu>("Main Menu Creation");
        window.minSize = new Vector2(460f, 520f);
    }

    private void OnEnable()
    {
        // Cargar la selección del Animator Controller desde las preferencias del editor
        string controllerPath = EditorPrefs.GetString(SelectedControllerKey);
        if (!string.IsNullOrEmpty(controllerPath))
        {
            animatorController = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        }

        string expressionParametersPath = EditorPrefs.GetString(SelectedExpressionParametersKey);
        if (!string.IsNullOrEmpty(expressionParametersPath))
        {
            expressionParameters = AssetDatabase.LoadAssetAtPath<VRCExpressionParameters>(expressionParametersPath);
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

        if (expressionParameters != null)
        {
            string expressionParametersPath = AssetDatabase.GetAssetPath(expressionParameters);
            EditorPrefs.SetString(SelectedExpressionParametersKey, expressionParametersPath);
        }
    }

    public void OnGUI()
    {
        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

        GUILayout.Label("Main Menu Creation", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Selecciona los objetos, el Animator Controller y los elementos que quieres generar.",
            MessageType.Info);

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        GUILayout.Label("1. Recursos", EditorStyles.boldLabel);

        animatorController = EditorGUILayout.ObjectField(
            "Animator Controller",
            animatorController,
            typeof(AnimatorController),
            false) as AnimatorController;

        expressionParameters = EditorGUILayout.ObjectField(
            "VRC Expression Parameters",
            expressionParameters,
            typeof(VRCExpressionParameters),
            false) as VRCExpressionParameters;

        EditorGUILayout.EndVertical();
        EditorGUILayout.Space(6f);

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        GUILayout.Label("2. Objetos", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Agregar selección"))
        {
            AgregarObjetosSeleccionados();
        }
        if (GUILayout.Button("Limpiar lista"))
        {
            ObjectManager.selectedObjects.Clear();
        }
        EditorGUILayout.EndHorizontal();

        ObjectManager.selectedObjects.RemoveAll(obj => obj == null);
        if (ObjectManager.selectedObjects.Count == 0)
        {
            EditorGUILayout.HelpBox("No hay objetos en la lista.", MessageType.Warning);
        }
        else
        {
            for (int i = ObjectManager.selectedObjects.Count - 1; i >= 0; i--)
            {
                GameObject obj = ObjectManager.selectedObjects[i];
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.ObjectField(obj, typeof(GameObject), true);
                if (GUILayout.Button("Quitar", GUILayout.Width(70f)))
                {
                    ObjectManager.selectedObjects.RemoveAt(i);
                }
                EditorGUILayout.EndHorizontal();
            }
        }

        EditorGUILayout.EndVertical();
        EditorGUILayout.Space(6f);

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        GUILayout.Label("3. Opciones", EditorStyles.boldLabel);
        createAnimations = EditorGUILayout.ToggleLeft("Crear clips On y Off", createAnimations);
        createLayers = EditorGUILayout.ToggleLeft("Crear parámetros Bool y layers en el Animator", createLayers);
        assignAnimations = EditorGUILayout.ToggleLeft("Asignar clips a los estados automáticamente", assignAnimations);
        createExpressionParameters = EditorGUILayout.ToggleLeft("Crear parámetros Bool en VRCExpressionParameters", createExpressionParameters);

        EditorGUILayout.HelpBox(
            createExpressionParameters
                ? "Se requiere el asset VRC Expression Parameters."
                : "Solo se generará contenido para el Animator Controller.",
            createExpressionParameters ? MessageType.Info : MessageType.None);
        EditorGUILayout.EndVertical();
        EditorGUILayout.Space(8f);

        GUI.enabled = ObjectManager.selectedObjects.Count > 0;
        if (GUILayout.Button("Crear configuración seleccionada", GUILayout.Height(36f)))
        {
            CreateSelectedConfiguration();
        }
        GUI.enabled = true;

        EditorGUILayout.EndScrollView();
    }

    void CreateSelectedConfiguration()
    {
        ObjectManager.selectedObjects.RemoveAll(obj => obj == null);
        if (ObjectManager.selectedObjects.Count == 0)
        {
            EditorUtility.DisplayDialog(
                "Main Menu Creation",
                "Agrega al menos un objeto a la lista.",
                "Aceptar");
            return;
        }

        bool needsAnimatorController =
            createAnimations || createLayers || assignAnimations;
        if (needsAnimatorController && animatorController == null)
        {
            EditorUtility.DisplayDialog(
                "Main Menu Creation",
                "Selecciona un Animator Controller para las opciones del Animator.",
                "Aceptar");
            return;
        }

        if (createExpressionParameters && expressionParameters == null)
        {
            EditorUtility.DisplayDialog(
                "Main Menu Creation",
                "Selecciona un asset VRC Expression Parameters o desmarca la opción.",
                "Aceptar");
            return;
        }

        if (createAnimations)
        {
            CreateAnimations(ObjectManager.selectedObjects, true);
            CreateAnimations(ObjectManager.selectedObjects, false);
        }

        if (createLayers)
        {
            CreateLayers(ObjectManager.selectedObjects);
        }

        if (assignAnimations)
        {
            AutoAssignAnimations();
        }

        if (createExpressionParameters)
        {
            int created = 0;
            foreach (GameObject obj in ObjectManager.selectedObjects)
            {
                if (obj != null && AddExpressionParameter(expressionParameters, obj.name))
                {
                    created++;
                }
            }

            EditorUtility.SetDirty(expressionParameters);
            AssetDatabase.SaveAssets();
            Debug.LogFormat(
                "[M Unity Tools] Se crearon {0} parámetros VRC nuevos.",
                created);
        }

        EditorUtility.DisplayDialog(
            "Main Menu Creation",
            "Configuración creada correctamente.",
            "Aceptar");
        AssetDatabase.Refresh();
    }

    private bool AddExpressionParameter(VRCExpressionParameters target, string name)
    {
        if (target == null || string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        if (target.parameters != null &&
            target.parameters.Any(parameter => parameter.name == name))
        {
            return false;
        }

        VRCExpressionParameters.Parameter[] parameters =
            target.parameters ?? new VRCExpressionParameters.Parameter[0];
        Array.Resize(ref parameters, parameters.Length + 1);
        parameters[parameters.Length - 1] = new VRCExpressionParameters.Parameter
        {
            name = name,
            valueType = VRCExpressionParameters.ValueType.Bool,
            defaultValue = 0
        };
        target.parameters = parameters;
        return true;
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
    [MenuItem("M <3 Menu/Bool Creators/Parameters Generator", false, 302)]
    [MenuItem("M Unity Tools/Bool Creators/Parameters Generator", false, 302)]
    public static void ShowWindow()
    {
        ParametersGenerator window = GetWindow<ParametersGenerator>("Parameters Generator");
        window.minSize = new Vector2(420f, 480f);
    }

    private void OnGUI()
    {
        string selectedParametersPath = EditorPrefs.GetString(ChangeParametersKey);
        if (Change_Parameters == null && !string.IsNullOrEmpty(selectedParametersPath))
        {
            Change_Parameters = AssetDatabase.LoadAssetAtPath<VRCExpressionParameters>(selectedParametersPath);
        }

        GUILayout.Label("Generador de parámetros VRC", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Captura los GameObjects seleccionados y crea parámetros Bool con el nombre de cada uno.",
            MessageType.Info);

        Change_Parameters = EditorGUILayout.ObjectField(
            "VRC Expression Parameters",
            Change_Parameters,
            typeof(VRCExpressionParameters),
            false) as VRCExpressionParameters;

        if (Change_Parameters != null)
        {
            string selectedExpressionParametersPath = AssetDatabase.GetAssetPath(Change_Parameters);
            EditorPrefs.SetString(ChangeParametersKey, selectedExpressionParametersPath);
        }

        if (Change_Parameters == null)
        {
            EditorGUILayout.HelpBox(
                "Selecciona un asset VRC Expression Parameters.",
                MessageType.Error);
            return;
        }

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        GUILayout.Label("1. Objetos capturados", EditorStyles.boldLabel);
        if (GUILayout.Button("Agregar selección de la jerarquía"))
        {
            CaptureObjectNames();
        }

        EditorGUILayout.BeginHorizontal();
        GUILayout.Label(
            ObjectManager.selectedObjects.Count == 1
                ? "1 objeto"
                : ObjectManager.selectedObjects.Count + " objetos",
            EditorStyles.miniBoldLabel);
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("Limpiar", GUILayout.Width(70f)))
        {
            ObjectManager.selectedObjects.Clear();
        }
        EditorGUILayout.EndHorizontal();

        for (int i = ObjectManager.selectedObjects.Count - 1; i >= 0; i--)
        {
            GameObject obj = ObjectManager.selectedObjects[i];

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.ObjectField(obj, typeof(GameObject), true);

            bool duplicate = HasParameter(Change_Parameters, obj.name);
            EditorGUILayout.LabelField(
                duplicate ? "Ya existe" : "Se creará",
                GUILayout.Width(70f));

            if (GUILayout.Button("Quitar", GUILayout.Width(70f)))
            {
                ObjectManager.selectedObjects.RemoveAt(i);
            }

            EditorGUILayout.EndHorizontal();
        }
        EditorGUILayout.EndVertical();

        EditorGUILayout.Space();

        GUI.enabled = ObjectManager.selectedObjects.Count > 0;
        if (GUILayout.Button("Crear parámetros Bool", GUILayout.Height(36f)))
        {
            CreateParametersFromCapturedNames();
        }
        GUI.enabled = true;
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
        if (Change_Parameters == null)
        {
            EditorUtility.DisplayDialog(
                "Generador de parámetros",
                "Selecciona un asset VRC Expression Parameters.",
                "Aceptar");
            return;
        }

        int created = 0;
        foreach (var obj in ObjectManager.selectedObjects)
        {
            if (obj != null &&
                AddExpressionParameter(Change_Parameters, obj.name) != null)
            {
                created++;
            }
        }

        EditorUtility.SetDirty(Change_Parameters);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog(
            "Generador de parámetros",
            created == 1
                ? "Se creó 1 parámetro Bool."
                : "Se crearon " + created + " parámetros Bool.",
            "Aceptar");
    }

    private bool HasParameter(VRCExpressionParameters target, string name)
    {
        return target != null &&
            target.parameters != null &&
            target.parameters.Any(parameter => parameter.name == name);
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

        if (target.parameters != null)
        {
            foreach (var param in target.parameters)
            {
                if (param.name == name)
                {
                    return null;
                }
            }
        }

        VRCExpressionParameters.Parameter newParam = new VRCExpressionParameters.Parameter
        {
            name = name,
            valueType = VRCExpressionParameters.ValueType.Bool,
            defaultValue = 0
        };

        List<VRCExpressionParameters.Parameter> newParams =
            target.parameters == null
                ? new List<VRCExpressionParameters.Parameter>()
                : new List<VRCExpressionParameters.Parameter>(target.parameters);
        newParams.Add(newParam);
        target.parameters = newParams.ToArray();

        EditorUtility.SetDirty(target);
        AssetDatabase.SaveAssets();

        return newParam;
    }
}