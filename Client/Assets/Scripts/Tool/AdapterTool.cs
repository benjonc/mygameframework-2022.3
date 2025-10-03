using DefaultNamespace;
using UnityEngine;



public class AdapterTool
{
    /// <summary>
    /// 适配主相机
    /// </summary>
    /// <param name="mainCamera"></param>
    public static void AdapterMainCamera(Camera mainCamera)
    {
        if (mainCamera == null) return;
        var size = Screen.height / 200f;
        mainCamera.orthographicSize = size;
    }

    /// <summary>
    /// 适配UI相机
    /// </summary>
    /// <param name="uiCamera"></param>
    public static void AdapterUiCamera(Camera uiCamera)
    {
        if (uiCamera == null) return;
        
        var size = Screen.height / 200f;
        uiCamera.orthographicSize = size;
    }

    /// <summary>
    /// 适配场景根节点坐标
    /// </summary>
    /// <param name="sceneRoot"> 根节点对象 </param>
    public static void AdapterSceneRootPointPos(GameObject sceneRoot)
    {
        if (sceneRoot == null) return;
        
        var width = Screen.width / 200f;
        var height = Screen.height / 200f;

        var posX = width - GameDefine.DesignHalfSize.x;
        var posY = -height + GameDefine.DesignHalfSize.y;

        sceneRoot.transform.position = new Vector3(posX, posY);
    }
}