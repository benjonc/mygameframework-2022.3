using System.IO;
using System.Text;
using MyGameFK.UI;
using UnityEditor;
using UnityEngine;

namespace MyGameFK.Editor.UI
{
    public static class UIAssetsGenTool
    {
        public static void CreateUIAsset(UIGenConfig genCfg, string scriptPath)
        {
            // Generator WindowView
            var newPath = GetScriptNewPath(scriptPath, genCfg.WindowName, "View");
            var tmpTemp = GetScriptTmpPath("View");
            CreateTemplateScriptAsset(newPath, tmpTemp, genCfg);

            // Generator WindowController
            newPath = GetScriptNewPath(scriptPath, genCfg.WindowName, "Controller");
            tmpTemp = GetScriptTmpPath("Controller");
            CreateTemplateScriptAsset(newPath, tmpTemp, genCfg);

            // Update ui config
            //SaveConfigAsset(config, cfgPath);

            AssetDatabase.Refresh();
        }


        public static void CreateUIConfigAsset(UIGenConfig genCfg, string cfgPath)
        {
            var uiCfg = new WindowConfig();
            uiCfg.ViewName = genCfg.WindowName;
            uiCfg.Cache = genCfg.CacheTime;
            uiCfg.Layer = genCfg.Layer;
            uiCfg.Prefab = genCfg.WindowPath;

            // 查找到列表信息，更新列表信息，再保存
            //Save2AllWinCfg(uiCfg, cfgPath);
        }


        private static string GetScriptNewPath(string scriptPath, string windowName, string viewOrCtrl, string extension = ".cs")
        {
            var path = $"{scriptPath}/{windowName}/{windowName}{viewOrCtrl}{extension}";
            return path;
        }


        private static string GetScriptTmpPath(string viewOrCtrl, string extension = ".cs")
        {
            var path = $"{Application.dataPath}/ThirdParty/GameFK/Editor/UI/Templete/UGUI{viewOrCtrl}{extension}.txt";
            return path;
        }

        private static void CreateTemplateScriptAsset(string newScriptPath, string templatePath, UIGenConfig genCfg)
        {
            // 读入模板内容
            StreamReader sr = new StreamReader(templatePath);
            string content = sr.ReadToEnd();
            sr.Close();

            // 修改内容中的部分内容
            var fileName = Path.GetFileNameWithoutExtension(newScriptPath);
            content = content.Replace("#namespace#", genCfg.NameSp);
            content = content.Replace("#Author#", genCfg.Author);
            content = content.Replace("#Year#", System.DateTime.Now.Year.ToString());
            content = content.Replace("#FileName#", fileName);
            content = content.Replace("#Time#", System.DateTime.Now.ToString("yyyy-MM-dd-HH:mm:ss"));

            content = content.Replace("#ViewName#", $"{genCfg.WindowName}View");
            content = content.Replace("#Prefab#", genCfg.WindowPath);
            content = content.Replace("#Cache#", $"CacheTime.{genCfg.CacheTime}");
            content = content.Replace("#Layer#", $"WindowLayer.{genCfg.Layer}");

            var parentPath = Directory.GetParent(newScriptPath).ToString();
            if (!Directory.Exists(parentPath))
            {
                Directory.CreateDirectory($@"{parentPath}");
            }

            // 将修改后的内容写入新创建的文件
            StreamWriter sw = new StreamWriter(Path.GetFullPath(newScriptPath), false, new UTF8Encoding(true, false));
            sw.Write(content);
            sw.Close();
        }


        public static void SaveConfigAsset(UIConfig config, string configPath)
        {
            if (config == null) return;

            var parentPath = Directory.GetParent(configPath).ToString();
            parentPath = parentPath.Replace("\\", "/");
            parentPath = parentPath.Replace(Application.dataPath, "Assets");
            if (!Directory.Exists(parentPath))
            {
                Directory.CreateDirectory(@$"{parentPath}");
            }

            var path = $"{configPath}";
            if (!File.Exists(path))
            {
                AssetDatabase.CreateAsset(config, configPath);
            }
            else
            {
                UIConfig saveConfig = AssetDatabase.LoadAssetAtPath<UIConfig>(configPath);
                saveConfig.UILoadMode = config.UILoadMode;
                EditorUtility.SetDirty(saveConfig);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

    }
}
