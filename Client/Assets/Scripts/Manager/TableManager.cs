using System;
using cfg;
using Luban;
using MyGameFK.Core;
using MyGameFK.Debug;
using MyUtility.Singleton;
using SimpleJSON;
using UnityEngine;


namespace Manager
{
    public class TableManager : BaseSingleton<TableManager>, IDisposable
    {
        /// <summary>
        /// 所有的配表
        /// </summary>
        public static Tables AllTabs => Ins._allTabs;

        /// <summary>
        /// 初始化配表
        /// </summary>
        public static void InitTables()
        {
            Ins._allTabs = new Tables(Ins.LoadByteBuf);
        }
        

        private ByteBuf LoadByteBuf(string path)
        {
            var textAsset = GameCenter.ResMgr.LoadAsset<TextAsset>($"Tables_{path}");
            if (textAsset == null)
            {
                Log.Error($"路径：{path} 错误, 未加载到资源！");
                return null;
            }

            ByteBuf bytes = new ByteBuf(textAsset.bytes);
            return bytes;
        } 

        /// <summary>
        /// 加载配表的接口
        /// </summary>
        /// <param name="path"> 配表路径(基本使用文件名) </param>
        /// <returns></returns>
        private JSONNode LoadJsonNode(string path)
        {
            var textAsset = GameCenter.ResMgr.LoadAsset<TextAsset>($"Tables_{path}");
            if (textAsset == null)
            {
                Log.Error($"路径：{path} 错误, 未加载到资源！");
                return null;
            }

            var json = textAsset.text;
            if (string.IsNullOrEmpty(json))
            {
                Log.Error($"{path}: 配置中无数据！");
                return null;
            }

            var node = JSON.Parse(json);
            return node;
        }

        protected override void OnInit()
        {
        }

        protected override void OnDispose()
        {
        }

        private Tables _allTabs;
    }
}