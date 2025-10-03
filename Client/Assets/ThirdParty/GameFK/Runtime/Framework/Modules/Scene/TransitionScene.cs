using Cysharp.Threading.Tasks;

namespace MyGameFK.Scene
{
    public class TransitionScene : BaseScene
    {
        public override async UniTask OnLoading()
        {
            await UniTask.Yield();
            IsLoadDone = true;
        }

        public override void OnLoadComplete()
        {
        }


        public override void OnExit()
        {
            IsLoadDone = false;
        }
    }
}
