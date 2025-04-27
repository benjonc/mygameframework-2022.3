using MyGameFK.Debug;
using MyGameFK.UI;
using UnityEngine;
using YooAsset;

namespace MyGameFK.Core
{
    public class GameFKConfig : MonoBehaviour
    {
        /// <summary>
        /// 是否开启sdk
        /// </summary>
        public bool IsEnableSDK = true;
        public static bool SDKEnable => Ins.IsEnableSDK;

        /// <summary>
        /// 是否保存日志
        /// </summary>
        public bool IsSaveLog = true;
        public static bool SaveLog => Ins.IsSaveLog;

        /// <summary>
        /// 是否开启GM
        /// </summary>
        public bool IsOpenGM = true;
        public static bool IsGM => Ins.IsOpenGM;

        /// <summary>
        /// 日志打印级别
        /// </summary>
        public LogLevel LogLevel = LogLevel.INFO;
        public static LogLevel LogLv => Ins.LogLevel;

        /// <summary>
        /// 资源包名
        /// </summary>
        public string Package = "Default";
        public static string PackageName => Ins.Package;

        /// <summary>
        /// 资源加载方式
        /// </summary>
        public EPlayMode ResPlayMode = EPlayMode.EditorSimulateMode;
        public static EPlayMode ResMode => Ins.ResPlayMode;

        /// <summary>
        /// 资源构建方式
        /// </summary>
        public EDefaultBuildPipeline ResBuildPipline = EDefaultBuildPipeline.BuiltinBuildPipeline;
        public static EDefaultBuildPipeline BuildPipline => Ins.ResBuildPipline;

        /// <summary>
        /// 资源服务器地址
        /// </summary>
        public string ResServerUrl = "127.0.0.1";
        public static string ResServerHost => Ins.ResServerUrl;

        /// <summary>
        /// UI资源加载方式
        /// </summary>
        public LoadType LoadType;
        public static LoadType UILoadType => Ins.LoadType;

        /// <summary>
        /// app版本
        /// </summary>
        public string AppVer = "v1.0.1";
        public static string AppVersion => Ins.AppVer;

        /// <summary>
        /// 框架根节点名
        /// </summary>
        public const string GAMEFKROOTNAME = "HXGameFramework";

        #region singleton
        public static GameFKConfig Ins => _ins;
        private void Awake()
        {
            _ins = this;
        }
        private static GameFKConfig _ins;
        #endregion
    }
}
