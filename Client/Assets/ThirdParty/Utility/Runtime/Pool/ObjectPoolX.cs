using System;
using System.Collections.Generic;

namespace MyUtility.Pool
{
    public class ObjectPoolX : IObjectPool
    {
        public static ObjectPoolX Get(GeneratePoolObject generateFunc, int capacity = 100)
        {
            var pool = new ObjectPoolX();
            pool.SetPool(generateFunc, capacity);
            return pool;
        }
        
        public void SetPool(GeneratePoolObject generateFunc, int capacity)
        {
            _capacity = capacity;
            _onCreate = generateFunc;

            if (_poolObjects.Count < _capacity) return;
            
            while (_poolObjects.Count > _capacity)
            {
                var obj = _poolObjects.Dequeue();
                obj.Release();
                obj.Destroy();
            }
        }
        
        public IPoolObject GetObj(params object[] args)
        {
            IPoolObject obj = null;
            if (_poolObjects.Count > 0)
            {
                obj = _poolObjects.Dequeue();
            }
            else
            {
                obj = _onCreate == null ? Activator.CreateInstance<IPoolObject>() : _onCreate.Invoke();
            }
            
            obj.Refresh(args);
            return obj;
        }

        public void Recycle(IPoolObject obj)
        {
            obj.Release();
            if (_poolObjects.Count >= _capacity)
            {
                obj.Destroy();
                return;
            }
            
            _poolObjects.Enqueue(obj);
        }

        public void LiteClear()
        {
            while (_poolObjects.Count > 0)
            {
                var obj = _poolObjects.Dequeue();
                obj.Destroy();
            }
            _poolObjects.Clear();
        }

        public void Clear()
        {
            _onCreate = null;
            while (_poolObjects.Count > 0)
            {
                var obj = _poolObjects.Dequeue();
                obj.Release();
                obj.Destroy();
            }
            _poolObjects.Clear();
        }
        
        public ObjectPoolX() { }
        
        private int _capacity = 100;
        private GeneratePoolObject _onCreate;
        private readonly Queue<IPoolObject> _poolObjects = new();
    }
}