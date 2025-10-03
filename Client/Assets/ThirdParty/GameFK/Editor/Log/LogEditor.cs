using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

namespace MyGameFK.EditorLog
{
    /// <summary>
    /// TODO: 待实现双击跳转功能
    /// </summary>
    public class LogEditor
    {
        [OnOpenAsset]
        private static bool OnOpenAsset(int instanceID, int line)
        {
            UnityEngine.Object instance = EditorUtility.InstanceIDToObject(instanceID);
            if (AssetDatabase.GetAssetOrScenePath(instance).EndsWith(".cs"))
            {
                return OpenAsset();
            }
            return false;
        }

        private static bool OpenAsset()
        {
            string stackTrace = GetStackTrace();
            if (stackTrace != "")
            {
                if (stackTrace.Contains("[日志.Info]") || stackTrace.Contains("[日志.Warning]") || stackTrace.Contains("[日志.Error]"))
                {
                    string[] paths = stackTrace.Split('\n');
                    int index = 0;
                    for (int i = 0; i < paths.Length; i++)
                    {
                        if (paths[i].Contains(" (at "))
                        {
                            index += 1;

                            if (index == 2)
                            {
                                return OpenScriptAsset(paths[i]);
                            }
                        }
                    }
                }
            }
            return false;
        }

        private static bool OpenScriptAsset(string path)
        {
            int startIndex = path.IndexOf(" (at ") + 5;
            int endIndex = path.IndexOf(".cs:") + 3;
            string filePath = path.Substring(startIndex, endIndex - startIndex);
            string lineStr = path.Substring(endIndex + 1, path.Length - endIndex - 2);

            TextAsset asset = AssetDatabase.LoadAssetAtPath<TextAsset>(filePath);
            if (asset != null)
            {
                int line = 0;
                if (int.TryParse(lineStr, out line))
                {
                    object consoleWindow = GetConsoleWindow();
                    _setActiveEntry.Invoke(consoleWindow, _setActiveEntryArgs);

                    EditorGUIUtility.PingObject(asset);
                    AssetDatabase.OpenAsset(asset, line);
                    return true;
                }
            }
            return false;
        }

        private static string GetStackTrace()
        {
            object consoleWindow = GetConsoleWindow();

            if (consoleWindow != null)
            {
                if (consoleWindow == EditorWindow.focusedWindow as object)
                {
                    object value = _activeTextInfo.GetValue(consoleWindow);
                    return value != null ? value.ToString() : "";
                }
            }
            return "";
        }

        private static object GetConsoleWindow()
        {
            if (_consoleWindow == null)
            {
                _consoleWindow = _consoleWindowInfo.GetValue(null);
            }
            return _consoleWindow;
        }

        static LogEditor()
        {
            Init();
        }

        private static void Init()
        {
            _consoleWin = Type.GetType("UnityEditor.ConsoleWindow,UnityEditor");
            _activeTextInfo = _consoleWin.GetField("m_ActiveText", BindingFlags.Instance | BindingFlags.NonPublic);
            _consoleWindowInfo = _consoleWin.GetField("ms_ConsoleWindow", BindingFlags.Static | BindingFlags.NonPublic);
            _setActiveEntry = _consoleWin.GetMethod("SetActiveEntry", BindingFlags.Instance | BindingFlags.NonPublic);
            _setActiveEntryArgs = new object[] { null };
        }


        private static Type _consoleWin;
        private static FieldInfo _activeTextInfo;
        private static MethodInfo _setActiveEntry;
        private static FieldInfo _consoleWindowInfo;

        private static object _consoleWindow;
        private static object[] _setActiveEntryArgs;
    }
}


