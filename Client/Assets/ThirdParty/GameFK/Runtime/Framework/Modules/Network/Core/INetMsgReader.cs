namespace MyGameFK.Network
{
    public interface INetMsgReader
    {
        byte ReadByte(byte[] buffer, int offset);
        short ReadShort(byte[] buffer, int offset);
        ushort ReadUShort(byte[] buffer, int offset);
        int ReadInt(byte[] buffer, int offset);
        uint ReadUInt(byte[] buffer, int offset);
        long ReadLong(byte[] buffer, int offset);
        ulong ReadULong(byte[] buffer, int offset);
        float ReadFloat(byte[] buffer, int offset);
        double ReadDouble(byte[] buffer, int offset);
        string ReadString(byte[] buffer, int offset);
        bool ReadBool(byte[] buffer, int offset);
    }
}