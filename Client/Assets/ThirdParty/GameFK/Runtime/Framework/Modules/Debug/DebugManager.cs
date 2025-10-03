using Cysharp.Threading.Tasks;
using MyGameFK.Core;

namespace MyGameFK.Debug
{
    public class DebugManager : BaseModule
    {
        #region module

        public override async UniTask OnCreate()
        {
            await UniTask.Yield();
        }

        public override void OnEditorGUI()
        {
        }

        public override void OnUpdate()
        {
        }

        public override void OnExit()
        {
        }
        #endregion
    }
}
