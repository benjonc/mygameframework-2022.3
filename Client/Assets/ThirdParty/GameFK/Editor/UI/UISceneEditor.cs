using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MyGameFK.Editor.UI
{
    public class UISceneEditor
    {
        [MenuItem("GameEditor/UIScene")]
        public static void OpenLaunchScene()
        {
            EditorSceneManager.OpenScene($"{Application.dataPath}/MotelEditor/UIScene/UIEditor.unity");
        }
    }
    
    
}