using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using GameFK.Event;
using MyGameFK.Core;
using MyGameFK.Debug;
using MyGameFK.Scene;
using MyUtility.Event;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;
using YooAsset;
using UObject = UnityEngine.Object;


namespace MyGameFK.Res
{
    /// <summary>
    /// 资源管理器
    /// </summary>
    public class ResManager : BaseModule, IResManager
    {
        public ResManager(IEventManager eventManager)
        {
            Kernel.IndexValue += 1;
            Priority = Kernel.IndexValue;
            _eventManager =  eventManager;
        }
        
        #region module
        
        public override async UniTask OnCreate()
        {
            // 初始化资源系统
            YooAssets.Initialize();
            // 创建默认的资源包

            var package = YooAssets.CreatePackage(GameFKConfig.PackageName);
            // 设置该资源包为默认的资源包，可以使用YooAssets相关加载接口加载该资源包内容。
            YooAssets.SetDefaultPackage(package);
            // 选择运行时资源加载方式
            await SwitchResLoadMode(package);

            // 热更新流程
            await HotUpdate();

            _sceneLoadHandles = new Dictionary<string, AssetHandle>();
            _eventManager.AddEvent(SceneEvent.ExitScene, OnCurSceneExit);
            
            SpriteAtlasManager.atlasRequested += OnRequestedAtlas;
        }

        public override void OnUpdate()
        {
        }

        public override void OnEditorGUI()
        {
        }

        public override void OnExit()
        {
        }
        #endregion

        /// <summary>
        /// 同步加载资源
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="path"></param>
        /// <returns></returns>
        public T LoadAsset<T>(string path) where T : UObject
        {
            if (!_sceneLoadHandles.TryGetValue(path, out var handle))
            {
                handle = YooAssets.LoadAssetSync<T>(path);
                _sceneLoadHandles.Add(path, handle);
            }

            var obj = handle.AssetObject as T;
            return obj;
        }

        /// <summary>
        /// 同步加载Sprite
        /// </summary>
        /// <param name="atlasName"></param>
        /// <param name="spriteName"></param>
        /// <returns></returns>
        public Sprite LoadSprite(string atlasName, string spriteName)
        {
            var atlas = LoadAsset<SpriteAtlas>($"Atlas_{atlasName}");
            if (atlas == null)
            {
                Log.Error($"Atlas_{atlasName} 图集没有找到！");
                return  null;
            }
            
            var sprite = atlas.GetSprite(spriteName);
            if (sprite == null)
            {
                Log.Error($"Atlas_{atlasName} 图集下没有{spriteName} 的图片！");
                return  null;
            }
            
            return sprite;
        }

        /// <summary>
        /// 异步加载Sprite
        /// </summary>
        /// <param name="atlasName"></param>
        /// <param name="spriteName"></param>
        /// <returns></returns>
        public async UniTask<Sprite> LoadSpriteAsync(string atlasName, string spriteName)
        {
            var atlas = await LoadAssetAsync<SpriteAtlas>($"Atlas_{atlasName}");
            var sprite = atlas.GetSprite(spriteName);
            
            return sprite;
        }


        /// <summary>
        /// 异步加载资源
        /// </summary>
        /// <typeparam name="T"> 资源类型 </typeparam>
        /// <param name="path"> 资源路径/名 </param>
        /// <param name="callback"> 加载完成的回调 </param>
        public void LoadAssetAsync<T>(string path, Action<T> callback) where T : UObject
        {
            UniTask.Void(async () =>
            {
                var obj = await LoadAssetAsync<T>(path);
                
                callback?.Invoke(obj);
            });
        }

        /// <summary>
        /// 异步加载资源
        /// </summary>
        /// <typeparam name="T"> 资源类型 </typeparam>
        /// <param name="path"> 资源路径/名 </param>
        /// <returns></returns>
        public async UniTask<T> LoadAssetAsync<T>(string path) where T : UObject
        {
            if (_sceneLoadHandles.ContainsKey(path))
            {
                var assetObj = _sceneLoadHandles[path].AssetObject;
                return (T)assetObj;
            }
            
            var handle = YooAssets.LoadAssetAsync<T>(path);
            await handle.Task;

            if (!_sceneLoadHandles.ContainsKey(path))
            {
                _sceneLoadHandles.Add(path, handle);
            }
            
            var obj = (T)handle.AssetObject;
            return obj;
        }

        /// <summary>
        /// 异步加载场景
        /// </summary>
        /// <param name="path"> 场景路径/名 </param>
        /// <returns></returns>
        public async UniTask LoadScene(string path, LoadSceneMode mode = LoadSceneMode.Single)
        {
            var handle = YooAssets.LoadSceneAsync(path, mode);
            await handle.Task;
        }

        public void ReleaseRes(string path)
        {
            _sceneLoadHandles.TryGetValue(path, out var handle);
            handle?.Release();
            _sceneLoadHandles.Remove(path);
        }

        /// <summary>
        /// 当前场景被移除时调用
        /// </summary>
        private void OnCurSceneExit(IEventMessage msg)
        {
            foreach (var item in _sceneLoadHandles)
            {
                item.Value?.Release();
            }
            _sceneLoadHandles.Clear();
        }

        /// <summary>
        /// 图集加载回调
        /// </summary>
        /// <param name="name"></param>
        /// <param name="callback"></param>
        private void OnRequestedAtlas(string name, Action<SpriteAtlas> callback)
        {
            if(string.IsNullOrEmpty(name)) return;
            
            var atlasName = $"Atlas_{name}";
            if (!YooAssets.CheckLocationValid(atlasName))
            {
                Log.Error($"图集资源路径{atlasName}无效，请检查");
                return;
            }

            var atlas = LoadAsset<SpriteAtlas>(atlasName);
            callback(atlas);
            
            Log.Info(name);
        }
        
        #region yooasset init
        private async UniTask SwitchResLoadMode(ResourcePackage defaultPkg)
        {
            InitializationOperation initializationOperation = null;
            switch (GameFKConfig.ResMode)
            {
                case EPlayMode.EditorSimulateMode:
                    initializationOperation = InitEditorSimulateMode(defaultPkg);
                    break;
                case EPlayMode.OfflinePlayMode:
                    initializationOperation = InitOfflinePlayMode(defaultPkg);
                    break;
                case EPlayMode.HostPlayMode:
                    initializationOperation = InitHostPlayMode(defaultPkg);
                    break;
            }

            if (initializationOperation == null)
            {
                Log.Error("初始化失败！");
                return;
            }

            await initializationOperation;
            if (initializationOperation.Status != EOperationStatus.Succeed)
            {
                Log.Error("初始化失败！");
                return;
            }

            Log.Info("资源管理系统初始化完成！");
        }

        private InitializationOperation InitEditorSimulateMode(ResourcePackage defaultPkg)
        {
            var initParameters = new EditorSimulateModeParameters();
            initParameters.EditorFileSystemParameters = FileSystemParameters.CreateDefaultEditorFileSystemParameters("DefaultPackage");
            var initializationOperation = defaultPkg.InitializeAsync(initParameters);
            return initializationOperation;
        }

        private InitializationOperation InitOfflinePlayMode(ResourcePackage defaultPkg)
        {
            var initParameters = new OfflinePlayModeParameters();
            initParameters.BuildinFileSystemParameters = FileSystemParameters.CreateDefaultBuildinFileSystemParameters();
            var initializationOperation = defaultPkg.InitializeAsync(initParameters);
            return initializationOperation;
        }

        private InitializationOperation InitHostPlayMode(ResourcePackage defaultPkg)
        {
            var appVersion = GameFKConfig.AppVersion;
            var defaultHostServer = GameFKConfig.ResServerHost;
            var fallbackHostServer = GameFKConfig.ResServerHost;
            IRemoteServices remoteServices = new RemoteServices(defaultHostServer, fallbackHostServer, appVersion);
            var createParameters = new HostPlayModeParameters();
            createParameters.BuildinFileSystemParameters = FileSystemParameters.CreateDefaultBuildinFileSystemParameters();
            createParameters.CacheFileSystemParameters = FileSystemParameters.CreateDefaultCacheFileSystemParameters(remoteServices);
            var initializationOperation = defaultPkg.InitializeAsync(createParameters);
            
            // var resHotUrl = GameFKConfig.ResServerHost;
            // var resfallbackUrl = GameFKConfig.ResServerHost;
            // var appVersion = GameFKConfig.AppVersion;
            // var initParameters = new HostPlayModeParameters();
            // initParameters.BuildinQueryServices = new GameQueryServices();
            // initParameters.DecryptionServices = new FileStreamDecryption();
            // initParameters.RemoteServices = new RemoteServices(resHotUrl, resfallbackUrl, appVersion);
            // initializationOperation = defaultPkg.InitializeAsync(initParameters);
            
            return initializationOperation;
        }
        
        /// <summary>
        /// 获取资源服务器地址
        /// </summary>
        private string GetHostServerURL()
        {
            //string hostServerIP = "http://10.0.2.2"; //安卓模拟器地址
            string hostServerIP = "http://127.0.0.1";
            string appVersion = "v1.0";

#if UNITY_EDITOR
            if (UnityEditor.EditorUserBuildSettings.activeBuildTarget == UnityEditor.BuildTarget.Android)
                return $"{hostServerIP}/CDN/Android/{appVersion}";
            else if (UnityEditor.EditorUserBuildSettings.activeBuildTarget == UnityEditor.BuildTarget.iOS)
                return $"{hostServerIP}/CDN/IPhone/{appVersion}";
            else if (UnityEditor.EditorUserBuildSettings.activeBuildTarget == UnityEditor.BuildTarget.WebGL)
                return $"{hostServerIP}/CDN/WebGL/{appVersion}";
            else
                return $"{hostServerIP}/CDN/PC/{appVersion}";
#else
        if (Application.platform == RuntimePlatform.Android)
            return $"{hostServerIP}/CDN/Android/{appVersion}";
        else if (Application.platform == RuntimePlatform.IPhonePlayer)
            return $"{hostServerIP}/CDN/IPhone/{appVersion}";
        else if (Application.platform == RuntimePlatform.WebGLPlayer)
            return $"{hostServerIP}/CDN/WebGL/{appVersion}";
        else
            return $"{hostServerIP}/CDN/PC/{appVersion}";
#endif
        }
        #endregion

        #region yooasset hotupdate
        private async UniTask HotUpdate()
        {
            await UniTask.Yield();
            return;
            
            // TODO: 待完善
            // // editor与离线模式直接退出
            // if (GameFKConfig.ResMode == EPlayMode.EditorSimulateMode ||
            //    GameFKConfig.ResMode == EPlayMode.OfflinePlayMode)
            //     return;
            //
            // await UniTask.Yield();
            // var resCfg = new ResConfig();
            // resCfg.ResMode = GameFKConfig.ResMode;
            // resCfg.PackageName = GameFKConfig.PackageName;
            // resCfg.BuildPipline = GameFKConfig.BuildPipline;
            //
            // // 开始热更新流程：
            // await HotUpdateResManager.StartHotUpdateFlow(resCfg);
        }
        #endregion

        private IEventManager _eventManager;
        private Dictionary<string, AssetHandle> _sceneLoadHandles;
    }
}
