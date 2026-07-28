using Mirror;

namespace MirrorHelloMessage
{
    public sealed class ClientMessageSubscriptions
    {
        private readonly SubscriptionUI _subscriptionUI;
        private readonly ClientMessagesReceiver _messagesReceiver;
        private readonly ClientMessagesSender _messagesSender;

        private bool _isSubscribedToHelloMessage;

        public ClientMessageSubscriptions(
            SubscriptionUI subscriptionUI,
            ClientMessagesReceiver messagesReceiver,
            ClientMessagesSender messagesSender
            )
        {
            _subscriptionUI = subscriptionUI;
            _messagesReceiver = messagesReceiver;
            _messagesSender = messagesSender;
        }

        public bool IsSubscribedToHelloMessage
        {
            get => _isSubscribedToHelloMessage;
            set
            {
                if (_isSubscribedToHelloMessage == value)
                    return;
                
                _isSubscribedToHelloMessage = value;

                if (value)
                    NetworkClient.RegisterHandler<HelloMessage>(_messagesReceiver.OnHelloMessage);
                else
                    NetworkClient.UnregisterHandler<HelloMessage>();
                
                if (NetworkClient.isConnected)
                    _messagesSender.SendSubscriptionChanged(value);
                
                // По-хорошему нужно вызывать событие при смене состояния или
                // использовать реактивщину и сделать свойство Observable,
                // на которое будет подписан UI
                _subscriptionUI.SetSubscribedToMessages(value);
            }
        }
    }
}