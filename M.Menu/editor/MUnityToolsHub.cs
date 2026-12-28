using System;
using UnityEditor;
using UnityEngine;

public class MUnityToolsHub : EditorWindow
{
    private Vector2 scrollPosition;
    private string searchText = "";
    private int selectedCategory;

    private readonly string[] categories = new[]
    {
        "Todas",
        "Animación",
        "Parámetros",
        "Editor",
        "Ayuda"
    };

    [MenuItem("M <3 Menu/Tools Hub", false, 0)]
    [MenuItem("M Unity Tools/Principal", false, 0)]
    public static void ShowWindow()
    {
        MUnityToolsHub window = GetWindow<MUnityToolsHub>("M Unity Tools");
        window.minSize = new Vector2(520f, 620f);
        window.Show();
    }

    [MenuItem("M <3 Menu/Tools Hub", true)]
    private static bool ShowWindowValidate()
    {
        return true;
    }

    [MenuItem("M Unity Tools/Bool Creators/Main Menu Creation", false, 100)]
    [MenuItem("M Unity Tools/Animación/Main Menu Creation", false, 100)]
    private static void OpenMainMenuCreation()
    {
        EditorApplication.ExecuteMenuItem("M <3 Menu/Main Menu Creation");
    }

    [MenuItem("M Unity Tools/Ints Creator/iNTS Creator", false, 101)]
    [MenuItem("M Unity Tools/Animación/iNTS Creator", false, 101)]
    private static void OpenIntsCreator()
    {
        EditorApplication.ExecuteMenuItem("M <3 Menu/Ints Creator/iNTS Creator");
    }

    [MenuItem("M Unity Tools/Animación/Create On Animation", false, 102)]
    private static void CreateOnAnimation()
    {
        CreateFastAnimation(false);
    }

    [MenuItem("M Unity Tools/Animación/Create Off Animation", false, 103)]
    private static void CreateOffAnimation()
    {
        CreateFastAnimation(true);
    }

    [MenuItem("M Unity Tools/Bool Creators/Parameters Generator", false, 110)]
    [MenuItem("M Unity Tools/Parámetros/Parameters Generator", false, 110)]
    private static void OpenParametersGenerator()
    {
        EditorApplication.ExecuteMenuItem("M <3 Menu/Parameters Generator");
    }

    [MenuItem("M Unity Tools/Parámetros/FX To Menu Parameter", false, 111)]
    private static void OpenFxToMenuParameter()
    {
        EditorApplication.ExecuteMenuItem("Tools/FX To Menu Parameter");
    }

    [MenuItem("M Unity Tools/Editor/Toggle Active", false, 120)]
    private static void ToggleActive()
    {
        EditorApplication.ExecuteMenuItem("GameObject/Toggle Active");
    }

    [MenuItem("M Unity Tools/Editor/Inspector Lock", false, 121)]
    private static void ToggleInspectorLock()
    {
        EditorApplication.ExecuteMenuItem("Edit/Block Inspector");
    }

    [MenuItem("M Unity Tools/Editor/Folder Inspector Detection", false, 122)]
    private static void ConfigureFolderDetection()
    {
        EditorApplication.ExecuteMenuItem("M <3 Menu/Folder Inspector Detection");
    }

    [MenuItem("M Unity Tools/Ayuda/Atajos y herramientas", false, 130)]
    private static void OpenHelp()
    {
        MUnityToolsHub window = GetWindow<MUnityToolsHub>("M Unity Tools");
        window.selectedCategory = 4;
        window.minSize = new Vector2(520f, 620f);
        window.Show();
    }

    private void OnGUI()
    {
        DrawHeader();
        DrawSearchAndCategories();

        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

        DrawCategoryTitle();

        DrawTool(
            "Bool Creator",
            "Crea clips On/Off, parámetros Bool, layers y asigna animaciones automáticamente.",
            "Abrir",
            "M <3 Menu/Main Menu Creation",
            1,
            "Sin atajo",
            "M <3 Menu/Bool Creators/Main Menu Creation");

        DrawTool(
            "Bool Parameters Generator",
            "Captura objetos seleccionados y los crea como parámetros Bool en VRCExpressionParameters.",
            "Abrir",
            "M <3 Menu/Parameters Generator",
            2,
            "Sin atajo",
            "M <3 Menu/Bool Creators/Parameters Generator");

        DrawTool(
            "Ints Creator",
            "Crea estados numerados controlados por parámetros Int y configura sus transiciones.",
            "Abrir",
            "M <3 Menu/Ints Creator/iNTS Creator",
            1,
            "Sin atajo",
            "M <3 Menu/Ints Creator/iNTS Creator");

        DrawTool(
            "FX To Menu Parameter",
            "Transfiere parámetros Bool, Float e Int desde un Animator Controller a parámetros de expresión.",
            "Abrir",
            "Tools/FX To Menu Parameter",
            2,
            "Sin atajo",
            "Tools/FX To Menu Parameter");

        DrawTool(
            "Create On/Off Animation",
            "Crea animaciones para activar o desactivar los GameObjects seleccionados.",
            "Abrir acciones",
            ShowFastAnimationMenu,
            1,
            "Menú contextual",
            "GameObject/Create On/Off Animation");

        DrawTool(
            "Toggle Active",
            "Activa todos los objetos seleccionados si alguno está desactivado; en caso contrario, los desactiva.",
            "Alternar",
            "GameObject/Toggle Active &a",
            3,
            "Alt + A",
            "GameObject/Toggle Active");

        DrawTool(
            "Inspector Lock",
            "Bloquea o desbloquea el Inspector de Unity.",
            "Alternar",
            "Edit/Block Inspector",
            3,
            "Ctrl + E",
            "Edit/Block Inspector");

        DrawTool(
            "Folder Inspector Detection",
            "Bloquea el Inspector al seleccionar carpetas y lo desbloquea al seleccionar otros assets.",
            "Configurar",
            "M <3 Menu/Folder Inspector Detection",
            3,
            "Sin atajo",
            "M <3 Menu/Folder Inspector Detection");

        DrawTool(
            "Scene Focus",
            "Devuelve el foco a la ventana Scene al entrar en modo Play.",
            4,
            "Automático",
            "Sin menú propio");

        DrawTool(
            "Ayuda de atajos",
            "Alt + A alterna objetos activos. Ctrl + E bloquea el Inspector en Windows. Cmd + E usa el mismo comando en macOS.",
            4,
            "Alt + A / Ctrl + E",
            "M Unity Tools");

        EditorGUILayout.EndScrollView();
    }

    private void DrawHeader()
    {
        EditorGUILayout.Space(10f);
        EditorGUILayout.BeginHorizontal();
        GUILayout.Space(8f);
        EditorGUILayout.BeginVertical();
        EditorGUILayout.LabelField("M Unity Tools", EditorStyles.boldLabel);
        EditorGUILayout.LabelField(
            "Centro de herramientas para animaciones, parámetros y utilidades del Editor.",
            EditorStyles.wordWrappedMiniLabel);
        EditorGUILayout.EndVertical();
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.Space(6f);
    }

    private void DrawSearchAndCategories()
    {
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("Buscar", GUILayout.Width(48f));
        searchText = EditorGUILayout.TextField(searchText);
        if (GUILayout.Button("Limpiar", GUILayout.Width(58f)))
        {
            searchText = "";
            GUI.FocusControl(null);
        }
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.Space(4f);
        selectedCategory = GUILayout.Toolbar(selectedCategory, categories);
        EditorGUILayout.Space(8f);
    }

    private void DrawCategoryTitle()
    {
        string title = selectedCategory == 0 ? "Todas las herramientas" : categories[selectedCategory];
        EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
        EditorGUILayout.Space(4f);
    }

    private void DrawTool(
        string title,
        string description,
        int category,
        string shortcut,
        string menuLocation)
    {
        DrawTool(title, description, null, (Action)null, category, shortcut, menuLocation);
    }

    private void DrawTool(
        string title,
        string description,
        string actionLabel,
        string menuPath,
        int category,
        string shortcut,
        string menuLocation)
    {
        DrawTool(title, description, actionLabel, () =>
        {
            if (!string.IsNullOrEmpty(menuPath))
            {
                EditorApplication.ExecuteMenuItem(menuPath);
            }
        }, category, shortcut, menuLocation);
    }

    private void DrawTool(
        string title,
        string description,
        string actionLabel,
        Action action,
        int category,
        string shortcut,
        string menuLocation)
    {
        if (selectedCategory != 0 && selectedCategory != category)
        {
            return;
        }

        if (!string.IsNullOrEmpty(searchText))
        {
            string haystack = (title + " " + description + " " + menuLocation + " " + shortcut).ToLowerInvariant();
            if (!haystack.Contains(searchText.Trim().ToLowerInvariant()))
            {
                return;
            }
        }

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
        EditorGUILayout.LabelField(description, EditorStyles.wordWrappedLabel);

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Atajo: " + shortcut, EditorStyles.miniLabel, GUILayout.Width(150f));
        EditorGUILayout.LabelField("Menú: " + menuLocation, EditorStyles.miniLabel);
        EditorGUILayout.EndHorizontal();

        if (!string.IsNullOrEmpty(actionLabel) && action != null)
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            if (GUILayout.Button(actionLabel, GUILayout.Width(120f), GUILayout.Height(26f)))
            {
                action.Invoke();
            }
            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndVertical();
        EditorGUILayout.Space(6f);
    }

    private static void ShowFastAnimationMenu()
    {
        GenericMenu menu = new GenericMenu();
        menu.AddItem(
            new GUIContent("Create On Animation"),
            false,
            () => CreateFastAnimation(false));
        menu.AddItem(
            new GUIContent("Create Off Animation"),
            false,
            () => CreateFastAnimation(true));
        menu.ShowAsContext();
    }

    private static void CreateFastAnimation(bool hide)
    {
        foreach (GameObject selectedObject in Selection.gameObjects)
        {
            if (selectedObject != null)
            {
                AnimationCreator.CreateAnimation(selectedObject, hide);
            }
        }

        if (Selection.gameObjects.Length == 0)
        {
            Debug.LogWarning("[M Unity Tools] Selecciona al menos un GameObject.");
        }
    }
}
