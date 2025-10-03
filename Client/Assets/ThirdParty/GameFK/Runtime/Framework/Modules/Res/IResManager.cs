using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UObject = UnityEngine.Object;

namespace MyGameFK.Res
{
    public interface IResManager
    {
        T LoadAsset<T>(string path) where T : UObject;
        Sprite LoadSprite(string atlasName, string spriteName);
        UniTask<Sprite> LoadSpriteAsync(string atlasName, string spriteName);
        void LoadAssetAsync<T>(string path, Action<T> callback) where T : UObject;
        UniTask<T> LoadAssetAsync<T>(string path) where T : UObject;
        UniTask LoadScene(string path, LoadSceneMode mode = LoadSceneMode.Single);
        void ReleaseRes(string path);
    }
}