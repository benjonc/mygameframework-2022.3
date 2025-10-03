using UnityEngine;



namespace MyGameFK.Core
{
    /// <summary>
    /// 框架启动器
    /// </summary>
    public class MyGameFramework : MonoBehaviour
    {
        /// <summary>
        /// 单例
        /// </summary>
        public static MyGameFramework Ins => _ins;

        /// <summary>
        /// 根节点
        /// </summary>
        public static GameObject Root => Ins.gameObject;

        public BaseGameStart GameStart { get; private set; }

        private void Awake()
        {
            _ins = this;
            Screen.orientation = ScreenOrientation.Portrait;
            gameObject.name = GameFKConfig.GAMEFKROOTNAME;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            GameStart = GetComponent<BaseGameStart>();
            
            Kernel.Init();
            GameCenter.CreateAllModule(() =>
            {
                GameStart.GameFKInitDone();
            });
        }

        private void Update()
        {
            Kernel.Update();
        }

        private void OnGUI()
        {
#if UNITY_EDITOR || DEBUG
            Kernel.OnGUI();
#endif
        }

        private void OnApplicationQuit()
        {
            Kernel.OnApplicationQuit();
        }

        private static MyGameFramework _ins;
    }
}
