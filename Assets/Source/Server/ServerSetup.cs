using System;
using Mirror;
using VContainer.Unity;

namespace MirrorHelloMessage
{
    public sealed class ServerSetup : IInitializable, IDisposable
    {
        private readonly NetworkState _networkState;
        private readonly AppNetworkManager _networkManager;
        private readonly ServerMessagesSubscriptions _messagesSubscriptions;
        private readonly ServerMessagesSender _messagesSender;

        public ServerSetup(
            NetworkState networkState,
            AppNetworkManager networkManager,
            ServerMessagesSubscriptions messagesSubscriptions,
            ServerMessagesSender messagesSender
        )
        {
            _networkState = networkState;
            _networkManager = networkManager;
            _messagesSubscriptions = messagesSubscriptions;
            _messagesSender = messagesSender;
        }

        public void Initialize()
        {
            if (!_networkState.HasFlag(NetworkState.Server))
                return;
            
            _networkManager.OnClientDisconnected += DisconnectClient;

            _messagesSubscriptions.IsSubscribedToClientSubscriptions = true;
        }

        private void DisconnectClient(NetworkConnectionToClient connection) => 
            _messagesSender.UpdateClientSubscription(connection, false);

        public void Dispose()
        {
            if (!_networkState.HasFlag(NetworkState.Server))
                return;

            _messagesSubscriptions.IsSubscribedToClientSubscriptions = false;
        }
    }
}