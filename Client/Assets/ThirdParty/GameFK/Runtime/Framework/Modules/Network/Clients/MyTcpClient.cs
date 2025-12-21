using System;
using System.Net.Sockets;
using Cysharp.Threading.Tasks;
using MyGameFK.Core;
using MyGameFK.Debug;
using MyUtility.Event;

namespace MyGameFK.Network
{
    public class MyTcpClient : INetClient
    {
        // 重要：
        // 自定义协议：
        // 使用大端序+(包头+包体)
        //  包头：
        //      4字节(int)代表包体长度
        //      2字节(short)代表协议号
        //  包体：
        //      使用protobuf进行序列化与反序列化
        
        public MyTcpClient(ICodec codec)
        {
            _codec = codec;
        }
        
        public void Connect(string host, int port)
        {
            UniTask.RunOnThreadPool(async () => { await ConnectAsync(host, port); }).Forget();
        }

        public void Send(INetMessage netMsg)
        {
            UniTask.RunOnThreadPool(async () => { await SendAsync(netMsg); }).Forget();
        }

        public void ReConnect()
        {
            Connect(_host, _port);
        }

        public void Close()
        {
            _netSteam.Close();
            _netSteam.Dispose();
            
            _client.Close();
            _client.Dispose();
        }

        private async UniTask ConnectAsync(string host, int port)
        {
            try
            {
                _client?.Dispose();
                _client = new();

                _host = host;
                _port = port;
                await _client.ConnectAsync(host, port);
                _netSteam = _client.GetStream();

                UniTask.RunOnThreadPool(OnLoopReceive).Forget();
                
                UniTask.RunOnThreadPool(TranslationMsg).Forget();
            }
            catch (Exception ex)
            {
                Log.Exception(ex);
                Close();
            }
            finally
            {
                // TODO:
            }
        }
        
        private async UniTask SendAsync(INetMessage netMsg)
        {
            try
            {
                var bytes = _codec.Encode(netMsg);
                await _netSteam.WriteAsync(bytes, 0, bytes.Length);
            }
            catch (Exception e)
            {
                Log.Error($"Sending message failed, Error : {e}");
                Close();
                
                // TODO: 是否需要关闭
                //  1.可以增加断线重连
                //  2.可以增加超时重连
            }
            finally
            {
                // TODO:
            }
        }

        private async UniTask OnLoopReceive()
        {
            try
            {
                while (_client.Connected)
                {
                    if (!_netSteam.DataAvailable)
                    {
                        await UniTask.Yield();
                        continue;
                    }
                    
                    var len = await _netSteam.ReadAsync(_writeBuffer,  0, _writeBuffer.Length);
                    _tcpBuffer.Write(_writeBuffer, 0, len);
                }
            }
            catch (Exception ex)
            {
                Log.Exception(ex);
                Close();
            }
            finally
            {
                // TODO:
            }
        }

        private async UniTask TranslationMsg()
        {
            try
            {
                while (_client.Connected)
                {
                    // 没有数据，直接返回等待
                    var isPeek = _tcpBuffer.Peek(_readBuffer, 0, HEAD_LEN_SIZE);
                    if (!isPeek)
                    {
                        await UniTask.Yield();
                    }

                    var bodyLen = _reader.ReadInt(_readBuffer, 0);
                    var len = HEAD_LEN_SIZE + HEAD_MSG_SIZE +  bodyLen;
                    var isRead = _tcpBuffer.TryRead(_readBuffer, len);
                    if (!isRead)
                    {
                        await UniTask.Yield();
                    }

                    var msgId = _reader.ReadShort(_readBuffer, HEAD_LEN_SIZE);
                    var msgObj = _reader.ReadMsgObj(_readBuffer, HEAD_LEN_SIZE + HEAD_MSG_SIZE, bodyLen, msgId);

                    // 回到主线程
                    await UniTask.SwitchToMainThread();
                    
                    // 分发网络消息
                    GameCenter.EventMgr.SendEvent($"{TcpClientEventDefine.NetMsgEvent}_{msgId}", new MyTcpNetMsg(msgObj));

                    // 处理完成回到线程池
                    await UniTask.SwitchToTaskPool();
                }
                
            }
            catch (Exception ex)
            {
                Log.Exception(ex);
            }
            
        }
        
        private byte[] _readBuffer;
        private byte[] _writeBuffer;
        private byte[] _packetStickingBuffer;
        
        private int _port;
        private string _host;
        private TcpClient _client;
        private readonly ICodec _codec;
        private MyTcpBuffer _tcpBuffer;
        private MyTcpMsgReader _reader;
        private NetworkStream _netSteam;
        
        private const int HEAD_LEN_SIZE = 4;
        private const int HEAD_MSG_SIZE = 2;
    }

    public static class TcpClientEventDefine 
    {
        public const string NetMsgEvent = "Net_TCP_Event";
    }

    public struct MyTcpNetMsg : IEventMessage
    {
        public INetMessage NetMsg { get; }

        public MyTcpNetMsg(INetMessage obj)
        {
            NetMsg = obj;
        }
    }
    

    public enum TcpClientState
    {
        None,
        Connecting,
        Connected,
        Disconnecting,
        Disconnected
    }
}