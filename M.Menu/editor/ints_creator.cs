using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.Collections.Generic;
using System.Linq;

public class AnimatorControllerInspectorWindow : EditorWindow
{
    private AnimatorController animatorController;
    private int selectedLayerIndex;
    private string parameterName = ""; // Puedes ajustar el nombre del parámetro según tus necesidades

    private Dictionary<string, AnimationClip> estadoAnimaciones = new Dictionary<string, AnimationClip>();

    [MenuItem("M <3 Menu/iNTS Creator")]
    public static void ShowWindow()
    {
        GetWindow<AnimatorControllerInspectorWindow>("iNTS Creator");
    }

    private void OnGUI()
    {
        GUILayout.Label("States in Animator Controller:");

        animatorController = EditorGUILayout.ObjectField("Animator Controller", animatorController, typeof(AnimatorController), false) as AnimatorController;

        if (animatorController != null)
        {
            // Allow editing the parameter name
            EditorGUILayout.Space();
            parameterName = EditorGUILayout.TextField("Nombre del Parámetro", parameterName);

            // Get layer names
            string[] layerNames = new string[animatorController.layers.Length];
            for (int i = 0; i < animatorController.layers.Length; i++)
            {
                layerNames[i] = animatorController.layers[i].name;
            }

            // Allow selecting the layer
            int prevSelectedLayerIndex = selectedLayerIndex;
            selectedLayerIndex = EditorGUILayout.Popup("Seleccionar Layer", selectedLayerIndex, layerNames);

            // Call DetectarYAsignarParametro if the layer selection changes
            if (prevSelectedLayerIndex != selectedLayerIndex)
            {
                AnimatorControllerLayer selectedLayer = animatorController.layers[selectedLayerIndex];
                AnimatorStateMachine stateMachine = selectedLayer.stateMachine;

                if (stateMachine != null)
                {
                    DetectarYAsignarParametro(stateMachine);
                }
            }

            // Buttons to call functions
            EditorGUILayout.Space();
            if (GUILayout.Button("Crear Siguiente Estado Numerado"))
            {
                CrearSiguienteEstadoNumerado();
            }

            EditorGUILayout.Space();
            if (GUILayout.Button("Asignar Nombres a los Estados"))
            {
                AsignarNombreAlEstado();
            }

            // Display states for the selected layer
            if (selectedLayerIndex >= 0 && selectedLayerIndex < animatorController.layers.Length)
            {
                AnimatorControllerLayer selectedLayer = animatorController.layers[selectedLayerIndex];
                AnimatorStateMachine stateMachine = selectedLayer.stateMachine;

                if (stateMachine != null)
                {
                    GUILayout.Label($"States in Layer: {selectedLayer.name}");

                    // Populate estadoAnimaciones dictionary for the selected layer
                    estadoAnimaciones.Clear();
                    foreach (ChildAnimatorState state in stateMachine.states)
                    {
                        estadoAnimaciones[state.state.name] = state.state.motion as AnimationClip;
                    }

                    foreach (ChildAnimatorState state in stateMachine.states)
                    {
                        EditorGUILayout.BeginHorizontal();
                        GUILayout.Label("State: " + state.state.name);

                        GUILayout.BeginHorizontal(GUILayout.MaxWidth(300f));
                        AnimationClip selectedAnimation = EditorGUILayout.ObjectField("", state.state.motion, typeof(AnimationClip), false) as AnimationClip;
                        GUILayout.EndHorizontal();

                        if (selectedAnimation != state.state.motion)
                        {
                            state.state.motion = selectedAnimation;
                            EditorUtility.SetDirty(animatorController);
                        }

                        EditorGUILayout.EndHorizontal();
                    }
                }
            }
        }
        else
        {
            GUILayout.Label("Please select an Animator Controller.");
        }
    }


    private void AsignarNombreAlEstado()
    {
        if (animatorController == null)
        {
            Debug.LogError("Selecciona un Animator Controller.");
            return;
        }

        if (selectedLayerIndex < 0 || selectedLayerIndex >= animatorController.layers.Length)
        {
            Debug.LogError("Selecciona un Layer válido.");
            return;
        }

        AnimatorControllerLayer layer = animatorController.layers[selectedLayerIndex];
        AnimatorStateMachine stateMachine = layer.stateMachine;
        if (stateMachine == null)
        {
            Debug.LogError($"El Layer '{layer.name}' no tiene una State Machine.");
            return;
        }

        foreach (ChildAnimatorState state in stateMachine.states)
        {
            string estadoNombre = state.state.name;

            if (estadoAnimaciones.TryGetValue(estadoNombre, out AnimationClip animacion))
            {
                if (animacion != null)
                {
                    // Reasignar nombre del estado según la animación
                    string nuevoNombre = $"{animacion.name}";
                    state.state.name = nuevoNombre;

                    Debug.Log($"Nombre del estado actualizado: '{estadoNombre}' -> '{nuevoNombre}'");
                }
                else
                {
                    Debug.LogWarning($"La animación asociada para el estado '{estadoNombre}' es nula.");
                }
            }
            else
            {
                Debug.LogWarning($"No se encontró animación asociada para el estado: '{estadoNombre}'");
            }
        }

        Debug.Log("Nombres de estados actualizados con éxito.");
    }

    private void CrearSiguienteEstadoNumerado()
    {
        if (animatorController == null)
        {
            Debug.LogError("Selecciona un Animator Controller.");
            return;
        }

        if (selectedLayerIndex < 0 || selectedLayerIndex >= animatorController.layers.Length)
        {
            Debug.LogError("Selecciona un Layer válido.");
            return;
        }

        string layerName = animatorController.layers[selectedLayerIndex].name;
        if (string.IsNullOrWhiteSpace(parameterName))
        {
            Debug.LogError("Introduce un nombre válido para el parámetro Int.");
            return;
        }

        AnimatorControllerLayer layer = animatorController.layers[selectedLayerIndex];
        AnimatorStateMachine stateMachine = layer.stateMachine;
        if (stateMachine == null)
        {
            Debug.LogError($"El Layer '{layerName}' no tiene una State Machine.");
            return;
        }

        // Crear el estado predeterminado si no existe
        AnimatorState defaultState = stateMachine.defaultState;
        if (defaultState == null)
        {
            defaultState = stateMachine.AddState("0");
        }

        // Obtener o crear el parámetro de int
        AnimatorControllerParameter intParameter = ObtenerOCrearParametroInt(animatorController, parameterName);
        if (intParameter == null)
        {
            Debug.LogError($"Ya existe '{parameterName}' con un tipo distinto de Int.");
            return;
        }

        // Encontrar el siguiente número disponible
        int nextNumber = ObtenerSiguienteNumeroDisponible(stateMachine);

        // Crear estado numerado y conectarlo al estado predeterminado
        AnimatorState state = stateMachine.AddState(nextNumber.ToString());
        state.motion = defaultState.motion;

        // Asignar valor específico al parámetro de int
        intParameter.defaultInt = nextNumber;

        // Crear transición de ida al estado numerado desde el estado predeterminado
        AnimatorStateTransition transitionIda = defaultState.AddTransition(state);
        ConfigurarTransicionNumerada(transitionIda, nextNumber, parameterName);

        // Crear transición de vuelta al estado predeterminado desde el estado numerado
        AnimatorStateTransition transitionVuelta = state.AddTransition(defaultState);
        ConfigurarTransicionNumerada1(transitionVuelta, nextNumber, parameterName);

        EditorUtility.SetDirty(animatorController);
        Debug.Log($"Estado numerado '{nextNumber}' creado en el Layer '{layerName}' con éxito.");
    }

    private void ConfigurarTransicionNumerada(AnimatorStateTransition transition, int number, string parameterName)
    {
        transition.AddCondition(AnimatorConditionMode.Equals, number, parameterName);
        transition.duration = 0f;
    }
        private void ConfigurarTransicionNumerada1(AnimatorStateTransition transition, int number, string parameterName)
    {
        transition.AddCondition(AnimatorConditionMode.NotEqual, number, parameterName);
        transition.duration = 0f;
    }

    private int ObtenerSiguienteNumeroDisponible(AnimatorStateMachine stateMachine)
    {
        // Obtener el número más alto de estados numerados existentes
        int nextNumber = 1;

        HashSet<int> existingNumbers = new HashSet<int>();

        foreach (ChildAnimatorState childState in stateMachine.states)
        {
            foreach (AnimatorStateTransition transition in childState.state.transitions)
            {
                foreach (AnimatorCondition condition in transition.conditions)
                {
                    if (condition.parameter == parameterName && condition.mode == AnimatorConditionMode.Equals)
                    {
                        existingNumbers.Add((int)condition.threshold);
                    }
                }
            }
        }

        // Encontrar el siguiente número disponible
        while (existingNumbers.Contains(nextNumber))
        {
            nextNumber++;
        }

        return nextNumber;
    }
    private void DetectarYAsignarParametro(AnimatorStateMachine stateMachine)
    {
        // Flag para indicar si se encontró un parámetro de tipo int
        bool parametroIntEncontrado = false;

        // Buscar un parámetro de tipo int en las transiciones
        foreach (ChildAnimatorState state in stateMachine.states)
        {
            foreach (AnimatorStateTransition transition in state.state.transitions)
            {
                foreach (AnimatorCondition condition in transition.conditions)
                {
                    // Obtener el nombre del parámetro
                    string paramName = condition.parameter;

                    // Verificar si el parámetro existe en el controlador y es de tipo int
                    if (paramName != null)
                    {
                        AnimatorControllerParameter[] parameters = animatorController.parameters;
                        AnimatorControllerParameter matchingParam = System.Array.Find(parameters, p => p.name == paramName);

                        if (matchingParam != null && matchingParam.type == AnimatorControllerParameterType.Int)
                        {
                            // Asignar el nombre del parámetro
                            parameterName = paramName;
                            parametroIntEncontrado = true;
                            break;  // Salir del bucle si se encuentra un parámetro int
                        }
                    }
                }

                // Si ya se encontró un parámetro int, no es necesario seguir buscando
                if (parametroIntEncontrado)
                    break;
            }
        }

        // Si no se detecta un parámetro de tipo int, borrar el nombre del parámetro
        if (!parametroIntEncontrado)
        {
            parameterName = "";
        }
    }

    private AnimatorControllerParameter ObtenerOCrearParametroInt(AnimatorController controller, string parameterName)
    {
        foreach (var parameter in controller.parameters)
        {
            if (parameter.name == parameterName)
            {
                return parameter.type == AnimatorControllerParameterType.Int
                    ? parameter
                    : null;
            }
        }

        AnimatorControllerParameter intParameter = new AnimatorControllerParameter
        {
            type = AnimatorControllerParameterType.Int,
            name = parameterName
        };
        controller.AddParameter(intParameter);
        return intParameter;
    }
}






