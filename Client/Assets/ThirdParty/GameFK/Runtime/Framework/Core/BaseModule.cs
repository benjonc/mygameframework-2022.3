using System;
using Cysharp.Threading.Tasks;
using MyGameFK.Debug;

namespace MyGameFK.Core
{
    public abstract class BaseModule : IModule
    {
        public string Name { get; protected set; }

        public int Priority { get; protected set; }
        

        public abstract UniTask OnCreate();

        public abstract void OnEditorGUI();

        public abstract void OnUpdate();

        public abstract void OnExit();
        

        /// <summary>
        /// 检测依赖
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns> [true 依赖存在] [false 依赖不存在] </returns>
        protected bool CheckDependence<T>() where T : BaseModule
        {
            try
            {
                if (!Kernel.Contains<T>())
                {
                    throw new System.Exception($"{Name} Module dependence On {typeof(T)}");
                }
            }
            catch (Exception)
            {
                return false;
            }

            return true;
        }

        protected ILog _log;
    }
}
