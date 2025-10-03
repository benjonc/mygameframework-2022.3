using Cysharp.Threading.Tasks;
using MyGameFK.Core;
using MyGameFK.Res;
using UnityEngine;

namespace MyGameFK.Location
{
    public class LocationManager : BaseModule, ILocationManager
    {
        public LocationManager(IResManager resManager)
        {
            _resManager = resManager;
        }
        
        #region Module
        

        public override async UniTask OnCreate()
        {
            await UniTask.Yield();
            if (!CheckDependence<ResManager>()) return;

            OnActive();
        }

        public override void OnUpdate()
        {
            
        }

        public override void OnExit()
        {
            
        }

        public override void OnEditorGUI()
        {
            
        }
        #endregion

        public int Language { get; private set; }
        
        /// <summary>
        /// 从配置表中获取ID对应的字符串
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public string GetLocationStr(string id)
        {
            string str = "";
            
            return str;
        }

        /// <summary>
        /// 设置设备语言
        /// </summary>
        /// <param name="language"></param>
        public void SetLanguage(int language)
        {
            Language = language;
            PlayerPrefs.SetInt("LocationLanguage", language);
        }
        
        private void OnActive()
        {
            Language = PlayerPrefs.GetInt("LocationLanguage", -1);
            
            if (Language == -1) Language = (int)Application.systemLanguage;
        }

        private IResManager _resManager;
    }
}