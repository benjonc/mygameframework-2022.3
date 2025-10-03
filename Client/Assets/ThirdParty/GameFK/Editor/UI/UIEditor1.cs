using System;
using System.Collections.Generic;
using MyGameFK.UI;
using UnityEditor;
using UnityEngine;

namespace MyGameFK.Editor.UI
{

    public class UIEditor1
    {
        #region 创建UI
        //[ShowInInspector]
        //[TabGroup("UITabs", "UI创建")]
        //[Title(title: "UI资源加载方式", bold: false)]
        //[OnValueChanged("OnLoadTypeChange")]
        private LoadType _uiLoadType;

        //[ShowInInspector]
        //[TabGroup("UITabs", "UI创建")]
        //[Title(title: "UI配置地址", bold: false)]
        //[FolderPath(ParentFolder = "Assets/GameRes")]
        private string _uiConfigPath = "Assets/GameRes/Config/UI/UIConfig.asset";

        //[ShowInInspector]
        //[TabGroup("UITabs", "UI创建")]
        //[Title(title: "UI脚本地址", bold: false)]
        //[FolderPath(ParentFolder = "Assets/Scripts/Logic")]
        private string _scriptPath = "Scripts/Logic/UI/";

        //[PropertySpace(20)]
        //[HideLabel]
        //[ShowInInspector]
        //[TabGroup("UITabs", "UI创建")]
        private UIGenConfig _genCfg = new UIGenConfig();

        //[ShowInInspector]
        //[GUIColor(0, 1, 0)]
        //[TabGroup("UITabs", "UI创建")]
        //[Button("创建UI脚本与配置", ButtonSizes.Large)]
        private void CreateUIAsset()
        {
            UIAssetsGenTool.CreateUIAsset(_genCfg, _scriptPath);
        }

        #endregion


        #region UI配置查看
        //[ReadOnly]
        //[ShowInInspector]
        //[TabGroup("UITabs", "UI配置")]
        //[Title(title: "UI所有界面的配置(只读)", bold: false)]
        private Dictionary<Type, UIGenConfig> _uiCfg;

        //[ShowInInspector]
        //[TabGroup("UITabs", "UI配置")]
        //[OnValueChanged("OnGetWinType")]
        //[AssetSelector(Paths = "Assets/Scripts/Logic/UI", Filter = "t:BaseController")]
        //[Title(title: "UI界面", bold: false)]
        private Type _winType;

        //[ShowInInspector]
        //[ShowIf("_winType")]
        //[TabGroup("UITabs", "UI配置")]
        //[Title(title: "UI界面的配置", bold: false)]
        private UIGenConfig _uiWinCfg;

        #endregion

        private void OnLoadTypeChange()
        {
            if (_config == null) _config = ScriptableObject.CreateInstance<UIConfig>();
            _config.UILoadMode = _uiLoadType;

            UIAssetsGenTool.SaveConfigAsset(_config, _uiConfigPath);
        }

        private void LoadConfig()
        {
            _config = AssetDatabase.LoadAssetAtPath<UIConfig>(_uiConfigPath);
            if (_config == null) return;

            _uiLoadType = _config.UILoadMode;
        }

        public UIEditor1()
        {
            LoadConfig();
        }

        private UIConfig _config;
    }
}


