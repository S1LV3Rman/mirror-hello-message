using Mirror;

namespace MirrorHelloMessage
{
    public sealed class ClientMessagesSender
    {
        public void SendSubscriptionChanged(bool isSubscribed)
        {
            NetworkClient.Send(new SubscriptionChangedMessage {IsSubscribed = isSubscribed});
        }
    }
}