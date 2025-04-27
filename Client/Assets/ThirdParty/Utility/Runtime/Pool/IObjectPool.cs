namespace MyUtility.Pool
{
    public interface IObjectPool
    {
        IPoolObject GetObj(params object[] args);
        
        void Recycle(IPoolObject pool);
        
        void Clear();
    }
}