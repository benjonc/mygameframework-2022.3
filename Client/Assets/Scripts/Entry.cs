using Manager;
using MyGameFK.Core;
using MyGameFK.Debug;
using MyUtility;

public class Entry : BaseGameStart
{
    protected override void OnGameFKInitDone()
    {
        AdapterTool.AdapterUiCamera(GameCenter.UIMgr.UICamera);
        MonoHelper.CreateMonoHelper();
        TableManager.CreateInstance();
        AppManager.CreateInstance();

        GameCenter.SceneMgr.LoadScene("Main");
        Log.Info("The game app start success!");

        Destroy(this);
    }
}