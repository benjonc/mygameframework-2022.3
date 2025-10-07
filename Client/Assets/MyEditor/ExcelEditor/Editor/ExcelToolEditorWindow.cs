using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Debug = UnityEngine.Debug;


public class ExcelToolEditorWindow : EditorWindow
{

    [SerializeField]
    private VisualTreeAsset m_VisualTreeAsset;

    private Button _cSharpFolderBtn;

    private TextField _cSharpPath;
    private ExcelToolData _data;
    private Button _dataTablesFolderBtn;
    private TextField _dataTablesPath;

    private Button _exportBtn;
    private Button _exportFolderBtn;
    private TextField _exportPath;
    private EnumField _exportType;

    private Button _lubanFolderBtn;
    private TextField _lubanToolPath;

    public void CreateGUI()
    {
        // Each editor window contains a root VisualElement object
        var root = rootVisualElement;

        // Instantiate UXML
        VisualElement labelFromUXML = m_VisualTreeAsset.Instantiate();
        root.Add(labelFromUXML);

        LoadWindowData();

        _exportType = root.Q<EnumField>("ExportType");
        _exportType.value = _data.ExcelExportType;

        _lubanToolPath = root.Q<TextField>("LubanToolPath");
        _lubanToolPath.value = _data.LubanToolPath;

        _exportPath = root.Q<TextField>("ExportFilePath");
        _exportPath.value = _data.ExportPath;

        _cSharpPath = root.Q<TextField>("CSharpPath");
        _cSharpPath.value = _data.CSharpPath;

        _dataTablesPath = root.Q<TextField>("DataTablesPath");
        _dataTablesPath.value = _data.DataTablesPath;

        _lubanFolderBtn = root.Q<Button>("SearchBtn1");
        _exportFolderBtn = root.Q<Button>("SearchBtn2");
        _cSharpFolderBtn = root.Q<Button>("SearchBtn3");
        _dataTablesFolderBtn = root.Q<Button>("SearchBtn4");

        _exportBtn = root.Q<Button>("ExportBtn");
        _exportBtn.clicked += OnClickExportBtn;

        _lubanFolderBtn.clicked += OnClickLubanFolder;
        _exportFolderBtn.clicked += OnClickExportFolder;
        _cSharpFolderBtn.clicked += OnClickCSharpFolder;
        _dataTablesFolderBtn.clicked += OnClickDataTablesFolder;
    }

    [MenuItem("Tools/Excel Editor")]
    public static void ShowExample()
    {
        var wnd = GetWindow<ExcelToolEditorWindow>();
        wnd.titleContent = new GUIContent("ExcelToolEditorWindow");
    }

    private void LoadWindowData()
    {
        var path = "Assets/MyEditor/ExcelEditor/Editor/ExcelToolData.asset";
        _data = AssetDatabase.LoadAssetAtPath<ExcelToolData>(path);

        if (_data == null)
        {
            _data = CreateInstance<ExcelToolData>();
            AssetDatabase.CreateAsset(_data, path);
        }
    }

    private void SaveWindowData()
    {
        if (_data == null)
            return;

        EditorUtility.SetDirty(_data);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private void OnClickLubanFolder()
    {
        OnClickFindFolder(_lubanToolPath);
        _data.LubanToolPath = _lubanToolPath.value;
    }

    private void OnClickExportFolder()
    {
        OnClickFindFolder(_exportPath);
        _data.ExportPath = _exportPath.value;
    }

    private void OnClickCSharpFolder()
    {
        OnClickFindFolder(_cSharpPath);
        _data.CSharpPath = _cSharpPath.value;
    }

    private void OnClickDataTablesFolder()
    {
        OnClickFindFolder(_dataTablesPath);
        _data.DataTablesPath = _dataTablesPath.value;
    }

    private void OnClickFindFolder(TextField textField)
    {
        var path = EditorUtility.OpenFolderPanel("请选择文件夹", "", "");
        textField.value = path;

        SaveWindowData();
    }

    private void OnClickExportBtn()
    {
        _data.ExcelExportType = (ExcelExportType)_exportType.value;

        DoExportExcel(_data.ExcelExportType);
        SaveWindowData();
    }

    private void DoExportExcel(ExcelExportType exportType)
    {
        var command = GetExportCommand(exportType);
        #if UNITY_EDITOR_LINUX
        DoLinuxCommand(command);
        #elif UNITY_EDITOR_64
        DoWindowsCommand(command);
        #endif
    }
    

    private string GetExportCommand(ExcelExportType exportType)
    {
        string command = string.Empty;
        
        #if UNITY_EDITOR_LINUX
        command = GetLinuxExportCommand(exportType);
        #elif UNITY_EDITOR_64
        command = GetWindowsExportCommand(exportType);
        #endif

        return command;
    }

    private string GetLinuxExportCommand(ExcelExportType exportType)
    {
        var exportTypeStr = exportType == ExcelExportType.Bin ? "cs-bin" : "cs-simple-json";
        var lubanDllPath = Path.Combine(_data.LubanToolPath, "Luban", "Luban.dll");
        var confPath = Path.Combine(_data.DataTablesPath, "luban.conf");
        var l10nPath = Path.Combine(_data.DataTablesPath, "Datas", "l10n", "texts.json");
        
        var command = $"dotnet {lubanDllPath} " +
                      $"-t client " +
                      $"-c {exportTypeStr} " +
                      $"-d bin " +
                      $"--conf {confPath} " +
                      $"-x outputCodeDir={_data.CSharpPath} " +
                      $"-x outputDataDir={_data.ExportPath} " +
                      $"-x pathValidator.rootDir={Application.dataPath}/ " +
                      $"-x l10n.textProviderFile=*@{l10nPath} && sleep 3";
        
        return command;
    }

    private string GetWindowsExportCommand(ExcelExportType exportType)
    {
        var exportTypeStr = exportType == ExcelExportType.Bin ? "cs-bin" : "cs-simple-json";
        var workSpace = _data.LubanToolPath.Replace("\\", "/");
        var dataTablesPath = _data.DataTablesPath.Replace("\\", "/");
        var exportPath = _data.ExportPath.Replace("\\", "/");
        var cSharpPath = _data.CSharpPath.Replace("\\", "/");
        var rootDir = $"{Application.dataPath}/";

        var command = $@"
set WORKSPACE={workSpace}

set LUBAN_DLL=%WORKSPACE%\Luban\Luban.dll
set CONF_ROOT={dataTablesPath}

dotnet %LUBAN_DLL% ^
    -t client ^
    -c {exportTypeStr} ^
    -d bin  ^
    --conf %CONF_ROOT%\luban.conf ^
    -x outputCodeDir={cSharpPath} ^
    -x outputDataDir={exportPath} ^
    -x pathValidator.rootDir={rootDir} ^
    -x l10n.textProviderFile=*@{dataTablesPath}\Datas\l10n\texts.json
    
timeout /t 3
";
        return command;
    }


    private void DoWindowsCommand(string command)
    {
        var isSuccess = false;
        var standardError = "";

        try
        {
            using var process = new Process();
            var startInfo = new ProcessStartInfo();
            startInfo.FileName = @"C:\Windows\System32\cmd.exe"; // 设置要启动的应用程序
            startInfo.RedirectStandardInput = true;              //接受来自调用程序的输入信息
            startInfo.RedirectStandardOutput = true;             // 重定向输出，以便可以读取输出
            startInfo.RedirectStandardError = true;
            startInfo.UseShellExecute = false; // 不使用系统外壳程序启动
            startInfo.CreateNoWindow = true;   // 不创建窗口
            startInfo.StandardOutputEncoding = Encoding.UTF8;

            process.StartInfo = startInfo;
            process.Start(); // 启动进程

            command = command.Trim().TrimEnd('&') + "&exit";
            process.StandardInput.WriteLine(command);

            // 读取输出
            var output = process.StandardOutput.ReadToEnd();

            // 读取错误输出
            standardError = process.StandardError.ReadToEnd();
            process.WaitForExit(); // 等待程序执行完退出进程
            process.StandardInput.AutoFlush = true;
            
            Debug.Log($"导表输出：{output}");

            var hasError = !string.IsNullOrEmpty(standardError);
            var ignoreErrorStr = "Input redirection is not supported, exiting the process immediately.";
            var hasIgnoreError = standardError.Contains(ignoreErrorStr);
            if (hasError && !hasIgnoreError)
                Debug.LogError($"导表错误: {standardError}");

            if (output.Contains("run failed!!!"))
                Debug.LogError("导表失败，请检查打印日志！");
            else if (output.Contains("bye~"))
                isSuccess = true;

            process.Close();
        }
        catch (Exception e)
        {
            Debug.LogError($"{e}, error: {standardError}");
        }
        finally
        {
            Debug.Log(isSuccess ? "导表成功！" : "导表失败！");
            AssetDatabase.Refresh();
        }
    }
    
    
    private void DoLinuxCommand(string command)
    {
        var isSuccess = false;
        var standardError = "";

        try
        {
            using var process = new Process();
            var startInfo = new ProcessStartInfo
            {
                FileName = @"/bin/bash", // 设置要启动的应用程序
                RedirectStandardInput = true, //接受来自调用程序的输入信息
                RedirectStandardOutput = true, // 重定向输出，以便可以读取输出
                RedirectStandardError = true,
                UseShellExecute = false, // 不使用系统外壳程序启动
                CreateNoWindow = true, // 不创建窗口
                StandardOutputEncoding = Encoding.UTF8
            };
            
            process.StartInfo = startInfo;
            process.Start(); // 启动进程

            command = command.Trim().TrimEnd('&') + "&exit";
            process.StandardInput.WriteLine(command);

            // 读取输出
            var output = process.StandardOutput.ReadToEnd();
            
            // 读取错误输出
            standardError = process.StandardError.ReadToEnd();
            process.WaitForExit(); // 等待程序执行完退出进程
            process.StandardInput.AutoFlush = true;
            
            Debug.Log($"导表输出：{output}");

            var hasError = !string.IsNullOrEmpty(standardError);
            var ignoreErrorStr = "Input redirection is not supported, exiting the process immediately.";
            var hasIgnoreError = standardError.Contains(ignoreErrorStr);
            if (hasError && !hasIgnoreError)
                Debug.LogError($"导表错误: {standardError}");

            if (output.Contains("run failed!!!"))
                Debug.LogError("导表失败，请检查打印日志！");
            else if (output.Contains("bye~"))
                isSuccess = true;

            process.Close();
        }
        catch (Exception e)
        {
            Debug.LogError($"{e}, error: {standardError}");
        }
        finally
        {
            Debug.Log(isSuccess ? "导表成功！" : "导表失败！");
            AssetDatabase.Refresh();
        }
    }
    
}
