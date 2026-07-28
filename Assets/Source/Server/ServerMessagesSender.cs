using System.Collections.Generic;
using Mirror;

namespace MirrorHelloMessage
{
    public sealed class ServerMessagesSender
    {
        private readonly HashSet<NetworkConnectionToClient> _messagesReceivers = new();

        public void UpdateClientSubscription(NetworkConnectionToClient connection, SubscriptionChangedMessage message)
            => UpdateClientSubscription(connection, message.IsSubscribed);

        public void UpdateClientSubscription(NetworkConnectionToClient connection, bool isSubscribed)
        {
            if (isSubscribed)
                _messagesReceivers.Add(connection);
            else
                _messagesReceivers.Remove(connection);
        }

        public void SendHelloMessageToAllSubscribers()
        {
            foreach (var messagesReceiver in _messagesReceivers)
                messagesReceiver.Send(new HelloMessage {Text = "Hello Client!"});
        }
    }
}