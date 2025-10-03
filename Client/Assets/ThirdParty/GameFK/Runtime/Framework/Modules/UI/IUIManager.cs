using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace MyGameFK.UI
{
    public interface IUIManager
    {
        Camera UICamera { get; }
        T GetWindow<T>() where T : BaseController;
        UniTask<BaseController> ShowWindow(Type type, bool isHidePre = false, params object[] args);
        UniTask<T> ShowWindowTask<T>(bool isHidePre = false, params object[] args) where T : BaseController;
        T ShowWindow<T>(bool isHidePre = false, params object[] args) where T : BaseController;
        void HideWindow<T>() where T : BaseController;
        void DestroyWindow<T>(T window) where T : BaseController;
        void ClearAllWindow();
    }
}