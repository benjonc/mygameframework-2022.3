using System;
using UnityEngine;

namespace MyGameFK.UI
{
    [Serializable]
    public class UIConfig : ScriptableObject
    {
        /// <summary>
        /// 资源加载方式
        /// </summary>
        public LoadType UILoadMode;
    }
}
