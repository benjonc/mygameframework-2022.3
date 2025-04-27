using System;
using Cysharp.Threading.Tasks;
using MyGameFK.Audio;
using MyGameFK.DB;
using MyGameFK.Location;
using MyGameFK.Res;
using MyGameFK.Scene;
using MyGameFK.UI;
using MyUtility.Event;
using UnityEngine;

namespace MyGameFK.Core
{
    /// <summary>
    /// 使用外观模式整合所有的模块
    /// 提供给外部使用
    /// </summary>
    public static class GameFacade
    {
        /// <summary>
        /// 框架是否已经初始化
        /// </summary>
        public static bool IsInitFK { get; private set; }

        /// <summary>
        /// 框架根节点
        /// </summary>
        public static GameObject FKRoot => MyGameFramework.Root;

        /// <summary>
        /// UI管理器
        /// </summary>
        public static UIManager UIMgr { get; private set; }

        /// <summary>
        /// 资源管理器
        /// </summary>
        public static ResManager ResMgr { get; private set; }

        /// <summary>
        /// 数据库管理器
        /// </summary>
        public static RealmDBManager DBMgr { get; private set; }

        /// <summary>
        /// 场景管理器
        /// </summary>
        public static SceneManager SceneMgr { get; private set; }

        /// <summary>
        /// 事件管理器
        /// </summary>
        public static EventManager EventMgr { get; private set; }
        
        /// <summary>
        /// 音频/音效管群里
        /// </summary>
        public static AudioManager AudioMgr { get; private set; } 
        
        /// <summary>
        /// 多语言管理器
        /// </summary>
        public static LocationManager LocationMgr { get; private set; } 

        /// <summary>
        /// 创建所有的模块
        /// </summary>
        public static void CreateAllModule(Action launchAction)
        {
            UniTask.Void(async () =>
            {
                ResMgr = await Kernel.CreateModule<ResManager>();
                UIMgr = await Kernel.CreateModule<UIManager>();
                DBMgr = await Kernel.CreateModule<RealmDBManager>();
                SceneMgr = await Kernel.CreateModule<SceneManager>();
                LocationMgr = await Kernel.CreateModule<LocationManager>();
                
                EventMgr = EventManager.Ins;
                AudioMgr = await Kernel.CreateModule<AudioManager>();

                launchAction?.Invoke();
                IsInitFK = true;
            });
        }

        /// <summary>
        /// 是否是编辑器模式下，且未初始化框架
        /// </summary>
        public static bool IsInEditorNoFk => Application.isEditor && !IsInitFK;
    }
    
}
