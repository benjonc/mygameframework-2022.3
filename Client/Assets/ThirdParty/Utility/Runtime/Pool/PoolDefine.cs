namespace MyUtility.Pool
{
    /// <summary>
    /// 对象池的对象
    /// </summary>
    public interface IPoolObject
    {
        void Refresh(params object[] args);

        void Release();

        void Destroy();
    }
    
    
    public delegate IPoolObject GeneratePoolObject();
    
}