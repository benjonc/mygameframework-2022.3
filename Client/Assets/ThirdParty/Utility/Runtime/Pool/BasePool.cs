using System;
using System.Collections.Generic;


namespace MyUtility.Pool
{
    public abstract class BasePool<T, P> where T : class, IPoolObject where P : BasePool<T, P>
    {
        /// <summary>
        /// 创建对象池
        /// </summary>
        /// <param name="poolName"></param>
        /// <param name="itemName"></param>
        /// <returns></returns>
        public static P GetPool(string poolName, string itemName)
        {
            var typeP = typeof(P);
            var pool = Activator.CreateInstance(typeP, poolName, itemName) as P;
            return pool;
        }

        public List<T> Items { get; private set; }

        public string PoolName { get; private set; }
        public string ItemName { get; private set; }
        public ObjectPool Pool { get; private set; }


        public T GetObject(params object[] args)
        {
            var t = Pool.GetObject<T>(ItemName, args);
            if (!Items.Contains(t)) Items.Add(t);
            return t;
        }

        public void RecycleObj(T obj)
        {
            if (Items.Contains(obj)) Items.Remove(obj);
            Pool.Recycle(ItemName, obj);
        }

        public void ClearAll()
        {
            foreach (var item in Items)
            {
                item.Release();
                item.Destroy();
            }
            Items.Clear();

            Pool.ClearAll();
        }

        protected abstract object CreateObj(params object[] args);
        protected void OnRefresh(object item, params object[] args)
        {
            var newItem = item as T;
            if (newItem == null) return;

            newItem.Refresh(args);
        }

        protected virtual void OnRelease(object item)
        {
            var newItem = item as T;
            if (newItem == null) return;

            newItem.Release();
        }

        protected virtual void OnDestroy(object item)
        {
            var newItem = item as T;
            if (newItem == null) return;

            newItem.Destroy();
        }


        protected BasePool(string poolName, string itemName)
        {
            PoolName = poolName;
            ItemName = itemName;
            Pool = ObjectPool.GetPool(poolName, CreateObj, OnRefresh, OnRelease, OnDestroy);
        }
    }


}