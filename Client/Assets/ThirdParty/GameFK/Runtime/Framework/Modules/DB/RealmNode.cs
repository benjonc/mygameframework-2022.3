using MongoDB.Bson;
using Realms;

namespace MyGameFK.DB
{
    public class RealmNode : RealmObject
    {
        /// <summary>
        /// 获取对象ID
        /// </summary>
        [PrimaryKey]
        public ObjectId ObjId { get; set; }

        /// <summary>
        /// 数据名
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// 数据版本
        /// </summary>
        public int Version { get; set; }

        /// <summary>
        /// 数据
        /// </summary>
        [Required]
        public byte[] Data { get; private set; }

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <typeparam name="T"> 数据类型 </typeparam>
        /// <returns> 数据对象 </returns>
        public T GetData<T>() where T : BaseDB
        {
            var obj = SerializationTool.DeCode<T>(Data);
            return obj;
        }


        /// <summary>
        /// 设置待存储的数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        public void SetData<T>(T obj) where T : BaseDB
        {
            if (obj == null) return;

            Name = obj.Name;
            Version = obj.Version;

            var data = SerializationTool.EnCode(obj);
            Data = data;
        }

        public RealmNode()
        {
            ObjId = ObjectId.GenerateNewId();
        }
    }
}
