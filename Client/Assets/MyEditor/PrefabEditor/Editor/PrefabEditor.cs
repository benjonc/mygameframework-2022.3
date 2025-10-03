using UnityEditor;
using UnityEngine;

namespace MYEditor.PrefabEditor
{
    public class PrefabEditor
    {
        [MenuItem("GameObject/Copy节点相对Prefab的路径", false, -10)]
        public static void CopyPathByPrefab()
        {
            Object obj = Selection.activeObject;
            if (obj == null)
            {
                Debug.LogError("You must select Obj first!");
                return;
            }
            
            string result = AssetDatabase.GetAssetPath(obj);
            if (string.IsNullOrEmpty(result))//如果不是资源则在场景中查找
            {
                Transform selectChild = Selection.activeTransform;
                if (selectChild != null)
                {
                    result = selectChild.name;
                    while (selectChild.parent != null)
                    {
                        selectChild = selectChild.parent;
                        if(selectChild.parent !=null)
                        {
                            result = $"{selectChild.name}/{result}";
                        }
                    }
                }
            }
            
            GUIUtility.systemCopyBuffer = result;
            Debug.Log($"The gameObject: {obj.name} path[{result}] has been copied to the clipboard!");
        }
    }
}