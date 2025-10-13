using System;
using Cysharp.Threading.Tasks;
using GameFK.Event;
using MyGameFK.Audio;
using MyGameFK.DB;
using MyGameFK.Location;
using MyGameFK.Network;
using MyGameFK.Res;
using MyGameFK.Scene;
using MyGameFK.UI;
using UnityEngine;
using EventManager = GameFK.Event.EventManager;

namespace MyGameFK.Core
{
    /// <summary>
    /// 使用外观模式整合所有的模块
    /// 提供给外部使用
    /// </summary>
    public static class GameCenter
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
        public static IUIManager UIMgr { get; private set; }

        /// <summary>
        /// 资源管理器
        /// </summary>
        public static IResManager ResMgr { get; private set; }

        /// <summary>
        /// 数据库管理器
        /// </summary>
        public static IRealmDBManager DBMgr { get; private set; }

        /// <summary>
        /// 场景管理器
        /// </summary>
        public static ISceneManager SceneMgr { get; private set; }

        /// <summary>
        /// 事件管理器
        /// </summary>
        public static IEventManager EventMgr { get; private set; }
        
        /// <summary>
        /// 音频/音效管群里
        /// </summary>
        public static IAudioManager AudioMgr { get; private set; } 
        
        /// <summary>
        /// 多语言管理器
        /// </summary>
        public static ILocationManager LocationMgr { get; private set; } 
        
        /// <summary>
        /// 网络管理器
        /// </summary>
        public static INetManager NetMgr { get; private set; }

        /// <summary>
        /// 创建所有的模块
        /// </summary>
        public static void CreateAllModule(Action launchAction)
        {
            UniTask.Void(async () =>
            {
                EventMgr = Kernel.GetModule<EventManager>();
                ResMgr = Kernel.GetModule<ResManager>();
                UIMgr = Kernel.GetModule<UIManager>();
                DBMgr = Kernel.GetModule<RealmDBManager>();
                AudioMgr = Kernel.GetModule<AudioManager>();
                SceneMgr = Kernel.GetModule<SceneManager>();
                LocationMgr = Kernel.GetModule<LocationManager>();
                NetMgr = Kernel.GetModule<NetworkManager>();
                
                await Kernel.ActiveModules();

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
