using Cysharp.Threading.Tasks;

namespace MyGameFK.Core
{
    public interface IModule
    {
        public string Name { get; }

        public int Priority { get; }

        UniTask OnCreate();

        void OnUpdate();

        void OnExit();

        void OnEditorGUI();
    }
}
