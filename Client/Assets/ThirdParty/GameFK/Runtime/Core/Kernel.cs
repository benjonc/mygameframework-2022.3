using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace MyGameFK.Core
{
    /// <summary>
    /// 内核
    /// </summary>
    internal static class Kernel
    {
        /// <summary>
        /// 帧更新
        /// </summary>
        public static void Update()
        {
            if (_isDirty)
            {
                SortModules();
                _isDirty = false;
            }

            for (int i = 0; i < _modules.Count; i++)
            {
                var module = _modules[i];
                module.OnUpdate();
            }
        }

        /// <summary>
        /// 创建模块
        /// </summary>
        /// <typeparam name="T"> 模块类型 </typeparam>
        /// <returns> 模块实例 </returns>
        public static async UniTask<T> CreateModule<T>() where T : BaseModule
        {
            var moduleType = typeof(T);

            var module = Activator.CreateInstance(moduleType) as T;
            await module.OnCreate();

            if (!_modules.Contains(module)) _modules.Add(module);
            _isDirty = true;
            return module;
        }

        /// <summary>
        /// 获取模块
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static T GetModule<T>() where T : BaseModule
        {
            var moduleType = typeof(T);

            foreach (var module in _modules)
            {
                if (module is T) return (T)module;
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
            for (int i = 0; i < _modules.Count; i++)
            {
                var module = _modules[i];
                module.OnEditorGUI();
            }
        }

        /// <summary>
        /// 当关闭游戏时调用
        /// </summary>
        public static void OnApplicationQuit()
        {
            for (int i = 0; i < _modules.Count; i++)
            {
                var module = _modules[i];
                module.OnExit();
            }
        }


        /// <summary>
        /// 对模块排序
        /// </summary>
        private static void SortModules()
        {
            _modules.Sort((a, b) => { return a.Priority < b.Priority ? -1 : 1; });
        }


        /// <summary>
        /// 初始化
        /// </summary>
        private static void Init()
        {
            _modules = new List<IModule>();
        }


        static Kernel()
        {
            Init();
        }

        private static bool _isDirty;
        private static List<IModule> _modules;
    }
}
