using MyGameFK.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;



namespace MyGameFK.Editor.UI
{
    public class UIEditor : EditorWindow
    {
        [MenuItem("GameEditor/UIEditor")]
        public static void ShowExample()
        {
            UIEditor wnd = GetWindow<UIEditor>();
            wnd.titleContent = new GUIContent("UIEditor");
        }


        public void CreateGUI()
        {
            _root = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/ThirdParty/GameFK/Editor/UI/EditorPanel/UIEditor.uxml");
            var rootTree = _root.CloneTree();
            rootVisualElement.Add(rootTree);

            _selectCfgPathBtn = rootTree.Q<VisualElement>("itemev1").Q<Button>("selectbtn");
            _selectCfgPathBtn.clicked += OnClickSelectCfgFolderBtn;
            _cfgPathInput = rootTree.Q<VisualElement>("itemev1").Q<TextField>("uiclasstext");
            _cfgPathInput.value = "Assets/GameRes/Configs/UICfg/UIConfig.asset";

            _loadType = rootTree.Q<VisualElement>("itemev2").Q<EnumField>("classenum");

            _saveCfgBtn = rootTree.Q<VisualElement>("itemev3").Q<Button>("savebtn");
            _saveCfgBtn.clicked += OnClickSaveCfgBtn;

            _uiConfig = new UIGenConfigEditor();
            rootVisualElement.Add(_uiConfig);
        }

        private void OnClickSelectCfgFolderBtn()
        {
            var path = EditorUtility.OpenFolderPanel("选择文件夹", $"{Application.dataPath}/GameRes", "UIConfig");
            if (string.IsNullOrEmpty(path)) return;

            _cfgPathInput.value = $"{path.Replace(Application.dataPath, "Assets")}/UIConfig.asset";
        }

        private void OnClickSaveCfgBtn()
        {
            UIConfig config = ScriptableObject.CreateInstance<UIConfig>();
            config.UILoadMode = (LoadType)_loadType.value;
            UIAssetsGenTool.SaveConfigAsset(config, _cfgPathInput.value);
        }

        [SerializeField]
        private VisualTreeAsset _root;

        private Button _selectCfgPathBtn;
        private TextField _cfgPathInput;

        private EnumField _loadType;

        private Button _saveCfgBtn;

        private UIGenConfigEditor _uiConfig;
    }

}

