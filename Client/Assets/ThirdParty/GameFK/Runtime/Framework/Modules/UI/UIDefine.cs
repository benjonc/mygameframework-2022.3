using UnityEngine;

namespace MyGameFK.UI
{
    /// <summary>
    /// 窗口配置
    /// </summary>
    [SerializeField]
    public class WindowConfig
    {
        /// <summary>
        /// 界面名字
        /// </summary>
        public string ViewName;

        /// <summary>
        /// 界面prefab路径
        /// </summary>
        public string Prefab;

        /// <summary>
        /// 界面缓存时间
        /// </summary>
        public CacheTime Cache;

        /// <summary>
        /// 界面层级
        /// </summary>
        public WindowLayer Layer;
    }

    /// <summary>
    /// 窗口层级
    /// 层级高遮挡层级低
    /// </summary>
    public enum WindowLayer
    {
        /// <summary>
        /// 基础层
        /// 最底层
        /// </summary>
        BASE = 0,
        /// <summary>
        /// win层
        /// </summary>
        WINDOW = 200,
        /// <summary>
        /// win层的子层
        /// </summary>
        CHILD = 400,
        /// <summary>
        /// 弹出层
        /// </summary>
        POP = 600,
        /// <summary>
        /// 引导层
        /// </summary>
        GUIDE = 800,
    }

    /// <summary>
    /// 缓存时间
    /// </summary>
    public enum CacheTime
    {
        /// <summary>
        /// 一次
        /// </summary>
        ONCE = 0,

        /// <summary>
        /// 一分钟
        /// </summary>
        ONEM = 1,

        /// <summary>
        /// 10分钟
        /// </summary>
        TENM = 10,

        /// <summary>
        /// 1000分钟
        /// </summary>
        MAX = 1000,
    }

    /// <summary>
    /// UI资源加载方式
    /// </summary>
    public enum LoadType
    {
        /// <summary>
        /// 异步
        /// </summary>
        ASYNC,

        /// <summary>
        /// 同步
        /// </summary>
        SYNC
    }
}
