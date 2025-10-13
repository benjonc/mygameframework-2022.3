using System;

namespace MyGameFK.Network
{

    public class NetCodec : ICodec
    {
        public byte[] Encode<T>(T msg) where T : INetMessage
        {
            return null;
        }

        public T Decode<T>(byte[] bytes) where T : INetMessage
        {
            return default(T);
        }

        public INetMessage Decode(byte[] bytes)
        {
            return null;
        }
    }
}