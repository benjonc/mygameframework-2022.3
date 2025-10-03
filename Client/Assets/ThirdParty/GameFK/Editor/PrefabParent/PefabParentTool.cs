using UnityEditor;
using UnityEngine;

public class PrefabParentTool : Editor
{
    [MenuItem("GameObject/Copy Prefab Parent Path", false, 0)]
    private static void OnFindParent()
    {
        var curObj = Selection.activeGameObject;
        var parentPath = string.Empty;
        var isPrefabIns = PrefabUtility.IsPartOfPrefabInstance(curObj);
        var isPartPrefab = PrefabUtility.IsPartOfPrefabAsset(curObj);
        if (isPrefabIns || isPartPrefab)
        {
            var prefabRoot = PrefabUtility.GetNearestPrefabInstanceRoot(curObj);
            parentPath = FindPrefabParentPath(curObj, prefabRoot);
        }
        else
        {
            parentPath = FindParentPath(curObj);
        }
        
        if (string.IsNullOrEmpty(parentPath)) return;
        GUIUtility.systemCopyBuffer = parentPath;
    }
    
    private static string FindPrefabParentPath(GameObject curObj, GameObject prefabRoot)
    {
        if (curObj == null) return null;
        
        var parentPath = curObj.transform.name;
        var parent = curObj.transform.parent;
        while (parent != null)
        {
            parentPath = $"{parent.name}/{parentPath}";
            if (prefabRoot == parent.gameObject)
            {
                break;
            }
            parent = parent.parent;
        }
        
        return parentPath;
    }
    
    private static string FindParentPath(GameObject curObj)
    {
        if (curObj == null) return null;
        
        var parentPath = curObj.transform.name;
        var parent = curObj.transform.parent;
        while (parent != null)
        {
            parentPath = $"{parent.name}/{parentPath}";
            parent = parent.parent;
        }
        
        return parentPath;
    }
    
}
