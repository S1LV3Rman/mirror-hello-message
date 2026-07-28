using System;
using Mirror;

namespace MirrorHelloMessage
{
    public sealed class AppNetworkManager : NetworkManager
    {
        public event Action<NetworkState> OnOnline;
        public event Action OnOffline;
        public event Action<NetworkConnectionToClient> OnClientDisconnected;

        private bool _isOnline;


        public override void OnStartServer()
        {
            if (mode == NetworkManagerMode.ServerOnly)
                Online(NetworkState.Server);
        }

        public override void OnStartClient()
        {
            if (mode == NetworkManagerMode.ClientOnly)
                Online(NetworkState.Client);
        }

        public override void OnStartHost()
        {
            Online(NetworkState.Host);
        }

        private void Online(NetworkState networkState)
        {
            if (_isOnline)
                return;

            _isOnline = true;
            OnOnline?.Invoke(networkState);
        }

        public override void OnServerDisconnect(NetworkConnectionToClient conn)
        {
            OnClientDisconnected?.Invoke(conn);
            base.OnServerDisconnect(conn);
        }

        public override void OnStopServer()
        {
            Offline();
        }

        public override void OnStopClient()
        {
            Offline();
        }

        // Нам не нужно проверять отключение хоста, т.к.
        // оно уже будет обработано отключением сервера

        private void Offline()
        {
            if (!_isOnline)
                return;
            
            _isOnline = false;
            OnOffline?.Invoke();
        }
    }
}