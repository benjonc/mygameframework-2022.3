using MyGameFK.DB;

namespace MyGameFK.DB
{
    public interface IRealmDBManager
    {
        T GetData<T>(string dataName) where T : BaseDB;
        void Save<T>(T data) where T : BaseDB;
        void Delete(string dataName);
        void ClearDB();
    }
}