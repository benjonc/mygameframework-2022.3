using MyGameFK.Debug;
using MyGameFK.UI;
using UnityEditor;
using UnityEngine;

public class BuildEditorWindow : EditorWindow
{
    [MenuItem("GameEditor/BuildEditor")]
    public static void OpenBuildWindow()
    {
        BuildEditorWindow window = EditorWindow.GetWindow<BuildEditorWindow>();
        window.name = "BuildWindow";
        window.minSize = new Vector2(800, 600);
        window.Show();
    }

    private GUIStyle tempStyle = new GUIStyle();

    private void OnGUI()
    {
        GUILayout.BeginVertical();
        SetTitle();
        SetBuildPlatform();
        if (selectPlatformIndex == 0)
        {
            SetBuildMode();
            SetIsFirstBuild();
            SetIsUnityTest();
            SetAppVersion();
            SetLoadType();
            if (selectModeIndex == 1)
            {
                SetResServerUrl();
            }
            SetLogLevel();
            SetOutPutPath();
            SetBuildButton();
        }
        GUILayout.EndVertical();
    }

    private void SetBuildButton()
    {
        GUILayout.Space(20);
        GUILayout.BeginHorizontal();
        tempStyle.normal.textColor = Color.green;
        tempStyle.fontSize = 12;
        GUILayout.Label("开始打包", tempStyle, GUILayout.Width(100));
        GUILayout.Space(30);
        if (GUILayout.Button("Build", GUILayout.Width(100)))
        {
            if (selectPlatformIndex == 0)
            {
                BuildTool.BuildAndroid(selectModeIndex, isFirstBuild, appVersion, loadType, resServerUrl, logLevel, isUnityTest, outPutPath);
            }
        }
        GUILayout.EndHorizontal();
    }

    private LogLevel logLevel = LogLevel.INFO;
    private void SetLogLevel()
    {
        GUILayout.Space(10);
        GUILayout.BeginHorizontal();
        tempStyle.normal.textColor = Color.green;
        tempStyle.fontSize = 12;
        GUILayout.Label("日志等级", tempStyle, GUILayout.Width(100));
        GUILayout.Space(30);
        logLevel = (LogLevel)EditorGUILayout.EnumPopup(logLevel, GUILayout.Width(100));
        GUILayout.EndHorizontal();
    }

    private string resServerUrl = "https://res06.bignox.com";
    private void SetResServerUrl()
    {
        GUILayout.Space(10);
        GUILayout.BeginHorizontal();
        tempStyle.normal.textColor = Color.green;
        tempStyle.fontSize = 12;
        GUILayout.Label("资源服务器地址", tempStyle, GUILayout.Width(100));
        GUILayout.Space(30);
        resServerUrl = GUILayout.TextField(resServerUrl, GUILayout.Width(400));
        GUILayout.EndHorizontal();
    }

    private LoadType loadType = LoadType.ASYNC;
    private void SetLoadType()
    {
        GUILayout.Space(10);
        GUILayout.BeginHorizontal();
        tempStyle.normal.textColor = Color.green;
        tempStyle.fontSize = 12;
        GUILayout.Label("设置加载模式", tempStyle, GUILayout.Width(100));
        GUILayout.Space(30);
        loadType = (LoadType)EditorGUILayout.EnumPopup(loadType, GUILayout.Width(100));
        GUILayout.EndHorizontal();
    }

    private bool isUnityTest = false;
    private void SetIsUnityTest()
    {
        GUILayout.Space(10);
        GUILayout.BeginHorizontal();
        tempStyle.normal.textColor = Color.green;
        tempStyle.fontSize = 12;
        GUILayout.Label("是否开启Unity测试模式", tempStyle, GUILayout.Width(100));
        GUILayout.Space(30);
        isUnityTest = GUILayout.Toggle(isUnityTest, "");
        GUILayout.EndHorizontal();
    }

    private string outPutPath = "";
    private void SetOutPutPath()
    {
        GUILayout.Space(10);
        GUILayout.BeginHorizontal();
        tempStyle.normal.textColor = Color.green;
        tempStyle.fontSize = 12;
        GUILayout.Label("选择导出路径", tempStyle, GUILayout.Width(100));
        GUILayout.Space(30);
        outPutPath = GUILayout.TextField(outPutPath, GUILayout.Width(400));
        GUILayout.Space(30);
        if (GUILayout.Button("选择", GUILayout.Width(50)))
        {
            outPutPath = EditorUtility.OpenFolderPanel("导出路径选择", "", "") + "/" + PlayerSettings.productName + ".apk";
        }
        GUILayout.EndHorizontal();
    }

    private string appVersion = "V1.0.1";
    private void SetAppVersion()
    {
        GUILayout.Space(10);
        GUILayout.BeginHorizontal();
        tempStyle.normal.textColor = Color.green;
        tempStyle.fontSize = 12;
        GUILayout.Label("设置版本号", tempStyle, GUILayout.Width(100));
        GUILayout.Space(30);
        appVersion = GUILayout.TextField(appVersion, GUILayout.Width(250));
        if (!appVersion.StartsWith("V") || appVersion.Split(".").Length != 3 || appVersion.Length < 6)
        {
            GUILayout.Space(10);
            tempStyle.normal.textColor = Color.red;
            GUILayout.Label("*版本号不符合规范，请重新填写", tempStyle);
        }
        GUILayout.EndHorizontal();
    }

    private bool isFirstBuild = true;
    private void SetIsFirstBuild()
    {
        GUILayout.Space(10);
        GUILayout.BeginHorizontal();
        tempStyle.normal.textColor = Color.green;
        tempStyle.fontSize = 12;
        GUILayout.Label("是否是首次打包", tempStyle, GUILayout.Width(100));
        GUILayout.Space(30);
        isFirstBuild = GUILayout.Toggle(isFirstBuild, "");
        GUILayout.EndHorizontal();
    }

    private string[] allMode = new string[] { "本地包", "热更包" };
    private int selectModeIndex = 0;
    private void SetBuildMode()
    {
        GUILayout.Space(10);
        GUILayout.BeginHorizontal();
        tempStyle.normal.textColor = Color.green;
        tempStyle.fontSize = 12;
        GUILayout.Label("选择打包模式", tempStyle, GUILayout.Width(100));
        GUILayout.Space(30);
        selectModeIndex = GUILayout.Toolbar(selectModeIndex, allMode, GUILayout.Width(300));
        GUILayout.EndHorizontal();
    }

    private string[] allPlatform = new string[] { "Android", "Ios" };
    private int selectPlatformIndex = 0;
    private void SetBuildPlatform()
    {
        GUILayout.Space(10);
        GUILayout.BeginHorizontal();
        tempStyle.normal.textColor = Color.green;
        tempStyle.fontSize = 12;
        GUILayout.Label("选择打包平台", tempStyle, GUILayout.Width(100));
        GUILayout.Space(30);
        selectPlatformIndex = GUILayout.Toolbar(selectPlatformIndex, allPlatform, GUILayout.Width(300));
        GUILayout.EndHorizontal();
    }

    private void SetTitle()
    {
        GUILayout.Space(10);
        tempStyle.normal.textColor = Color.red;
        tempStyle.fontSize = 15;
        GUILayout.Label("一键打包窗口", tempStyle);
    }
}
