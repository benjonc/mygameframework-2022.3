using MyUtility.Event;


namespace MyGameFK.Scene
{
    /// <summary>
    /// 场景相关事件
    /// </summary>
    public static class SceneEvent
    {
        /// <summary>
        /// 加载场景事件
        /// </summary>
        public static string LoadScene => "Load_Scene_Event";

        /// <summary>
        /// 离开场景事件
        /// </summary>
        public static string ExitScene => "Exit_Scene_Event";
    }

    public class SceneEventMsg : IEventMessage
    {
        public BaseScene Scene { get; private set; }

        public SceneEventMsg(BaseScene scene)
        {
            Scene = scene;
        }
    }
}
