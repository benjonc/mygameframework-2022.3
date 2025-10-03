using Cysharp.Threading.Tasks;

namespace MyGameFK.Core
{
    public interface IModule
    {
        string Name { get; }

        int Priority { get; }

        UniTask OnCreate();

        void OnUpdate();

        void OnExit();

        void OnEditorGUI();
    }
}
