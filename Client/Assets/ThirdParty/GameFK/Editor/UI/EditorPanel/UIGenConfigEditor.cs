using MyGameFK.Editor.UI;
using MyGameFK.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;



public class UIGenConfigEditor : VisualElement
{
    public TemplateContainer Root { get; private set; }

    public UIGenConfigEditor()
    {
        OnCreate();
        OnInit();
    }

    public UIGenConfig GetUIEditorConfig()
    {
        UIGenConfig config = new UIGenConfig();

        if (string.IsNullOrEmpty(_windowPath.value)) return null;
        config.WindowPath = _windowPath.value;

        if (string.IsNullOrEmpty(_nameSpace.value)) return null;
        config.NameSp = _nameSpace.value;

        if (string.IsNullOrEmpty(_windowName.value)) return null;
        config.WindowName = _windowName.value;

        if (string.IsNullOrEmpty(_author.value)) return null;
        config.Author = _author.value;

        config.CacheTime = (CacheTime)_cacheTime.value;
        config.Layer = (WindowLayer)_windowLayer.value;

        return config;
    }

    protected void OnCreate()
    {
        var tree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/ThirdParty/GameFK/Editor/UI/EditorPanel/UIGenConfigEditor.uxml"); ;
        Root = tree.CloneTree();
        Add(Root);
    }

    protected void OnInit()
    {
        _windowPath = Root.Q<VisualElement>("itemev1").Query<TextField>("uiclasstext");
        _nameSpace = Root.Q<VisualElement>("itemev2").Query<TextField>("uiclasstext");
        _windowName = Root.Q<VisualElement>("itemev3").Query<TextField>("uiclasstext");
        _author = Root.Q<VisualElement>("itemev4").Query<TextField>("uiclasstext");
        _cacheTime = Root.Q<VisualElement>("itemev5").Query<EnumField>("classenum");
        _windowLayer = Root.Q<VisualElement>("itemev6").Query<EnumField>("classenum");
        _author.value = "BojunC";
        _scriptBtn = Root.Q<VisualElement>("itemev7").Query<Button>("scriptbtn");
        _scriptField = Root.Q<VisualElement>("itemev7").Query<TextField>("uiclasstext");
        _scriptBtn.clicked += OnClickScriptButton;
        _createBtn = Root.Q<VisualElement>("itemev8").Query<Button>("createbtn");
        _createBtn.clicked += OnClickCreateButton;
    }

    private void OnClickCreateButton()
    {
        var editorCfg = GetUIEditorConfig();
        if (editorCfg != null && !string.IsNullOrEmpty(_scriptField.value))
        {
            UIAssetsGenTool.CreateUIAsset(editorCfg, _scriptField.value);
        }
    }

    private void OnClickScriptButton()
    {
        _scriptField.value = EditorUtility.OpenFolderPanel("选择文件夹", $"{Application.dataPath}/Scripts/", "");
    }

    private TextField _windowPath;

    private TextField _nameSpace;
    private TextField _windowName;
    private TextField _author;

    private EnumField _cacheTime;
    private EnumField _windowLayer;

    private TextField _scriptField;
    private Button _scriptBtn;

    private Button _createBtn;
}