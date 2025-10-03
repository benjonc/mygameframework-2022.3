using MyGameFK.Core;
using MyGameFK.Debug;
using MyGameFK.UI;
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using YooAsset;
using YooAsset.Editor;

public class BuildTool
{
    /// <summary>
    /// cmd命令调用方法
    /// </summary>
    public static void CMDAndroidBuild()
    {
        string outputParentPath = Application.dataPath.Replace("Assets", "OutPut");
        if (!Directory.Exists(outputParentPath))
        {
            Directory.CreateDirectory(outputParentPath);
        }
        string outputPath = outputParentPath + "/" + PlayerSettings.productName + ".apk";
        string[] commandLineArgs = Environment.GetCommandLineArgs();
        string buildMode = commandLineArgs[commandLineArgs.Length - 1];
        LoadType loadType = Enum.Parse<LoadType>(commandLineArgs[commandLineArgs.Length - 2]);
        string resServerUrl = commandLineArgs[commandLineArgs.Length - 3];
        LogLevel logLevel = Enum.Parse<LogLevel>(commandLineArgs[commandLineArgs.Length - 4]);
        string appVersion = commandLineArgs[commandLineArgs.Length - 5];
        if (buildMode == "本地包")
        {
            BuildAndroid(0, true, appVersion, loadType, resServerUrl, logLevel, false, outputPath);
        }
        else if (buildMode == "热更包")
        {
            BuildAndroid(1, true, appVersion, loadType, resServerUrl, logLevel, false, outputPath);
        }
    }

    /// <summary>
    /// 打包安卓
    /// </summary>
    /// <param name="buildMode">模式 0：本地包 1：热更包</param>
    /// <param name="isIncremental">是否增量打包</param>
    /// <param name="appVersion">打包版本</param>
    /// <param name="outPutPath">输出路径</param>
    public static void BuildAndroid(int buildMode, bool isIncremental, string appVersion, LoadType loadType, string resServerUrl, LogLevel logLevel, bool isTest, string outPutPath)
    {
        SwitchUnityPlatform(BuildTargetGroup.Android, BuildTarget.Android);
        if (TrySetGameFKConfig(buildMode == 0 ? EPlayMode.OfflinePlayMode : EPlayMode.HostPlayMode, appVersion, logLevel, resServerUrl, loadType))
        {
            BuildAssetBundle(BuildTarget.Android, isIncremental , EBuildinFileCopyOption.OnlyCopyAll, null, appVersion);
            
            BuildApk(BuildTarget.Android, appVersion, isTest, outPutPath);
            TrySetGameFKConfig(EPlayMode.EditorSimulateMode, "V1.0.1", LogLevel.INFO, "https://res06.bignox.com", LoadType.ASYNC);
            Debug.Log("Android包打包完成");
        }
        else
        {
            Debug.LogError("找不到相应场景配置，无法进行打包");
        }
    }

    /// <summary>
    /// 生成apk
    /// </summary>
    private static void BuildApk(BuildTarget buildTarget, string appVersion, bool isTest, string outputPath)
    {
        if (File.Exists(outputPath))
        {
            File.Delete(outputPath);
        }
        EditorUserBuildSettings.development = isTest;
        EditorUserBuildSettings.connectProfiler = isTest;
        EditorUserBuildSettings.buildWithDeepProfilingSupport = isTest;
        EditorUserBuildSettings.allowDebugging = isTest;
        EditorUserBuildSettings.waitForManagedDebugger = isTest;
        PlayerSettings.bundleVersion = appVersion.Replace("V", "");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetApiCompatibilityLevel(NamedBuildTarget.Android, ApiCompatibilityLevel.NET_Unity_4_8);
        BuildPipeline.BuildPlayer(new string[] { "Assets/Resources/Scene/Launch.unity" }, outputPath, buildTarget, BuildOptions.None);
        Debug.LogError("打包完成");
        AssetDatabase.Refresh();
    }

    /// <summary>
    /// 生成AssetBundle
    /// </summary>
    /// <param name="buildTarget"> 打包平台 </param>
    /// <param name="isIncremental"> 是否增量构建 </param>
    /// <param name="buildinFileCopyOption"> 如何复制ab </param>
    /// <param name="buildinFileCopyParams"> 参数 </param>
    /// <param name="packageVersion"> 版本 </param>
    private static void BuildAssetBundle(BuildTarget buildTarget, bool isIncremental,  EBuildinFileCopyOption buildinFileCopyOption, string buildinFileCopyParams, string packageVersion)
    {
        if (AssetBundleCollectorSettingData.Setting.Packages.Count > 0)
        {
            string packageName = AssetBundleCollectorSettingData.Setting.Packages[0].PackageName;
            BuiltinBuildParameters buildParameters = new BuiltinBuildParameters();
            buildParameters.BuildOutputRoot = AssetBundleBuilderHelper.GetDefaultBuildOutputRoot();
            buildParameters.BuildinFileRoot = AssetBundleBuilderHelper.GetStreamingAssetsRoot();
            buildParameters.BuildPipeline = EBuildPipeline.BuiltinBuildPipeline.ToString();
            buildParameters.BuildBundleType = (int)EBuildBundleType.AssetBundle;
            buildParameters.BuildTarget = buildTarget;
            
            buildParameters.PackageName = packageName;
            buildParameters.PackageVersion = packageVersion;
            buildParameters.VerifyBuildingResult = true;
            buildParameters.EnableSharePackRule = true;
            buildParameters.FileNameStyle = EFileNameStyle.HashName;
            buildParameters.BuildinFileCopyOption = buildinFileCopyOption;
            buildParameters.BuildinFileCopyParams = string.IsNullOrEmpty(buildinFileCopyParams) ? AssetBundleBuilderSetting.GetPackageBuildinFileCopyParams(packageName, $"{EBuildPipeline.BuiltinBuildPipeline}") : buildinFileCopyParams;
            buildParameters.EncryptionServices = CreateEncryptionInstance(packageName, EBuildPipeline.BuiltinBuildPipeline);
            buildParameters.CompressOption = ECompressOption.LZ4;
            // ClearBuildCacheFiles=[false 增量构建][true 新构建]
            buildParameters.ClearBuildCacheFiles = !isIncremental;
            //使用资源依赖关系数据库，可以提高打包速度！            
            buildParameters.UseAssetDependencyDB = true;
            BuiltinBuildPipeline pipeline = new BuiltinBuildPipeline();
            var buildResult = pipeline.Run(buildParameters, true);
            if (buildResult.Success)
            {
                EditorUtility.RevealInFinder(buildResult.OutputPackageDirectory);
            }
            AssetDatabase.Refresh();
            Debug.Log("生成AssetBundle成功");
        }
    }

    /// <summary>
    /// 创建加密类实例
    /// </summary>
    private static IEncryptionServices CreateEncryptionInstance(string packageName, EBuildPipeline buildPipeline)
    {
        // var encyptionClassName = AssetBundleBuilderSetting.GetPackageEncyptionClassName(packageName, buildPipeline);
        // var encryptionClassTypes = EditorTools.GetAssignableTypes(typeof(IEncryptionServices));
        // var classType = encryptionClassTypes.Find(x => x.FullName.Equals(encyptionClassName));
        // if (classType != null)
        //     return (IEncryptionServices)Activator.CreateInstance(classType);
        // else
        //     return null;

        return null;
    }

    /// <summary>
    /// 尝试设置打包场景的游戏模式
    /// </summary>
    /// <param name="playMode">设置模式</param>
    /// <returns>是否成功</returns>
    private static bool TrySetGameFKConfig(EPlayMode playMode, string version, LogLevel logLevel, string resServerUrl, LoadType loadType)
    {
        Scene launchScene = EditorSceneManager.GetActiveScene();
        if (launchScene.name != "Launch")
        {
            launchScene = EditorSceneManager.OpenScene("Assets/Resources/Scene/Launch.unity");
        }
        GameObject[] allRootGames = launchScene.GetRootGameObjects();
        for (int i = 0; i < allRootGames.Length; i++)
        {
            GameFKConfig gameFKConfig = allRootGames[i].GetComponentInChildren<GameFKConfig>();
            if (gameFKConfig != null)
            {
                gameFKConfig.ResPlayMode = playMode;
                gameFKConfig.AppVer = version;
                gameFKConfig.LogLevel = logLevel;
                gameFKConfig.ResServerUrl = resServerUrl;
                gameFKConfig.LoadType = loadType;
                EditorUtility.SetDirty(gameFKConfig);
                if (EditorSceneManager.MarkSceneDirty(launchScene))
                {
                    if (EditorSceneManager.SaveScene(launchScene))
                    {
                        Debug.Log("成功切换模式并保存");
                        AssetDatabase.Refresh();
                        return true;
                    }
                }
            }
        }
        return false;
    }

    /// <summary>
    /// 切换目标平台
    /// </summary>
    /// <param name="buildTargetGroup">buildTargetGroup</param>
    /// <param name="buildTarget">buildTarget</param>
    private static void SwitchUnityPlatform(BuildTargetGroup buildTargetGroup, BuildTarget buildTarget)
    {
        if (EditorUserBuildSettings.activeBuildTarget != buildTarget || EditorUserBuildSettings.selectedBuildTargetGroup != buildTargetGroup)
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(buildTargetGroup, buildTarget);
            Debug.Log("切换到目标平台");
        }
    }

}
