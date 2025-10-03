using System;
using System.Collections.Generic;

namespace MyUtility.Pool
{
    /// <summary>
    /// 对象创建函数
    /// </summary>
    /// <param name="args"></param>
    /// <returns></returns>
    public delegate T CreateFunc<out T>(params object[] args) where T : class;

    /// <summary>
    /// 刷新对象
    /// </summary>
    /// <param name="obj"></param>
    /// <param name="args"></param>
    public delegate void RefreshObject<in T>(T obj, params object[] args)  where T : class;
    

    /// <summary>
    /// 对象池
    /// </summary>
    public class ObjectPool<T> where T : class
    {
        /// <summary>
        /// 获取对象池
        /// </summary>
        /// <param name="name"> 对象池名 </param>
        /// <param name="create"> 对象创建函数 </param>
        /// <param name="refresh"> 对象初始化 </param>
        /// <param name="release"> 对象释放函数 </param>
        /// <param name="destroy"> 对象卸载函数 </param>
        /// <returns> 对象池 </returns>
        public static ObjectPool<T> GetPool(string name, CreateFunc<T> create, RefreshObject<T> refresh, Action<T> release, Action<T> destroy)
        {
            var pool = new ObjectPool<T>(name)
            {
                _createFunc = create,
                _refresh = refresh,
                _release = release,
                _destroy = destroy
            };

            return pool;
        }

        /// <summary>
        /// 对象池名
        /// </summary>
        public string Name => _name;

        /// <summary>
        /// 设置容量
        /// 如果不设置，则代表无线容量
        /// </summary>
        /// <param name="capacity"></param>
        public void SetCapacity(int capacity)
        {
            _capacity = capacity;
        }

        /// <summary>
        /// 获取对象
        /// </summary>
        /// <typeparam name="T"> 对象类型 </typeparam>
        /// <param name="name"> 对象名 </param>
        /// <param name="args"> 获取时创建参数 </param>
        /// <returns> 对象 </returns>
        public T GetObject(params object[] args)
        {
            T obj = null;
            if (_pools is {Count: > 0})
            {
                obj = _pools.Dequeue();
            }
            else
            {
                obj = _createFunc?.Invoke(args);
            }
            
            _refresh?.Invoke(obj, args);
            return obj;
        }

        /// <summary>
        /// 回收对象
        /// </summary>
        /// <param name="name"></param>
        /// <param name="obj"></param>
        public void Recycle(T obj)
        {
            _release?.Invoke(obj);
            if (_pools.Contains(obj)) return;
            
            if (_capacity == 0 || _pools.Count < _capacity)
            {
                _pools.Enqueue(obj);
            }
            else
            {
                _destroy?.Invoke(obj);
            }
        }

        /// <summary>
        /// 清理所有对象池
        /// </summary>
        public void ClearAll()
        {
            foreach (var obj in _pools)
            {
                _destroy?.Invoke(obj);
            }

            _pools.Clear();
        }

        private ObjectPool(string name)
        {
            _name = name;
            _pools = new Queue<T>();
        }

        private int _capacity;
        private readonly string _name;
        private readonly Queue<T> _pools;
        
        private Action<T> _release;
        private Action<T> _destroy;
        private RefreshObject<T> _refresh;
        private CreateFunc<T> _createFunc;
    }
}