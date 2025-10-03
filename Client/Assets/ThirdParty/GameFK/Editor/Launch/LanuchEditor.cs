using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MyGameFK.EditorLaunch
{
    public class LanuchEditor
    {

        [MenuItem("Launch/Start")]
        public static void OpenLaunchScene()
        {
            EditorSceneManager.OpenScene($"{Application.dataPath}/Resources/Scene/Launch.unity");
        }
    }
}
