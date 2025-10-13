using System;

namespace MyGameFK.Network
{
    public class MyTcpMsgReader : INetMsgReader
    {
        public byte ReadByte(byte[] buffer, int offset)
        {
            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(buffer, offset, 4);
            }
            return 0;
        }

        public short ReadShort(byte[] buffer, int offset)
        {
            return 0;
        }

        public ushort ReadUShort(byte[] buffer, int offset)
        {
            return 0;
        }

        public int ReadInt(byte[] buffer, int offset)
        {
            return 0;
        }

        public uint ReadUInt(byte[] buffer, int offset)
        {
            return 0;
        }

        public long ReadLong(byte[] buffer, int offset)
        {
            return 0;
        }
        

        public ulong ReadULong(byte[] buffer, int offset)
        {
            return 0;
        }

        public float ReadFloat(byte[] buffer, int offset)
        {
            return 0;
        }

        public double ReadDouble(byte[] buffer, int offset)
        {
            return 0;
        }

        public string ReadString(byte[] buffer, int offset)
        {
            return "";
        }

        public bool ReadBool(byte[] buffer, int offset)
        {
            return false;
        }

        public INetMessage ReadMsgObj(byte[] buffer, int offset, int len, int msgId)
        {
            return null;
        }
    }
}