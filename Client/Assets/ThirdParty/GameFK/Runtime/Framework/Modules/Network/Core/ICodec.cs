namespace MyGameFK.Network
{
    /// <summary>
    /// 编码解码器
    /// </summary>
    public interface ICodec
    {
        /// <summary>
        /// 编码
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        byte[] Encode<T>(T msg) where T : INetMessage;
        
        /// <summary>
        /// 解码
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        T Decode<T>(byte[] bytes) where T : INetMessage;


        INetMessage Decode(byte[] bytes);
    }
}