using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using GameFK.Event;
using MyGameFK.Core;
using MyGameFK.Debug;

namespace MyGameFK.Network
{

    public class NetworkManager : BaseModule, INetManager
    {
        public NetworkManager(IEventManager eventManager)
        {
            _eventManager = eventManager;
            Kernel.IndexValue += 1;
            Priority = Kernel.IndexValue;
        }

        public override async UniTask OnCreate()
        {
            if (!CheckDependence<EventManager>()) return;

            _ioc = new();
            _ioc.Init();

            _allClients = new();

            SelectClient(NetClientType.LocalStorageClient);
            await UniTask.Yield();
        }

        public override void OnUpdate()
        {

        }

        public override void OnExit()
        {

        }

        public override void OnEditorGUI()
        {
        }

        public void SelectClient(NetClientType clientType)
        {
            _curClientType = clientType;
            _allClients.TryGetValue(clientType, out var client);
            if (client != null) return;

            switch (clientType)
            {
                case NetClientType.TcpClient:
                    client = _ioc.Get<MyTcpClient>();
                    break;
                case NetClientType.UdpClient:
                    break;
                case NetClientType.WebSocketClient:
                    break;
                case NetClientType.LocalStorageClient:
                    client = _ioc.Get<LocalStorgeClient>();
                    break;
            }

            _allClients.TryAdd(clientType, client);
        }


        public void Connect(string host, int port)
        {
            _client.Connect(host, port);
        }

        public void Send(INetMessage netMsg)
        {
            _client.Send(netMsg);
        }

        public void ReConnect()
        {
            _client.ReConnect();
        }

        public void Close()
        {
            _client.Close();
        }

        private INetClient _client
        {
            get
            {
                _allClients.TryGetValue(_curClientType, out var client);
                if (client == null)
                {
                    Log.Error($"ClientType = {_curClientType}, Client is null");
                }

                return client;
            }
        }


        private NetworkIOC _ioc;
        private IEventManager _eventManager;
        private NetClientType _curClientType;
        private Dictionary<NetClientType, INetClient> _allClients;
    }
}