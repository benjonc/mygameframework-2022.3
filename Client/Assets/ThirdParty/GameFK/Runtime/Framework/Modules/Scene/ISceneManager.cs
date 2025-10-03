using Cysharp.Threading.Tasks;

namespace MyGameFK.Scene
{
    public interface ISceneManager
    {
        void LoadScene(string sceneName);
        UniTask LoadSceneTask(string sceneName);
    }
}