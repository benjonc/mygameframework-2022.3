using UnityEngine;

namespace MyGameFK.UI
{
    public abstract class BaseView
    {
        /// <summary>
        /// 获取控制器
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T Ctrl<T>() where T : BaseController
        {
            return (T)_ctrl;
        }

        /// <summary>
        /// 根节点
        /// </summary>
        public GameObject Root => _root;

        /// <summary>
        /// Canvas Group
        /// </summary>
        public CanvasGroup Window { get; protected set; }

        /// <summary>
        /// Canvas
        /// </summary>
        public Canvas Canvas { get; protected set; }

        /// <summary>
        /// 初始化根节点
        /// </summary>
        /// <param name="root"></param>
        public void InitRoot(GameObject root)
        {
            _root = root;
            Canvas = root.GetComponent<Canvas>();
            Window = root.GetComponent<CanvasGroup>();
        }


        public BaseView()
        {
        }

        /// <summary>
        /// 设置控制器
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ctrl"></param>
        public void SetController<T>(T ctrl) where T : BaseController
        {
            _ctrl = _ctrl == null ? ctrl : _ctrl;
        }

        /// <summary>
        /// 初始化
        /// </summary>
        public abstract void OnInit();
        /// <summary>
        /// 当界面显示时调用
        /// </summary>
        /// <param name="args"></param>
        public abstract void OnEnable(params object[] args);
        /// <summary>
        /// 当界面关闭时调用
        /// </summary>
        public abstract void OnDisable();
        /// <summary>
        /// 当界面缺失/恢复焦点时调用
        /// </summary>
        /// <param name="isFocus"></param>
        /// <param name="args"></param>
        public abstract void OnFocus(bool isFocus);
        /// <summary>
        /// 当界面销毁时调用
        /// </summary>
        public abstract void OnDestroy();

        protected GameObject FindObj(string name)
        {
            var tran = Root.transform.Find(name);
            if (tran == null) return null;

            return tran.gameObject;
        }

        protected T FindObj<T>(string name) where T : MonoBehaviour
        {
            var obj = FindObj(name);
            if (obj == null) return null;

            var com = obj.GetComponent<T>();
            return com;
        }


        protected GameObject _root;
        protected BaseController _ctrl;
    }
}