using Cysharp.Threading.Tasks;
using Manager;
using MyGame.UI;
using MyGameFK.Core;
using MyGameFK.Scene;
using UnityEngine;

public class MainScene : BaseScene
{
    public override async UniTask OnLoading()
    {
        // 加载所有的配置
        // TODO: 暂时关闭
        // TableManager.Ins.LoadAllTables();

        // 所有所有的模块数据
        AppManager.Ins.CreateAllModules();

        await UniTask.Yield();

        GameCenter.UIMgr.HideWindow<LoadingWindowController>();

        IsLoadDone = true;
    }

    public override void OnLoadComplete()
    {
        AdapterTool.AdapterMainCamera(Camera.main);

        var sceneRoot = GameObject.Find("RootPoint");
        AdapterTool.AdapterSceneRootPointPos(sceneRoot);
    }

    public override void OnExit()
    {
    }
}