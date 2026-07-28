using Mirror;

namespace MirrorHelloMessage
{
    public sealed class ServerMessagesSubscriptions
    {
        private readonly ServerMessagesReceiver _messagesReceiver;
        
        private bool _isSubscribedToClientSubscriptions;

        public ServerMessagesSubscriptions(
            ServerMessagesReceiver messagesReceiver
            )
        {
            _messagesReceiver = messagesReceiver;
        }

        public bool IsSubscribedToClientSubscriptions
        {
            get => _isSubscribedToClientSubscriptions;
            set
            {
                if (_isSubscribedToClientSubscriptions == value)
                    return;
                
                _isSubscribedToClientSubscriptions = value;
                
                if (value)
                    NetworkServer.RegisterHandler<SubscriptionChangedMessage>(_messagesReceiver.OnSubscriptionChangedMessage);
                else
                    NetworkClient.UnregisterHandler<SubscriptionChangedMessage>();
            }
        }
    }
}