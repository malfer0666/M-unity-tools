using System;
using UnityEditor;
using UnityEngine;

public class MUnityToolsHub : EditorWindow
{
    private enum ToolLanguage
    {
        Spanish,
        English,
        Japanese
    }

    private const string LanguagePreferenceKey = "MUnityToolsHub.Language";
    private readonly string[] languageNames = { "Español", "English", "日本語" };

    private Vector2 scrollPosition;
    private string searchText = "";
    private int selectedCategory;
    private ToolLanguage language;

    private void OnEnable()
    {
        language = (ToolLanguage)EditorPrefs.GetInt(
            LanguagePreferenceKey,
            (int)ToolLanguage.Spanish);

        if (!System.Enum.IsDefined(typeof(ToolLanguage), language))
        {
            language = ToolLanguage.Spanish;
        }
    }

    [MenuItem("M Unity Tools/Principal", false, 0)]
    public static void ShowWindow()
    {
        MUnityToolsHub window = GetWindow<MUnityToolsHub>("M Unity Tools");
        window.minSize = new Vector2(520f, 620f);
        window.Show();
    }

    [MenuItem("M Unity Tools/Bool Creators/Main Menu Creation", false, 100)]
    [MenuItem("M Unity Tools/Animación/Main Menu Creation", false, 100)]
    private static void OpenMainMenuCreation()
    {
        EditorApplication.ExecuteMenuItem("M Unity Tools/Bool Creators/Main Menu Creation");
    }

    [MenuItem("M Unity Tools/Ints Creator/iNTS Creator", false, 101)]
    [MenuItem("M Unity Tools/Animación/iNTS Creator", false, 101)]
    private static void OpenIntsCreator()
    {
        EditorApplication.ExecuteMenuItem("M Unity Tools/Ints Creator/iNTS Creator");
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
        EditorApplication.ExecuteMenuItem("M Unity Tools/Bool Creators/Parameters Generator");
    }

    [MenuItem("M Unity Tools/Parámetros/FX To Menu Parameter", false, 111)]
    private static void OpenFxToMenuParameter()
    {
        EditorApplication.ExecuteMenuItem("M Unity Tools/Parámetros/FX To Menu Parameter");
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
        EditorApplication.ExecuteMenuItem("M Unity Tools/Editor/Folder Inspector Detection");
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
            GetText("Bool Creator"),
            GetText("Bool Creator Description"),
            GetText("Open"),
            "M Unity Tools/Bool Creators/Main Menu Creation",
            1,
            GetText("No Shortcut"),
            "M Unity Tools/Bool Creators/Main Menu Creation");

        DrawTool(
            GetText("Bool Parameters Generator"),
            GetText("Parameters Generator Description"),
            GetText("Open"),
            "M Unity Tools/Bool Creators/Parameters Generator",
            2,
            GetText("No Shortcut"),
            "M Unity Tools/Bool Creators/Parameters Generator");

        DrawTool(
            GetText("Ints Creator"),
            GetText("Ints Creator Description"),
            GetText("Open"),
            "M Unity Tools/Ints Creator/iNTS Creator",
            1,
            GetText("No Shortcut"),
            "M Unity Tools/Ints Creator/iNTS Creator");

        DrawTool(
            GetText("FX To Menu Parameter"),
            GetText("FX Parameter Description"),
            GetText("Open"),
            "M Unity Tools/Parámetros/FX To Menu Parameter",
            2,
            GetText("No Shortcut"),
            "M Unity Tools/Parámetros/FX To Menu Parameter");

        DrawTool(
            GetText("Create On/Off Animation"),
            GetText("On Off Animation Description"),
            GetText("Open Actions"),
            ShowFastAnimationMenu,
            1,
            GetText("Context Menu"),
            "GameObject/Create On/Off Animation");

        DrawTool(
            GetText("Toggle Active"),
            GetText("Toggle Active Description"),
            GetText("Toggle"),
            "GameObject/Toggle Active &a",
            3,
            "Alt + A",
            "GameObject/Toggle Active");

        DrawTool(
            GetText("Inspector Lock"),
            GetText("Inspector Lock Description"),
            GetText("Toggle"),
            "Edit/Block Inspector",
            3,
            "Ctrl + E",
            "Edit/Block Inspector");

        DrawTool(
            GetText("Folder Inspector Detection"),
            GetText("Folder Detection Description"),
            GetText("Configure"),
            "M Unity Tools/Editor/Folder Inspector Detection",
            3,
            GetText("No Shortcut"),
            "M Unity Tools/Editor/Folder Inspector Detection");

        DrawTool(
            GetText("Scene Focus"),
            GetText("Scene Focus Description"),
            4,
            GetText("Automatic"),
            GetText("No Own Menu"));

        DrawTool(
            GetText("Shortcut Help"),
            GetText("Shortcut Help Description"),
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
            GetText("Header Description"),
            EditorStyles.wordWrappedMiniLabel);
        EditorGUILayout.EndVertical();
        EditorGUILayout.LabelField(GetText("Language") + ":", GUILayout.Width(70f));
        int languageIndex = (int)language;
        int selectedLanguage = EditorGUILayout.Popup(languageIndex, languageNames, GUILayout.Width(110f));
        if (selectedLanguage != languageIndex)
        {
            language = (ToolLanguage)selectedLanguage;
            EditorPrefs.SetInt(LanguagePreferenceKey, selectedLanguage);
        }
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.Space(6f);
    }

    private void DrawSearchAndCategories()
    {
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label(GetText("Search"), GUILayout.Width(48f));
        searchText = EditorGUILayout.TextField(searchText);
        if (GUILayout.Button(GetText("Clear"), GUILayout.Width(58f)))
        {
            searchText = "";
            GUI.FocusControl(null);
        }
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.Space(4f);
        selectedCategory = GUILayout.Toolbar(selectedCategory, GetCategories());
        EditorGUILayout.Space(8f);
    }

    private void DrawCategoryTitle()
    {
        string[] categories = GetCategories();
        string title = selectedCategory == 0 ? GetText("All Tools") : categories[selectedCategory];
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
        EditorGUILayout.LabelField(GetText("Shortcut") + ": " + shortcut, EditorStyles.miniLabel, GUILayout.Width(150f));
        EditorGUILayout.LabelField(GetText("Menu") + ": " + menuLocation, EditorStyles.miniLabel);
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

    private string[] GetCategories()
    {
        switch (language)
        {
            case ToolLanguage.English:
                return new[] { "All", "Animation", "Parameters", "Editor", "Help" };
            case ToolLanguage.Japanese:
                return new[] { "すべて", "アニメーション", "パラメーター", "エディター", "ヘルプ" };
            default:
                return new[] { "Todas", "Animación", "Parámetros", "Editor", "Ayuda" };
        }
    }

    private string GetText(string key)
    {
        switch (language)
        {
            case ToolLanguage.English:
                return GetEnglishText(key);
            case ToolLanguage.Japanese:
                return GetJapaneseText(key);
            default:
                return GetSpanishText(key);
        }
    }

    private static string GetSpanishText(string key)
    {
        switch (key)
        {
            case "Create On Animation": return "Crear animación On";
            case "Create Off Animation": return "Crear animación Off";
            case "Header Description": return "Centro de herramientas para animaciones, parámetros y utilidades del Editor.";
            case "Language": return "Idioma";
            case "Search": return "Buscar";
            case "Clear": return "Limpiar";
            case "All Tools": return "Todas las herramientas";
            case "Shortcut": return "Atajo";
            case "Menu": return "Menú";
            case "Open": return "Abrir";
            case "Open Actions": return "Abrir acciones";
            case "Toggle": return "Alternar";
            case "Configure": return "Configurar";
            case "No Shortcut": return "Sin atajo";
            case "Context Menu": return "Menú contextual";
            case "Automatic": return "Automático";
            case "No Own Menu": return "Sin menú propio";
            case "Bool Creator": return "Bool Creator";
            case "Bool Creator Description": return "Crea clips On/Off, parámetros Bool, layers y asigna animaciones automáticamente.";
            case "Bool Parameters Generator": return "Generador de parámetros Bool";
            case "Parameters Generator Description": return "Captura objetos seleccionados y los crea como parámetros Bool en VRCExpressionParameters.";
            case "Ints Creator": return "Ints Creator";
            case "Ints Creator Description": return "Crea estados numerados controlados por parámetros Int y configura sus transiciones.";
            case "FX To Menu Parameter": return "FX a parámetro de menú";
            case "FX Parameter Description": return "Transfiere parámetros Bool, Float e Int desde un Animator Controller a parámetros de expresión.";
            case "Create On/Off Animation": return "Crear animación On/Off";
            case "On Off Animation Description": return "Crea animaciones para activar o desactivar los GameObjects seleccionados.";
            case "Toggle Active": return "Alternar activos";
            case "Toggle Active Description": return "Activa todos los objetos seleccionados si alguno está desactivado; en caso contrario, los desactiva.";
            case "Inspector Lock": return "Bloqueo del Inspector";
            case "Inspector Lock Description": return "Bloquea o desbloquea el Inspector de Unity.";
            case "Folder Inspector Detection": return "Detección de carpetas";
            case "Folder Detection Description": return "Bloquea el Inspector al seleccionar carpetas y lo desbloquea al seleccionar otros assets.";
            case "Scene Focus": return "Foco de escena";
            case "Scene Focus Description": return "Devuelve el foco a la ventana Scene al entrar en modo Play.";
            case "Shortcut Help": return "Ayuda de atajos";
            case "Shortcut Help Description": return "Alt + A alterna objetos activos. Ctrl + E bloquea el Inspector en Windows. Cmd + E usa el mismo comando en macOS.";
            default: return key;
        }
    }

    private static string GetEnglishText(string key)
    {
        switch (key)
        {
            case "Create On Animation": return "Create On Animation";
            case "Create Off Animation": return "Create Off Animation";
            case "Header Description": return "Tool center for animations, parameters and Editor utilities.";
            case "Language": return "Language";
            case "Search": return "Search";
            case "Clear": return "Clear";
            case "All Tools": return "All tools";
            case "Shortcut": return "Shortcut";
            case "Menu": return "Menu";
            case "Open": return "Open";
            case "Open Actions": return "Open actions";
            case "Toggle": return "Toggle";
            case "Configure": return "Configure";
            case "No Shortcut": return "No shortcut";
            case "Context Menu": return "Context menu";
            case "Automatic": return "Automatic";
            case "No Own Menu": return "No own menu";
            case "Bool Creator": return "Bool Creator";
            case "Bool Creator Description": return "Creates On/Off clips, Bool parameters, layers and assigns animations automatically.";
            case "Bool Parameters Generator": return "Bool Parameters Generator";
            case "Parameters Generator Description": return "Captures selected objects and creates Bool parameters in VRCExpressionParameters.";
            case "Ints Creator": return "Ints Creator";
            case "Ints Creator Description": return "Creates numbered states controlled by Int parameters and configures transitions.";
            case "FX To Menu Parameter": return "FX to Menu Parameter";
            case "FX Parameter Description": return "Transfers Bool, Float and Int parameters from an Animator Controller to expression parameters.";
            case "Create On/Off Animation": return "Create On/Off Animation";
            case "On Off Animation Description": return "Creates animations to enable or disable the selected GameObjects.";
            case "Toggle Active": return "Toggle Active";
            case "Toggle Active Description": return "Activates every selected object if any is disabled; otherwise disables them.";
            case "Inspector Lock": return "Inspector Lock";
            case "Inspector Lock Description": return "Locks or unlocks the Unity Inspector.";
            case "Folder Inspector Detection": return "Folder Inspector Detection";
            case "Folder Detection Description": return "Locks the Inspector for folders and unlocks it for other assets.";
            case "Scene Focus": return "Scene Focus";
            case "Scene Focus Description": return "Returns focus to the Scene window when entering Play mode.";
            case "Shortcut Help": return "Shortcut Help";
            case "Shortcut Help Description": return "Alt + A toggles active objects. Ctrl + E locks the Inspector on Windows. Cmd + E uses the same command on macOS.";
            default: return key;
        }
    }

    private static string GetJapaneseText(string key)
    {
        switch (key)
        {
            case "Create On Animation": return "Onアニメーションを作成";
            case "Create Off Animation": return "Offアニメーションを作成";
            case "Header Description": return "アニメーション、パラメーター、エディターユーティリティのツールセンターです。";
            case "Language": return "言語";
            case "Search": return "検索";
            case "Clear": return "クリア";
            case "All Tools": return "すべてのツール";
            case "Shortcut": return "ショートカット";
            case "Menu": return "メニュー";
            case "Open": return "開く";
            case "Open Actions": return "操作を開く";
            case "Toggle": return "切り替え";
            case "Configure": return "設定";
            case "No Shortcut": return "ショートカットなし";
            case "Context Menu": return "コンテキストメニュー";
            case "Automatic": return "自動";
            case "No Own Menu": return "専用メニューなし";
            case "Bool Creator": return "Bool Creator";
            case "Bool Creator Description": return "On/Offクリップ、Boolパラメーター、レイヤーを作成し、アニメーションを自動割り当てします。";
            case "Bool Parameters Generator": return "Boolパラメーター生成";
            case "Parameters Generator Description": return "選択したオブジェクトを取得し、VRCExpressionParametersにBoolパラメーターを作成します。";
            case "Ints Creator": return "Ints Creator";
            case "Ints Creator Description": return "Intパラメーターで制御する番号付きステートを作成し、トランジションを設定します。";
            case "FX To Menu Parameter": return "FXからメニューパラメーターへ";
            case "FX Parameter Description": return "Animator ControllerのBool、Float、Intパラメーターを表情パラメーターへ転送します。";
            case "Create On/Off Animation": return "On/Offアニメーションを作成";
            case "On Off Animation Description": return "選択したGameObjectを有効または無効にするアニメーションを作成します。";
            case "Toggle Active": return "アクティブ状態を切り替え";
            case "Toggle Active Description": return "選択オブジェクトの一つでも無効なら全て有効化し、全て有効なら全て無効化します。";
            case "Inspector Lock": return "Inspectorロック";
            case "Inspector Lock Description": return "Unity Inspectorをロックまたはロック解除します。";
            case "Folder Inspector Detection": return "フォルダー検出";
            case "Folder Detection Description": return "フォルダー選択時はInspectorをロックし、他のアセット選択時はロック解除します。";
            case "Scene Focus": return "シーンフォーカス";
            case "Scene Focus Description": return "再生モード開始時にSceneウィンドウへフォーカスを戻します。";
            case "Shortcut Help": return "ショートカットヘルプ";
            case "Shortcut Help Description": return "Alt + Aでオブジェクトのアクティブ状態を切り替えます。WindowsではCtrl + E、macOSではCmd + EでInspectorをロックします。";
            default: return key;
        }
    }

    private void ShowFastAnimationMenu()
    {
        GenericMenu menu = new GenericMenu();
        menu.AddItem(
            new GUIContent(GetText("Create On Animation")),
            false,
            () => CreateFastAnimation(false));
        menu.AddItem(
            new GUIContent(GetText("Create Off Animation")),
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
