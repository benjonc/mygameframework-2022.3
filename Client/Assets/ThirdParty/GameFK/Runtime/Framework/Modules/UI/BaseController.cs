using UnityEngine;

namespace MyGameFK.UI
{
    public abstract class BaseController
    {
        public WindowConfig Config => _config;
        public bool IsFocus { get; protected set; }
        public float CreateTime { get; protected set; }
        public bool IsLoadRootDone { get; private set; }

        public BaseController()
        {
            IsLoadRootDone = false;
            ConfigSelf();
        }

        public T View<T>() where T : BaseView
        {
            return (T)_view;
        }

        public void InitVC<T>(T view) where T : BaseView
        {
            _view = view;
            _view.SetController(this);
        }

        public void Init(GameObject root)
        {
            _view.InitRoot(root);
            CreateTime = Time.realtimeSinceStartup;

            OnInit();
            _view.OnInit();
            IsLoadRootDone = true;
        }


        public void Enable(params object[] args)
        {
            OnEnable(args);
            _view.OnEnable(args);
        }

        public void Disable()
        {
            OnDisable();
            _view.OnDisable();
        }

        public void Focus(bool isFocus)
        {
            IsFocus = isFocus;
            OnFocus(isFocus);
            _view.OnFocus(isFocus);
        }

        public void Destroy()
        {
            _view.OnDestroy();
            GameObject.Destroy(_view.Root);
            
            _view = null;
            IsLoadRootDone = false;
            
            OnDestroy();
        }

        protected abstract void ConfigSelf();
        protected abstract void OnInit();
        protected abstract void OnEnable(params object[] args);
        protected abstract void OnDisable();
        protected abstract void OnFocus(bool isFocus);
        protected abstract void OnDestroy();

        protected BaseView _view;
        protected WindowConfig _config;
    }
}
