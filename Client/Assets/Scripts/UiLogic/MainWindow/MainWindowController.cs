/*----------------------------------------------------------------
// Copyright (C) 2024 
// 版权所有。
//
// 文件名：MainWindowController.cs
// 功能描述：
// 
// 创建作者：BojunC 
// 创建时间: 2024-11-19-09:11:16
//
// 修改标识：
// 修改描述：
//
//----------------------------------------------------------------*/

using MyGameFK.Core;
using MyGameFK.UI;
using MyUtility.Event;


namespace Game.UI
{
    public class MainWindowController : BaseController
    {
		/// <summary>
		/// 设置界面配置
		/// </summary>
		protected override void ConfigSelf()
		{
			_config = new WindowConfig();
			// 这里填入界面名
			_config.ViewName = "MainWindowView";
			// 这里填入界面prefab名
			_config.Prefab = "UI_MainWindow";
			// 这里设置界面缓存时间
			_config.Cache = CacheTime.MAX;
			// 这里设置界面层级
			_config.Layer = WindowLayer.BASE;
		}

        /// <summary>
        /// 初始化
        /// </summary>
        protected override void OnInit()
        {
        }

        /// <summary>
        /// 当界面显示时调用
        /// </summary>
        /// <param name="args"></param>
        protected override void OnEnable(params object[] args)
        {
	        
        }

        /// <summary>
        /// 当界面关闭时调用
        /// </summary>
        protected override void OnDisable()
        {
        }

        /// <summary>
        /// 当界面缺失/恢复焦点时调用
        /// </summary>
        /// <param name="isFocus"></param>
        protected override void OnFocus(bool isFocus)
        {
        }

        /// <summary>
        /// 当界面销毁时调用
        /// </summary>
        protected override void OnDestroy()
        {
        }

        private void OnUpdatePomodoroView(IEventMessage msg)
        {
        }
    }
}
