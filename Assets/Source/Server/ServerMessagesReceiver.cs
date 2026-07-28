using Mirror;

namespace MirrorHelloMessage
{
    public sealed class ServerMessagesReceiver
    {
        private readonly ServerMessagesSender _messagesSender;

        public ServerMessagesReceiver(
            ServerMessagesSender messagesSender
        )
        {
            _messagesSender = messagesSender;
        }

        public void OnSubscriptionChangedMessage(
            NetworkConnectionToClient connection,
            SubscriptionChangedMessage message)
        {
            _messagesSender.UpdateClientSubscription(connection, message);
            if (message.IsSubscribed)
                _messagesSender.SendHelloMessageToAllSubscribers();
        }
    }
}