using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using GameFK.Event;
using MyGameFK.Audio;
using MyGameFK.DB;
using MyGameFK.Location;
using MyGameFK.Res;
using MyGameFK.Scene;
using MyGameFK.UI;

namespace MyGameFK.Core
{
    /// <summary>
    /// 内核
    /// </summary>
    internal static class Kernel
    {
        public static int IndexValue;
        
        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            _modules = new ();
            _ioc = new();
            _ioc.RegisterAllModules();
            InitModules();
            SortModules();
            _isInited = true;
        }
        
        /// <summary>
        /// 帧更新
        /// </summary>
        public static void Update()
        {
            if (!_isInited || !_isCreated) return;

            foreach (var module in _modules)
            {
                module.OnUpdate();
            }
        }

        /// <summary>
        /// 顺序激活所有模块
        /// </summary>
        public static async UniTask ActiveModules()
        {
            foreach (var module in _modules)
            {
                await module.OnCreate();
            }

            _isCreated = true;
        }

        /// <summary>
        /// 获取模块
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static T GetModule<T>() where T : BaseModule
        {
            foreach (var module in _modules)
            {
                if (module is T baseModule) return baseModule;
            }

            return null;
        }

        /// <summary>
        /// 检测是否有某一个模块
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static bool Contains<T>() where T : BaseModule
        {
            var module = GetModule<T>();
            return module != null;
        }


        /// <summary>
        /// 绘制编辑器UI
        /// </summary>
        public static void OnGUI()
        {
            foreach (var module in _modules)
            {
                module.OnEditorGUI();
            }
        }

        /// <summary>
        /// 当关闭游戏时调用
        /// </summary>
        public static void OnApplicationQuit()
        {
            foreach (var module in _modules)
            {
                module.OnExit();
            }
        }


        /// <summary>
        /// 对模块排序
        /// </summary>
        private static void SortModules()
        {
            _modules.Sort((a, b) => a.Priority < b.Priority ? -1 : 1);
        }

        private static void InitModules()
        {
            CreateModule<EventManager>();
            CreateModule<ResManager>();
            CreateModule<UIManager>();
            CreateModule<AudioManager>();
            CreateModule<SceneManager>();
            CreateModule<LocationManager>();
            CreateModule<RealmDBManager>();
        }

        private static void CreateModule<T>() where T : BaseModule
        {
            var tIns = _ioc.Get<T>();
            if (_modules.Contains(tIns)) return; 
                
            _modules.Add(tIns);
        }
        

        private static bool _isDirty;
        private static bool _isInited;
        private static bool _isCreated;
        private static IOCModuleRegister _ioc;
        private static List<BaseModule> _modules;
    }
}
