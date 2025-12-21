using System;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Debug = System.Diagnostics.Debug;

public class SprotoEditor : EditorWindow
{
    [SerializeField]
    private VisualTreeAsset m_VisualTreeAsset = default;

    [MenuItem("GameEditor/SprotoEditor")]
    public static void ShowExample()
    {
        SprotoEditor wnd = GetWindow<SprotoEditor>();
        wnd.titleContent = new GUIContent("SprotoEditor");
        wnd.Show();
    }

    public void CreateGUI()
    {
        VisualElement root = rootVisualElement;

        // Instantiate UXML
        VisualElement labelFromUXML = m_VisualTreeAsset.Instantiate();
        root.Add(labelFromUXML);

        LoadConfig();

        _contentVE = root.Q<VisualElement>("ContentVE");

        var item1 = _contentVE.Q("ItemVE1");
        _luaField = item1.Q<TextField>("TextField");
        _luaBtn = item1.Q<Button>("Button");
        _luaBtn.clickable.clicked += OnClickLuaBtn;
        _luaField.value = _configAsset.LuaPath;

        var item2 =  _contentVE.Q("ItemVE2");
        _luaRocksField = item2.Q<TextField>("TextField");
        _luaRocksBtn = item2.Q<Button>("Button");
        _luaRocksBtn.clickable.clicked += OnClickLuaRocksBtn;
        _luaRocksField.value = _configAsset.LuaRocksPath;
        
        var item3 = _contentVE.Q("ItemVE3");
        _sprotoField = item3.Q<TextField>("TextField");
        _sprotoBtn = item3.Q<Button>("Button");
        _sprotoBtn.clickable.clicked += OnClickSprotoBtn;
        _sprotoField.value = _configAsset.SprotoPath;

        var item4 = _contentVE.Q("ItemVE4");
        _exportTypeField = item4.Q<EnumField>("EnumField");
        _exportTypeField.RegisterValueChangedCallback(OnEnumChanged);
        _exportTypeField.value = _configAsset.ExType;

        var item5 = _contentVE.Q("ItemVE5");
        _sprotoExField = item5.Q<TextField>("TextField");
        _sprotoExBtn = item5.Q<Button>("Button");
        _sprotoExBtn.clickable.clicked += OnClickExBtn;
        _sprotoExField.value = _configAsset.ExFolder;
        
        var item6 = _contentVE.Q("ItemVE6");
        _packageNameField = item6.Q<TextField>("TextField");
        _packageNameField.value = _configAsset.PackageName;
        _packageNameField.RegisterValueChangedCallback(OnPackageFieldChanged);
        
        var item7 = _contentVE.Q("ItemVE7");
        _nameSpaceField = item7.Q<TextField>("TextField");
        _nameSpaceField.value = _configAsset.NameSpace;
        _nameSpaceField.RegisterValueChangedCallback(OnNameSpaceFieldChanged);
        
        var item8 = _contentVE.Q("ItemVE8");
        _genBtn = item8.Q<Button>("Button");
        _genBtn.clickable.clicked += OnClickGenBtn;
    }

    private void LoadConfig()
    {
        _configAsset = AssetDatabase.LoadAssetAtPath<SprotoConfig>("Assets/MyEditor/SprotoEditor/Editor/SprotoConfig.asset");
    }

    private void SaveConfig()
    {
        EditorUtility.SetDirty(_configAsset);
        AssetDatabase.SaveAssetIfDirty(_configAsset);
    }

    private void OnClickLuaBtn()
    {
        var openFolder = string.IsNullOrEmpty(_configAsset.LuaPath) ? Application.dataPath : _configAsset.LuaPath;
        var folder = EditorUtility.OpenFolderPanel("选择Lua文件夹", openFolder, "");
        _luaField.value = folder;
        _configAsset.LuaPath = folder;
        SaveConfig();
    }

    private void OnClickLuaRocksBtn()
    {
        var openFolder = string.IsNullOrEmpty(_configAsset.LuaRocksPath) ? Application.dataPath : _configAsset.LuaRocksPath;
        var folder = EditorUtility.OpenFolderPanel("选择LuaRocks文件夹", openFolder, "");
        _luaRocksField.value = folder;
        _configAsset.LuaRocksPath = folder;
        SaveConfig();
    }

    private void OnClickSprotoBtn()
    {
        var openFolder = string.IsNullOrEmpty(_configAsset.SprotoPath) ? Application.dataPath : _configAsset.SprotoPath;
        var folder = EditorUtility.OpenFolderPanel("选择Sproto文件夹", openFolder, "");
        _sprotoField.value = folder;
        _configAsset.SprotoPath = folder;
        SaveConfig();
    }

    private void OnClickExBtn()
    {
        var openFolder = string.IsNullOrEmpty(_configAsset.ExFolder) ? Application.dataPath : _configAsset.ExFolder;
        var folder = EditorUtility.OpenFolderPanel("选择导出文件夹", openFolder, "");
        _sprotoExField.value = folder;
        _configAsset.ExFolder = folder;
        SaveConfig();
    }

    private void OnEnumChanged(ChangeEvent<Enum> exType)
    {
        _configAsset.ExType = (ExportType)exType.newValue;
        _exportTypeField.value = exType.newValue;
        SaveConfig();
    }

    private void OnPackageFieldChanged(ChangeEvent<string> nameSpace)
    {
        _configAsset.PackageName = nameSpace.newValue;
        SaveConfig();
    }
    
    private void OnNameSpaceFieldChanged(ChangeEvent<string> nameSpace)
    {
        _configAsset.NameSpace = nameSpace.newValue;
        SaveConfig();
    }
    
    private void OnClickGenBtn()
    {
        var files = FindFiles(_configAsset.SprotoPath, "*.sproto");
        if (files is not { Length: > 0 })
        {
            EditorUtility.DisplayDialog("提示", $"文件夹: {_configAsset.SprotoPath} 下无.sproto文件, 请检查！", "确定");
            return;
        }
        var sprotoFiles = string.Join(" ", files);
        
        var lua = $"Lua {_configAsset.LuaPath}/sprotodump.lua";
        var type = $"-{_configAsset.ExType.ToString().ToLower()}";
        var exFolder = $"-d {_configAsset.ExFolder}/";

        var package = string.Empty;
        if (!string.IsNullOrEmpty(_configAsset.PackageName)) package = $"-p {_configAsset.PackageName}";

        var namnameSpace = string.Empty;
        if (!string.IsNullOrEmpty(_configAsset.NameSpace))  namnameSpace = $"-namespace {_configAsset.NameSpace}";
        
        var command = @$"{lua} {type} {sprotoFiles} {exFolder} {package} {namnameSpace}";

        UnityEngine.Debug.Log(command);
        RunRealTime(command, _configAsset.LuaPath);
        
        AssetDatabase.Refresh();
    }
    
    public static string[] FindFiles(string folderPath, string pattern)
    {
        if (!Directory.Exists(folderPath))
            return new string[0];

        // SearchOption.AllDirectories 表示递归子目录
        return Directory.GetFiles(folderPath, pattern, SearchOption.AllDirectories);
    }
    
    public static void RunRealTime(string command, string workingDirectory)
    {
        var psi = new ProcessStartInfo
        {
            FileName               = "cmd.exe",
            Arguments              = $"/c {command}",
            RedirectStandardOutput = true,
            RedirectStandardError  = true,
            UseShellExecute        = false,
            CreateNoWindow         = true,
            WorkingDirectory       = workingDirectory
        };

        using var proc = new Process();
        proc.StartInfo = psi;
        proc.EnableRaisingEvents = true;
        proc.OutputDataReceived += (s, e) =>
        {
            if (!string.IsNullOrEmpty(e.Data))
                UnityEngine.Debug.Log(e.Data);   // 实时打印
        };
        proc.ErrorDataReceived  += (s, e) =>
        {
            if (!string.IsNullOrEmpty(e.Data))
                UnityEngine.Debug.LogError(e.Data);
        };

        proc.Start();
        proc.BeginOutputReadLine();
        proc.BeginErrorReadLine();
        proc.WaitForExit();
    }

    private VisualElement _contentVE;

    private TextField _luaField;
    private Button _luaBtn;
    
    private TextField _luaRocksField;
    private Button _luaRocksBtn;
    
    private TextField _sprotoField;
    private Button _sprotoBtn;
    
    private TextField _sprotoExField;
    private Button _sprotoExBtn;
    
    private TextField _packageNameField;
    private TextField _nameSpaceField;
    private EnumField _exportTypeField;

    private Button _genBtn;

    private SprotoConfig _configAsset;
}
