using Cysharp.Threading.Tasks;

namespace MyGameFK.Scene
{
    public abstract class BaseScene
    {
        public string SceneName { get; set; }
        
        /// <summary>
        /// 是否加载完成
        /// </summary>
        public bool IsLoadDone { get; protected set; }

        /// <summary>
        /// 加载中
        /// </summary>
        /// <returns></returns>
        public abstract UniTask OnLoading();

        /// <summary>
        /// 加载完成
        /// </summary>
        public abstract void OnLoadComplete();

        /// <summary>
        /// 退出
        /// </summary>
        /// <returns></returns>
        public abstract void OnExit();
    }
}
