using System;
using System.Reflection;
using Cysharp.Threading.Tasks;
using GameFK.Event;
using MyGameFK.Core;
using MyGameFK.Debug;
using MyGameFK.Res;
using MyGameFK.UI;
using MyUtility.Extension;
using UnityEngine;
using UObject = UnityEngine.Object;

namespace MyGameFK.Scene
{
    public class SceneManager : BaseModule, ISceneManager
    {

        public SceneManager(IResManager resManager, IUIManager uiManager, IEventManager eventManager)
        {
            _resManager = resManager;
            _uiManager = uiManager;
            _eventManager = eventManager;
            Kernel.IndexValue += 1;
            Priority = Kernel.IndexValue;
        }

    #region module
    
        public override async UniTask OnCreate()
        {
            if (!CheckDependence<ResManager>()) return;
            await UniTask.Yield();

            CreateTransitionCamera();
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

        public async UniTask LoadSceneTask(string sceneName)
        {
            await LoadSceneAsync(sceneName);
        }

        public void LoadScene(string sceneName)
        {
            LoadSceneAsync(sceneName).Forget();
        }

        private async UniTask LoadSceneAsync(string sceneName)
        {
            // 1.退出前拍照
           // await UniTask.WaitForEndOfFrame(GameFKConfig.Ins);
           //
           // var texture = ScreenCapture.CaptureScreenshotAsTexture();
           // _spRender.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.one * 0.5f);
           // _transitionCamera.gameObject.SetActive(true);

            // 清理资源
            await ExitScene(_curScene);
            
            // 加载Loading界面
            var assembly = GetAssemblyCSharp();
            if (assembly == null)
            {
                Log.Error("未加载到Hotupdate程序集！");
                return;
            }
            // 等待Loading加载完成
            var loadingWindowType= assembly.GetType("MyGame.UI.LoadingWindowController");
            await _uiManager.ShowWindow(loadingWindowType);

            // 加载过渡场景与执行转换表现
            await _resManager.LoadScene("Scenes_Transition");
            var transitionScene = new TransitionScene();
            await transitionScene.OnLoading();
            while (!transitionScene.IsLoadDone)
            {
                await UniTask.Yield();
            }
            
            _transitionCamera.gameObject.SetActive(false);
            transitionScene.OnLoadComplete();
            transitionScene.OnExit();
            
            // 生成场景类
            var strs = sceneName.Split('_');
            if (strs.Length < 1)
            {
                Log.Error("传入场景名错误！");
                return;
            }
            
            var sName = strs[strs.Length - 1];
            _curScene = (BaseScene)assembly.CreateInstance($"{sName}Scene");
            if (_curScene == null)
            {
                Log.Error($"未找到名为：{sName}Scene 的场景类！");
                return;
            }
            _curScene.SceneName = sName;
            
            // 发送场景加载事件
            _eventManager.SendEvent(SceneEvent.LoadScene, new SceneEventMsg(_curScene));
            
            // 在过渡场景中加载新场景
            await _resManager.LoadScene($"Scenes_{sceneName}");
            
            // 动态加载场景资源
            await _curScene.OnLoading();
            
            // 等待加载完成
            while (!_curScene.IsLoadDone)
            {
                await UniTask.Yield();
            }

            // 加载完成
            _curScene.OnLoadComplete();
            Log.Info($"场景：{sceneName} 动态加载完成 ！");
        }

        private async UniTask ExitScene(BaseScene scene)
        {
            if (scene != null) scene.OnExit();

            _eventManager.SendEvent(SceneEvent.ExitScene, new SceneEventMsg(scene));

            _uiManager.ClearAllWindow();
            await Resources.UnloadUnusedAssets().ToUniTask();

            ClearRes();
        }

        /// <summary>
        /// 清理所有资源
        /// </summary>
        private void ClearRes()
        {
            GC.Collect();
        }


        private void CreateTransitionCamera()
        {
            var cameraObj = new GameObject("TransitionCamera");
            cameraObj.transform.position = Vector3.right * 10000;
            UObject.DontDestroyOnLoad(cameraObj);

            _transitionCamera = cameraObj.AddComponent<Camera>();
            _transitionCamera.depth = 10;
            _transitionCamera.orthographic = true;
            _transitionCamera.orthographicSize = (Screen.height / 100f) * 0.5f;
            _transitionCamera.nearClipPlane = -10f;
            _transitionCamera.farClipPlane = 10f;

            var spObj = new GameObject("TransitionSprite");
            spObj.ResetParent(cameraObj);
            _spRender = spObj.AddComponent<SpriteRenderer>();
            _spRender.sortingLayerName = "Window";
            _spRender.sortingOrder = 1000;

            cameraObj.SetActive(false);
        }


        private Assembly GetAssemblyCSharp()
        {
            // TODO: 待优化
            string name = "Assembly-CSharp";
            var assemblys = AppDomain.CurrentDomain.GetAssemblies();
            foreach (var a in assemblys)
            {
                var listStr = a.FullName.Split(",");
                if (listStr[0] == name) return a;
            }

            return null;
        }

        private BaseScene _curScene;
        private SpriteRenderer _spRender;
        private Camera _transitionCamera;
        
        private IUIManager _uiManager;
        private IResManager _resManager;
        private IEventManager _eventManager;
    }
}
