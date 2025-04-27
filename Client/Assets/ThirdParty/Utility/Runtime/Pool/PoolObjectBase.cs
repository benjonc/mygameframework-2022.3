using UnityEngine;

namespace MyUtility.Pool
{
    public abstract class PoolObjectBase<T> : IPoolObject where T : PoolObjectBase<T>, IPoolObject, new()
    {
        public static T Get(params object[] args)
        {
            var obj = _ins._pool.GetObj(args);
            
            return obj as T;
        }

        public void Recycle()
        {
            _pool.Recycle(this);
        }
        
        public void Refresh(params object[] args)
        {
            OnRefresh(args);
        }

        public void Release()
        {
            OnRelease();
        }

        public void Destroy()
        {
            OnDestroy();
        }

        

        protected abstract void OnRefresh(params object[] args);
        protected abstract void OnRelease();
        protected abstract void OnDestroy();
        
        private static T Constructor()
        {
            return new T();
        }
        
        private static T _ins = new ();
        private ObjectPoolX _pool = ObjectPoolX.Get(Constructor);
    }
}