namespace MyGameFK.Network
{
    public interface INetClient
    {
        void Connect(string host, int port);
        void Send(INetMessage netMsg);
        void ReConnect();
        void Close();
    }
}