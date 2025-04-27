using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using MyGameFK.Core;
using MyGameFK.Debug;
using MyGameFK.Res;
using MyUtility.Extension;
using MyUtility.UniTaskTool;
using MyUtility.Utility;
using UnityEngine;

namespace MyGameFK.UI
{
    public class UIManager : BaseModule
    {
        #region module

        public override async UniTask OnCreate()
        {
            if (!CheckDependence<ResManager>()) return;

            await UniTask.Yield();

            _removeList = new List<Type>();
            _showList = new List<BaseController>();
            _allWindows = new Dictionary<Type, BaseController>();
            _cacheWindows = new Dictionary<Type, BaseController>();

            _uiConfig = GameFacade.ResMgr.LoadAsset<UIConfig>("Configs_UIConfig");

            FindUIRoot();
        }

        public override void OnUpdate()
        {
            CheckCache();
        }

        public override void OnEditorGUI()
        {
        }

        public override void OnExit()
        {
        }

        #endregion

        /// <summary>
        /// UI相机
        /// </summary>
        public Camera UICamera => _uiCamera;

        /// <summary>
        /// 获取ui相机
        /// </summary>
        /// <returns></returns>
        public Camera GetUICamera()
        {
            return _uiCamera;
        }

        public void MoveToX(float targetPosX, Action onFinish = null)
        {
            foreach (var item in _uiParent)
                UniTaskNode.DoVoidTask(async (token) =>
                {
                    await ((RectTransform)item.Value.transform).DoMove(new Vector2(targetPosX, 0), 1.2f,
                        Ease.Linear, token);
                    onFinish?.Invoke();
                });
        }

        /// <summary>
        /// 获取已显示界面的某个界面
        /// </summary>
        /// <typeparam name="T"> 界面类型 </typeparam>
        /// <returns> 界面实例 </returns>
        public T GetWindow<T>() where T : BaseController
        {
            var winType = typeof(T);
            _allWindows.TryGetValue(winType, out var ctrl);
            return (T)ctrl;
        }

        /// <summary>
        /// 展示界面
        /// TODO: 给展示Loading使用
        /// </summary>
        /// <param name="winType"></param>
        /// <param name="isHidePre"></param>
        /// <param name="args"></param>
        public async UniTask ShowWindow(Type winType, bool isHidePre = false, params object[] args)
        {
            // 1.如果已有这个界面，则直接返回
            if (_cacheWindows.TryGetValue(winType, out var winCtrl))
            {
                _cacheWindows.Remove(winType);

                CheckFocusBackAction(winCtrl, isHidePre);
                AddShowCache(winCtrl);

                EnableWindow(winCtrl, args);
                return;
            }

            if (_allWindows.TryGetValue(winType, out winCtrl))
            {
                Log.Warning("当前界面已显示！");
                return;
            }

            // 2.如果没有这个界面，则创建
            winCtrl = winType.Assembly.CreateInstance($"{winType.Namespace}.{winType.Name}") as BaseController;
            if (winCtrl == null)
            {
                Log.Error($"未加载到名为：{winType.Name} 的界面！");
                return;
            }

            var winView = winType.Assembly.CreateInstance($"{winType.Namespace}.{winCtrl.Config.ViewName}") as BaseView;
            winCtrl.InitVC(winView);

            var prefabs = winCtrl.Config.Prefab.Split("/");
            var prefab = prefabs[prefabs.Length - 1];
            prefab = prefab.Replace(".prefab", "");

            GameObject uiPrefab = null;
            switch (_uiConfig.UILoadMode)
            {
                case LoadType.ASYNC:
                    uiPrefab = await GameFacade.ResMgr.LoadAssetAsync<GameObject>(prefab);
                    break;
                case LoadType.SYNC:
                    uiPrefab = GameFacade.ResMgr.LoadAsset<GameObject>(prefab);
                    break;
            }

            var winObj = GameObject.Instantiate(uiPrefab);
            // 设置父节点，设置层级
            InitWindow(winCtrl, winObj, isHidePre);
            EnableWindow(winCtrl, args);
        }

        /// <summary>
        /// 用于在异步代码块中使用
        /// </summary>
        /// <param name="isHidePre"></param>
        /// <param name="args"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public async UniTask<T> ShowWindowTask<T>(bool isHidePre = false, params object[] args) where T : BaseController
        {
            var winType = typeof(T);
            // 1.如果已有这个界面，则直接返回
            if (_cacheWindows.TryGetValue(winType, out var winCtrl))
            {
                _cacheWindows.Remove(winType);

                CheckFocusBackAction(winCtrl, isHidePre);
                AddShowCache(winCtrl);

                EnableWindow(winCtrl, args);
                return (T)winCtrl;
            }

            if (_allWindows.TryGetValue(winType, out winCtrl))
            {
                Log.Warning("当前界面已显示！");
                return (T)winCtrl;
            }

            // 2.如果没有这个界面，则创建
            winCtrl = Activator.CreateInstance<T>();
            var winView = winType.Assembly.CreateInstance($"{winType.Namespace}.{winCtrl.Config.ViewName}") as BaseView;
            winCtrl.InitVC(winView);

            var prefabs = winCtrl.Config.Prefab.Split("/");
            var prefab = prefabs[prefabs.Length - 1];
            prefab = prefab.Replace(".prefab", "");

            GameObject uiObj = null;
            switch (_uiConfig.UILoadMode)
            {
                case LoadType.ASYNC:
                    uiObj = await GameFacade.ResMgr.LoadAssetAsync<GameObject>(prefab);
                    break;
                case LoadType.SYNC:
                    uiObj = GameFacade.ResMgr.LoadAsset<GameObject>(prefab);
                    break;
            }

            var winObj = GameObject.Instantiate(uiObj);
            // 设置父节点，设置层级
            InitWindow(winCtrl, winObj, isHidePre);
            EnableWindow(winCtrl, args);

            return (T)winCtrl;
        }

        /// <summary>
        /// 显示一个界面
        /// </summary>
        /// <typeparam name="T"> 界面类型 </typeparam>
        /// <param name="isHidePre"> 是否暂时关闭上一个界面的显示 </param>
        /// <param name="args"> 打开界面的参数 </param>
        /// <returns> 界面实例 </returns>
        public T ShowWindow<T>(bool isHidePre = false, params object[] args) where T : BaseController
        {
            var winType = typeof(T);
            // 1.如果已有这个界面，则直接返回
            if (_cacheWindows.TryGetValue(winType, out var winCtrl))
            {
                _cacheWindows.Remove(winType);

                CheckFocusBackAction(winCtrl, isHidePre);
                AddShowCache(winCtrl);

                EnableWindow(winCtrl, args);
                return (T)winCtrl;
            }

            if (_allWindows.TryGetValue(winType, out winCtrl))
            {
                Log.Warning("当前界面已显示！");
                return (T)winCtrl;
            }

            // 2.如果没有这个界面，则创建
            winCtrl = Activator.CreateInstance<T>();
            var winView = winType.Assembly.CreateInstance($"{winType.Namespace}.{winCtrl.Config.ViewName}") as BaseView;
            winCtrl.InitVC(winView);

            var prefabs = winCtrl.Config.Prefab.Split("/");
            var prefab = prefabs[prefabs.Length - 1];
            prefab = prefab.Replace(".prefab", "");

            switch (_uiConfig.UILoadMode)
            {
                case LoadType.ASYNC:
                    GameFacade.ResMgr.LoadAssetAsync<GameObject>(prefab, (obj) =>
                    {
                        var winObj = GameObject.Instantiate(obj);
                        // 设置父节点，设置层级
                        InitWindow(winCtrl, winObj, isHidePre);
                        EnableWindow(winCtrl, args);
                    });
                    break;
                case LoadType.SYNC:
                    var obj = GameFacade.ResMgr.LoadAsset<GameObject>(prefab);
                    var winObj = GameObject.Instantiate(obj);

                    // 设置父节点，设置层级
                    InitWindow(winCtrl, winObj, isHidePre);
                    EnableWindow(winCtrl, args);
                    break;
            }

            return (T)winCtrl;
        }

        /// <summary>
        /// 关闭一个界面
        /// </summary>
        /// <typeparam name="T"> 界面类型 </typeparam>
        public void HideWindow<T>() where T : BaseController
        {
            var winType = typeof(T);
            var ctrl = GetWindow<T>();
            if (ctrl == null)
            {
                Log.Warning($"显示列表中未找到类型 {winType} 的界面！");
                return;
            }

            var view = ctrl.View<BaseView>();
            view.Window.alpha = 0;
            view.Root.transform.localPosition = Vector3.right * 10000f;
            ctrl.Disable();
            _allWindows.Remove(winType);
            _cacheWindows.TryAdd(winType, ctrl);

            CheckFocusFrontAction(ctrl);
        }


        public void DestroyWindow<T>(T window) where T : BaseController
        {
            var typeT = typeof(T);
            if (_allWindows.ContainsKey(typeT))
            {
                _allWindows[typeT].Destroy();
                _allWindows[typeT] = null;
            }

            if (_cacheWindows.ContainsKey(typeT))
            {
                _cacheWindows[typeT].Destroy();
                _cacheWindows[typeT] = null;
            }
        }

        /// <summary>
        /// 清理所有界面
        /// </summary>
        public void ClearAllWindow()
        {
            foreach (var item in _allWindows)
            {
                item.Value.Disable();
                item.Value.Destroy();
            }

            _allWindows.Clear();

            foreach (var item in _cacheWindows) item.Value.Destroy();
            _cacheWindows.Clear();

            _showList.Clear();
        }


        private void AddShowCache<T>(T ctrl) where T : BaseController
        {
            _allWindows.TryAdd(ctrl.GetType(), ctrl);

            if (!_showList.Contains(ctrl)) _showList.Add(ctrl);
        }


        private void InitWindow<TC>(TC ctrl, GameObject root, bool isHidePre) where TC : BaseController
        {
            CheckFocusBackAction(ctrl, isHidePre);
            AddShowCache(ctrl);

            // 初始化
            ctrl.Init(root);

            // 设置父节点，层级
            CalWindowLayer(ctrl);
        }

        private void EnableWindow<TC>(TC ctrl, params object[] args) where TC : BaseController
        {
            var view = ctrl.View<BaseView>();
            view.Root.transform.localPosition = Vector3.zero;
            view.Root.gameObject.SetActive(true);
            view.Window.alpha = 1;
            ctrl.Enable(args);
        }

        private void CheckFocusBackAction(BaseController ctrl, bool isHidePre)
        {
            if (_showList == null || _showList.Count == 0) return;

            var preWindow = _showList[_showList.Count - 1];
            if (isHidePre)
            {
                preWindow.View<BaseView>().Window.alpha = 0;
                preWindow.Focus(false);
            }
        }

        private void CheckFocusFrontAction(BaseController ctrl)
        {
            if (_showList == null || _showList.Count == 0) return;

            if (_showList.Contains(ctrl)) _showList.Remove(ctrl);
            if (_showList.Count == 0) return;

            var preWindow = _showList[_showList.Count - 1];
            if (!preWindow.IsFocus)
            {
                preWindow.View<BaseView>().Window.alpha = 1;
                preWindow.Focus(true);
            }
        }

        private void CheckCache()
        {
            _checkTime -= Time.deltaTime;
            if (_checkTime > 0) return;

            _checkTime = 1;
            _removeList.Clear();
            foreach (var item in _cacheWindows)
            {
                if (Time.realtimeSinceStartup - item.Value.CreateTime < (int)item.Value.Config.Cache * 60) continue;

                _removeList.Add(item.Key);
                item.Value.Destroy();
            }

            foreach (var key in _removeList) _cacheWindows.Remove(key);
        }

        private void CalWindowLayer<TC>(TC ctrl) where TC : BaseController
        {
            _uiParent.TryGetValue(ctrl.Config.Layer, out var parentCanvas);
            if (parentCanvas == null)
            {
                Log.Error($"请先查找{ctrl.Config.Layer}对应的Canvas!");
                return;
            }

            // 设置父节点
            var view = ctrl.View<BaseView>();
            view.Root.transform.ResetParent(parentCanvas.gameObject);
            var rootRect = view.Root.transform as RectTransform;
            if (rootRect == null)
            {
                Log.Error($"{ctrl.Config.ViewName} 界面根节点未添加Canvas，请检查！");
                return;
            }

            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.pivot = 0.5f * Vector2.one;
            rootRect.sizeDelta = Vector2.zero;

            // 设置层级
            var layer = GetOrderLayer(ctrl);
            view.Canvas.sortingLayerID = parentCanvas.sortingLayerID;
            view.Canvas.sortingOrder = layer;
        }

        private int GetOrderLayer<TC>(TC ctrl) where TC : BaseController
        {
            var index = 0;
            foreach (var win in _allWindows)
            {
                var view = win.Value.View<BaseView>();
                if (ctrl != win.Value && win.Value.Config.Layer == ctrl.Config.Layer &&
                    index <= view.Canvas.sortingOrder) index = view.Canvas.sortingOrder + 1;
            }

            index = index == 0 ? 1 : index;
            return index;
        }


        private void FindUIRoot()
        {
            _uiRoot = GameObject.Find("UIRoot");
            if (_uiRoot == null) _uiRoot = GameObject.Instantiate(Resources.Load<GameObject>("Prefabs/UIRoot"));

            _uiRoot.name = "UIRoot";
            GameObject.DontDestroyOnLoad(_uiRoot);

            _uiCamera = _uiRoot.transform.Find("UICamera").GetComponent<Camera>();
            var canvasObj = _uiRoot.transform.Find("CanvasRoot");
            if (canvasObj == null)
            {
                Log.Error("未找到UIRoot下CanvasRoot节点！");
                return;
            }

            _winRoot = canvasObj.transform;
            _winRootCanvas = canvasObj.GetComponent<Canvas>();

            _uiParent = new Dictionary<WindowLayer, Canvas>();
            var canvas = _winRoot.Find("BaseCanvas").GetComponent<Canvas>();
            _uiParent.Add(WindowLayer.BASE, canvas);

            canvas = _winRoot.Find("WindowCanvas").GetComponent<Canvas>();
            _uiParent.Add(WindowLayer.WINDOW, canvas);

            canvas = _winRoot.Find("ChildCanvas").GetComponent<Canvas>();
            _uiParent.Add(WindowLayer.CHILD, canvas);

            canvas = _winRoot.Find("PopCanvas").GetComponent<Canvas>();
            _uiParent.Add(WindowLayer.POP, canvas);

            canvas = _winRoot.Find("GuideCanvas").GetComponent<Canvas>();
            _uiParent.Add(WindowLayer.GUIDE, canvas);
        }


        /// <summary>
        /// 缓存时间
        /// </summary>
        private float _checkTime;

        /// <summary>
        /// UI根节点
        /// </summary>
        private GameObject _uiRoot;

        /// <summary>
        /// ui相机
        /// </summary>
        private Camera _uiCamera;

        /// <summary>
        /// 界面父节点
        /// </summary>
        private Transform _winRoot;

        /// <summary>
        /// Canvas父节点
        /// </summary>
        private Canvas _winRootCanvas;

        /// <summary>
        /// UI配置
        /// </summary>
        private UIConfig _uiConfig;

        /// <summary>
        /// 待移除的列表
        /// </summary>
        private List<Type> _removeList;

        /// <summary>
        /// 显示列表
        /// </summary>
        private List<BaseController> _showList;

        /// <summary>
        /// 对应的界面父节点
        /// </summary>
        private Dictionary<WindowLayer, Canvas> _uiParent;

        /// <summary>
        /// 当前显示的界面
        /// </summary>
        private Dictionary<Type, BaseController> _allWindows;

        /// <summary>
        /// 当前缓存的界面
        /// </summary>
        private Dictionary<Type, BaseController> _cacheWindows;
    }
}