using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace MyGameFK.DB
{
    /// <summary>
    /// 序列化与反序列化
    /// </summary>
    public static class SerializationTool
    {

        /// <summary>
        /// 将对象序列化为二进制
        /// </summary>
        /// <typeparam name="T"> 对象类型 </typeparam>
        /// <param name="obj"> 对象实例 </param>
        /// <returns> 二进制 </returns>
        public static byte[] EnCode<T>(T obj)
        {
            if (obj == null) return null;

            using (var ms = new MemoryStream())
            {
                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(ms, obj);
                byte[] result = new byte[ms.Length];
                //将流数据 拷贝到结果数组
                Buffer.BlockCopy(ms.GetBuffer(), 0, result, 0, (int)ms.Length);
                ms.Close();
                return result;
            }
        }

        /// <summary>
        /// 将二进制反序列化为对象
        /// </summary>
        /// <typeparam name="T"> 对象类型 </typeparam>
        /// <param name="bytes"> 二进制 </param>
        /// <returns> 对象实例 </returns>
        public static T DeCode<T>(byte[] bytes)
        {
            if (bytes == null) return default(T);

            //创建编码解码的内存流对象 并将需要反序列化的数据写入其中
            using (MemoryStream ms = new MemoryStream(bytes))
            {
                //二进制流序列化对象
                BinaryFormatter bw = new BinaryFormatter();
                //将流数据反序列化为obj对象
                object result = bw.Deserialize(ms);
                ms.Close();

                return (T)result;
            }
        }

    }
}
